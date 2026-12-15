# Engine, SF2 rules and story-program boundary

## What needs repair before broader script reuse

**Decision for [#2858](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2858)
under #1881.** Keep the state-driven engine and typed programs. Fix the balance and save
boundaries first. Two scripts with the same behavior can also produce different play under
a different name or instruction layout. Remove those dependencies where demonstrated before
promising that kind of substitution. The voyage pilot can proceed independently of the battle
repairs. It needs a content selection boundary and a test of both routes.

High rigor because one input can affect combat, the returning party, the next scene and a
durable record. This is an implementation review against [ADR 0019](../../../docs/decisions/0019-state-and-content-driven-remake-engine.md)
and the [architecture](../architecture.md) through ending and bonus entry. It changes no
behavior or acceptance contract. Findings below use **Confirmed** for source-level facts,
**Inferred** for consequences deduced across those calls and **Unknown** for unobserved reach
or delivery. Test references name reproducible starting points and existing assertions.
No new runtime pass is claimed.

**Review object.** `7adf9560ae3d8336753c9496b6b270a4a77e3161`, tree
`c9cd11e951c53e26ff6fb61e93fe0ea594df7932`. From the assigned
`d1a32b4daa3c4c6d2ca44c962cd87d59013a7da6` only the accepted #2856 design and its doc
routes changed. The [post-campaign assessment](#post-campaign-boundary-assessment) and
earlier reviews below retain their own bases. B1/B2, the finite pre-voyage fixes and F6–F8
remain attributed there. The current questions concern different states and consumers.

Source locators below use unique file stems, with lines at the review object. D, A and C
are `remake/src/Sf2.Remake.{Domain,Application,Content}` respectively, G is `remake/game/src`,
T is `remake/tests/Sf2.Remake.Engine.Tests` and P is `src/sf2tool`. Locate a stem with
`git ls-tree -r --name-only 7adf9560 -- remake src/sf2tool` and read with
`git show 7adf9560:<path>`. F followed by a number in a gameplay trace denotes a story flag.

### P1 · A reward can take gold away and a legitimate balance can block Record

**Current status · [#2874](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2874).**
On `8b6ebdc2`, both Search commands turned 1,200,000 plus 30 into 999,999, and Record
rejected 1,000,003 after a sale. Both now use `BattleRewards.Gold`, and field reconstruction
checks `BattleRewards.MaxGold`. T `FieldSearchTests` and `BattleSearchTests` confirm 1,200,030,
saturation at 9,999,999, repeat Search without another grant and battle turn consumption.
The field tests and T `SettledFieldSnapshotTests` exercise church Record and a fresh session
from serialized bytes after Search and sale, spending after Continue and rejection of 10,000,000.
Natural reach remains **Unknown**. The original finding and arithmetic control below refer to
the review object.

**Confirmed.** The [field](../../../docs/research/world/field-search-control.md) and
[battle search](../../../docs/research/battle/battle-functions.md) paths call `IncreaseGold`.
The [arithmetic evidence](../../../docs/research/battle/runtime-rng-and-battle-math.md)
at `0x899A`, `tests/fixtures/h3/gold-boundaries-v1.json` and the
[economy contract](../../../docs/design/synthesis/themes/progression-and-economy.md)
put the cumulative limit at 9,999,999. D `BattleRewards:23` widens the addition and saturates
there. A `ShopService:117–120` uses it for sales. D `BattleTurnFlow:80` and
`BattleContinuationRestore:16` admit that range. C `FieldSearchReader:18` and
`BattleSearchReader:44` bound a single award. That is a different quantity.

* Search an unclaimed 30-gold location. A `FieldSearch:109–120` and D `BattleSearch:40–43`
  clamp the **result** to 999,999. The field receipt or A `BattleSearchContinuation:30–51`
  consumes the opportunity, with turn consumption in battle. G `BattleSearchView:76` can
  still announce the award. T `FieldSearchTests:345–351` and `BattleSearchTests:136–149`
  actually expect the lower cap starting at 999,995 and 999,990. Correct totals are
  1,000,025 and 1,000,020. At 1,200,000 the same addition **loses 200,001**.
* Keep the balance instead. T `ShopServiceTests:381` already uses 9,999,997 and
  `PhysicalBattleTests:340–346` exercises the upper range. A `BattleOutcome:36,77` carries
  battle resources back. `FieldPartySnapshot.Rebuild:53` rejects any balance above 999,999
  with `save-range`. `SettledFieldSnapshot:29–60` rebuilds during capture as well as on
  restore. `GameSession:40–48` publishes the church candidate only on success.

**Inferred.** A legitimate sale crossing one million can disable a settled field save.
Searching for gold can make the save eligible again by destroying money. The failure is
before publication. **Unknown.** How often sustained ordinary play reaches the threshold.
The discrepancy is in the reducers, snapshot and their assertions, independent of the
performance work in #2284. The field (#1430) and battle (#1662) search cases cover
consumption but agree with each other on the wrong number.

For a direct arithmetic control, read the three limits from the additions at this object.
At 1,200,000 this gives 999,999 twice and 1,200,030 once. This evaluates the expressions
independently of a session.

```powershell
$files = git ls-files remake/src | Where-Object { $_ -match '/(BattleSearch|FieldSearch|BattleRewards)\.cs$' }
foreach ($file in $files) {
    $source = Get-Content -LiteralPath $file -Raw
    if ($source -notmatch 'Math\.Min\(([\d_]+)UL, \(ulong\)\S+ \+ (gold|award)\)') { throw $file }
    $limit = [int]$Matches[1].Replace('_', '')
    foreach ($balance in 999990, 999995, 1200000, 9999990) {
        "$file $balance + 30 = $([Math]::Min($limit, ($balance + 30)))"
    }
}
```

**Repair and acceptance.** Domain owns one cumulative limit and addition. Use both in
search and the limit in field reconstruction. Keep award admission and full-pack behavior.
Vary both existing searches below, across and above one million and near 9,999,999, then
search again. Verify the actual balance, receipt and battle turn. Sell across the threshold,
Record, cold Continue, spend and return from battle. Reject 10,000,000 on read. Fix the
two incorrect expectations against the named evidence.

### P1 · A legal Caravan exchange can leave the party unable to save

**Current status · [#2875](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2875).**
**Confirmed** in an authored session on `4f7f45fb`. After conversion and retreat, exchanging
reserve 13 for active 23 kept F23, cleared F55 and set F45. Back at walking input with 13
active, `QueryFieldSnapshot` returned `save-shape`. [Caravan Relief](../application/caravan-services-design.md#join-and-purge)
now checks the proposed active list before commit. T `Battle32RulesTests` covers unchanged
state on refusal, cancel, leader protection, legal exchanges at 13 and 12, direct Purge,
Record and cold Continue with inactive resources and slot 143, and retry trimming.
The test places a Caravan caller on the return map. Natural access and retail behavior
remain **Unknown**. The original finding below refers to the review object.

**Confirmed.** [Battle32](../application/battle32-jaro-moun-approach.md) permits temporary
overflow through conversion. T `Battle32RulesTests:45–79` starts with active members 0–11,
converts 143 to 23, runs JoinAI, retreats, cold-restores 13 and goes straight to a new
formation. A `BattleEntry:97–105` trims there. The gap is **before** that entry.

1. Keep an initialized, living, joined reserve such as member 13 in addition to those twelve.
   After conversion retain F23, F55 and the converted slot through retreat. Reach the
   [Caravan](../application/caravan-services-design.md) while still at 13. For an isolated
   service comparison use the interaction in T `CaravanWorldServiceTests:17–19`. Its later
   join of 23 with space available exercises the opposite direction.
2. Choose Join, select 13 and relieve 23. G `CaravanServiceView:103–138` offers the active
   list from joined actors (A `PartyDetailsQuery:34–49`). A `CaravanService:53–74,106–118,139–162` requests relief at or above capacity,
   protects the leader and commits party, flags and lists. D `MapPartyMembership.Deploy:34–46`
   clears F55 and adds F45. Thirteen remain active. Closing to walking does not enter
   `BattleEntry`. A `ProgramRunner:125–141` can derive the same active set again.
3. Request a settled field save. A `FieldPartySnapshot:43–48` requires F55 for overflow
   (`save-shape`). `SettledFieldSnapshot:146–155` independently requires 23 in a retained
   13-member active list. Conversion provenance alone no longer suffices.

**Inferred.** The successful exchange prevents a new Record until formation changes.
Purge to twelve is a useful control. **Unknown.** Natural timing of the overworld interaction
after the fixed Map2 return, and retail selection at thirteen. For the former check the
south exit toward Map78, F530 and stationary Caravan availability with F65 at walking input
(A `CaravanRuntime:13–24`, `ExplorationDispatcher:649–656`). The pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`,
`disasm/code/common/menus/caravan/caravanactions_1.asm:96–124`, branches to relief at or
above capacity. This establishes the comparison only.

**Repair and acceptance.** Application should preflight this exchange and explain Purge
first if retaining the current save contract. If the exchange must succeed, reconcile both
restore checks with proven overflow provenance. Preserve the ordinary cap, leader protection
and retry policy. Exercise the above sequence plus relieving a different nonleader, Purge,
cancel and direct retry. Require unchanged state on refusal or cold equivalence on success,
including inactive resources and retained 143.

### P2 · Inspect can clear publication uncertainty without reading the affected slot

**Confirmed.** [The save contract](../application/battle-save-and-continue.md) at lines
596–597 and 899 requires reconciling the actual slot before another write. G
`LocalSaveStore:66–76,117–169` checks the pair under lock and distinguishes attempted
publication from a temporary-file failure. A history page reads at most six pairs. The new
slot number is offered even on the first page.

With slots 1–6, create 7 from page one. Let the move succeed but final validation fail.
G `OpeningPersistenceHost:143–172,235–243,364–398` remembers uncertainty as a Boolean.
Choose Inspect. `ShowContinue:426–450` awaits history for the current page and clears the
Boolean. The target is absent from rows 1–6, the selection falls back to row zero and
Cancel can return to play. The Save and quit guards at 305 and 572–595 now see false.
Even for an existing slot 7, closing and reopening the panel can reset page and selection
(202–205). New Game has the same uncertainty callback and offers Cancel
(`NewGameSetupHost:24–48,109–120`), with no equivalent check in `BeginNewGame`.

**Inferred.** Players can resume writing without learning whether their last save took.
Normal per-write rechecks still apply. **Unknown.** Actual disk outcome and frequency.
[#1638's failure controls](../verification/battle-save.md) cover different publication
stages. A single-slot inspection cannot detect this page error.

**Repair and acceptance.** Host persistence should retain the store and slot on uncertain
write or recovery, read and present that pair including an absent new slot, and keep the
guard on storage failure. Share it with New Game. On disposable storage compare a denied
replacement of 7, failed readback after creating 7 and a pre-move failure. Check Back,
Inspect, unrelated pages, cancellation and window close. No blind retry or forced restore.

**Disposition.** [#2876 reproduction and repair](../verification/battle-save.md#slot-inspection)
confirm the cross-page failure under controlled replacement denial and record the corrected behavior.

### P2 · Renaming an outcome program changes the clock

**Confirmed.** P `remake_exploration_battles.py:471,551–572` emits `source-outcome-return`
with fade out, `ReturnBattleMap`, black fade in and end. C `ExplorationContentReader:433,570,844`
and `ExplorationProgramLinker:51,67–76` read typed operations and resolve locations. A
`BattleOutcome:132–134`, `ProgramRunner:244–257` and `MapTransfer:464–482` carry return,
pending warp and target initialization. At `ProgramRunner:594–599` the equal-palette
shortcut requires **both** that literal program ID and an immediately preceding
`ReturnBattleMap` in the instruction array, as well as the outcome continuation and cue shape.

Use the first Galam victory of T `Battle42OutcomeTests:143–171`. Keep the cleared base,
queued Map59 (13,34), retained music and Battle43 entry. From a fresh definition rename the
return program and retarget every reference, or keep its name and put an admitted zero-tick
wait between return and fade (C `ExplorationContentReader:828`, A `ProgramRunner:584–586`).
No saved cursor is being migrated. The otherwise identical black fade falls through to
`ProgramRunner:609–629` and `MapTransfer.BeginFade:162–180`.

**Inferred.** An extra script wait now needs logical time and presentation completion
(`MapTransfer:185–235`) before the next input. **Unknown.** Native duration under that
variation. #2728/#2729 protect the original route. The exact cursor assertion alone cannot
prove equivalence, and an ordinary caller with that same name lacks the required continuation.

**Repair and acceptance.** Give automatic reveal after return a typed meaning in the
producer and Application, dependent on post-init display state. Preserve explicit script
fades. Compare renamed, zero-wait and original forms through the first controllable menu,
with equal and unequal palettes, repeat victory and an ordinary explicit fade as controls.
Compare waits, music and input order, allowing different program locations.

**Disposition.** [#2877 controlled reproduction and repair](../application/battle42-galam.md#return-reveal-and-script-fades)
confirmed an extra managed fade in both variants. The existing producer distinguishes
explicit black fades with `FullBlackFade`. Application now scopes the bare reveal to the
executed return and its caller depth, preserving the selected package.

### P2 · An authored encounter name aliases newly appearing actors to the leader

**Confirmed.** In `remake/content/authored/hidden-spawns.json:7,203` change only the two
`hidden-court` keys to `battle-32` in a disposable input. Leave the package, terrain,
deployments and start alone. C `AuthoredScenarioPackageReader:339,430–445` and
`BattleStoryReader.Start:52–55` need no start visuals for this input. D `BattleTurnFlow:34–42`
now synthesizes visual slots solely from the encounter name. This runs even without the
`NewBattle` and F23 conditions of the retained-enemy rule at 67. Leader and sentry are
placed. Both initially unplaced actors receive slot zero. `BattleVisualState.ProjectStart`
checks conflicts among placed actors only.

Use T `HiddenSpawnSessionTests:19–54`, North, Stay and complete both appearance waits.
A `BattleRoundContinuation:58–75` and D `BattleSpawnRules:33–63` update actors while
`EngineBattleState.With` preserves aliases. A `BattleVisibility:21–22` and G `BattlePresentation:43–47` supply logical
actors to `BattleMapViewport:41–42,359–395,444`, where the leader, returner and hidden
actor resolve to the same marker. Four living actors have only two display keys.

**Inferred.** Positions and later movement overwrite the same node despite distinct
targeting. **Unknown.** Native appearance under this authored variation. This makes no
claim of hidden spawns on the selected private Battle32.

**Repair and acceptance.** Bind the slot requirement to the admitted conversion capability
(C `PrivateBattle32Bindings` and battle entry), keeping the deliberate 143→23 alias.
Ordinary authored encounters should remain independent of spelling. Verify both names,
all four positions after appearance, death, return and next selection, then actual conversion
and retry. Do not globally forbid shared presentation identity.

**Disposition.** [#2878](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2878)
reproduced the collision in `HiddenSpawnSessionTests` on `95c9f2ee`. After North, Stay
and both waits, only the renamed input resolved to `leader, leader, leader, sentry`.
With [conversion visuals bound at admission](../application/battle32-jaro-moun-approach.md#conversion-visuals),
both names keep separate keys for leader (2,3), returner (2,2), hidden (3,3) and
sentry (6,6). After both kills only the returner reappears, and the leader can move
south again. These are controlled session observations. Native rendering and natural
campaign reach remain **Unknown**.

### P2 · A region program can re-enable fallback labels for live sprites

**Confirmed.** A `BattleRoundContinuation:32–42` marks the selected row played and retains
a program across waits. During a Battle32 region dialogue with sprite-backed actors,
G `BattleSessionView:527–545` presents the board. `BattleMapViewport:207–229,363–404,614–645` creates a numbered label per deployment,
hides it for each displayed sprite, then shows **every hidden label** with a physical
visual for the duration of the program. Hidden because a sprite is in use and absent from
the board are indistinguishable to that loop. Its intended exception is a retained scene
subject. `ObserveActors:587–607` reports the sprite's visibility when it exists, so the
reported visibility can be correct while the label is also visible.

**Inferred.** Extra labels or stale subjects can appear behind or alongside a sprite.
**Unknown.** Actual occlusion and visible pixels. Prior sprite identity evidence does not
measure the sibling label. **Repair and acceptance.** G should keep a single representation
per projected appearance and retain only a requested off-board subject. Inspect live node
visibility, physical key and position at the region wait, after conversion and on return to
the next turn. Include a dead subject, an unrelated casualty and the label-only board.
No change to HP, activation, conversion or program scheduling is required.

**Disposition.** [#2879](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2879)
**Confirmed** on `ada99893` with the public `jaro-conversion.json` region start and synthetic
map sprites. During both dialogue waits the physical `enemy-jaro` sprite at (336,240) and
its sibling label at (290,196) were both visible in the tree. The animated leader also
had both nodes visible and the fallen sentry had a label at (578,196).

G `BattleMapViewport` now checks the camera slot and open text speaker against the label
and sprite for each requested appearance. Run the [controlled Debug build](../development-and-verification.md#locked-net-workflow)
with `--headless --path remake/game --script res://probes/engine_hd_battle_raster_observation.gd -- --region-board`.
G `BattleRasterObservation.ObserveRegionBoard` checks the actual siblings through camera
wait, both dialogues and the next player selection. The 143→23 alias keeps one sprite
or one numbered marker on the label-only board, including when HP is zero and the
position is still projected. With no position, only a current camera or text request
retains the label at (386,196). It clears on return to the leader. The unrelated
casualty stays hidden. Natural campaign reach and pixel occlusion remain **Unknown**.

### P2 · Warp admission rejects an unrelated entry after End

**Confirmed.** Use T `ExplorationSessionTests:920–978` and its ordinary East move in
`WarpWorld([], false, 123, onLoad: …)`. Use this instruction sequence for the destination.

```csharp
[new WriteFlag(602, true), new EndProgram(),
 new PresentCue(PresentationCueKind.FlashWhite, "white"), new EndProgram()]
```

Entry zero ends before the separate entry at two. The latter uses the existing unsupported
flash binding from `UnsupportedStaticBindingsRejectBeforeMovement`. C
`ExplorationContentReader:829–847` can represent it and `ExplorationProgramLinker:13–17,67–76`
checks locations. A `ExplorationDispatcher:603–644` calls `MapTransfer.Validate:36–75`.
After resolving pure leading flag branches and jumps, `Check` scans the entire suffix,
including through end, return and the fallthrough of unconditional jumps. `ValidateFlash:99–105`
throws `flash-pulse-binding` before the move. `ProgramRunner:277–291` would have ended
or returned without reaching the flash. Moving entry two to a separate program removes
the rejection without changing the requested path.

**Inferred.** Merely packing independent entries together can block travel. **Unknown.**
Which selected destinations, if any, contain this arrangement. #1561's pure dispatch
narrowing does not address unconditional termination after a write.

**Repair and acceptance.** Limit Application preflight to possible successors. Stop at
unconditional exits, follow a jump without fallthrough and retain caller tails after calls.
Keep conservative conditional arms after mutations. Compare split and packed variants
through F602 and walking input. An actual jump to the bad flash must still reject before
movement. Preserve the separate dynamic failure case with its consumed prefix and cursor.

**Disposition.** [#2880](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2880)
**Confirmed** with the [ordinary East cases](../../tests/Sf2.Remake.Engine.Tests/ExplorationSessionTests.WarpPreflight.cs).
On product `f35cbf41dd39b4c7c89f5c13f2df07496fc37af8`, the split script allowed walking.
The packed End, callee Return and skipped jump fallthrough each rejected the first East
with `flash-pulse-binding`. After the repair all four set F602 at (9,9) on the destination
and accept East to (10,9). Pure entry dispatch still uses the admitted flags. After a write,
preflight follows both conditional arms, including a jump back to the entry. A bad flash
at a jump target, in a callee or after a call still rejects before movement with no
observations. `DynamicOnLoadFailureKeepsMapConsumedWorkAndCursor` still stops on the
destination at `arrive[1]` with F603 set and 27 ticks consumed. **Unknown** whether
natural campaign play encounters this layout.

### Where authority held under variation

**Confirmed** here means the named code and assertions distinguish these alternatives.
These are the controls for the findings, with the limits of each comparison.

**Which actor can reach a target and pay for an action?** A `BattleAdvancer` consumes the live queue,
control and status. D `WeightedMovement`, `SourceEnemyAi` and `SourceMoveOrderAi` separate passable
cells, payable stops and thinking state. A `BattleMovementContinuation` waits for route delivery
before the next selection. T `BattleMovementTests:17–111` varies an edge, an ally in the path and
forest cost. `BattleTerrainTests:17–99` changes protection independently and follows AI lethality
through settlement. `SourceEnemyAiTests:20,157–227` rejects a detour and changes mover and thinking
draw. No expected round or probe receipt chooses the destination in this path.

**Can the second hit, recoil or counter undo the first?** D `Sf2PhysicalAction:163–204,211–305`
carries HP and MP, checks survival and counter range, uses the moved destination for the defender and
resolves drops before action awards. `BattleActionResolution:666–705` and A `BattleSceneContinuation`
publish the staged changes. T `PhysicalBattleTests:104–188`, `PhysicalCurseTests:81–126` and
`PhysicalMpDrainTests:109–162` cover carried rounds, lethal second hits, lethal recoil and prior
drain. Check death, custody, one reward and next living actor together. No case for moving follow-up
logic into scenario scripts.

**Can a target be both payer and recipient, or already dead?** D `Sf2AttackSpellAction:69–172` walks
ordered targets and accumulating awards. A scene payment is separate from each target reaction. T
`AttackSpellSessionTests:26–74` exercises two deaths and cancellation. `EnemySpellSessionTests:15–135`
separates unsupported automatic area selection before movement from player area casts and ordinary
automatic Blaze/Heal. `MuddleConfusedTurnTests:77–185` varies self-hit and allegiance.
`PermanentGrowthItemTests:93–103` makes Bread on a fallen target an explicit supported case. A global
living-target gate would break it.

**What carries across growth, service and inventory decisions?** D `Sf2BattleProgressionRule` and
`Sf2ClassRules` distinguish earned bases, class caps and refreshed stats. A `FieldService`,
`FieldInventory` and `CaravanService` resolve actual holder and equipment. T `BattleGrowthTests:13–90`
checks one threshold and live spell choices. `FieldServiceTests:19–156` varies cursed duplicates,
consent, material holder and appearance availability. `CaravanDepotServiceTests:34–127` keeps unknown
custody distinct from empty, tests a reserve, stale input and a later callback failure after deposit.
G menu indices do not authorize a second payment.

**Is return failure atomic?** A query or cancellation spends nothing. After confirmation a paid escape
and a selected unlock change can survive a failed destination lookup. A `BattleOutcome` invokes
`Sf2OutcomeReturnPolicy:10–45` with completed state or the specific 38/39 disarm rule, then
destination and raft policy. T `BattleRetreatTests:23–180` compares eight MP, dead party members,
another armed return and a rule override. Restarting the command risks charging twice. Preserve this prefix
separately from the pre-commit refusal above.

**Does changing maps imply a new visit?** A `ExplorationDispatcher` resolves occupancy and the first
enabled row. `MapTransfer` differentiates retained scroll, fresh rebuild, current map and scripted
scene load. D map geometry and A `FieldLayout` drive collision, layers, roofs and stairs before G
projection. T `LayeredFieldMovementTests:16–37` varies secondary offsets and follower layer.
`RaftTravelTests:17–120` compares parked raft, scroll, encounter dismount and rebuild.
`FieldVisitSnapshotTests:22–215` distinguishes saved words and cast, living recovery, queued warp and
a post-move recovery fault. A scene change alone cannot justify respawning or healing.

**Who owns an actor during a script?** C `ExplorationProgramLinker` resolves locations. A
`ProgramRunner` owns cursor, caller return, live flags and pending warp. `BattleRoundContinuation`
commits the played flag before nested waits and resumes into population without reselecting the row.
`MapTransfer:380–405` retains the scene cast across a black scene load. T `FieldCurrentEntitiesTests`
and `FollowerTransferTests` distinguish physical list order from logical identity and explicit reload.
Rebuilding active members for field input does not eagerly rewrite every counted party list. The two
display defects above are downstream of that distinction.

**Can fast input consume the next decision?** A `DialogueSegmentSkip:11–32,73–115` and
`BattleEntrySkip:9–22` use scoped requests, with 32 operations per entry batch and 32,768 per request.
Choice, name, service and mandatory item decisions stop automatic work. T
`DialogueSegmentSkipTests:19–175` crosses nested dialogue, defeated staging and region waits without
consuming appearance delivery. `BattleEntrySkipTests:18–215` varies speed, enemy-first, stale
completion and unsupported work. G still owes resource and audio delivery. A completed text window
alone grants no fresh choice or next skip.

**Which music survives a scene?** A `ExplorationMusicRunner:115–145` separates carrying bound field
music from invalidating stale history and rejects context replacement during a music wait. G
`SessionAudio:195–247` consumes the selected context. T `ExplorationMusicTests:22–216` varies early
completion, fixed waits, previous music and acknowledgment. `SceneMusicContextTests` covers the scene
seam. Keep #2850's carry across scene loads for both voyage variants. It differs from F8's
selected-view identity. Actual device latency remains outside this check.

**What can Continue reconstruct?** A `OpeningSave:10–26` checks package, gameplay revision, rules,
recipe and provenance. A lower otherwise matching recipe reports `save-version`. C `OpeningSaveJson`
reads the wire shape. A `BattleSave:48–99` checks a stable actor, layout and unmoved preview.
`BattleRestore:16–64` reconstructs against content, while `FieldVisitBindings` relinks visit state.
Preserve intentional old-recipe rejection (#2487), including roster changes. Do not advance AI to find
a convenient replacement turn. A matching old package name cannot prove compatibility with a future
script selection.

**Does completion leak into a new session?** A `EndingWitchRunner` waits for the completion result. G
`EndingCompletionHost:32–49` and `EndingCompletionStore:65–102` own publication and readback. T
`EndingWitchTests:20–103` retains the cursor on failure and distinguishes completed bonus from first
unlock. `BonusBattleJourneyTests:16` carries the live party. A `BonusBattleContinuation` and G
`BonusBattleTerminalHost:14–83` separate terminal choice, session ownership, re-admission and release.
The Map63 role check and A `SessionContract:144` literal `battle-0` suspend exclusion remain bound to
the supported catalog. Revisit if another package can supply that role. No supported alternate bonus
save was established.

**Unknown.** Final status after a first-hit ailment followed by ordinary second damage
deserves a narrower comparison than counting assignments. D `Sf2PhysicalAction:218–253`
emits damage and ailment separately. At the pinned source above,
`disasm/code/gameflow/battle/battleactions/attack.asm:38–58`,
`inflictdamage.asm:113–121` and `inflictailment.asm:44–55,86–90` also separate damage
status sampling and a reaction. Compare first proc then normal hit versus dodge through
delivery and next actor before calling a later status write a parity defect. No hardware
conclusion follows from the shape of the writes.

### Which changes belong to content selection

The [accepted design](../content/modding-design.md) makes original play the intended default
and continuous voyage opt-in. The inspected producer still composes the continuous route.
No launch selector or working new default is established by that decision.

1. **Keep the branch and staging in content.** P `remake_voyage_content.py:44–118,160–217`
   changes the captain's Yes call (`map44-1fb-entityevent7:8`) and Map73 first-visit
   fallthrough (`ms-map73-initfunction`) together with `grans-to-parmecia` and `voyage-sea`.
   Restore `cs-54578:0` and the `cs-503a6:0` fallthrough with F700 for the base. The
   alternative calls the shared `cs-50426:165` tail and sets F700 itself. A captain-only
   replacement can leave the other first-visit trigger enabled. Verify No, both Yes paths,
   skip at the hold, later Map73 entry, F700 once and Map14 (40,8) Left then Down.
2. **Resolve assets and references before play.** C `ExplorationContentReader:166–167`
   recognizes the chart. `PrivateVoyageSceneContent:12–61` joins Map66/73 donors, common
   water block 3, ten-bit block range and matching animation phases. These dependencies
   travel with the chart. Verify missing or mismatched donors, removed references and
   unchanged world maps before starting a session. Use one effective world for new play,
   restoration and title re-entry. Keep selection identity with save compatibility. No
   voyage-specific branch is needed in movement, palette, audio or the input loop.
3. **Distinguish role, source policy and script spelling.** G `OpeningSequenceHost:90–154`
   handles opening ownership, focus, skip and disposal before title. That role may end
   without committing a campaign. P `remake_ending_finale.py:157–217` validates Peter's
   staging on the producer side. Preserve live camera and logical geometry (#2846).
   A `Sf2StoryPolicy:22` explicitly bounds a source case to `byte-513a8:1` and Map3.
   Treat that as a dependency when substituting that particular caller. None requires
   identifying a Peter scene or voyage route in the general interpreter. The literal
   outcome ID above already affects an otherwise equivalent variation.

**Order of work.** Correct arithmetic and field capture together, then reconcile temporary
membership with Caravan. Close the uncertain-slot gap before broadening save selection.
Repair the two visual paths independently. For general script substitution, remove the
return spelling dependency and bound preflight before admitting equivalent repackaging.
Do not gate the two-route content comparison on a new VM, a universal save migrator or
generalizing every source policy.

### Reproducing coverage and its limits

```powershell
git ls-tree -rl 7adf9560 -- remake/src remake/game/src remake/tests remake/game/probes src/sf2tool
rg -n 'ProjectReference|Compile |InternalsVisibleTo' remake -g '*.csproj' -g '*.props'
git grep -n -E 'source-outcome-return|battle-32|999999|9_999_999|saveNeedsInspection|ValidateFlash' 7adf9560 -- remake/src remake/game/src remake/tests src/sf2tool/remake_exploration_battles.py
git diff --name-only d1a32b4d 7adf9560
```

Count Git blob bytes and group by path and extension. Use `rg` in the named checkout.
The 803 core entries include four projects and four lockfiles. The 795 C# files total
7,860,101 bytes, of which 473 production files account for 3,709,401 bytes.

| Surface | Complete directory inventory in C# files | Project references and review boundary |
| --- | --- | --- |
| D · 105 | Battles Rules 34, State 11, Gameplay Authored 3, Sf2 45, Maps 12 | No project reference. State transitions and source rules. |
| A · 134 | Content Scenarios 18, Gameplay root 1, Authored 2, Sf2 3, Runtime root 10, Battles 31, Exploration 57, Persistence 12 | D. Typed contracts, authoritative session, commands, waits and recovery. |
| C · 68 | Scenarios 58, Persistence 6, Localization 3, Decoding 1 | A and D. Read and bind inputs, including privately pinned content. |
| G · 166 | Root 2, Audio 3, Battles 51, Entry 23, Exploration 40, Input 8, Localization 7, Maps 2, Observation 3, Persistence 2, UI 25 | A, C and D. Mount, project, deliver input and own storage. ExportRelease excludes probe sources. |
| T and shared · 322 | Engine.Tests 321 plus linked `PrivateInputFactAttribute` | A, C and D. Behavior assertions, fixtures and helpers are mixed. Host delivery needs a separate observation. |

The adjacent inventory separates 95 top-level `remake_*.py` files (1,651,534 bytes,
including tooling) from 159 `remake_h4` Python files (845,416 bytes). Trace producer
outputs through the C readers above. PrivateAdmission references C. LiveInspection,
input-quit diagnostics and game probes (13 C#, 177 GDScript and two Python files) are
observation surfaces. No production project reference to T or a reference runtime was
found. The sweep covers directories and dependency direction. Behavioral depth is the
specific call chains above, without exhaustive combinations of programs, rosters or maps.

**Cost and remaining evidence.** Linear file scans and bounded caller inspection, one
worker, under 10 MiB of isolated local files at review, against 650 MiB allowed. No private
pair copy, media generation, external run, profile write, SDK, native, H3 or full suite.
The serial runtime slot was released for E2E. Natural full play, selected-package
frequency, live node visibility, actual failed disk publication, hardware timing and Mod
compatibility remain **Unknown**. The targeted variants above define what would resolve
them. Existing verification drivers and historical receipts are controls, never legality
conditions or new acceptance results.

## Maintenance priorities for content and gameplay changes

**Decision.** Keep the four production projects. Start [#2864](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2864) with candidate package
output and [#2865](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2865) with presentation instructions. The first has unrelated callers
correcting a chapter-specific result. The second has frequent changes on both sides of
a content contract that controls the next input. These are the first two maintenance
priorities under [#1881](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1881). Their priority is independent of player defect severity
in [the behavior review](#what-needs-repair-before-broader-script-reuse).

**Confirmed.** The follow-up uses `b3d789d64dccd683c81b122e17ec77d6f08386d2`, tree
`806c872606769c4eb8bf5f9507320c3154e68cef`. There is no diff from `7adf9560` under
`remake/src`, `remake/game/src`, `remake/tests` or `src/sf2tool`. The
[project references and directory counts](#reproducing-coverage-and-its-limits) still apply.
Domain owns rules, Application owns the session, Content binds definitions and the host
delivers input and presentation. The concentration is **within** those boundaries.
Application's Runtime/Exploration holds 57 files, Content's Scenarios 58. Of 62,883 physical
lines across 473 production C# files, 17 files reach 500 lines and five reach 800. The five
include a localization key list as well as the interpreter and reader. Size alone gives no
reason to split them all.

### How many files changed together

**Confirmed.** In the last 40 matching first-parent commits at that object
(`8ee9fa67` through `d1a32b4d`), 20 touched one to three counted files, 11 touched four to
twelve and nine touched at least thirteen. The count covers the C# production roots and
top-level `remake_*.py` files only. It excludes tests, docs, assets and nested Python tools.

| Change | Commit | Counted files | Boundary exercised |
| --- | --- | ---: | --- |
| Peter's entrance | `a666d649` | 1 | Finale producer |
| Search on nine late setups | `db4ea9e7` | 1 | Existing field search capabilities |
| Pursuit with an unreachable reverse grid | `c256d92d` | 1 | Domain movement rule |
| Scene music carry | `d1a32b4d` | 3 | Transfer, logical music and audio delivery |
| Wing and EGRESS return contexts | `316c4289` | 3 | Content binding, execution and return |
| Menu interaction and modal input | `4a891583` | 15 | Shared coordination and its views |
| Witch farewell through bonus request | `f1517419` | 29 | New ending content and execution |
| Bonus battle, terminal title and Continue | `43288931` | 43 | Session, persistence and host lifecycle |

**Inferred.** Existing commands and rules allowed several corrections to stay local. Changes
to who can resume input, or which session survives a transition, require following many
consumers. A broad change can be justified, as with a shared UI migration. **Unknown.**
Effort per change, defect rates and future Mod development cost. This sample includes a
concentration of ending and UI work. It cannot predict a typical feature's duration.

### Who owns candidate publication

**Confirmed.** Of 130 top-level Python modules in `src/sf2tool`, 95 match `remake_*.py`.
Among these, 18 modules import from `remake_battle33_content`, 18 from
`remake_battle34_content` and nine from `remake_battle35_content`. The sets overlap.
The imports include encoding, copying, writing and actor mounting.

[The writer](../../../src/sf2tool/remake_battle34_content.py#L469-L495) copies a predecessor,
writes world and catalog, checks growth and returns `battle=34` in its summary.
[Battle37](../../../src/sf2tool/remake_battle37_content.py#L149) replaces that value.
[Peter staging](../../../src/sf2tool/remake_ending_finale.py#L227-L230) and
[Yeel](../../../src/sf2tool/remake_yeel_return_content.py#L131-L134) delete it.
**Inferred.** Each new consumer must know which incidental field to repair. This concerns
the summary. There is no evidence here of a corrupt world. For P1 [#2864](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2864), share the
copy and write operations, let callers own identity and compare both a battle and a
non-battle result. Preserve input independence, admission, catalog pairing, byte budgets
and existing external reports. The [Mod design](../content/modding-design.md) and full
campaign reconstruction have separate acceptance boundaries.

### Where to split story handling

**Confirmed.** [ProgramRunner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs#L584-L629)
has 958 lines, including 126 lines starting with `case` after indentation, and appears
in eight sampled commits. Multiple cases may handle the same operation.
[ExplorationContentReader](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs#L829-L847)
has 936 lines and appears in five. `StoryProgram` appears in five. A `present` row passes
through optional-field and type checks, then reaches camera, sound, palette or actor
operations with different delivery requirements. A true source policy may legitimately
depend on the selected game. The outcome rename in the earlier behavior review
demonstrates a dependence on spelling even when the requested operation stays the same.

**Inferred.** P1 [#2865](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2865) can isolate this family inside the existing reader and runtime.
Keep one loop responsible for cursor, call stack, revision, observations and failure prefix.
Compare normal and skipped delivery, late completions, choices, explicit fades and the next
controllable turn. Keep the earlier outcome and warp findings visible as separate behavior
questions. A refactor does not establish that either variation has been fixed.

### Which party values must survive an edit

**Confirmed.** D `BattleStartInput:38–43` already has `WithSeeds` and `WithResources`.
A `ProgramRunner:125–139,750–756`, `CaravanService:139–148` and `FieldInventory:169–174`
restate many of the same fields when changing active members, one resource or custody.
This includes retained enemy 143, visual aliases and death credit. F4's
[earlier recovery fix](structure-and-quality-review.md#f4f5-bounded-repair-disposition)
still stands. **Inferred.** A future field can disappear at one of these boundaries.
P2 [#2866](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2866) should exercise reserves, zero HP, conversion, custody and the next
battle or eligible save. Keep intentional initialization separate from editing a carried
party. The gold and thirteen-member contradictions above illustrate why different
expressions implementing one rule also need review. A text scan misses that relationship.

### What the repeated view code controls

**Confirmed.** G `BattleDiscardView:18–70`, `BattleGiveView:18–73` and
`BattleSearchView:18–66` each restart reveal on a new token, advance visible characters,
deliver `CompleteTextReveal`, page through text and finally acknowledge. The remaining
C# match involves `ApolloEffectView` and `DaoEffectView`. **Inferred.** The three result
views are a useful shared responsibility because an input change has to preserve the
same sequence in each. P2 [#2867](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2867) should vary instant and gradual text, hidden panels
and repeated confirmation in the host. Keep action-specific copy, choices and turn effects
local. A similar effect fragment alone does not establish a useful shared abstraction.

### Where session ownership crosses files

**Confirmed.** Fifteen G files declare parts of `GameRoot`. In `EntryLoadingHost.LoadEntry`
the host checks the panel, entry and session before accepting a background result. It
observes publication before applying cancellation. `OpeningPersistenceHost` and
`NewGameSetupHost` consume the result, while `BonusBattleTerminalHost:49–73` checks
ownership again before releasing a session. **Inferred.** Moving files alone would leave
this ordering implicit. P2 [#2868](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2868) is a design decision about one asynchronous
operation. Trace cancel, uncertain publication, recovery cover and return to title before
choosing whether to extract anything. Keep the actual-slot inspection finding separate from
the independently tracked bonus music failure [#2863](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2863).

### When to group tests by capability

**Confirmed.** At the audit baseline, all 321 C# files in `Sf2.Remake.Engine.Tests` sat in
the project root, excluding the linked shared attribute. Browsing `Ending*` missed the
party setup and outcome helper. Browsing `BonusBattle*` missed the `witchend` start.

**Decision.** Keep these eight files together in [Ending](../../tests/Sf2.Remake.Engine.Tests/Ending)
for [#2869](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2869).
Follow `EndingGuidanceTests.WitchEndAndTheConnectedBonusTerminalNeverOfferAFieldTask`
from the Map20 start through the black draw to Battle00. For party setup, follow
`BonusBattleJourneyTests.CastleMusicRetiresWhenTheFarewellHandsControlToTheBoard`
into `ExerciseDirectFarewell`. It calls `BonusBattleOutcomeTests.Exercise`, a helper
with no discoverable cases. Both tests still load the selected world through
[MitulaReturnTests.ReadSelected](../../tests/Sf2.Remake.Engine.Tests/MitulaReturnTests.cs).
The SDK and verification selector already cover subdirectories.

### Reproducing the maintenance sample

**Confirmed.** A hit requires an identical window of eight retained lines in two different
files of the same group. Trim line ends and apply the prefix filter below. Count each
participating file and each retained line position once, including overlaps. This simple
filter retains some literals, imports continued over multiple lines and data tables. It
does not normalize identifiers or compare semantics. The Python group includes tooling.

| Group | Files | Retained lines | Files with hits | Positions with hits |
| --- | ---: | ---: | ---: | ---: |
| Production C# | 473 | 44,703 | 5 | 110 |
| Top-level remake Python | 95 | 31,588 | 42 | 1,331 |

The first scan counted 1,306 Python positions. It kept just the first occurrence in the
first file for each shared window. Counting every occurrence adds 25 positions, all in
`remake_private_package.py`. The affected file counts and C# result stay unchanged.
The final two values for each group show the first count and the difference by file.
Use these figures to select code for inspection. They measure text overlap only.

Use a clean checkout of `b3d789d6` with full history. At the repository root after locked
setup, pass this body to `uv run --locked --no-dev python -X utf8 -` on standard input.
The inventory and window index run in memory with fixed window size. History inspection
is bounded to the 40 commits. No package preparation, game process or test suite is needed.

```python
import re
import subprocess
from collections import Counter, defaultdict
from pathlib import Path


def git(*args):
    return subprocess.check_output(["git", *args], encoding="utf-8").splitlines()


core = [p for p in git("ls-files", "remake/src", "remake/game/src") if p.endswith(".cs")]
flat = [p for p in git("ls-files", "src/sf2tool") if re.fullmatch(r"src/sf2tool/[^/]+\.py", p)]
tools = [p for p in flat if Path(p).name.startswith("remake_")]


def read(p):
    return Path(p).read_text(encoding="utf-8-sig").splitlines()


sizes = [len(read(p)) for p in core]
tests = git("ls-files", "remake/tests/Sf2.Remake.Engine.Tests")
print(len(flat), sum(p.endswith(".cs") for p in tests), sum(sizes),
      sum(n >= 500 for n in sizes), sum(n >= 800 for n in sizes))
print(sum(any("partial class GameRoot " in s + " " for s in read(p)) for p in core))

for p in core:
    if Path(p).name in {"ProgramRunner.cs", "ExplorationContentReader.cs"}:
        print(p, len(read(p)), sum(s.lstrip().startswith("case ") for s in read(p)))


def scan(paths):
    blocks = defaultdict(list)
    total = 0
    skip = re.compile(r"^($|[(){}\],;]+$|//|#|using [\w.]+;|namespace |from |import )")
    for p in paths:
        rows = [s.strip() for s in read(p)]
        rows = [s for s in rows if not skip.match(s)]
        total += len(rows)
        for i in range(len(rows) - 7):
            blocks[tuple(rows[i:i + 8])].append((p, i))
    hits, first = set(), set()
    for group in blocks.values():
        if len({p for p, i in group}) < 2:
            continue
        for p, i in group:
            hits.update((p, i + j) for j in range(8))
            if (p, i) == group[0] or p != group[0][0]:
                first.update((p, i + j) for j in range(8))
    print(len(paths), total, len({p for p, i in hits}), len(hits), len(first),
          Counter(p for p, i in hits - first))


scan(core)
scan(tools)
for n in (33, 34, 35):
    prefix = f"from sf2tool.remake_battle{n}_content import"
    print(n, sum(any(prefix in s for s in read(p)) for p in tools))

roots = ["remake/src", "remake/game/src", ":(glob)src/sf2tool/remake_*.py"]
widths, touches = Counter(), Counter()
for h in git("log", "-40", "--first-parent", "--format=%H", "b3d789d6", "--", *roots):
    paths = [p for p in git("diff-tree", "--no-commit-id", "--name-only", "-r", h)
             if re.fullmatch(r"remake/(src|game/src)/.+\.cs|src/sf2tool/remake_[^/]+\.py", p)]
    widths[len(paths)] += 1
    touches.update(paths)
print(sorted(widths.items()), touches.most_common(8))
```

To inspect a counted change, substitute its commit in
`git diff-tree --no-commit-id --name-only -r 43288931` and apply the same path filter.
Use `git grep -n 'partial class GameRoot' b3d789d6 -- remake/game/src` to follow the
host declarations. The six tickets above are proposed work. This supplement changes no
gameplay, public format, production directory, test identity or active selection.

## Post-campaign boundary assessment

**Decision: continue bounded chapter work with the existing engine; repair the named seams before
depending on their broader compositions.** No general script VM, engine rewrite or migration of
shared SF2 algorithms into chapter scripts is justified. Three P2 findings concern defeated-scene
resource authority, scene-load follower ordering and logical/adapter music context. They are
[F6–F8 in the structure review](structure-and-quality-review.md#post-campaign-findings), with concrete
variation, correction owners and acceptance boundaries. No new failure of the accepted Battle01–07
through first Map14 route, or P0/P1 on that route, is established by this source inspection.

**Current F6 disposition:** [Issue1566's bounded repair](structure-and-quality-review.md#f6-bounded-repair-disposition)
implements reached-instruction restrictions and typed staging prerequisite failures under #1566,
with affected engine behavior verified; independent acceptance and CI status belong to the Issue/PR. Ordinary field resource/lifecycle
operations retain their existing context. This repairs the implemented F6 seam at the stated finite
boundary; it does not make the interpreter a universal defeated-program executor.

**Current F7 disposition:** [the bounded repair](structure-and-quality-review.md#f7-bounded-repair-disposition)
preserves `CurrentEntities` across scene-map replacement. Actual program cases vary physical append
order, resume the caller tail without target init, and distinguish both explicit entity reloads,
which still rebuild the allocation/list. Party/resources, aliases and existing actor motions remain
intact. The audit-base observations, inferred consequences and retained failures below continue to
describe their named Git object.

**Current F8 disposition:** [the bounded repair](structure-and-quality-review.md#f8-bounded-repair-disposition)
shares immutable selected-view context between logical music, stable save music and Godot delivery.
CameraB/playerA and off-area player variations retain matching area/cue/history, finite generations
and native completion; autoscroll does not change identity. Missing/ambiguous view context fails
before music publication. Save eligibility and the separately owned shutdown warning remain unchanged.

**Standard rigor**, [Issue1564](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1564):
assess reuse and design minimal corrections; retain the existing High-rigor campaign, transaction
and persistence agreements. Scope is this report, the structure review and architecture's current
scope/navigation. Production, tests, research, schemas and other owners remain read-only. No runtime
fix, new chapter, general audit framework, compatibility change or automatic repair dispatch follows.

Inspected accepted commit **`75d682862e7ae196662769c04bd890ed7bf04405`**, tree
**`84b364832c9d77b3cb4ae17fb18c40f6c1dee33c`**; diff from the prior finite audit's
`7fcd630d7474586e3b91aaa69889ca7e294e6007`, plus necessary current callers. Reproduce with
`git diff 7fcd630d 75d68286 -- <path>` and `git show 75d68286:<path>`. Findings pin source links to
that commit. **Confirmed** means inspected source or assertion structure; **Inferred** means the
unexecuted consequence of the stated variation. **Unknown** remains unobserved. Retained campaign
observations and tests are evidence at their own boundaries, never a fresh runtime PASS here.

### Responsibility and consumer matrix

Paths below are relative to `remake/src/` unless prefixed otherwise; class/method names locate the
inspected callers. The [campaign owner](../application/pre-voyage-campaign.md) supplies the admitted
source provenance and retained ordinary-input observations, rather than remake code proving the original.

| Responsibility | Actual chain and valid variation | Assessment |
| --- | --- | --- |
| State publication and staged death | `GameSession.Submit` → `BattleSceneContinuation.End` → `BattleActionCommitter.Publish` → `ContinueStory` → `BattleDefeatedProgram.Begin/Resume` → field-death delivery → `BattleOutcome.Begin`. `DefeatedScene.CompletedWorld` projects poses while the suspended battle owns combat. `BattleEndPositionTests` varies origin and stages a retained ally. | One session publisher remains. F6 is a conflicting temporary resource copy, not a second Godot combat reducer. A changed reset/join in the admitted defeated program crosses an unguarded boundary. |
| SF2 battle outcome policy | `BattleEndPositions.Apply` consumes definition `DeathPositions`; `Sf2OutcomeReturnPolicy.Start/Finish` consumes route, live egress, member layout and completion flags. `BattleOutcome` executes the selected program and shared tail. | Source slots128/158, first active member ordering and immortal members7/28 are finite SF2 semantics, not Battle05/07 IDs selecting generic execution. `CompletedDefeatMap` expresses the admitted capture-on-defeat policy; it is not an arbitrary map load in the presenter. Preserve this fixed-service limit when considering alternative rules. |
| Chapter content and source admission | `src/sf2tool/remake_exploration_battles.py` lowers selected source hooks, after-leader positions and the verified completed-on-defeat tail; `remake_exploration_programs.py`, `_actions.py`, `_scene.py`, `_view.py` lower actual operands. `ExplorationContentReader.ReadOutcome/Link` links them. | Battle05 positions/defeated/after ordering, Battle04 capture, Map73→Map14 and F700 are content. Changing supported positions, text, branch targets or loop counts need not add a runtime chapter case. The reader's broad `defeatedScene` escape is nevertheless F6; compiler finiteness alone cannot constrain authored admission. |
| Ordinary transfer versus scene load | `ProgramRunner` drains `ScriptWarp` through `MapTransfer.Validate/BeginWarp`; `Apply` chooses setup/early battle using passed `rules`, then pushes the actual caller under `OnLoad`. `LoadScene`/`BindScene` retain cursor/callers and bind a black scene; `Return` resumes the tail. | Map73 init may load Map14 then write F700 without running Map14 init. `DepartureProgramTests.WarpInitCanReplaceTheSceneAndResumeItsCallerWithoutRunningTheSceneMapInit` checks the scene/tail and forbidden init; it is not a complete ordinary-warp replay. F7 concerns the retained follower list, not lost callers. |
| Source placement and EGRESS/retry | `MapTransfer.Build(sourcePlacement)` skips blocked-cell rejection but still requires an admitted area. Queued script warps and source outcome projection request it; ordinary walking/warp, preserve-map landing and save rebuild remain strict. `FieldRecovery` → `FieldEgress.Begin` validates recovery/destination before payment; its program flashes, resets living resources and warps. | Battle02's enclosed victory and Map73(26,13) are scripted placement, not permission to walk/save through walls. `PrivateFieldEgress.Bind` admits source overworld Maps66–78 and command77; live egress and F399/F64/F640 remain source rules. Defeat-only fallback is explicit data, never a universal fallback for retreat. `FieldEgressTests` and `Battle02OutcomeTests` vary obstruction, live anchors and failure/payment boundaries. |
| AI classes, recruitment and naming | `Sf2ClassRules` maps Tortoise→11; `PhysicalTargetRules.ClassRank` supplies source priority tables, consumed through mover-specific AI. `JoinPartyMember` uses member bindings and `WithResources`; `CharacterNames.Binding` resolves a unique actor. `NameWait`/`NameMember` validate token/text; `PartyNameHost` submits the command. | Kiwi is not a runtime string comparison selecting AI or join. `KiwiTests` varies mover/ties and name confirmation/refusal. Empty input restores fallback naming without changing membership/resources. Supported different member/actor bindings reuse these paths; new source classes need explicit rule/admission work. |
| Physical following | `SceneEntities.Build` initializes `CurrentEntities` from actual allocation; `AddExplorationFollower` appends after its last physical slot; `FollowEntity` uses an explicit leader. `EntityActionRunner`/`FollowerMotion` perform movement independently of party flags. | Royal followers need not be party members; a scene hide does not remove Jaha from combat membership. `MapEntityLifecycleTests` checks allocation and ordinary copies. F7 identifies the missed `LoadScene` copy; merely retaining entity records does not preserve the chain's append authority. |
| View, waits and audio | `ExplorationViewRunner` owns selected area, independent plane origins/autoscroll and completion. Godot projects these values. `SessionAudio.Observe` uses the logical view area, ignoring mutable autoscroll registers for identity. `ExplorationMusicRunner` still uses the player tile for context. | Counted source loops become finite operations, not a hardcoded voyage timeline. Actual view/music completions and generation tokens remain necessary. Fixed command/channel/PCM timer admission is audio policy, not story sequencing. F8 concerns inconsistent context selection; hardware-exact timing/acoustics remain Unknown. |
| Safe save and Continue | `OpeningSave.Query/Capture` → stability checks → selected `Sf2OpeningRestore.Select/Rebuild`; `OpeningRestore` builds a detached candidate. Map58 recipe uses retained return anchor, F507/F74/F640 and absence of F407/F999. | Legitimate finite policy: generic save/storage does not decide a chapter. Rebuild validates collision/occupancy and does not replay init/outcome/healing. `PreVoyageSaveTests` changes progress and rejects missing predicates; retained fresh-process Continue is bounded evidence. Map14 scene arrival, arbitrary checkpoints and battle suspend remain excluded. |

### Prior dispositions at the inspected head

**Confirmed:** B1's `BattleEntry` captures the post-before-program field binding. Ordinary victory,
defeat and paid retreat consume it; source population intentionally resets speed32, while strict
named authored worlds retain their configured speed. `FieldPlayerReturnTests` includes traveler96,
scout192 and later transfer. B2's `MapTransfer.Apply/Validate/BeginWarp` and program callers carry the
selected `SessionRules` into early selection; `MapTransferPolicyTests` includes refused selection
and retry without replaying accepted prefix writes. These fixes are not reopened by the campaign.
F6's new defeated-scene admission must not be mistaken for B1 coverage of arbitrary named scenes.

**Confirmed:** F4/F5 are merged via
[PR1545](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1545), commit `a5e68a53`, already
an ancestor of this audit. `WithResources`, recovery validation and pre-silence target requirements
remain present. The later campaign's recovery now clears only the admitted silence bits `0xC0`;
other nonzero bits still refuse. The older statement that *all* nonzero status refuses is historical,
not current policy. Original F4 API failure and F5 pre-fix failures remain below/at their owner.

### Continuation, sampling and retained limits

The audit-base recommendation was F6 before adding resource-affecting defeated scripts or admitting new defeated
profiles; F7 before scene-load/follower-append composition; F8 before explicit music/history waits
in scenes whose selected view and player area differ. Unrelated bounded content can proceed after
declaring its own unsupported operations. F6/F7/F8 now have the bounded dispositions above.
The audit recommendations alone do not authorize further runtime fixes.
Prefer explicit restrictions at an unsupported context over accepting a write then losing it; do
not disable legitimate ordinary field scripts or replace the engine with a universal VM.

This is a responsibility-led sample, not an exhaustive proof of every opcode, malformed package,
custom algorithm, full campaign, performance or original reach. Identifier searches only located
owners; conclusions above follow the named callers and changed-state examples. Selected text reads
are linear in inspected bytes, with bounded scratch below2 MiB and no private payload processing,
new runtime experiment, SDK build, Godot/emulator run or full-route replay. Document/link/fence checks,
`git diff --check` and clean-head planner/CI are the audit gates; their actual results belong to the
Issue/PR handoff. No gameplay environment is controlled by this audit.

Preserve the campaign's completed2069 PASS/25 FAIL/2 SKIP aggregate and its narrow dispositions.
The two private probes
`PrivateExplorationTests.APrivateWorldWithDifferentRomProvenanceCannotStartTheSession` and
`PrivateExplorationTests.PrivatePresentationBytesAndRequiredSpriteLinksAreAdmittedBeforeStartup`
stopped at `document-size` before their intended identity checks during that retained run. The
[current probe disposition](../development-and-verification.md#private-world-mutation-probes) records
the measured serialization cause and direct staged-package replacement for the obsolete validation
nodes. All three rejection codes, valid admission and strict size rejection pass. The historical
failures remain; the aggregate was not rerun. ObjectDB exit causality remains **Unknown**.
Source natural reach, original timing/media,
physical devices and human play/aesthetic acceptance remain separately bounded; no source review
or retained native observation closes them.

## Finite pre-voyage audit

This section retains #1528's original scope/base and evidence. The post-campaign assessment above
owns the current continuation decision.

**Decision at that base:** continue bounded development with the existing modular monolith and typed programs.
No P1 or general engine/script redesign was identified in the five accepted changes for
[#1528](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1528).
The [current repair disposition](structure-and-quality-review.md#f4f5-bounded-repair-disposition)
records **F4/F5 implemented under #1536 and merged in PR1545**. Recovery and related same-lifetime resource edits preserve carried context; targeted
spell preparation requires selection before the silence shortcut. Audit-base source/failures below
remain evidence of the original findings. Unrelated bounded work can proceed; this is not acceptance
of the complete Battle03–07 or first-departure route.

**Standard rigor:** the outcome is a continuation decision and minimal repair design, under the
[finite batch agreement](../domain/special-mechanics-design.md#finite-pre-voyage-foundation-agreement).
Existing High-rigor transaction/save requirements remain. Tracked ownership is exactly this report
and `structure-and-quality-review.md`; architecture navigation already reaches both. No production,
test, content, research, schema or gate policy changes were part of that audit. The separate #1536
repair scope and executable acceptance are owned by the linked disposition. Main-gate retains
independent acceptance and integration; this report opens no implementation tickets.

Inspection is the diff from accepted `9a99132a325218c81f47528f6dfdee51a0c02ff9` to
**`7fcd630d7474586e3b91aaa69889ca7e294e6007`**, tree
**`b6d8b2f22e2a0b65f18d5c2d6718f1f2df1e9a3c`**, plus the named necessary callers.
Use `git diff 9a99132a 7fcd630d -- <path>` and `git show 7fcd630d:<path>` for these observations;
later historical sections retain their own bases. All five implementations were independently
accepted before this inspection. **Confirmed** means source structure, inspected assertions or the
explicit F4 API observation. **Inferred** marks unexecuted consequences. **Unknown** remains an
unobserved boundary. Reading a test or an earlier native report is not a fresh PASS.

### Current responsibility and variation assessment

| Boundary | Confirmed source trace and representative variation | Assessment |
| --- | --- | --- |
| One state publisher | `GameSession.Submit` admits session/revision/actor, routes ordinary and `ShopCommand` inputs, and alone assigns `_current`. Domain returns candidates; `ProgramRunner.Commit` and scene continuations construct snapshots for that publisher. | No second mutable party, inventory, spell or shop authority was introduced. Query/selection changes do not publish an action or spend its resources. |
| Equipment and ordinary legality | `BattleEquipment.Physical/Attack` derive range and ATT from live loadout/base progress. `Sf2PhysicalAction`, `EnemyPhysicalDecision` and `AiMovementRules.AttackPosition` share selected physical geometry. `EarlyRangedPhysicalTests` changes 1–1/1–2/2–2 range, equipped slot, occupied tiles and mover/class priority. | Ordinary legality is not selected by Bowie, a battle number, a reference round or anticipated level. Source class/prowess mappings remain finite SF2 policy; private class identity is admitted in Content. |
| Player damage spells | `Sf2AttackSpellAction` resolves a legal center and source-ordered area recipients, then shared drop/progression work. `BattleChoices` rechecks action/target at confirmation. `AttackSpellAdmissionTests` varies learned levels and composes growth, drops, outcome and walking re-entry. | Damage definitions stay separate from healing/fairy playback. BLAZE1–2/BLAST1 is an explicit supported family boundary, not a universal spell engine. F3's definition replacement remedy is consumed here. |
| Enemy choice versus execution | `SourceEnemyAi`/`SourceMoveOrderAi` call finite attack/heal/support decisions. `BattleDecisionRules.Decide` discards the preparation preview; only decision state/RNG is retained. `BattleMovementContinuation.FinishAutomatic` then uses the same `BattleChoices.Prepare` and scene as player actions. | No duplicate MP/reward publication found. MAIN category draws are separate from thinking draws. Mage spell ties and mover-specific physical ties are distinct. Unsupported enemy area variants reject before movement publication; these were corrected in #1525. |
| Shared effects, cost and reward | `BattleSceneContinuation` pays at `ActionMessage`, applies each reaction at its delivery boundary, and awards at the shared tail. Later area recipients enter `TargetEnter`, not another payment. Enemy damage/heal creates no ally EXP award; `BattleAfterTurnContinuation` orders sleep, silence, poison and queue consumption. | Existing staged commits and wait identity remain useful. `EnemySpellSessionTests` and `SilenceSessionTests` inspect payment, no enemy reward, stale completion, combined statuses and separate extra actions. F5 concerns missing target admission before this chain, not double payment. |
| Story versus services | `ShopInstructionReader` admits immutable stock/catalog; `ProgramRunner` supplies an `OpenShop` wait and resumes its actual caller. The maintained source compiler lowers admitted `j_ShopMenu` operands. `ShopService` owns ordinary Buy/Sell terms and confirmation. | Galam identity is at source-content selection, not runtime price/recipient legality. Default Map16 has no shop rows; F663 callers135/144 select stock1/16. F530 remains excluded. This follows the accepted [source admission owner](../content/profiles-and-trust.md#finite-galam-shop-admission), not a new original-game observation. |
| Transaction and save | `ShopService.Submit` revalidates token, phase, offer, live member/slot, funds and capacity; gold and detached loadout enter one `ProgramRunner.Commit`. `OpeningSave.RequireStable` excludes active waits; completed resources use the existing capture/restore payload. | Cancel/full/poor/stale input retains resources. Later caller failure retains the completed trade. `OpeningSaveTests.CompletedShopResourcesUseTheExistingSavePayloadAndRestoreAuthority` is a controlled supported-savepoint composition, not qualification of Map16 or in-shop persistence. No second persistence path is needed. |
| Godot | `ShopServiceView` stores focus/scroll and submits semantic commands; it displays prices/offers from session data. `AttackSpellView` draws functional fire/wind; `BattleSceneView` projects supplied reactions and sends matching completion. | No damage, price, gold, inventory or status reducer moved into views. Finite presentation branches are justified by different consumers. Existing ordinary-input native evidence is bounded to its named authored/private samples. |

### Accepted corrections and explicit continuation limits

**Confirmed:** #1527's DETOX correction is present in `BattleChoices.RequireCureContent` and
`BattleSceneContinuation.Begin`: actual ordinary caster/target/scenery content is required when
selected, but DETOX does not require the HEAL fairy/cursor. `Sf2HealingRule.RequireSpell` and
`EnemySpellDecision.Heal` both reject `CuresPoison` for enemy HEAL, including an authored `heal/1`
alias. `GalamShopContentTests.RequiredPrivateDetoxUsesOrdinaryCastContentWithoutHealingFairyAndKeepsHealGuard`
and `PoisonCureTests.EnemyHealAliasCannotAdmitCureOrPublishAutomaticMovementPaymentStatusOrRng`
cover those concrete corrections. They are not open findings.

The five main-gate acceptance records were read as prior evidence: ranged equipment, player
Fire/Wind, enemy BLAZE/HEAL, DISPEL/silence and shop/purchased supply input all reached subsequent
usable control in their named native samples. #1527's corrected head has CI41911216004 success and
four independent native PASS observations; its initial lint failure and completed 233 PASS/1 FAIL
remain recorded. #1491's completed 1801 PASS/6 FAIL/1 SKIP, school03 exit2, ObjectDB teardown Unknown,
and #1519/#1523–#1526 failures are not rerun, erased or relabeled here. The durable source/test/recipe
owners, accepted commits and PRs remain the reproduction route; local handoffs are coordination.

**Unknown / excluded:** full Battle03–07 story and outcome composition, all-map saves/suspend,
promotion/rings/curse/break, broader enemy spells/items, Deals/Repair, original media/timing/natural
reach, physical-device behavior and human aesthetics. Existing `return-status-refresh` refusal for
nonzero status is still explicit at the finite outcome policy; this audit does not turn it into
general status recovery. Do not infer chapter readiness from authored battle support. A next slice
that crosses an excluded boundary must declare that behavior and its acceptance before implementation.

The bounded review uses selected text and existing compact reports, linear in inspected bytes;
new local output stays under2 MiB with at least1 GiB disk free. F4 is the only new paired API
experiment; no SDK build, Godot/emulator process, suite, screenshot, acquisition or comparison platform
was needed. Document checks and actual candidate/plan/CI/process status belong to the handoff.

## Earlier boundary review and implemented dispositions

The following review retains its original inspected base and observations. The post-campaign
assessment owns the current decision; historical proposals and limits are not newly dispatched work.

The current remake can express another conversation, flag branch, call/wait sequence, supported
map event or recruitment ceremony as typed content. It is not a chapter-independent engine with
every gameplay rule supplied by scripts. Several source services deliberately remain compiled SF2
rules. That distinction is useful: moving Taros's weapon rule or physical-slot semantics into every
chapter script would duplicate rules, not improve authoring.

At the audit base, two inspected seams needed focused correction before dependent work: battle outcomes replace an
authored field player's identity/speed with source defaults (**B1**), and a scripted transfer omits
the selected story policy during early battle selection (**B2**). Neither requires a new scripting
system. The Map3 scratch exception is deliberately isolated compatibility policy; Jaro's ceremony
is already content; Caravan's fixed choreography is an intentional finite source service. The
poison-only standalone terminal boundary and definition-copy risk F3 are conditional follow-up
concerns, not newly authorized implementation.

B1 is implemented under [#1381](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1381);
its current binding lifetime and source rule belong to the
[session owner](../application/session-and-programs.md#field-player-binding-across-connected-battles).
B2 is implemented under [#1382](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1382);
its selected-rule guarantee belongs to the [session owner](../application/session-and-programs.md#selected-rules-during-map-transfer).
The conditional concerns retain their separate scope. Audit source links below remain pinned to the
inspected base; implementation dispositions add bounded engine/native evidence without changing
those historical findings.

## Scope and evidence

**Standard rigor:** bounded investigation and design for [#1379](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1379).
The deliverable supports the decision about what to fix before further chapter/content work.
The original audit changed only this report and an architecture navigation link; production, tests,
content, research and prior audit history were read-only for that investigation. The separately
authorized B1 and B2 implementations are recorded in their dispositions and owning session agreements. Remaining
proposals do not authorize refactoring or replace the current architecture owners.

Inspected accepted source: **`b4882a0dddd045b44c9110e43b097efd9358d652`**, tree
**`77df88ad880b0365103d9f3b91e5457cf91d16cc`**. Source links below pin that commit. Symbol names
are the reproduction anchors; line links locate the inspected implementation. The prior
[structure review](structure-and-quality-review.md) supplies F1/F2 repair context and deferred F3;
those repairs are already in this base. Their historical observations are not new runs here.

**Confirmed** below means directly established source structure or inspected assertion content.
**Inferred** identifies the predicted consequence of a stated execution path that this audit did
not run. **Unknown** is an unobserved or excluded boundary. No new runtime experiment, suite,
native process, emulator, private extraction or asset acquisition was needed. Existing tests were
read, not rerun. Assertions described below are not reported as fresh PASS results.

The inspection uses selected text files and caller searches, linear in bytes inspected, with no
whole-history/data acquisition. New ignored output is confined to `local/issue1379`, budgeted below
1 MiB. A runtime dispute or a new execution platform would require a focused claim and revised
method; this report does not initiate either. #638 remains paused; #1047's Unknowns and the separate
UI topic are unchanged.

## Responsibility map

Assembly placement is not the classification test. The test is what decides behavior and who may
publish it. The same Application assembly contains both generic continuation and SF2 policy.

| Semantic responsibility | Actual owner and boundary | What an author changes |
| --- | --- | --- |
| Runtime mechanics | [GameSession][session] binds rules once, validates command envelopes and alone assigns `Current`. [ProgramRunner][runner] owns PC, callers, waits, instruction commits and retained prefixes; dispatchers calculate results. | Programs reuse this machinery. A new blocking effect needs an explicit typed operation and completion semantics, not an alternate state owner. |
| SF2 gameplay rules | Domain numerical/action/activation/spawn rules; [Sf2OutcomeReturnPolicy][outcome-policy] chooses recovery/return; [BattleStoryOperations][battle-story] implements ordered conversion and membership writes. Some fixed services remain in `Runtime/Exploration`. | Existing parameters/bindings are data. A different algorithm requires ordinary C# composition where supported, or a separately scoped fixed-service extension. |
| Authored story facts | [ExplorationContentReader][reader] constructs programs, ordered events, map routes, flags, positions and text. [Jaro content][jaro] supplies the recruitment order; [story A][story-a] and [story B][story-b] supply different conditional histories. | Change linked data and restart. No package-name dispatcher chooses the story. Supported operations still have context and operand restrictions. |
| Source compatibility | [Sf2StoryPolicy][source-policy] owns the exact retired Map3 scratch seam. [SourceStoryRules][source-port] validates its narrowly bounded candidate. Source population uses logical aliases and physical slots. | Preserve the named source guard. A different source seam needs evidence and a finite operation; it cannot reuse an unrelated compatibility exception by renaming IDs. |
| Private trust/admission | [PrivateExplorationReader][private-reader] verifies source/ROM provenance against admitted private definitions before shared decoding. Selected private encounter import stays separate from authored admission. | New private bindings require admitted evidence/import support, even if execution needs no new instruction. Authored IDs cannot confer private fidelity. |
| Host presentation | [GameRoot][host] selects source and `ForGame()` composition, wires one existing session into both views and installs return callbacks before initial view choice. Views submit semantic commands and actual completion. | Assets/text/presentation may need work for a new chapter. The host should not decide recruitment, flags or outcomes from chapter IDs. No such chapter branch was found in the inspected root. |

This preserves [ADR 0017](../../../docs/decisions/0017-heavy-boundaries-light-internals.md) and
[ADR 0019](../../../docs/decisions/0019-state-and-content-driven-remake-engine.md): one authority,
heavy trust/mutation boundaries, light internal calls. The current
[finite replacement scope](../domain/gameplay-rules.md#scope-and-fixed-services) explicitly excludes
general refresh, activation/control, movement-cost and field/scene service replacement. These
exclusions do not make every source constant a bug, nor certify every constant as appropriate.

## Findings and smallest corrections

### B1 — implemented: retain field-player binding across battle

**Confirmed at audit base: source mismatch. Confirmed by #1381 reproduction: named-player failure
and corrected authored return/movement.** The following pinned analysis describes the audit base.
[BattleOutcome.Begin:36][outcome] and `ReturnFromRetreat:72` call `MapTransfer.Build` with
`new("entity-0")` and speed `32`. These are shared execution paths, not private-only branches.
[ExplorationContentReader.Read:259][reader] accepts `start.player` and speed1–384;
[ExplorationDispatcher.Start:19][dispatcher] passes them into the initial world.
[MapTransfer.Build:185][transfer] inserts the requested player and, without source population,
excludes only that ID from ordinary map entities. Later `MapTransfer.Apply:293` preserves the
*current* world's player and speed, so the outcome replacement persists through return.

Concrete data/context: [progression-outcome-victory.json:1164][progression] already starts
`traveler` at speed96 and supplies an outcome route. Its default source outcome policy does not
select a replacement field identity or speed. On the last qualifying battle action,
`GameSession.Submit` calls `BattleOutcome.Begin`; the latter builds `entity-0` at32 before running
the configured after-program. The source assignment is certain; this audit did not replay the
package to measure movement or host display.

A credible changed-content trigger is to add `face traveler` to that package's after-program or
returned-map program, while keeping `traveler` out of NPC definitions as at initial construction.
Strict named resolution in `ProgramRunner.Entity` then has no such player. The expected result is
`program-entity` at the reached instruction after the accepted outcome prefix. A map that instead
defines a `traveler` entity can bind that instruction to an NPC, which is also wrong for the
configured player. Movement otherwise continues using the substituted32 rather than96.

The legitimate counterexample is source population: [SceneEntities.Build:45][entities] explicitly
requires logical `entity-0`, and source physical player slot0 is meaningful. Preserve that source
contract. Applying its identity to a strict named authored world is the leak.

**Implemented disposition:** the existing `StoryState` entry/return continuation holds only a
`FieldPlayerBinding` (player ID and applicable speed). `BattleEntry` captures the live values after
the before-program and successful battle validation, including connected startup. Both outcome
projection paths consume it; clearing the completed return route clears the binding. Source
population explicitly retains `entity-0` and its established return speed32; authored fields retain
live speed, including an authored player named `entity-0`. No public Content start change, stale
world snapshot, battle-leader inference or registry is needed.

This is a small cross-continuation correction, with moderate review risk because entry, retreat
and both outcomes share the lifetime. Authoring benefit: a chapter can refer to its declared player
before and after combat without knowing `entity-0` or compensating with script renames.

**Validation:** `FieldPlayerReturnTests` reproduces the pre-fix `program-entity` failure for
`traveler/96` and `scout/192`. Corrected behavior covers victory/defeat/retreat projection,
direct/transfer entry, pre-battle speed changes, named motion/text/presentation waits, subsequent
map transfer, carried resources/RNG/flags, paid retreat, source population, failed initialization,
and a later failure's committed prefix/cursor. The ordinary host witness returns `traveler/96`
after a real victory, then moves x768→864 at y768 in the same session, with one return and no
runtime errors. The [bounded reproduction](../development-and-verification.md#authored-field-player-return)
records commands and limits; no screenshots or original replay establish additional fidelity.

### B2 — implemented: transfer carries selected rules

**Confirmed at audit base: missing propagation. Confirmed by #1382 reproduction: opposite-policy
entry ordering and bypassed throwing policy.** The following pinned analysis describes the audit base.
[ProgramRunner.Run:464][runner-transfer] executes `TransferToMap` by calling `MapTransfer.Apply`
without its final `rules` argument. In contrast, queued warp and `ReturnBattleMap` in that same
runner pass the selected rules. [MapTransfer.Apply:260][transfer-apply] accepts null; if
`world.Party.NewBattle` is non-null it asks `BattleEntry.First` whether to select a battle before
map rebuild/on-load. [BattleEntry.EnterCompleted:16][entry] substitutes `RuleCompositions.Sf2()`
when rules are absent. SF2 then admits a completed encounter iff `PrivateDefinitions` exists.
The session's bound `ISourceStoryPolicy.EnterCompletedBattle` is bypassed at this early decision.

The trigger requires all of: an initialized-party world (`NewBattle != null`), an unlocked but
completed destination route, a reached typed `transfer`, and a selected story policy whose answer
differs from the SF2 default for that definition. A trusted compiled replacement policy or a
source-compatible definition with a different selected replay policy supplies that difference.
The public authored JSON reader uses controlled starts with no `NewBattle`, so simply changing
story A/B or Jaro's JSON does **not** demonstrate this branch. No shipped default-composition
regression is claimed.

For a source-compatible private definition with a selected policy that refuses replay, fallback
can enter the completed battle before the selected policy gets control. For an initialized
definition with a selected policy that admits replay while the fallback refuses it, map rebuild
and on-load effects can run first; a later `BattleEntry.Continue` using the selected rules does not
undo that prefix. Thus the risk is entry ordering and unintended effects, not just a different
final battle flag. A destination on-load flag write makes the distinction observable. This audit
did not execute either constructed composition; the initialized engine tests below now reproduce both.

**Implemented disposition:** `ProgramRunner` passes its existing selected rules into typed transfer.
The policy-sensitive `MapTransfer` validation/warp/load/apply/continuation and `BattleEntry`
selection/continuation parameters are required and non-nullable. Direct comparison callers select
their composition explicitly; named source-default session/runner entries remain available. No new
registry, policy abstraction, source guard or Content trust change is involved.

**Validation:** `MapTransferPolicyTests` starts project-authored initialized definitions through
`GameSession` and typed simulation commands. Before repair, selected repeat loaded the destination
instead of retaining the origin for before-battle; selected refuse retained the origin and entered
before destination on-load; throwing selections produced no policy failure. The four ordinary/default
controls passed. Corrected behavior checks on-load versus before/load/start waits, exact PCs, flags,
unlock/intro handling, selected failure attribution, no speculative publication and committed
prefix/retry. Synthetic source metadata changes only the fallback discriminator and is not private
input/provenance evidence. The [session guarantee and reproduction](../application/session-and-programs.md#selected-rules-during-map-transfer)
own scope and command selection. Existing queued-warp and return behavior remains covered by the
scoped engine suite. No shipped default-composition regression or new original-game claim follows.

### Conditional design work, not present chapter-hardcoding defects

| Boundary | Confirmed current behavior and concrete expansion trigger | Smallest proposed response and acceptance |
| --- | --- | --- |
| Standalone terminal outcome is coupled to poison | [AuthoredScenarioPackageReader:291][authored-reader] reads standalone `outcome` only when `battlePoison` is present. [GameSession.Start:50][session] performs its initial outcome pass only for Poison; [BattleOutcome.Begin:21][outcome] publishes standalone `BattleEnded` only for Poison. Removing poison is therefore not an admitted way to retain the same terminal battle capability. The [poison owner](../domain/gameplay-rules.md#authored-poison-after-turn) explicitly scoped this subset. | When non-poison standalone terminal battles are requested, bind terminal-vs-world-return behavior directly to the encounter/session definition and reuse the outcome checker. Keep poison as after-turn capability. Accept initial dead-leader and ordinary victory/defeat with and without poison, no return program for terminal mode, and unchanged connected outcomes. Moderate admission/lifecycle work; no fix or general outcome framework now. |
| Definition-copy risk F3 | [Prior F3](structure-and-quality-review.md#f3--p2-avoid-silent-defaults-when-reconstructing-definitions) traces outcome reconstruction omitting later optional fields. `BattleDefinition` now owns narrow capability-preserving replacements, including explicit connected Give/Discard bindings. Their engine persistence/return behavior checks consume that composition; standalone reader guards remain. | Continue using these replacements when adding a capability. Wider connected poison/status admission remains separate; this is not a generic capability bag or proof of arbitrary composition. |
| Replay convention consults private-definition presence | [Sf2StoryPolicy.EnterCompletedBattle:14][source-policy] intentionally distinguishes private source replay from authored one-shot completion. This is a profile convention inside a policy, not a program-name or chapter check. | Keep the documented convention now. If repeatable authored encounters become a requirement, make replay semantics an explicit route/policy input with compatibility defaults, separately from provenance. Test held completion/unlock and first/repeat hooks. Do not weaken private admission or confuse this prospective change with B2's omitted selected policy. |

## Representative traces and changed-content assessment

### Ordinary branches, calls and waits

[StoryPolicyReplacementTests:19][story-tests] inspects two externally different programs through
one runner: live flag40 chooses a first/repeat branch, nested calls record two return addresses,
text waits for acknowledgement, a timer blocks, then entity/flag effects execute and callers return.
[Reader.Link][reader] resolves even untaken branch/call targets. `ProgramRunner.Run` advances only
the selected target and retains the blocking PC; matching dispatcher completion releases it.
Its256-instruction budget yields rather than defining a legal story length or a named round.

**Confirmed classification:** runtime invariant plus authored story facts. Program IDs, flag IDs,
text, entities and ordering can change within admitted operations without C# changes. Moving a write
before versus after the wait intentionally changes which prefix survives failure. A new arbitrary
condition type or effect is new capability: it needs a finite typed operation, admission and actual
behavior assertions. No interpreter/DSL rewrite is justified by another conversation.

### Opening/chapter source operation

The ordinary Map3/castle story is prepared as data. The inspected
[preparer's MoveEntityOutOfMap lowering:539][lowering] emits ordinary `hide` except for the exact
`map03/mapsetups/s6_initfunction.asm`, `byte_513A8`, entity142 seam, where it emits
`retired-map3-entity-scratch`. [Reader.ReadInstruction][reader] maps that opcode to a typed
`RetiredMap3EntityScratch`; the runner delegates the source family to the selected policy.

[Sf2StoryPolicy.Apply:16][source-policy] checks `byte-513a8:1`, `map-3`, map-loaded/outcome-map-loaded
continuation, closed text, F603, and actual live alias or the accepted removed record with F1 and
X/Y `0x7000`. [SourceStoryRules.Apply][source-port] permits only no change or the exact hide of
an existing physical record. It cannot supply a PC, wait, party, RNG or publication.
[BattleOutcomeProgramTests:255][outcome-tests] varies the map, cursor, window, flags, physical
record and tombstone; the alias test at314 prevents re-resolving a different alias.

**Confirmed classification:** source compatibility guard, intentionally not reusable chapter logic.
Renaming its map/PC or applying it to another NPC should reject. Relaxing those checks would extend
an evidence-limited inactive-scratch abstraction beyond its justification. Normal hide/motion and
conditional programs remain the route for other content. The
[opening owner](../application/session-and-programs.md#original-map-3-opening) and
[source-policy owner](../application/session-and-programs.md#source-story-policy) retain original
provenance and reach limits. This audit establishes the implementation routing, not new original
observations or a general native-call implementation.

### Battle entry, outcome and return

Map data supplies ordered routes with encounter, unlocked/completed/intro flags, before/load/start
and outcome programs. [BattleEntry.Continue/Select][entry] chooses the first eligible route,
runs the configured hooks, rebuilds active party membership where initialized, initializes battle
before publishing, then runs load/start. [BattleOutcome][outcome] asks selected outcome/return rules,
carries battle resources into exploration, executes the after/defeat program, then commits the
join/flag/recovery tail and runs the configured return program. Victory alone is not usable return.

**Confirmed classification:** reusable sequencing mixed with explicit SF2 services. Flags88
(suspended entry unsupported),399 (battle context), and90–105 (region reset) are fixed source
services on initialized paths, not encounter-number tests. Outcome policy's399/64/640 egress checks,
half-gold defeat and special dead-member7/28 recovery are SF2 policy, not universal runtime laws.
The existing [outcome owner](../domain/gameplay-rules.md#implemented-progression-and-outcome-policies)
and [battle admission owner](../application/session-and-programs.md#battle01-admission-and-first-input)
bound their meaning. Nonzero unsupported return status fails explicitly.

Another admitted encounter can change route/map/flag/program data; B1 constrains arbitrary field
player continuity and B2 constrains replacement-policy consistency. New defeat families, non-no-op
defeated programs, suspended battles or new effects need capability work. Renumbering all flags in
an initialized SF2 world is not merely changing a chapter's story flags: it changes the selected
source service's reserved state encoding. Keeping that fixed is acceptable under the current scope.

### Jaro conversion and victory recruitment

[BattleRoundContinuation.Begin:23][round] selects an ordered region-program row from live region
flags and its configured played flag, commits that flag, and runs the shared program before spawn
and turn generation. It contains no Battle32 or Jaro23 dispatch. In battle,
[BattleStoryOperations.Convert/JoinAi][battle-story] consumes explicit enemy/ally source slots,
retains two logical actors, removes the enemy, positions/joins the ally and copies the physical
visual alias in source order. `PrefixFailure` retains earlier writes if the later alias operation
fails. These are finite SF2 operations, not a generic faction switch.

After victory, [jaro-victory.json][jaro] authors join23, text, ten ticks, clear AI, text, leave23 and
another wait. The outcome route owns432/532 and return; common policy skips the ceremony when
completed. [OutcomePartyOperations.Apply][party] accepts a member operand, retained ally resources,
victory continuation and source30/0/32/12 layout. It clears AI bit2 or active32+member without
rebuilding the cached lists; the later common join rebuilds them. [JaroVictoryProgramTests:130][jaro-tests]
changes member23 to5 and the associated source/flag bindings and asserts reserve5 with unchanged
other activation bits. It also examines retained prefixes/retries after join, clear and leave.

**Confirmed classification:** ceremony/order/character operand in content; SF2 slot/layout and
write chronology in a finite typed operation. Different retained characters and dialogue ordering
within that context are data edits. Calling leave in arbitrary field input, changing the roster
layout, inventing raw post-battle X/Y state or implementing actual Battle32/Moun is new capability.
Keep these guards; do not hardcode a new character ceremony in `BattleOutcome` or make every party
write an unconstrained script mutation. The public example does not prove original media/timing.

### Taros, Prism, Fairy Woods and Caravan

| Family and caller trace | Classification and changed-content result | Keep or change |
| --- | --- | --- |
| [TarosEffectiveness.PrepareInitial][taros] → `Sf2PhysicalAction.Prepare` → strike/scene/reward continuation; [reader][taros-reader] binds the Bowie actor, enemy definitions and weapon types. | Definition88 and item61 are real identities in the selected Taros rule. Logical actor names, deployment order and map/package names do not select it. [Tests][taros-tests] vary actor, slot/name, current equipped weapon, double/counter and later failure. Different names/bindings work; a different boss weakness algorithm is not a new Taros chapter. | Keep the named SF2 rule. For a separately requested different weakness, select a narrow rule/binding with its own semantics; do not expose all numeric constants as arbitrary script knobs. Source provenance belongs to the [Taros owner](../domain/gameplay-rules.md#finite-taros-physical-effectiveness). |
| [PrismLaserDecision/PrismLaser][prism] → automatic action → ordinary scene/death continuation. | Direction and explicit source slot are data, independent of display facing/name/order. Construction recomputes current both-side targets and consumes its own RNG; decision focus is not an immutable target list. Source ranges and status/activation restrictions are explicit finite admission. [Tests][prism-tests] examine live and empty shots, ordered deaths and accounting retry. | Keep the algorithm and explicit Unsupported paths. Different positions/directions/actor IDs are data. Non15 activation, ambiguous overlap, new statuses or private Battle36 need implementation/admission work, not a script that bypasses the ray rule. |
| [BattleSpawnRules.Populate][spawn] → [round continuation][round] → actual appearance completion → queue generation. | Explicit source slots, spawn modes, original placement and regions drive reset/reappearance. No Fairy Woods/Battle44 name selects it. The region-program prefix runs first. [HiddenSpawnSessionTests][spawn-tests] examine later reappearance, walking retry and failure after delivered appearances. | Keep reset-before-delivery and delayed queue generation. Changed region/placement/played flags are data within the finite encoding. Fairy trial score/result/session-best and real Battle44 are separate missing capabilities, not evidence that spawn should be scripted per enemy. |
| [MapEventDispatcher.Move:30][events] → reserved boarding/landing programs built by [CaravanPrograms][caravan-programs] → [CaravanRuntime][caravan] → sprite/entity waits → committed travel mode. | Boarding requires source flag65 and terrain marker; source follower flag rows and physical pointers remain compiled. Logical follower, current physical list, player appearance and map geometry are data. [CaravanContentReader.Bind][caravan-reader] admits one authored map and rejects transfer/battle/population combinations; generated IDs are reserved. [CaravanTests][caravan-tests] changes logical names, raw mappings/lists and follower flags. | Keep the finite SF2 vehicle service. The shrink/grow sequence is choreography in C#, but reused source choreography, not a route itinerary. A new acquisition story can use ordinary flags/programs; actual cross-map Caravan integration remains unsupported. Different follower flag tables or choreography require scoped work: first parameterize the concrete table/sequence needed, retaining existing typed operations and physical-slot semantics, not a general vehicle framework. |

The Caravan distinction is especially important for planning. Existing authoring cannot replace its
generated boarding program just by supplying the same ID: admission rejects that. If a future
product requirement makes the sequence authorable, move the actual ordered program into validated
content with explicit bindings and keep mode commit/readiness checks in the runtime. Until then,
its compile requirement is an intentional fixed-service limitation, not a hidden promise of data-only
vehicle customization. Preserve the [Caravan boundary](../application/session-and-programs.md#caravan-boarding-travel-and-landing).

## Decision order and acceptance boundaries

1. **B1's entry/return binding correction is implemented.** Preserve its named-player behavior,
   source-population rule and [bounded acceptance](#b1--implemented-retain-field-player-binding-across-battle).
2. **B2's selected-rule transfer correction is implemented.** Preserve the selected composition at
   early initialized admission and its [bounded guarantee](../application/session-and-programs.md#selected-rules-during-map-transfer).
3. **At the affected capability expansion, address conditional debt.** Separate terminal outcome
   from poison only when broadening terminal battles; resolve F3 before enabling connected fields
   that the copy currently drops. These concerns have different triggers and should not be bundled
   into a broad engine rewrite.
4. **Keep legitimate source rules and finite exclusions.** New chapters reuse operations but still
   need content linking, source import/provenance, required assets and capability coverage. If a new
   mechanic is missing, implement the smallest typed rule/operation at its actual authority boundary.

All proposed changes must preserve one `GameSession`, immutable admitted definitions, deterministic
RNG, real wait completion, stale-input rejection and accepted-prefix failure semantics. Preparation
failure publishes no speculative state; failure after committed instructions cannot rewind the
chapter or replay earlier payment/join effects. New behavior acceptance should vary valid content
and history, not assert package names or mirror implementation structure. Reuse affected comparisons
only where their claim actually changes. No generic event bus, plugin VM, new DSL, global portability
goal, new test infrastructure or automatic refactor queue follows from this audit.

## Reproduction, checks and limits

From an owning repository checkout, inspect the pinned objects rather than a floating branch:

```powershell
git show b4882a0dddd045b44c9110e43b097efd9358d652:remake/src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs
git show b4882a0dddd045b44c9110e43b097efd9358d652:remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs
git show b4882a0dddd045b44c9110e43b097efd9358d652:remake/src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs
```

Follow the symbols and pinned caller/data links above. B1's variant changes only public authored
content before admission; B2 requires the explicitly stated initialized state and selected compiled
policy. The implementation dispositions above identify the subsequent bounded runtime reproductions.
Original-game facts remain with
their existing research/contracts and pinned upstream provenance; this report does not derive them
from remake behavior.

Documentation acceptance is exact two-path scope, `git diff --check`, local link/anchor and pinned
source-path/line checks, balanced fences and private-boundary inspection. On the clean committed
candidate, load the existing worktree environment and run
`uv run sf2 verify plan --base origin/main --head HEAD`; inspect actual docs-scoped CI separately.
Candidate/head/tree, plan and CI outcomes belong in the PR handoff. No engine/research/native suite
is warranted solely by this document. Previously completed failures remain preserved.

Coverage is responsibility-led, not a whole-engine certificate: runner/dispatcher, battle entry/
outcome/return, party operations, selected policies/readers, the six-family paths above, public
examples/assertions and ordinary host composition. Not exhaustively inspected: all opcodes, all
source importers, all malformed inputs, arbitrary rule compositions, save/load, later chapters,
performance, full private media or all presenter branches. No private payload was needed. Actual
changed-content executions, original natural reach/timing and effects outside the admitted profiles
remain **Unknown** here. Independent main-gate review must trace B1/B2 and the no-action
counterexamples before accepting this design artifact; implementation requires its own scope.

[session]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/GameSession.cs#L22
[runner]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs#L23
[runner-transfer]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs#L464
[outcome]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs#L17
[outcome-policy]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Gameplay/Sf2/Sf2OutcomeReturnPolicy.cs#L9
[source-policy]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Gameplay/Sf2/Sf2StoryPolicy.cs#L8
[source-port]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/ISourceStoryPolicy.cs#L10
[battle-story]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Battles/BattleStoryOperations.cs#L9
[party]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/OutcomePartyOperations.cs#L10
[reader]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs#L186
[authored-reader]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Content/Scenarios/AuthoredScenarioPackageReader.cs#L291
[private-reader]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Content/Scenarios/PrivateExplorationReader.cs#L12
[dispatcher]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/ExplorationDispatcher.cs#L12
[transfer]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs#L185
[transfer-apply]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs#L260
[entry]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs#L9
[entities]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/SceneEntities.cs#L29
[host]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/game/src/GameRoot.cs#L93
[progression]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/content/authored/progression-outcome-victory.json#L1164
[jaro]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/content/authored/jaro-victory.json#L476
[story-a]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/content/authored/story-rule-demo-a.json
[story-b]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/content/authored/story-rule-demo-b.json
[story-tests]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/tests/Sf2.Remake.Engine.Tests/StoryPolicyReplacementTests.cs#L19
[outcome-tests]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/tests/Sf2.Remake.Engine.Tests/BattleOutcomeProgramTests.cs#L255
[jaro-tests]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/tests/Sf2.Remake.Engine.Tests/JaroVictoryProgramTests.cs#L130
[lowering]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/src/sf2tool/remake_exploration_programs.py#L539
[round]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Battles/BattleRoundContinuation.cs#L23
[taros]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Domain/Gameplay/Sf2/TarosEffectiveness.cs#L25
[taros-reader]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Content/Scenarios/TarosEffectivenessReader.cs#L26
[taros-tests]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/tests/Sf2.Remake.Engine.Tests/TarosEffectivenessTests.cs#L25
[prism]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Domain/Gameplay/Sf2/PrismLaser.cs#L37
[prism-tests]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/tests/Sf2.Remake.Engine.Tests/PrismLaserSessionTests.cs#L16
[spawn]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Domain/Battles/Rules/BattleSpawnRules.cs#L31
[spawn-tests]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/tests/Sf2.Remake.Engine.Tests/HiddenSpawnSessionTests.cs#L19
[events]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/MapEventDispatcher.cs#L10
[caravan-programs]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/CaravanPrograms.cs#L9
[caravan]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Application/Runtime/Exploration/CaravanRuntime.cs#L66
[caravan-reader]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/src/Sf2.Remake.Content/Scenarios/CaravanContentReader.cs#L43
[caravan-tests]: https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/b4882a0dddd045b44c9110e43b097efd9358d652/remake/tests/Sf2.Remake.Engine.Tests/CaravanTests.cs#L107
