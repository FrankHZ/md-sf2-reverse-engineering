# Burst Rock turns and reactive explosions

**Design decision for [#2679](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2679).**
Build the entire action, including any reactive explosions, during `BattleActionRules.Prepare`.
Play it as one scene with a single return to battle control. High rigor applies because target
order decides which rock can explode, construction consumes RNG, and playback decides when a
casualty becomes visible to death processing. One implementation slice should deliver the authored
mechanism and its adapter path. [Battle38](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2616)
will consume it through its own encounter and presentation bindings.

**Confirmed:** At accepted remake commit `3a9b5664`, `source-orders` can run standby and MOVE1.
The session can prepare a physical attack, damaging spell or Prism laser and play ordered
reactions. Each prepared resolution has one root actor and destination. Its scene advances a
reaction index, pays rewards and ends. There is no kind-32 decision, Burst Rock action, or
reactive pass. Prism already demonstrates stationary automatic action delivery, both-side
damage and known-absent first-ally credit. Its directional ray and its one animation cannot
express a change of exploding actor. [AI](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceEnemyAi.cs) ·
[Action admission](../../src/Sf2.Remake.Domain/Battles/Rules/IBattleActionRule.cs) ·
[Resolution](../../src/Sf2.Remake.Domain/Battles/Rules/BattleActionResolution.cs) ·
[Scene](../../src/Sf2.Remake.Application/Runtime/Battles/BattleSceneContinuation.cs)

## Source behavior the engine must preserve

**Confirmed:** The following rules describe supplied states in the pinned US source.
The Battle38 studies own the evidence for activation, AI, damage, ordering and HP restoration.
The shared contracts own action construction, control dispatch and combat validation.
[Activation and first turn](../../../docs/research/chapters/moun-nazca-grans/battle38-activation-and-first-turn-dispatch.md) ·
[Burst Rock explosion](../../../docs/research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) ·
[Action construction](../../../docs/design/contracts/battle/battle-action-construction.md) ·
[AI decision](../../../docs/design/contracts/battle/battle-ai-decision.md) ·
[Combat resolution](../../../docs/design/contracts/battle/combat-resolution.md)

1. On an activated enemy AI turn, kind 32 tests occupancy around itself. An empty list takes
   MOVE1 directly. With any eligible target, including another enemy, use the thinking byte
   recurrence `b = (541*b + 12345) & 255` until `b < 6`. Exactly 4 selects action 4 at the
   current position. Every other result takes MOVE1, retains its route, then forces Stay.
2. At construction, rebuild occupancy from live positions and current construction HP.
   Insert living, placed, non-neutral combatants in unsigned source-slot order (allies 0–29,
   enemies 128–159). The last eligible insertion on a tile wins. Visit the twelve tiles at
   Manhattan distance 1 or 2 from the rock, clipping to the 48×48 tactical grid. Every occupant
   on the center tile is excluded. Terrain, LOS, movement reach, faction and camera crop add
   no filters. Order ordinary targets by slot, then rocks by slot. Make **one** left-to-right
   adjacent pass over the rocks, swapping if the left HP is lower. For slots 139, 140, 141 at
   HP 20, 10, 30 the result is 139, 141, 140. Ties retain slot order.
3. Emit the actor explosion message (318), enemy Burst Rock animation (selector 30), and
   actor self-removal before the first target. An empty rebuilt list still executes these
   three steps. Each target starts at power 18. In inherited COUNTER context halve first
   to 9. A rock takes the resulting power with no variance. For an ordinary target, subtract
   two independent main draws with the same range `(power >> 3) + 1`, minimum damage 1.
   An ordinary active pass therefore deals 14–18 to a non-rock and 18 to a rock. Preserve
   the calculated amount for the damage message (285) even on overkill. The death message
   uses the victim's side (290 enemy, 291 ally).
4. At the shared `InflictDamage` call, a lethal hit on a rock registers it only at `d7.w == 0`.
   In the target loop this is the final sorted target. Set its construction HP to zero, emit
   its damage and death messages, and give its target reaction zero HP delta. Earlier lethal
   rocks receive their normal lethal reaction. The single pending actor is replaced by a later
   qualifying call and survives nonqualifying calls. After per-target drops, item wear and
   physical follow-up validation, consume and clear it, rebuild around its retained position,
   and emit another complete explosion. No activation, move, thinking draw or queue entry occurs.
5. Keep attack type across that re-entry. The initial physical impact uses a one-target loop
   (`d7.w == 0`). The separately dispatched second hit and counter follow its exhausted `DBF`
   (`$FFFF`), without starting a new one-target loop. Their position at the end of a remake
   reaction list grants no eligibility. A surviving rock cannot perform the ordinary counter.
   Existing dodge, critical, damage and follow-up decisions stay with physical combat. A
   reactive explosion reached with COUNTER already set uses the reduced power on every pass.
   Natural reach of such a context is **Unknown**. [Construction loop](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/battleactionsengine_1.asm) ·
   [Damage gate](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/inflictdamage.asm)

**Inferred:** For a fixed legal battle state, each pass consumes a distinct rock. A rock
selected for re-entry already has zero construction HP, and later target rebuilds omit it.
This gives the managed builder a finite loop without a gameplay chain-length cap.
**Unknown:** Natural Battle38 positions, thinking bytes, chain frequency and native animation
timing/RNG totals. The authored cases below use controlled inputs.

## Integration decision

Construction already owns damage rolls, per-target drops and the eventual reward calculation.
Playback already owns HP writes and later reaction-motion RNG. Constructing the next pass on a
death-message acknowledgement would see the pending rock still alive and could use a seed advanced
by animation. Correcting that approach would require retaining a parallel HP/RNG history across
player waits. Choose finite **prepared explosion passes**. Their transient HP calculation ends
inside preparation. The session retains only the ordered instructions it must display and apply.

**Definition and AI.** Add optional integer `sourceEnemy` on an authored enemy placement and
bind it to the existing `BattleDeploymentDefinition.SourceEnemy` byte. Missing values preserve
existing authored behavior. Kind 32 on an enemy identifies a rock. Require the existing
`Initialization.SourceCombatants` map to cover that encounter's deployments uniquely, in their
faction slot ranges, including encounters without hidden spawns. Reuse the hidden-spawn slot
validation for this check. Validate the kind-32 deployment against automatic `source-orders`
and its initialization. The private reader already sets `SourceEnemy = enemy.Id` and constructs
the slot map. A later Battle38 binder supplies these same operands, terrain, source orders and
loadouts. Spawn mode, region activation, reset, appearance and queue insertion keep their
existing owners. A dormant row contributes no occupied tile. A successfully reset rock uses
its live HP, position and activation word. [Authored reader](../../src/Sf2.Remake.Content/Scenarios/AuthoredScenarioPackageReader.cs) ·
[Initialization](../../src/Sf2.Remake.Content/Scenarios/AuthoredBattleInitializationReader.cs) ·
[Private reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs) ·
[Spawn rules](../../src/Sf2.Remake.Domain/Battles/Rules/BattleSpawnRules.cs)

Branch in `SourceEnemyAi.Resolve` after the non-SWARM Tested reset and active/standby guard,
before dead-follow promotion, attack search or commandset execution. Keep triggered Flags.
Use the existing `NextThinkingWord` with range 6 on the high word of `ThinkingSeed`. Preserve
the untouched seed bits and record the before/after and result with the existing thinking-roll
effect. Empty occupancy skips that draw. On success return `ChosenAction = BurstRock`,
`Target = null`, stationary path, `QueueOnly = false`. The actor supplies the center. On fallback
call the unrestricted MOVE1 pursuit directly with the post-decision state, keeping its own effects,
legal grid, path and destination. Return no chosen action or target. `FinishAutomatic` already
delivers that path then commits Stay without reconsidering an attack. Extend
`BattleAutomaticAction.Validate` to recognize both outcomes of this branch and the exact thinking
transition. Other source-order decisions keep their existing checks.
[Thinking RNG](../../src/Sf2.Remake.Domain/Battles/Rules/BattleRandom.cs) ·
[Movement delivery](../../src/Sf2.Remake.Application/Runtime/Battles/BattleMovementContinuation.cs)

**Root and pass construction.** Register one automatic-only `IBattleActionRule` for
`BattleActionKind.BurstRock` in `SessionRules.Actions`. Offers and target choices are empty.
Admit a stationary live kind-32 root with bare action reference and null target. The ordinary
`BattleChoices.Prepare` → `BattleActionRules.Prepare` route calls and validates the selected
rule. Discarded previews never publish RNG or effects. The internal pass builder also accepts
the consumed pending rock at its retained position and zero construction HP. Both entries use
the same occupancy, sort, self-removal and damage logic. [Composition](../../src/Sf2.Remake.Application/Runtime/SessionRules.cs) ·
[Commit path](../../src/Sf2.Remake.Application/Runtime/Battles/BattleChoices.cs)

Keep `BattleActionResolution.Actor` and `Destination` as the root. Keep its ordinary
`Reactions` for a physical or spell prefix. Add a finite list of passes, each containing the
exploder, origin and ordered target reactions. Entry implies one self-removal, even with zero
targets. An active Burst Rock starts with the first pass. An ordinary action completes its
prefix and then enters the first pending pass, if present. For a pending hit keep `HpAfter` as
the **logical** result for strike validation, death message, kill credit and drop. Mark that hit
for deferred removal and use `HpBefore` as its **playback** HP result. Keep its amount, status and
receipt. Only the later self-removal sets actual HP to zero and appends that actor to the death
batch. Ordinary casualties still become dead at their normal target reaction.

At each eligible physical or damaging-spell impact, pass the source loop position, target kind
and logical HP result to the registration rule. Skip the two ordinary variance rolls against
rock targets in both damage producers. Retain the caller's other modifiers and rolls. For a
damaging area spell in a rock encounter, build its usual legal recipients around the chosen
center and use source target ordering, including the single rock HP pass, before the first
critical or damage roll. Existing item effects and converted physical attacks which already
delegate to spell damage share this path. A miss, silence, status, DESOUL, recoil and field
poison do not call this registration from a generic HP-to-zero handler.

Finish the prefix's drops, wear and physical follow-ups against logical outcomes. Before final
reward randomization, call the common builder with its pending actor, current attack type,
destination-adjusted positions, prefix HP results and next main seed. Keep one working HP per
affected actor, defaulting reads to the input battle. For each pass, select and sort targets
from that view, zero the exploder, apply each target's logical loss there and inspect the new
pending slot. The already registered rock may still be displayed during playback. Never
supply playback HP to a target rebuild. Blast hits and removals write only HP. They preserve
MP already spent and status or custody already applied by the prefix. Discard the HP working
values at the preparation boundary. `Prepared` publishes movement, inventory, eligible gold
and construction RNG changes with HP still at its pre-scene values. Validate the actual
preparation before publishing it. Construction completes before reaction-motion draws.
The authored explosion visual draws no gameplay RNG. Native particle draws and their eventual
impact on the main stream belong to a later native observation.

**Accounting and return.** At the root, damage/kill EXP and eligible gold/drop contributions
use the logical victim and actual attacker, including a rock whose first reaction defers removal.
Preserve source ordering of the drop roll, custody write and its receipt. Rock attacks and actor
self-removal add no ally EXP, gold or drops. Accumulate root contributions, then apply the single
End gate against **final construction HP**. A dead original ally skips GiveExpAndGold, including
its gold publication and the EXP randomization draws. A surviving eligible ally uses the root
contributions, the post-chain main seed and the existing progression policy once. Preserve the
enemy-root counter check and its surviving recipient in the ordinary physical path. In the source
End restores the root actor pointer and tests the target-list head's HP for an enemy in COUNTER
context. Use the kind-32 predicate in physical counter validation on the prospective
counterattacker. This preserves the direction of the source exclusion for both authored and
private deployments. [End gate](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/battleactionsengine_2.asm) ·
[Progression](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2BattleProgressionRule.cs)

`BattleDeathCredit` is set once at scene entry. An active explosion starts with known no first
ally, including when an ally is hit first. A reactive pass keeps the original scene's first-ally
credit. Field kills/defeats use that credit and ordered casualties under existing
`BattleDeathBatch.Clean` rules, independently of which impacts earned gold or EXP. In particular,
an original first ally can receive an enemy-death statistic for a casualty of the chain.
Use `BattleDeathBatch.Append` on the actual before/after HP transitions, including each exploder.
Run terminal admission against the whole plan, including self-removals. After all passes, receipts,
reward/growth and gold notices, complete scene End once. Publish via `BattleActionCommitter` with
the root actor/destination and that one batch. Its defeated hook, leader sweep, field cleanup,
outcome precedence and queued actor's after-turn/next input remain authoritative.
[Death batch](../../src/Sf2.Remake.Domain/Battles/Rules/BattleDeathBatch.cs) ·
[Committer](../../src/Sf2.Remake.Application/Runtime/Battles/BattleActionCommitter.cs) ·
[Field cleanup](../../src/Sf2.Remake.Application/Runtime/Battles/BattleFieldDeathContinuation.cs)

## Scene delivery

Advance a pass index beside the existing reaction index in `BattleSceneState`. Project the
**current** action kind, exploder, origin, displayed side/target, amount, logical death, playback
HP change, phase and wait token. Outside the ordinary prefix, spell cost, spell animation,
receipt and wear selectors must read only their owning step. A reactive pass never repays MP
or a used item. Reuse ActionMessage → ActionAnimation. Completion of the explosion animation
commits actor self-removal with the common batch. For each target enter its side, apply its
playback reaction once, play reaction motion, acknowledge damage and any death/receipt. A
deferred lethal hit still plays its damage reaction with zero HP change. It remains visible
through the death message. Actor self-removal uses its own cue and skips normal damage motion.
At the end of the prefix (after any wear notice) or a pass, advance into the next explosion
message, even if it has no targets. Only the last pass falls through to root settlement.

`BattleSceneView` consumes these properties in both full and compact modes, identifies the
current rock by name, displays a distinct authored explosion cue in full view, and advances
compact presentation through its existing board/message policy. Use localized semantic text
for explosion, damage and death and bind the corresponding source message roles when private
text is available. Show the actor before removal and each victim on its own side. Support an
empty pass without indexing a target. `BattleSessionView` continues submitting revision-bound
`Acknowledge` for messages and matching `CompletePresentation` for timed animation, target
transitions and End. A stale token or gameplay command during a wait leaves the current step
and all committed HP, inventory, RNG and deaths intact. [Scene view](../../game/src/Battles/BattleSceneView.cs) ·
[Compact mode](../../game/src/Battles/BattleSceneView.Compact.cs) ·
[Input and delivery](../../game/src/Battles/BattleSessionView.cs)

## Implementation ownership

Dispatch one writer from accepted main. Preparation and scene delivery share the logical/playback
HP contract. Splitting them into independently released behaviors would expose a lethal-hit path
that either removes a pending rock early or hands off before it explodes. Paths below are relative
to `remake/`. New files are named at their intended owner.

| Location | Implementation responsibility |
| --- | --- |
| `src/Sf2.Remake.Content/Scenarios/AuthoredScenarioPackageReader.cs` | Read the optional enemy kind into the existing placement. Use `AuthoredBattleInitializationReader` for slots and controlled start words. |
| `src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs` and `Battles/Rules/BattleSpawnRules.cs` under the same Domain project | Add the action kind. Factor the existing slot-map check so initialized rock encounters can use it independently of hidden spawn mode. Invoke the shared check for rock encounters when the session binds its definitions. |
| `src/Sf2.Remake.Domain/Gameplay/Sf2/SourceEnemyAi.cs` and new sibling `BurstRock.cs` | Extract the unrestricted MOVE1 tail from `SourceEnemyAi` for use by ordinary pursuit and rock fallback. Keep standby and other commandsets intact. New file owns the kind predicate, decision, target selection/order and automatic action rule. Bind the action in `src/Sf2.Remake.Application/Runtime/SessionRules.cs`. |
| `src/Sf2.Remake.Domain/Battles/Rules/BattleActionResolution.cs`, new sibling `BattleAutomaticAction.cs` and `Gameplay/Sf2/BurstRockResolution.cs` in Domain | Move the existing automatic decision record and its validator together. Add the pass representation and deferred playback operand. The new SF2 owner prepares and validates the chain, using only construction-local HP. Keep scope/identity, resource and RNG validation at `BattleActionRules.Prepare` in `Battles/Rules/IBattleActionRule.cs`. |
| `src/Sf2.Remake.Domain/Gameplay/Sf2/{PhysicalStrikeRules,Sf2PhysicalAction,Sf2AttackSpellAction}.cs` and `Battles/Rules/IBattleOutcomeRule.cs` in Domain | Feed the common damage/registration seam and the full casualty set to admission. Move final award/gold gating past chain construction in these producers. Validate the root prefix and pass draws in their own ranges. The scalar `Sf2PhysicalAction.Resolve` uses the same prepared removals/hits when folding a result without a scene. |
| `src/Sf2.Remake.Application/Runtime/Battles/BattleSceneContinuation.cs` | Own the two indices, active-segment projection, removal edge, receipt/award transitions and one call to End. Reuse `BattleMovementContinuation`, `BattleSceneRules.Reaction`, `BattleDeathBatch`, `BattleActionCommitter` and `BattleFieldDeathContinuation` at the edges above. |
| `game/src/Battles/BattleSceneView.cs`, `BattleSceneView.Compact.cs` and new sibling `BattleSceneView.BurstRock.cs` | Keep pass-specific visual setup, delivery and teardown in the new partial. Wire the existing full/compact paths and localization through `game/src/Localization/GameText.Keys.cs` and `game/localization/{en,zh_CN}.po`. Reuse existing target/result text. |
| `tests/Sf2.Remake.Engine.Tests/BurstRockSessionTests.cs` (new) and `content/authored/burst-rock.json` (new) | One small project-authored encounter shared by managed acceptance and the authored view. Vary legal controlled starting inputs in the behavior tests. Update this design's implementation status and the gameplay navigation on acceptance. |

## Managed acceptance and Battle38 handoff

Run each behavior through the authored package reader, `GameSession` and ordinary commands.
Use supplied start HP, positions, queue conditions and seed inputs. Observe the draws at their
consumer, current HP/batch at each wait, and the next accepted command or outcome. The examples
below can share actors and definitions.

| Controlled case | Distinguishing observation |
| --- | --- |
| Activated rock 128 at (8,8), thinking byte 7, surviving ordinary ally and enemy on the ring. Rocks 140 at (6,8) and 141 at (10,8) each have 18 HP. Rock 142 at (11,8) has 18 HP. | 7 yields 4. Both factions take damage in slot order. The origin has only its self-removal. 140 dies on impact. 141 takes a zero-delta lethal reaction, then explodes and reaches 142 outside the original radius. 142's empty pass still presents and removes it. The explosion actors are 128, 141, 142. The batch orders 128, 140, 141, 142. No explosion EXP/gold/drop. Verify a stale completion during the chain and the next legal input after cleanup. |
| Rock has only another enemy in the ring, an ally farther away and a legal MOVE1 step. Supply thinking byte 104. Repeat with an empty ring. | The enemy alone enables the draw. 104 yields 1. The empty case skips that draw. Both runs clear Tested while retaining held region flags, deliver MOVE1 and commit Stay at the accepted stop, even if the stop offers an attack. |
| A player's first physical hit kills a rock with a bound Herb drop and room in the attacker's pack. Its blast kills a nearby enemy. | The root damage/death and drop receipt precede the explosion. Skip rock-target variance. The rock retains its actual HP at that first playback hit, then drops to zero at self-removal. A surviving attacker earns EXP/gold only for the original hit and kill. Field accounting uses first-ally credit for both enemy deaths. With the original attacker at lethal blast HP, the End gate suppresses the award and gold even after an earned drop. |
| Player casts an admitted damaging area spell on an ordinary enemy and multiple wounded rocks. Deliberately vary processing order from source slots. | Pay MP once. Deal damage in source order with the single rock HP pass. Only the lethal final rock re-enters. Complete its message, animation, result and death waits. A leader/gate casualty settles only after the full batch. |

Run `uv run sf2 verify engine` and `uv run sf2 verify adapter` for that implementation.
A small Domain check can supply inherited COUNTER power (9 against a rock) without constructing
an impossible natural turn. Preserve applicable physical/spell, move and field-death behavior.
The design itself uses document scope, links, UTF-8, private-boundary and committed planner/CI
checks. It does not advance the playable campaign boundary.

The next Battle38 content assignment supplies its real formation, hidden activation and remaining
enemy/loadout, map, scene and native asset bindings. It can then observe the actual adapter's
state, delivery, input and errors with the owned instance. Authored playback establishes only
the managed mechanism and its authored presentation path. A natural chapter run, inherited save,
asset collection, seed search and final-seed comparison are outside this acceptance.
