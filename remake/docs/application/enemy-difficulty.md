# Battle difficulty for a journey

The [#3032 engine](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3032)
implements four difficulty rows, journey changes and [save compatibility](#continue-and-rollback)
for [#2404](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2404).
The [#3033 host](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3033)
still needs to switch both pickers together. Until then the host explicitly supplies the
[previous choices](../verification/host.md#enemy-strategy-trial). Do not release this intermediate host.

**High rigor** because a changed score can shift later random draws and a bad restore can
strand the next automatic turn. Preserve existing journeys first. Offer exactly **Normal**
(default), **Hard**, **Super**, **Ouch** at New Game and in System. Keep Focused for tests
and readback only. Preserve player control, formations, rewards and the next-battle boundary. No global
preference, difficulty flags, Debug shortcut, extra switch or new AI commands.

## Evidence and current limits

**Confirmed static** for the [USA baseline](../../../README.md#pinned-original-baseline).
In SF2DISASM use `git -C $upstream show c834c652b6862bc5679fd7f69a38a7093206efc6:disasm/<path>`.
Under `code/gameflow/battle/`, `getdifficulty.asm:GetDifficulty` reads
[F78 + 2 × F79](../../../docs/design/contracts/system/save-system.md#confirmed-new-game-runtime-matrix).
See `sf2enums.asm`,
[`pt_TargetPriorityScripts`](../../../docs/research/battle/battle-ai.md#difficulty-and-activation-script-matrix)
in `ai/command/attack/prioritizetargets.asm` and
[`AdjustEnemyBaseAttForDifficulty`](../../../docs/research/chapters/grans-opening/battle02-initialization-and-first-control.md#enemy-refresh-entity-load-and-activation)
in `battleloop/initializecombatants.asm`.

| USA value | Column 0 | 1 | 2 (also allies) | 3 | Enemy base ATT before gear |
| --- | --- | --- | --- | --- | --- |
| 0 Normal | 1 | 2 | 3 | 4 | Q(a) |
| 1 Hard | 1 | 2 | 1 | 4 | Q(a) |
| 2 Super | 2 | 2 | 2 | 2 | Q(Q(a)) |
| 3 Ouch | 2 | 2 | 2 | 2 | Q(a) |

* The index is four times difficulty plus column. For enemies take the **live** activation
  word's high nibble `h` for physical attacks, `h & 3` for spells. Values 4–15 on the
  physical path can cross rows or leave the 16 pointers. Both ally paths force column 2.
  Confusion changes the target side. The command's attack parameter does not select a column.
  `data/stats/enemies/enemydefs.asm` has 103 definitions, maximum base ATT 109, all modifiers
  0–3. Dark Smoke 86 and Willard 90 have 0. A successful `ResetSpawningEnemyStats` restores
  the incoming activation word after initialization, so a hidden spawn can also score with 0.
* Let `r = max(0, HP − estimate)`, `L = 1 + 15 × [r = 0]` and `P = 2 × [same target]`.
  Script **1** scores L + P. **2** adds [3r ≤ HP] and [5r ≤ max HP] to that score.
  **3** draws under 3 per score. Zero gives L. Otherwise take 19 minus the doubled
  movement cost (byte), minimum 1. **4** gives L + [5r ≤ max HP]. Compare the low
  16 bits of each HP product unsigned. Use the [terrain and resistance estimates](../../../docs/research/battle/battle-ai.md#attack-potential-damage-model).
  Each spell center sums its recipients' scores before the signed byte comparison.
* Scripts 1 and 2 read `AI_LAST_TARGET_TABLE[attacker & 0x7F]`. In `ai/command/attack.asm`
  only enemies write it. Attacks and spells remember the target. Items remember the user.
  [Class adjustment](../../../docs/design/contracts/battle/battle-ai-decision.md#priority-is-a-scoring-model-not-resolution)
  in `ai/command/attack/adjusttargetpriority.asm` adds a mover-table entry only for non-confused allies.
  A previous target of Sarah (1) selects Mage. `code/common/stats/combatantstats_1.asm:GetClass`
  reads offset 10. The enemy copy puts `spellPower` there (`sf2macros.asm`, regular 0 or
  enhanced 99). Index 99 exceeds each 32-byte table in `data/battles/global/aipriority.asm`.
* Both consecutive equal branches allow the first `Q(a) = floor(5a/4)` on every setting.
  Only Super rereads the stored byte and repeats Q. Under `code/common/stats/`,
  `combatantstats_2.asm:SetBaseAtt` uses `combatantstats_3.asm:SetCombatantByte`.
  `updatecombatantstats.asm:InitializeCurrentStats` copies base ATT. An equipment increase
  goes through `IncreaseCurrentAtt` and `IncreaseAndClampByte` with cap 200.

Natural reach, out-of-table results in play and relative challenge remain **Unknown**.

**Two-choice baseline** at `d48e081af791077968d22a3070a28a96d909e17e`. [Private placement](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs)
admits modifiers through 15. [Score](../../src/Sf2.Remake.Domain/Gameplay/Sf2/PhysicalTargetRules.cs)
uses the whole high nibble for both attacks. Normal gives enemy scripts **3 / 2 / 3 / 4**,
3 for other values and 3 for all allies. It lacks script 1. Focused substitutes script 2 and
caps area scores at 127 only for automatic `source-orders` enemies attacking opponents in
routed New Game battles. Both choices use one Q per initialization. Raw `Difficulty`
must stay zero at bootstrap, entry, [ally AI](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceAllyAi.cs) and restore.

**Confirmed in the controlled [#3026 case](battle43-zeon.md#blue-shaman-using-healing-rain).** At Battle43
slot 143 the old payment preview produced 93 and failed validation. One Healing Rain now
restores Zeon from 250 to 500, leaves the Holy Staff and one Rain, ATT 109 and drop bit 19
clear. Peter's Movement survived a cold v9 read, identical recapture and Confirm.
The [controlled case without a policy](../../tests/Sf2.Remake.Engine.Tests/RecoveryItemSessionTests.cs)
still expects 93. Natural use and actual drop remain unverified.

## One change to attack selection

Use the single [`EnemyTargeting` value](../../src/Sf2.Remake.Domain/Battles/State/BattleInitializationDefinition.cs).
Use stable wire codes **0 LegacyNormal, 1 Focused, 2 Normal, 3 Hard, 4 Super, 5 Ouch**.
Map to USA rows by name. Keep raw bootstrap, controlled and absent old choices at 0. Leave
`difficulty: 0`, both control overrides false and the private input schema unchanged. This
keeps old column-0 draws intact without a second policy or a migration on Continue.

In `NewGame` battles with `BeforeBattleRouted`, select the script by attack kind in
[physical](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemyPhysicalDecision.cs) and
[ranged](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemySpellDecision.cs) scoring. Pass it to
the shared scorer in place of the Focused boolean. Use the two existing behaviors above
unchanged for codes 0 and 1. For the four new choices apply the USA table as follows.

* Use automatic `source-orders` attacks, including [move orders](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceMoveOrderAi.cs),
  breaths and the Taros sword spell. Preserve activation, standby, follow and swarm gates.
  For physical `h > 3` keep the current script 3 fallback to avoid reading another row.
  At `0x5001` Normal draws for physical but uses script 2 for spells. LegacyNormal
  draws for both. Never rewrite activation to select a script.
* Include existing `SourceAllyAi` turns (including Jaro) and temporary MUDDLE turns.
  Rank 1 keeps opposing targets. Rank 2 uses the active row against its own side for
  either faction. Focused keeps old scoring for own-side attacks and all allies.
  Preserve action limits, protected slots, self guard, no-winner fallback and pursuit.
  Leave manual input, authored AI, lasers, rocks, healing and support unchanged.
* Keep [`BattleOffense.Choose`](../../src/Sf2.Remake.Domain/Battles/Rules/BattleOffense.cs)
  writes, including item-slot self memory and no guarded or ally write. For ally i
  read the last target of enemy slot 128 + i if present, else none. Compare full
  identities per recipient. On scripts 1/2 add the index-0 bonus for non-confused allies
  against regular-power enemies (+4 Regular, +3 Flying/Archer/Mage, Sarah forces Mage).
  For enhanced enemies (99), skip the invalid lookup and give no class bonus. Reuse the
  [`EnhancedSpellPower` flag](../../src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs).
* Score eligible item spells, learned spells and physical attacks in existing order,
  reversing reachable candidates and keeping `SpellScoreOrder` within each center.
  Use resisted raw spell power. Only script 3 consumes **scoring** RNG, on the thinking
  stream. Preserve category rolls, AQUA1 bypass, sword category and preflight.
  For the four choices cap summed centers at 127 before byte conversion, reusing Focused's
  protection. Eight 18s would otherwise compare as −112 and can leave no winner.
  Saturated centers tie. Preserve signed selection, the raw maximum cohort, existing
  class and movement ties, then the output cap of 15. Damage resolution stays separate.

### Hand check at decision entry

Reuse the [routed duel](../../tests/Sf2.Remake.Engine.Tests/EnemyTargetingTests.cs) at fixed
current ATT 8 to isolate scoring. An active column-2, commandset-6 enemy at (4,3), Move 2,
has no last target. A at (3,3) has 12/12 HP and B at (7,3) has 4/12 HP. Both have DEF 4. Use open
terrain without resistance. Score B then A. Compare the chosen station before resolution.

| Attack | Normal and LegacyNormal | Hard | Super, Ouch and Focused |
| --- | --- | --- | --- |
| Melee only, costs 4/0, estimate 4 | 11/19 → A from (4,3) | 16/1 → B from (6,3) | 18/1 → B from (6,3) |
| Add BLAZE1, 2 MP, costs 2/0, power 6 | 15/19 → A from (4,3) | 16/1 → B from (5,3) | 18/1 → B from (5,3) |

[Thinking](../../src/Sf2.Remake.Domain/Battles/Rules/BattleRandom.cs) `0x00EF5678` gives
1, 2 under 3, ending at `0x02EF5678` for melee alone with no main draw. With BLAZE1
these rolls score spells, then 0, 1 score melee. Main `0x10000000` gives 4 under 6 and
selects the spell in every case. Only Normal and LegacyNormal draw for scoring here.

* Change just h to 0. Normal now scores 16/1 and takes B without a draw. LegacyNormal
  still takes A. At h = 3 both give 17/1 and ignore memory.
* At h = 2 give B **6/10**, estimate 4 and last target B. Remaining 2 meets both
  equalities. Hard scores 3, Ouch 5. To separate their **choices**, remove memory
  and swap the targets' positions. Hard ties 1/1 and takes the costlier A. Ouch
  takes B, 3/1. At fresh base 9, Ouch gives 11 ATT and Super gives 9 → 11 → 13.
  Truncating only at the end would give 14.
* On Hard a Regular ally scoring a nonlethal hit without a repeat bonus against a
  regular-power enemy gets 1 + 4 = 5. If the paired slot remembers Sarah, expect 4.
  A confused ally hitting a teammate with no repeat scores 1.

### Enemy ATT through a battle

Keep [`EnemyAttack`](../../src/Sf2.Remake.Domain/Battles/Rules/BattleInitializationRules.cs)
as the single adjustment from the selected immutable definition. Use the frozen choice
for validation, initialization and [spawn reset](../../src/Sf2.Remake.Domain/Battles/Rules/BattleSpawnRules.cs).
Check each Q in a wider integer before narrowing. One pass admits a ≤ 204. Super admits
a ≤ 163 (163 → 203 → 253). Reject 164 → 205 → 256 before equipment, even if gear would cap
it. Before accepting Super at New Game, Apply or restore, check the bound enemies
and repeat candidates so an unsupported mod cannot strand a journey on entry.

* Bind [repeat replacements](../../src/Sf2.Remake.Domain/Gameplay/Sf2/RepeatEnemySelection.cs)
  first. With no equipment definition keep the adjusted byte, even above 200. Otherwise
  use [`EffectiveAttack`](../../src/Sf2.Remake.Domain/Battles/Rules/BattleEquipment.cs)
  with its 200 cap before and during ordered gear effects. Base 129 yields 201 bare on
  Super and 200 through that equipment path. Keep enemy ATT on status refresh.
* Keep constructor ATT and the existing empty/carried pack until successful hidden
  appearance. A blocked reset keeps prior ATT and inventory. A successful appearance
  or respawn starts from definition and placement gear under **this** battle's choice.
  Never feed current ATT back into Q. Preserve activation, memory and drop custody.
* [Recovery payment](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2ItemAction.cs) and
  [drops](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemyItemDropRules.cs) already pass
  the start policy to `RemoveItem`. Recompute initialized enemy ATT from the same base
  rule and remaining equipment. Keep ally, uninitialized, no-equipment and null-policy
  paths intact. On Super expect 64 → 80 → 100 + 29 = 129 through Rain. For the
  [hidden spear case](../../tests/Sf2.Remake.Engine.Tests/EnemyTargetingSaveTests.cs)
  expect 11 → 13 → 16, 21 equipped and 16 after the drop (18 → 13 on Focused).
* In [continuation](../../src/Sf2.Remake.Domain/Battles/State/BattleContinuationRestore.cs)
  pass the active choice to `Actor` and `DormantAttack` in place of hardcoded zero.
  Check saved ATT, including dead initialized units and failed mode-3 respawns. Preserve
  fresh hidden, cleared carry and last-refresh exceptions. Never rerun initialization.

**One cross-battle exception.** [Joined Jaro's Battle32](battle32-jaro-moun-approach.md#retained143-implementation-authority)
skips slot 143. Its saved ATT can come from a different rule. A cap can hide which base
to use after removal. In a synthetic case, 152 with +10 shows 200 either way, then 190
or 200 without that weapon. Keep one `superBase` bit with
[slot 143](../../src/Sf2.Remake.Domain/Battles/State/RetainedEnemySlot.cs)
to record whether its last initialization used two passes. Preserve it through skip, failed reset,
payment, drop and absent-slot clear. Fresh hidden starts false. Successful reset or
overwrite takes the initializing battle's rule. Use that bit for this retained actor's
ATT only. Its decisions use the current row. Preserve the entry copy in the player
binding separately from the live actor. Validate each against its source and loadout,
including the cleared exception. Reject a mismatched ATT even if the other rule fits.

## When a choice takes effect

The two-choice host references `EnemyTargeting.Normal` (legacy 0) explicitly. The four rows are
`UsaNormal` (2, the `NewGameOptions` default), `Hard`, `Super` and `Ouch`. Until the host
cutover [New Game](../../src/Sf2.Remake.Application/Runtime/OpeningNewGame.cs) still admits
explicit 0/1 and [Apply](../../src/Sf2.Remake.Application/Runtime/EnemyTargetingCommand.cs)
admits them only if the pending choice is also legacy. Applying 2–5 is one-way.
At cutover restrict both player submissions to 2–5 and keep 0/1 for compatibility and tests.
Controlled policies require 0 and null-policy comparisons retain their current scoring.

| Boundary | Owner and effect |
| --- | --- |
| New Game | Default `NewGameOptions` to 2. Validate the unmodified bootstrap (including F0/F32/F80) first. Copy the choice to the candidate party before Initialize → CaptureNewGame → RestoreNewGame. Replace the session only on successful publication. |
| Field → battle | `Exploration.Party.NewBattle.EnemyTargeting` owns the next choice. [BattleEntry.Continue](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs) copies it after the before program. `BattleTurnFlow.Start` freezes `EngineBattleState.StartPolicy`. Intro skips never reselect. |
| Ordinary battle | Seed `Story.FieldPlayer.NextEnemyTargeting` from the same input. Only this return value can change. Temporary field projections cannot replace it. |
| Victory, defeat, paid EGRESS or Wing | Both [outcome paths](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs) use `ReturnParty` before `OutcomeReturnRules.Start`. Preserve party equality, recovery, `AfterDeath` replacement and flag order. Return the next choice to field carry before clearing the binding or following a warp. |
| Next entry | Fresh retry, repeat, Fairy Woods and [42 → 43](battle42-galam.md#galams-outcome-and-the-map59-return) consume it even without field input. Resume, command retry and board loading keep the active rule. [Battle00](battle00-terminal-design.md#entry-from-endgame) takes the ending party's choice, shows only the active value and has no next battle or suspend. |

Query `GameSession.QueryEnemyTargeting()` after music observation. Keep the offer until
[Submit](../../src/Sf2.Remake.Application/Runtime/GameSession.cs) with its session ID, revision,
actor (null on field) and `SetEnemyTargeting`. Recheck those values, New Game origin and
`SettledFieldSnapshot.HasStableControl` or routed
[`BattleSave.RequireStable`](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSave.cs)
(player Movement at origin with return binding). Refuse stale, busy, controlled and terminal
edits unchanged. Publish only a lossless `WithParty` or `Story.Copy` update, one revision and
one observation. Same code is a no-op. LegacyNormal → Normal is a real change. No time,
RNG, queue, actor, cost, reward or slot changes. Save explicitly to persist.

## Continue and rollback

Keep the [existing recipes](opening-session-lifecycle.md#reader-and-writer-cutover).
Use new top-level versions for all four choices, including new Normal. Otherwise the
previous reader could play the wrong rule or offer recovery over newer progress.

| Record and members under `data` | Existing reads | New format |
| --- | --- | --- |
| Initial `enemyTargeting` | v1 `new-game` with choice absent → 0, v10 requires 1 | v13 requires 2–5 |
| Settled field / Church `party.enemyTargeting` | v6/8 absent → 0, v11 requires 1 | v14 requires 2–5 |
| Movement `battle.options.enemyTargeting`, `story.player.nextEnemyTargeting` | v2/4/5/7/9 both absent → 0/0, v12 requires 0/1, 1/0 or 1/1 | v15 requires active 0–5 and next 2–5 |

* On explicit write use v1/8/9 for all-zero choices, v10/11/12 for legacy choices
  containing 1. After applying Hard to 1/0, Save writes **v15 1/3**. The next field
  Save writes **v14 3**. Never write a current preset with a pending legacy choice.
  In v14/15 require `superBase` on each saved slot-143 enemy (`SavedBattleActor` in
  retained carry and on the board), absent elsewhere and in old formats. Old carry
  implies false. Check binding against the resolved deployment. Ordinary 143 must agree
  with the frozen rule and initialization state. On skip, match the entry origin until
  a successful reset. Preserve the bit in copies, projection, capture and equality.
* Update [version selection](../../src/Sf2.Remake.Content/Persistence/SaveRecord.cs)
  including `OpeningSaveRecord.VersionFor` used by [local storage](../../game/src/Persistence/LocalSaveStore.cs).
  Check [presence and codes](../../src/Sf2.Remake.Content/Persistence/EnemyTargetingWire.cs)
  before [typed binding](../../src/Sf2.Remake.Content/Persistence/OpeningSaveJson.cs).
  Require both battle values even at zero. Extend [battle wire](../../src/Sf2.Remake.Content/Persistence/BattleSaveWire.cs)
  and the shared carry converter. Keep v14/15 on current stacks, class terms, kind, recipe
  and layout checks. Only v6 and pre-v9 battles use legacy depot conversion.
* Keep `OpeningSaveData`, `FieldPartySnapshot`, `SavedBattleOptions` and `SavedBattlePlayer`
  consistent through capture, typed validation and equality. Preserve `save-initial-boundary`,
  settled field control checks and rejection of v3 and retired recipes. Refuse invalid
  writes. Treat unknown codes, missing required choices and contradictory versions
  as protected `save-version`. Keep checksum, malformed, null and duplicate diagnostics.
  Preserve `SaveCompatibility`, provenance, rules, recipes,
  base identity and ordered mods. Difficulty belongs to progress.
* Continue and System Load use the configured no-init reader and detached
  [restore](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleRestore.cs).
  Restore the actual actors, memory, queue, cursor, seeds and Movement. Inspection never
  migrates bytes. Keep audio/view preflight and the mounted journey on failure or Cancel.
  Preserve [rollback protection](battle-save-and-continue.md#future-shape-protection-and-binary-rollback).
  Only missing/corrupt primaries allow explicit repair from a valid backup. Unsupported
  versions or choices, semantic failures and composition mismatches block recovery.
  Preserve protected backups and the [confirmed incompatible-copy exception](battle-save-and-continue.md#overwriting-an-incompatible-primary).
  Roll back with an untouched older slot or a compatible reader.

## One picker in both places

**Pending host work in #3033.**

Use **Difficulty** and the same four rows in [New Game](../../game/src/Entry/NewGameSetupHost.cs)
and [System](../godot/host-ui.md#enemy-strategy). Give the focused row a short explanation
in the [shared reading area](../../game/src/Entry/EnemyTargetingHost.cs).
Localize the same meanings in English and Simplified Chinese.

| Row | Player explanation |
| --- | --- |
| Normal | Enemies use varied tactics. Some prefer nearby targets. |
| Hard | More enemies favor a finishing blow or their last target. Attack stays the same as Normal. |
| Super | Enemies favor finishing blows, heavy hits and repeat targets. Their base Attack gets a second boost before equipment. |
| Ouch | Same targeting as Super, with Normal's base Attack. |

* Witch and replacement setup reset to Normal. Keep slot → keyboard name → picker →
  final Start with name, slot, choice and overwrite warning. Back retraces those steps
  retaining drafts. Invalidate prepared data/audio on edits and keep retry seeds.
* Keep Settings initially selected with Difficulty next. Show **Next battle** on field,
  **This battle** and **Next battle** separately in combat. Explain disabled states.
  Label 0 **Normal (legacy)** and 1 **Focused (test)** as read-only status wherever
  present. Focus and mark the pending row if selectable. Otherwise focus Normal with
  **no** selected row. Navigation never writes. Confirm/click drafts a choice. Show the
  proposed change, “From the next battle” and “Save to keep this change”. Focus Back
  and require explicit Apply. Back returns to the draft. Cancel/right-click out
  preserves both codes. On failure explain and refresh. On exit restore the System
  row and preserve the underlying cursor.
* Reuse pause, [mapped input](../godot/input-remapping.md), separate focus and selection,
  overflow scrolling, release guards and pointer suspension on resize or focus loss.
  No preference in title Settings or `InputSettings`.

## Implementation order and release checks

1. [#3032](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3032)
   owns rules, session and storage. Extend the existing targeting tests at the decision,
   command and save boundaries. Prove the duel, a move order, crowded area, ally and
   confused turns, reset/drop/Rain, cap and overflow. Change difficulty across retained
   143 in both directions and reject wrong ATT. Check the exact command delta, victory,
   defeat, paid retreat, re-entry, queued successor and bonus.
2. Cold-read bootstrap, field/Record and battle saves. Cover the four legacy pairs,
   all four presets, mixed transitions, re-save and actual next input. Use a short routed
   campaign entry. Repeat the [older-reader check](../verification/battle-save.md#journey-targeting-and-rollback)
   with v13–15 against the two-choice build, newer primary then newer backup. Expect
   refusal and unchanged bytes. Contrast checksum damage, unsupported codes and wrong
   mods. Update rule and persistence owners. Keep the current two-choice release
   intact until the host can submit and display the new set together.
3. [#3033](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3033) owns the
   shared picker, `GameText`, catalogs, capability matrix, trial, [English](../player-guide.md)
   and [Chinese](../player-guide.zh-CN.md) guides. Replace the binary row index and
   the non-Focused label fallback. Verify exactly four rows, default, Back,
   overwrite, disabled and failed Load paths with both languages, large text, keyboard,
   mouse and mapped pad. Inspect state, focus, geometry and errors.

**Short trial.** In a disposable profile start Super and Continue its initial slot.
For a one-step comparison use the [Map40 preparation](../verification/host.md#numbered-save-location-and-activity-2477)
at (14,13) with a legacy Focused field save. Apply Ouch and step north into Battle01.
Reload the original, cancel the same draft and step north. At Movement apply Hard,
save separately and cold Continue. Expect Focused now, Hard next, the same actor
and cursor. Confirm opens the action menu. Check the return choice with
the [short outcome cases](../verification/battle-save.md#method-and-reproduction).
