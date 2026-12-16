# Enemy targeting for a journey

**[Journey option](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2404).**
[Rules, session and saves](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3020)
and the [shared picker](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3021)
are implemented. The [short trial](../verification/host.md#enemy-strategy-trial) is ready for player feedback.
**High rigor** because a bad save transition can strand a journey at entry or on an automatic
turn. Offer **Enemy strategy** at New Game and in System. Default every new journey to Normal.
Apply the choice to the next fresh battle and keep it with that journey.

| Choice | Shared player explanation |
| --- | --- |
| Normal | Enemies pick targets as usual. Some prefer nearby foes. |
| Focused | Some enemies favor targets they can defeat or badly hurt. They also favor their last target. Stats stay the same. |

Focused reuses an existing score and can change the chosen victim at equal stats. A stat-only
option misses that decision. Reproducing all four retail presets would affect ally turns and
require another attack adjustment. Keep commands, ally control, stats, formations and rewards
unchanged. Defer numeric modes and balance claims.

## Evidence and current limits

**Confirmed static** for the [USA baseline](../../../README.md#pinned-original-baseline).
Read `git -C $upstream show c834c652b6862bc5679fd7f69a38a7093206efc6:disasm/<path>`
in SF2DISASM. Under `code/gameflow/battle/`, `getdifficulty.asm:GetDifficulty` reads
F78 + 2 × F79. See [New](../../../docs/design/contracts/system/save-system.md#confirmed-new-game-runtime-matrix),
[`pt_TargetPriorityScripts`](../../../docs/research/battle/battle-ai.md#difficulty-and-activation-script-matrix)
in `ai/command/attack/prioritizetargets.asm` and
[`AdjustEnemyBaseAttForDifficulty`](../../../docs/research/chapters/grans-opening/battle02-initialization-and-first-control.md#enemy-refresh-entity-load-and-activation)
in `battleloop/initializecombatants.asm`.

| Retail value (`sf2enums.asm`) | Attack scripts for columns 0 / 1 / 2 / 3 | Base ATT before equipment |
| --- | --- | --- |
| 0 Normal | 1 / 2 / 3 / 4 | Q(a) |
| 1 Hard | 1 / 2 / 1 / 4 | Q(a) |
| 2 Super | 2 / 2 / 2 / 2 | Q(Q(a)) |
| 3 Ouch | 2 / 2 / 2 / 2 | Q(a) |

Physical scoring takes the high activation nibble. Offensive spells take its low two bits
and sum over recipients. Allies force column 2. Only four columns per row are defined.
For enemies, script 1 gives 1 plus 15 for predicted death and 2 for the last target.
Script 2 adds the two inclusive HP tests below. Script 3 draws under 3. Zero scores
16 for a predicted kill or 1 otherwise. The other results favor cheaper movement.
Script 4 gives 1 plus 15 for death and 1 at or below one fifth of maximum. The separate
[class adjustment](../../../docs/design/contracts/battle/battle-ai-decision.md#priority-is-a-scoring-model-not-resolution)
only applies to non-confused allies. The consecutive equal branches let every setting reach
Q(a) = floor(5a/4). Only Super repeats it on the stored result. For base 7 this gives 8 or
10 before gear. Natural frequency and relative challenge are **Unknown**.

**Normal baseline confirmed by inspection** at `45a41fbb7731fc78cb9429dce9332d14c39eb0df`.
[Private placement](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs)
binds ordinary enemies to `source-orders`. [Score](../../src/Sf2.Remake.Domain/Gameplay/Sf2/PhysicalTargetRules.cs)
uses the live high nibble for both attacks. Nibble 1 gets script 2 and 3 gets script 4.
**All other enemy values, including 0, and all allies get script 3.** A hidden reset can retain a zero
high nibble.
Preserve that fallback and draw order exactly in Normal. The scorer has no script 1.

| Boundary | Numeric difficulty constraints |
| --- | --- |
| Entry | `PrivateBattleContentReader` seeds zero. `OpeningNewGame.RequireBootstrap` and `OpeningRestore.InitialStart` require zero, manual allies, automatic enemies and the exact opening flags. `SettledFieldSnapshot.Build` rejects nonzero difficulty or control overrides before returning the field. |
| Admission | [Validate and EnemyAttack](../../src/Sf2.Remake.Domain/Battles/Rules/BattleInitializationRules.cs) each require zero. `ControlledBattleStartReader` parses a byte, then domain admission rejects nonzero. [SourceAllyAi](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceAllyAi.cs) independently rejects positive difficulty, on both source-controlled and temporary MUDDLE ally turns. Relaxing just entry can strand the player. |
| Stats | Fresh initialized enemies use Q once (source ≤204), then `BattleEquipment.EffectiveAttack` when equipped. [Spawn validation and reset](../../src/Sf2.Remake.Domain/Battles/Rules/BattleSpawnRules.cs) and [drop removal](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemyItemDropRules.cs) also consume difficulty. `BattleActorState.With` retains enemy ATT across status refresh. Drop removal supplies the adjusted base to recompute remaining gear. |
| Readback | [BattleContinuationRestore](../../src/Sf2.Remake.Domain/Battles/State/BattleContinuationRestore.cs) requires zero and both controls off. `Actor` and `DormantAttack` explicitly use zero for initialized and failed respawn checks. Preserve fresh hidden inventory, applied status counters, cleared carry exceptions and [retained slot 143](../../src/Sf2.Remake.Domain/Battles/State/RetainedEnemySlot.cs). A future numeric mode must settle byte limits, equipment caps and carried ATT across different battles first. |

**Inferred existing risk, independent of targeting.** At [Battle43 slot 143](battle43-zeon.md#roster-and-field),
let an active Blue Shaman use Healing Rain with Zeon at half HP. Its
[base 64 and Holy Staff](../../../docs/research/chapters/final-confrontations-ending/battle43-initialization.md#definition-copies-holdings-and-refreshed-current-values)
give 80 + 29 = 109 ATT. Unlike a drop, [item consumption](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2ItemAction.cs)
calls `RemoveItem` without the adjusted base, predicting 64 + 29 = 93.
[`ValidateItem` → `ValidateState`](../../src/Sf2.Remake.Domain/Battles/Rules/BattleActionResolution.cs)
expects 109 and could refuse the turn. Check that single action and readback before any numeric
extension. Runtime reach is **Unknown**. Keep this separate from the targeting change.

## One change to attack selection

[NewBattleStartPolicy](../../src/Sf2.Remake.Domain/Battles/State/BattleInitializationDefinition.cs)
has an internally initialized `EnemyTargeting` value (Normal 0, Focused 1). Keep legacy `Difficulty` zero throughout. Reject unknown choices
and non-Normal controlled policies. Preserve private JSON rejection of extra keys, nonzero
difficulty and control overrides. Leave null-policy comparisons alone. Never encode the choice
in flags, control bits or Debug actions.

Use Focused only on a routed New Game battle for an automatic `source-orders` enemy targeting
opponents. Pass the same decision from the live policy to [physical candidates](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemyPhysicalDecision.cs)
and [offensive spell recipients](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemySpellDecision.cs),
including move-order attacks, offensive breaths and the Taros sword spell. Reuse the
script 2 branch of `PhysicalTargetRules.Score` regardless of nibble. With r = max(0, HP − estimate),
score **1 + 15 if lethal + 1 if 3r ≤ HP + 1 if 5r ≤ max HP + 2 if last target**.
Each bonus is independent. Retain the existing 16-bit HP products, physical terrain estimate
and raw resisted spell power.

Sum each spell center in an integer. For Focused only, saturate at 127 before byte conversion.
Eight predicted deaths can score 144. The signed comparison in `Select` would treat that as
−112 and can leave no winner. Saturated centers tie. Preserve Normal's signed behavior.
Select on the resulting priority before the output cap of 15. Retain existing class, movement and order
ties, category rolls, action preflight, `BattleOffense.Choose` memory and actual damage rules.
Leave confused own-side attacks, all ally decisions, healing, support, standby, pursuit, swarm
gates, lasers, rocks and authored strategies alone. Different targets can still change later play.

### Hand check at decision entry

In a routed journey fixture use open terrain, no protection or resistance. An active
column-2, commandset-6 melee enemy at (4,3) has ATT 8, Move 2 and no last target. In array order,
A at (3,3) has 12/12 HP,
B at (7,3) has 4/12 HP. Both have DEF 4. Score B then A. From thinking `0x00EF5678`,
[range 3](../../src/Sf2.Remake.Domain/Battles/Rules/BattleRandom.cs) returns 1 then 2.
Both draws use 19 − twice the weighted station cost, minimum 1.

| Case | Normal, B / A | Focused, B / A |
| --- | --- | --- |
| Physical only, cost 4 / 0, estimate 4 | 11 / 19 → A from (4,3) | 18 / 1 → B from (6,3) |
| Add BLAZE1 with 2 MP, cost 2 / 0, power 6 | 15 / 19 → A from (4,3) | 18 / 1 → B from (5,3) |

The first case ends scoring at `0x02EF5678` in Normal with no main draw. In the second,
spell scores precede physical scores (next thinking results 0 and 1). Main `0x10000000`
gives 4 under 6, choosing the spell in both modes. Focused takes no thinking draws for
these scores. Keep AQUA1's bypass and the sword's category rule. Compare the action and
station before resolution. Later RNG and damage can differ.

## When a choice takes effect

| Transition | Single owner at that point |
| --- | --- |
| New Game | `NewGameOptions` defaults to Normal. [Prepare](../../src/Sf2.Remake.Application/Runtime/OpeningNewGame.cs) validates the unmodified source bootstrap and the option separately. Copy the policy onto the candidate party before Initialize → CaptureNewGame → RestoreNewGame. Keep F0/F32/F80. Only successful initial publication replaces the live session. |
| Field → battle | `Exploration.Party.NewBattle.EnemyTargeting` is the next choice. Preserve it in party copies. [BattleEntry.Continue](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs) takes it after the before program when building the routed input. `BattleTurnFlow.Start` freezes it in `EngineBattleState.StartPolicy`. Encounter defaults supply actors. Intro skips, repeat replacements and dormant spawns never reselect targeting. |
| Ordinary battle | Seed `Story.FieldPlayer.NextEnemyTargeting` from that same input. Only this return binding can change. An edit leaves the battle object and its policy untouched. Entry and defeated-program field projections are temporary. They cannot override the return choice. |
| Victory, defeat, paid EGRESS or Wing | Both [BattleOutcome.Begin and ReturnFromRetreat](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs) use `ReturnParty` to copy the policy with the return choice **before** `OutcomeReturnRules.Start`. Keep the existing party equality check, recovery, `AfterDeath` replacement and flag order. Field carry now owns the choice again, before `ProgramRunner` clears the binding or follows a queued warp. |
| Next admission | A fresh retry, random repeat, Fairy Woods or [42 → 43](battle42-galam.md#galams-outcome-and-the-map59-return) counts even without field input. Resuming a save, retrying a failed command or loading a board does not. [Battle00](battle00-terminal-design.md#entry-from-endgame) consumes the ending party's choice through the bonus request and fresh entry. It has no field binding, suspend or next battle. Show the active choice read-only and return to title normally. |

Call `GameSession.QueryEnemyTargeting()` for the
[offer](../../src/Sf2.Remake.Application/Runtime/EnemyTargetingCommand.cs)
after music observation. The offer has `Allowed`, `Error`, `ThisBattle` (null on field) and
`NextBattle` (null on the terminal board). Keep the offer through confirmation. On explicit
Apply, send `new CommandEnvelope(offer.SessionId, offer.Revision, offer.Actor, new SetEnemyTargeting(choice))` through
[GameSession.Submit](../../src/Sf2.Remake.Application/Runtime/GameSession.cs). Recheck session,
revision, selected actor (null on field), value and eligibility before dispatch to simulation.
Require New Game origin in both modes and `BeforeBattleRouted` in battle. Use
`SettledFieldSnapshot.HasStableControl` on field and
[BattleSave.RequireStable](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSave.cs)
(player Movement at origin with return binding). Refuse busy, controlled and terminal callers.
Reuse stability checks independently of storage, audio and save capture.

Change only the party policy via `WithParty` and a lossless `BattleStartInput` copy, or `FieldPlayerBinding`
via `Story.Copy`. Publish one revision and observation. Reject stale input unchanged. Same value
is a no-op. Reopening edits the last accepted next choice, including switching back. Never advance
time, draw RNG, regenerate queues, revive actors, restage actions, pay costs or grant rewards.
Measure this delta after System opens since existing music observation can publish its own revision.
Keep the saved revision unchanged until explicit Save or successful mount.

## Continue and rollback

Retain [current and legacy formats](opening-session-lifecycle.md#reader-and-writer-cutover)
for Normal. Use fresh top-level versions for extended writes so older binaries reject them
before binding. This avoids exposing a newer primary to
[corruption recovery](battle-save-and-continue.md#future-shape-protection-and-binary-rollback).

| Record | Read existing formats without new members | Extended write and required members under `data` |
| --- | --- | --- |
| Initial | v1 `new-game` → Normal | v10 same recipe, `enemyTargeting` = 1 |
| Settled field / Church | v6, v8 → Normal | v11 based on v8, `party.enemyTargeting` = 1 |
| Player Movement | v2/4/5/7/9 → Normal now and next | v12 based on v9, `battle.options.enemyTargeting` and `story.player.nextEnemyTargeting` each 0 or 1, at least one 1 |

Write v1/v8/v9 when all relevant values are Normal. Keep `difficulty: 0` and controls false
in every format. Reject unsupported old nonzero values and controls before mounting, including
settled fields. Gate settled values in `SettledFieldSnapshot.Build` to keep the bootstrap's
`save-initial-boundary` diagnostic. Never map a raw 1 to Focused. Missing legacy required data, retired recipes and v3 stay rejected.

* [SaveRecord](../../src/Sf2.Remake.Content/Persistence/SaveRecord.cs) selects versions.
  [LocalSaveStore](../../game/src/Persistence/LocalSaveStore.cs) uses `OpeningSaveRecord.VersionFor`
  for the bootstrap. [OpeningSaveJson](../../src/Sf2.Remake.Content/Persistence/OpeningSaveJson.cs)
  checks [member presence and codes](../../src/Sf2.Remake.Content/Persistence/EnemyTargetingWire.cs)
  against the version before binding, including explicit zero in a mixed pair.
  Use legacy depot conversion only for v6 and pre-v9 battles. Keep v9 and v12 on the same
  current stacks, battle kind, class terms, layout and recipe checks. Treat missing extended
  members, contradictory versions and unknown strategy codes as protected unsupported data. Keep strict duplicate, null, malformed and checksum handling.
* Carry the values through `OpeningSaveData`, `FieldPartySnapshot`, `SavedBattleOptions` and
  `SavedBattlePlayer`. Validate typed restore inputs too. Include both in capture/rebuild equality
  (`BattleContinuationValues`, `BattleSaveStory`). [BattleRestore](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleRestore.cs)
  restores the actual queue, cursor, units, memory, seeds and Movement without fresh entry.
  Keep `SaveCompatibility` identical, including rule/recipe revisions, provenance and legacy
  versus composed base and ordered mod identities. Strategy belongs to progress.
* Continue and System Load use the configured no-init reader and detached restore. Read-only
  inspection never migrates bytes. Preserve the mounted journey on cancellation, mismatch,
  failed validation or publication. Keep `MountSession` audio/view preflight before release. Keep
  explicit recovery for missing/corrupt primaries with a valid backup. Unsupported versions, semantic failures and composition mismatches cannot use
  recovery. Preserve blocked backups and the existing confirmed incompatible-copy exception.
  Use a compatible reader or an untouched old slot for rollback. Never convert on load.

## One picker in both places

[EnemyTargetingHost](../../game/src/Entry/EnemyTargetingHost.cs) reuses
[SaveSlotView](../../game/src/Entry/SaveSlotView.cs) choices, reading region and mapped
input under the existing pause. Show both explanations above two rows. Focus the selected
choice, mark it separately from hover and let Up/Down move focus. Confirm or a completed click
chooses a draft. Cancel or right-click returns. Keep Left/Right and wheel for overflow.
Disarm held input between panels, suspend pointer on resize or focus loss and require fresh
activation. No write on navigation.

* Witch and replacement New Game share [BeginNewGame](../../game/src/Entry/NewGameSetupHost.cs).
  Reset to Normal there. Use slot → physical-keyboard name → picker → final Start.
  Picker Back returns to naming. Final Back returns to the selected row. Retain slot/name and
  draft within setup. The New Game hint names the default and when to choose.
  Both confirmation variants show name, slot, selected strategy and overwrite consequences.
  Invalidate prepared data/audio on edits. Reuse the attempt's seeds on retry. Cancellation
  abandons the draft and restores the caller.
* **Enemy strategy** follows Settings in [System](../godot/host-ui.md#enemy-strategy).
  Keep Settings initially selected. Disable with a reason outside eligible base control,
  including inspection and movement preview. Display **Next battle** and, in combat,
  **This battle** separately. After choosing, show the proposed next value and “Save to keep
  this change” with Back focused and Apply explicit. Back returns to the picker. Apply rechecks
  the captured offer. On failure show the reason and refresh. Apply or picker Cancel returns
  to the same System row with committed values. Resume preserves the underlying cursor.
  Keep `InputSettings` and the title Settings page independent. No new binding or preference.

## Implementation order and release checks

1. **Domain and session.** Prove the hand check via `EnemySpellDecisionTests` and source orders,
   including a move order, threshold equality, previous target and a crowded center. Keep Normal
   columns 0–3, controlled refusals, Jaro and MUDDLE ally turns. On Focused entry exercise an
   equipped spawn and drop, then read back ATT and once flags. Assert the command delta and
   victory, defeat, paid retreat, re-entry, a queued successor and bonus entry.
2. **Persistence before exposure.** Extend `NewGameSetupTests`, `SettledFieldSnapshotTests`,
   `BattleSaveReturnTests` and `CompositionSaveTests` at their respective boundaries. Cold-load
   both bootstrap and field choices and all four battle pairs. Take the next real input.
   Pair an extended primary with a valid old backup under the preceding reader and check refused
   recovery and unchanged bytes. Contrast checksum damage, unsupported selection and wrong mods.
3. **Host and trial.** Coordinate shared UI and both PO files against the accepted host head.
   Update `GameText.Keys`, EN/zh-CN confirmations, [opening](opening-session-lifecycle.md),
   menu, save and player guides ([English](../player-guide.md), [Chinese](../player-guide.zh-CN.md))
   together. Use [installed mappings](../godot/input-remapping.md). Check both locales, large text, keyboard,
   remapped pad and mouse on the two surfaces, including Back, held input and failed Load.
   Inspect state, focus, geometry and errors.

**Short trial.** Follow the [host route](../verification/host.md#enemy-strategy-trial) in a
disposable profile to verify a Focused New Game and cold Continue of its initial slot. For a one-step battle comparison reuse the [Map40 slot 7 preparation](../verification/host.md#numbered-save-location-and-activity-2477).
Capture the settled journey at (14,13) **before** stepping north. Continue that field slot,
apply Focused and step north into Battle01. At Movement cancel a change, then apply Normal.
Save separately and cold Continue. Expect Focused now, Normal next, identical actor and cursor.
Confirm the action menu, then verify the return choice using the existing
[short outcome cases](../verification/battle-save.md#method-and-reproduction). Compare targets
with the routed fixture above. Natural entry timing and exact seeds can vary.
