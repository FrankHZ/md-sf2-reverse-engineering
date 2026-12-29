# Gameplay Rules and Composition

## Battle mechanism review order

**Standard rigor.** This order coordinates the Domain, Application, Content and host owners for
[#2141](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2141) against the playable
battles through Battle26 and the named authored cases. Keep the existing High-rigor transaction
and save agreements where the review crosses them. Dispatch each slice separately after its
prerequisites are dispositioned. The six planned mechanism slices have review dispositions.
The playable boundary and the open questions in each mechanism owner still govern coverage.
[Campaign boundary](../capability-status.md#campaign-feature-trace)

**Shared boundary.** Content admits definitions, deployments and bindings. The session owns the
live battle and story snapshots. Godot submits revision-bound commands and consumes choices,
state and presentation waits. Domain rules evaluate movement, action operands and state changes.
Application runs movement, settlement, turn and outcome continuations against the live state.
Keep actor identity, actual faction, source slot, turn owner and selected target relation distinct.
Queries and preflight leave live resources and both RNG streams intact. At delivery, each accepted
effect and queue transition belongs to its designated commit point. The save record reconstructs
the admitted settled state through the same rules.
[Architecture](../architecture.md#state-and-command-flow) ·
[GameSession](../../src/Sf2.Remake.Application/Runtime/GameSession.cs) ·
[Adapter input and projection](../../game/src/Battles/BattleSessionView.cs)

1. **Identity, control and target relation — reviewed.** The bounded review traced ordinary
   opposition, both MUDDLE ranks, and the protected, self and collateral cases through automatic
   dispatch, selection and reaction admission. The shared relation preserves faction and permanent
   control. No rule correction was required in the admitted profile.
   [Review and reproduction](hostile-spells-design.md#identity-control-and-target-relation-review) ·
   [Scripted conversion](#jaro-conversion-and-source-ally-commandset6)
2. **Movement, terrain and occupancy — reviewed.** Paired manual and automatic corridor
   cases agree on weighted reach, occupied cells and the committed stop. The review corrected
   inactive standby delivery to validate against the grid that selected its route.
   [Review and reproduction](#movement-terrain-and-occupancy-review)
3. **Action admission, construction and payment — reviewed.** Manual Attack now excludes
   neutral targets at preview and confirmation. The controlled HEAL and offensive item cases
   verify free Back, a paid silenced cast and exact-slot consumption through scene settlement.
   [Review and reproduction](#action-admission-construction-and-payment-review) ·
   [Remake transaction contract](#implementable-api-and-transaction-boundary) ·
   [Offensive item contract](offensive-items-design.md#remake-item-action)
4. **Casualties, rewards, custody and outcome — reviewed.** The connected confused-enemy area
   cast settles two ordered deaths without player rewards or a drop, then returns to usable
   exploration. The review corrected death cleanup for casualties already hidden by the scene
   return table. The ordinary carrier, ally half-EXP and leader-loss controls cover the adjacent
   settlement rules. [Review and reproduction](#casualty-reward-custody-and-outcome-review)
5. **Status lifetime and recovery — reviewed.** A sleeping ally skips its first entry, clears
   MUDDLE during recovery and takes manual control of its second entry in the same round.
   SILENCE processes at both entry boundaries. A failed BOOST recast on a teammate leaves
   the last-applied stats in use until the teammate finishes its own entry. Fresh battle
   recovery now rebuilds ATT for eligible allies after clearing the temporary status word.
   [Review and reproduction](support-spell-status-design.md#status-lifetime-and-recovery-review)
6. **Save, restore and first consumer — reviewed.** The controlled Battle25 save carries
   the partially consumed queue, Dark Bishop's active rank-2 word, an initialized cleaned slot
   and both RNG words. A fresh-process Continue preserves the complete captured and decoded data.
   Both runs send one Stay and reach Bowie's Movement with the same guarded action, RNG draws,
   projected casualty and gameplay state. Save is refused during the guarded scene. The actual
   engine kill-and-clean case covers the adjacent empty MOVE branch. The bounded review found no
   persistence or first-action defect.
   [Review and reproduction](../application/battle-save-and-continue.md#save-restore-and-first-consumer-review)

Start each follow-up with the named original contract, the accepted remake rule and the current
consumer. Reuse retained evidence for matching boundaries. When static inspection leaves a
gameplay question, run the smallest actual engine case that distinguishes the outcomes. Use a
short native input, state, projection and error observation only for an unresolved host seam.
Record trigger, effect, evidence, owner, smallest correction and remaining **Unknown** with the
mechanism owner. Keep controlled remake observations distinct from original evidence and from
**Inferred** risk. A bounded check may close without a defect. Escalate concrete cross-layer
redesign separately. Game-wide parity, unadmitted combinations and full spell presentation have
their own scope. Main-gate owns follow-up dispatch and acceptance.
[Spell presentation #2104](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2104)

## Finite purchased supplies and DETOX1

**Standard finite pre-voyage agreement; existing payment/custody High retained.** Source is pinned
SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`, consuming the accepted
[service contract](../../../docs/design/contracts/party/service-interactions.md#shop-source-boundary),
[item data](../../../docs/design/contracts/party/item-definition-data.md) and
[DETOX contract](../../../docs/design/contracts/battle/spell-resolution.md#confirmed-detox-status-clearing-subset).
`shopactions.asm` Buy calls DecreaseGold then AddItem; Sell calls IncreaseGold then DropItemBySlot,
using `ITEMSELLPRICE_MULTIPLIER=3` and shift2 (`sf2enums.asm`). The runtime publishes each pair atomically,
using live member and slot, preserving the existing gold cap, packed custody and equipment accessors.
Selection/decline/cancel and failed preparation never spend, grant, remove or draw RNG.

`HealingItemDefinition.CuresPoison` / `HealingSpellDefinition.CuresPoison` explicitly distinguish the
finite poison-removal algorithm from HP recovery within the existing friendly action family. They
survive immutable definition copies. Healing Seed1 uses HEALIN2 power20, no variance or MP cost, and
`min(20, missingHP)`; Herb0 and Wing4 keep their existing effects. Antidote3 delegates to DETOX1 without
MP cost and consumes its selected compacting slot. DETOX1 uses learned-spell legality, MP3/range0–1,
single living, positioned, non-neutral same-faction target. Marked-spell silence still pays before
its no-effect result.
`castspell.asm:spellEffect_Detox` clears poison bit2 and preserves every unrelated bit. An effective
target contributes5 status EXP once; a clean target consumes the source threshold8 range8 ineffective
draw and contributes0 before the common randomized/minimum EXP award. Same-side status EXP bypasses
the battle halving table. Neither case restores HP or clears stun/curse/sleep/silence. Payment,
status reaction, notice and subsequent turn remain staged; DETOX uses no HEAL fairy. Antidote does not
inherit the spell-only silence gate. Query/cancel, bad range/target, missing MP/accounting and stale
input preserve the complete prior state. Learned DETOX 2/3 use MP6/10 and range 0–2 to clear
poison and stun on a single admitted teammate. Effective Battle casts refresh the recipient
and award once per target. Field casts can target joined reserves or fallen members and
clamp MP at zero, with refresh on both outcomes and no RNG or EXP. Rank 3 also clears CURSE
and unequips cursed gear through the shared equipment rules. Rank 2 preserves CURSE and equipped
words. Rank 4 uses the rank-3 mask,
spends 16 MP and allows a center at range 0–3 with radius 2 in Battle. Field rank 4 keeps one
joined recipient and clamps payment. [Higher-rank rules and acceptance](detox-ranks-design.md#detox-4-area-and-field-admission).
Enemy cure effects (including a `heal/1` authored alias) reject at both finite
HEAL AI decision and spell admission before any automatic movement, payment, effect or RNG publication;
this does not admit enemy DETOX.

**Confirmed static operands:** `data/stats/items/shopinventories.asm` stock1 has Short Sword, Short
Spear, Bronze Lance, Short Axe, Wooden Rod, Short Rod and Short Knife; stock16 has Herb, Seed, Antidote,
Wing. `itemdefs.asm` and `spelldefs.asm` own price, type, use-spell, power/range/properties; source
`allystats01.asm` PRST learns DETOX1 at level4. Legal levels are not capped by an expected walkthrough.
The [private admission](../content/profiles-and-trust.md#finite-galam-shop-admission) preserves the
important default/F663 distinction. `PoisonCureTests`, `ShopServiceTests`, `GalamShopContentTests`
and the actual native [recipe](../development-and-verification.md#galam-shop-and-supply-observation)
reproduce these bounded consumers. **Unknown:** natural original first shop/use reach, original
caller/window/audio timing and full later story. No new original observation closes those Unknowns.

## Finite DISPEL, SUPPORT and silence

**Implemented bounded capability, Standard rigor:** `SupportSpellDefinition` and
`Sf2SupportSpellAction` add DISPEL1 (MP5, range1–2, radius1) at the existing action seam.
One packed `BattleActorState.Status` remains authoritative. SILENCE is `0x0300`, counter unit
`0x0100`; it changes no numerical ATT/DEF/AGI. Immutable outcome/deployment copies retain support
definitions alongside the existing capabilities. No buff platform, secondary status map or scene-ID
legality is introduced. Existing transaction and later-failure prefix boundaries remain binding.

The living, placed, initialized, non-neutral opposing center must be in caster range. Actual
Manhattan area recipients use deployment/source processing order. Each recipient consumes one main
range8 draw. Without a known spell, threshold8 makes the target immune; otherwise the threshold is
`5 + ((Resistance >> 14) & 3)`. A roll at least that threshold succeeds. Fresh and already-silenced
targets use the same roll; success ORs `0x0300` with their existing status, refreshing all three
counters, and contributes5 EXP (per-action cap49, existing battle halving and two-draw award).
The source minimum award can still grant1 EXP for an unsuppressed wholly ineffective player cast.
Enemy casts do not award EXP. Preparation publishes neither status nor MP; one cost reaction precedes
ordered per-target status/no-effect results, reward and after-turn. Invalid/unsupported preparation,
queries and cancellation publish no speculative movement, RNG, cost or effects.

Ordinary learned HEAL/AURA, BLAZE/BLAST and DISPEL carry `AFFECTEDBYSILENCE`. They remain selectable
and confirmable under silence, with their usual learning/MP/target admission. The common action
boundary prepares a suppressed cast without target-effect or award draws. Its scene publishes MP
once, then the silenced/no-effect message and action end; HP/status/EXP target commands are absent.
This is a paid legal action, not an illegal-command refusal. Physical attacks, Stay, free Equip,
Give/Drop and items remain unaffected; Herb's HEALIN is unmarked. EGRESS is a source exception:
`ExecuteIndividualTurn @CheckBattleaction_CastEgress` branches to its special return before the
ordinary spell scene even though its table has the silence property. It retains its own8MP payment
and retreat continuation. Unmarked SPOIT is not implemented by this slice.

`EnemySupportDecision` participates at the existing SUPPORT command positions in sets2/6/7/8/9/14,
after standby/earlier successful commands. It requires known DISPEL1, sufficient MP and a reachable
legal station. Score is the number of actual area recipients whose first eligible attack-spell
family has an affordable rank, or who know a healing spell. The source attack getter for ally
books considers BLAZE, FREEZE, BOLT, BLAST, KATON and RAIJIN in book order. It skips DESOUL
before choosing the first family. [Source filter](../../../docs/research/battle/battle-ai.md#spell-filtering)
Healing's getter ignores MP. Silence and existing status/resistance do not remove contributors.
Each actor contributes at most1. Areas
below2 are filtered; the last highest candidate in source processing order wins, with existing
station/path construction. SUPPORT consumes no scoring/category RNG and does not update LastTarget.
It never substitutes center damage, a Mage attack tie table or MP alone for this score. A silenced
enemy can select the same action and reaches the same paid suppression as the player.

The admitted source silence prowess has critical1/4, no bonus damage, double1/16 and counter1/16.
A successful physical critical ORs silence only if the surviving target knows a spell; there is no
DISPEL resistance draw. Damage and the later status-message/reaction remain separate publications.
Miss/no-spell/dead cases do not fabricate a silence write. Existing sleep, double/counter and
`ExtraRoundAction` mechanisms remain in use; numerical AGI13 plus the extra entry is not AGI141.

`SilenceRules` and the existing `BattleAfterTurnContinuation` process each living, nonterminal action
entry once: sleep first, then silence, then opted-in poison. Silence draws main range equal to the
current masked field. A masked-zero result expires it with message351; otherwise it subtracts one
unit silently. Expiry status publishes after matching notice delivery. One counter always expires;
two/three can expire early. Combined sleep/silence/poison retain unrelated bits, including lethal
poison's existing death/accounting/queue path. Extra round entries each take their own pass; death
or a resolved action outcome bypasses it. Other status bits and Prism's status-free profile remain
explicitly Unsupported. A repeated engine lifetime is not new original-runtime evidence.

**Confirmed provenance:** the accepted [spell contract](../../../docs/design/contracts/battle/spell-resolution.md#confirmed-dispel-1-spell-gate-and-recast)
and [Battle07 static account](../../../docs/research/chapters/grans-opening/battle07-opening-and-first-control.md)
own original evidence. Additional exact source reads use pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`, relative to `disasm/`:
`sf2enums.asm` (DISPEL6, status masks), `data/stats/spells/spelldefs.asm`,
`data/stats/allies/classes/criticalhitdefs.asm`, `data/stats/enemies/enemydefs.asm` (Dark Smoke86),
and these paths under `code/gameflow/battle/`: `ai/command/support.asm`,
`ai/command/support/prioritizetargetsforsupportspells.asm`, `ai/getnextuseableaiaction.asm`,
`ai/gethighestusablespelllevel.asm`, `battleactions/{castspell,inflictailment,determinecriticalhit,earnexp,giveexpandgold}.asm`,
`battlefunctions/executeindividualturn.asm`, and `battleloop/processafterturneffects.asm`.
Under each full `code/gameflow/battle/` path, reproduce an exact object with
`git -C $pinnedSf2Disasm show c834c652b6862bc5679fd7f69a38a7093206efc6:disasm/<path>`.
SUPPORT's occupancy branch follows the actual CCR-overwriting MOVE/CLR instructions, not just the
table targeting property. This is static support, not proof of a natural first cast or critical.

[Behavior tests](../../tests/Sf2.Remake.Engine.Tests/SilenceSpellTests.cs),
[session tests](../../tests/Sf2.Remake.Engine.Tests/SilenceSessionTests.cs) and
[decision tests](../../tests/Sf2.Remake.Engine.Tests/SupportDecisionTests.cs) cover changed states,
source/private admission, staged writes/cost, mixed lifecycle and queue boundaries. The
[native recipe](../development-and-verification.md#silence-observation) uses an authored small battle
through ordinary inputs in English/Chinese. Private binding, original natural timing/reach and
full Battle07 story connection remain separate; Sarah’s SLOW 1/2 and Karna’s BOOST 1 use the ordinary Magic command and ordered per-target stat changes. MUDDLE and additional buff ranks remain outside this boundary. [SLOW and BOOST rules](support-spell-status-design.md)

## Galam and Zeon's Demon Breath

**Confirmed** in pinned SF2DISASM. Galam (species 97) learns DEMON 1 and Zeon (98) learns
DEMON 2. Both have enhanced spell power. The spell costs 0 MP and carries `TYPE_ATTACK`,
so silence allows the cast. Its element is NEUTRAL. Each target receives the full enhanced
power before its own resistance and variance adjustments. `spellEffect_DemonBreath` sets
the critical chance to zero. `battlesceneScript_CalculateSpellDamage` then skips the critical draw entirely.
[Enemy definitions](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/enemies/enemydefs.asm) ·
[Spell definitions](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm) ·
[Spell elements](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spellelements.asm) ·
[Critical constant and selectors](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/sf2enums.asm) ·
[Cast dispatch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/castspell.asm) ·
[Damage calculation](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/calculatespelldamage.asm)

| Learned rank | Packed byte | Base power | Enhanced power | Cast range | Radius | Selector | Yard damage, center / resistant edge |
| --- | --- | --- | --- | --- | --- | --- | --- |
| DEMON 1 | 19 | 34 | 42 | 1–2 | 1 | 11 | 41 / 20 |
| DEMON 2 | 83 | 38 | 47 | 1–3 | 2 | 43 | 46 / 22 |

**Confirmed** in two managed `enemy-spells` sessions using the source spell binder. After the
player chooses Stay, the ordinary enemy moves one tile and casts from maximum range. Rank 2
casts under silence. Each cast keeps the caster at zero MP, draws variance twice per target,
and delivers the center and edge damage results in order. The edge target has major NEUTRAL
resistance. The ally one tile beyond the radius keeps all 60 HP. After the acknowledgements
the next Confirm opens the action menu.

A separate `burst-rock` session gives the authored player mage DEMON 1. Its only spell target
is the rock with the Herb. The 34-damage hit takes zero spell draws. The Herb changes hands
before the first explosion draws from the pre-cast seed. Fuse, East and Far explode, the
mage receives EXP, gold rises from 73 to 77 and the next Confirm opens the action menu.
Reproduce these cases from `remake/` with the locked SDK and
`& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --filter FullyQualifiedName~EnemyDemonBreathTests`.
[Engine cases](../../tests/Sf2.Remake.Engine.Tests/EnemyDemonBreathTests.cs) ·
[Locked SDK](../development-and-verification.md#locked-net-workflow) ·
[Presentation boundary](../godot/spell-presentation.md#item-innate-and-special-rows)

## Devil Griffin's learned FLAME 3

**Confirmed** in pinned SF2DISASM. Species 54 has enhanced spell power and learns FLAME 3
(spell 17, packed byte 145). Rank 3 costs 0 MP, has power 34, and hits one opponent at
range 1. Its FIRE element selects fire resistance. Its `TYPE_ATTACK` properties allow the
breath under silence. In `castspell.asm`, `spellEffect_FlameBreath` takes the common damage
path with a 1-in-16 critical roll.
[Enemy definition](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/enemies/enemydefs.asm) ·
[Spell rows](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm) ·
[Elements](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spellelements.asm) ·
[Damage branch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/castspell.asm)

**Confirmed** in two managed `enemy-spells` sessions. The authored reader supplies the yard
and its ordinary enemy orders. Content binds the three FLAME rows before session start.
After the player chooses Stay, the AI moves into range and chooses the learned rank 3.
Enhanced power raises 34 to 42. With the same controlled rolls, the unresisted hit deals
35 damage. With silence on the caster and major fire resistance on the target, it deals 18.
Both casts keep the caster at zero MP, deliver the breath and damage messages, and return
control for the player's next Confirm. The controlled yard covers the spell mechanism.
Its private Battle42 caller and native audiovisual playback remain **Unknown**.
[Engine cases](../../tests/Sf2.Remake.Engine.Tests/EnemyFlameThreeTests.cs) ·
[Learned breath presentation](../godot/spell-presentation.md#learned-enemy-flame-breath)

To reproduce from `remake/` with the [locked SDK](../development-and-verification.md#locked-net-workflow),
run `& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --filter FullyQualifiedName~EnemyFlameThreeTests`.

## Chaos Dragon's SNOW 2

**Confirmed** in SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`. Under
`disasm/data/stats/`, `enemies/enemydefs.asm` assigns SNOW level 2 to species 53.
`spells/spelldefs.asm` gives both admitted ranks zero MP cost, single-target range
1 and `TYPE_ATTACK`. Rank 1 has power 20 and rank 2 has power 28. The ICE entry for
key 18 in `spells/spellelements.asm` selects the target's ice resistance. Combining
`SNOW_BREATH` with VARIATION2 or VARIATION3 in `sf2enums.asm` gives animation
selectors 55 and 87 respectively.

**Confirmed** in the authored spell yard using Battle41's source-bound slot 147 and
its packed spell byte 82. The player chooses Stay. With silence held and zero MP,
the Dragon's ordinary AI chooses SNOW 2 at distance one. Against the same controlled
rolls, a neutral target loses 30 HP and a target with major ice resistance loses
15 HP. The cast retains zero MP, the player acknowledges the damage result and the
next Confirm opens the action menu. [Session and reproduction](../application/battle41-ancient-tower.md#standalone-battle41)

## Reaper's physical Muddle

**Confirmed** in pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`. Reaper occupies
enemy slot 128 in `disasm/data/battles/spritesets/spriteset41.asm`. Its row in
`disasm/data/stats/enemies/enemydefs.asm` selects `CRITICAL_MUDDLE|DOUBLE_1IN16|COUNTER_1IN16`.
Under `disasm/`, `data/stats/allies/classes/criticalhitdefs.asm` gives this setting a
one-in-four critical roll and zero damage bonus. In `code/gameflow/battle/battleactions/`,
`determinecriticalhit.asm` selects the ailment branch. In `attack.asm` a dodge skips
damage and ailment, and a kill returns after damage. On a surviving hit, the ailment
precedes curse recoil and the double/counter decision. In `inflictailment.asm`,
`inflictAilment_Muddle` emits timed message 346 and queues a reaction with the target's
status ORed with `0x08 | 0x30` (`sf2enums.asm`). The physical proc uses the critical
roll alone. [Battle41 source roster](../../../docs/research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md)

**Confirmed** in the remake's managed session. A source-bound Reaper profile hits a target
with maximum spell status resistance for 5 ordinary damage. The damage result and confusion
notice both show the prior status. Completing the notice writes `0x138` from either
`0x100` or `0x118`, preserving silence and refreshing the confused turn count. The victim
then targets its own side and rolls for Muddle recovery before the next manual input.
A second strike and a counter can each inflict confusion. Dodge, failed critical and lethal
impact skip the notice and write. Full and compact presentation use the target's name and
the existing localized `battle.scene.muddle` text. [Engine cases](../../tests/Sf2.Remake.Engine.Tests/PhysicalMuddleTests.cs)

From `remake/`, use the [locked SDK setup](../development-and-verification.md#locked-net-workflow)
and set `$artifacts` to an ignored build directory in the current worktree.

```powershell
& $env:DOTNET_BIN restore tests/Sf2.Remake.Engine.Tests --locked-mode --artifacts-path $artifacts
if ($LASTEXITCODE) { throw 'Locked restore failed' }
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-restore `
    --artifacts-path $artifacts --filter 'FullyQualifiedName~PhysicalMuddleTests'
```

## Physical SLOW

**Confirmed** from pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
In `disasm/data/stats/enemies/enemydefs.asm`, Arch Demon (55) and Zeon Guard (38)
share the SLOW critical and 1/16 counter. Their double chances are 1/32 and 1/16,
respectively. The SLOW row in `data/stats/allies/classes/criticalhitdefs.asm` gives a
1/4 chance and zero damage bonus. In `code/gameflow/battle/battleactions/`,
`determinecriticalhit.asm` selects the ailment and `attack.asm` skips it on dodge
or lethal damage. On a surviving hit, `inflictailment.asm:inflictAilment_Slow`
calls `castspell.asm:battlesceneScript_DisplaySlowMessages`. It displays agility
loss first, then defense loss, each equal to three eighths of its base operand
rounded down. The agility operand includes the extra-action bit. The helper
then ORs the original target status with `0x0C00` and queues its reaction.
The ordinary critical draw also decides reapplication. Zeon Guard's actual
Battle43 turn uses the line-attack handler. [Guard action](../../../docs/research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md)

**Confirmed** in an authored remake encounter using the two Content-bound profiles.
After Stay, the Arch Demon profile hits a target with maximum spell status resistance
for 5 damage. The target keeps its prior status and attributes through the agility
and defense notices. Acknowledging the defense notice refreshes both attributes and
preserves the unrelated silence bit, including on reapplication. The physical
damage estimate and turn-order calculation consume the refreshed values. Three
target turns take the SLOW field through `0x0800`, `0x0400` and expiry. The target
recovers its original agility and defense. Second strikes and counters use the same
rule. A counter against a target with packed base agility 228 reports a loss of 85.
Both scene layouts use the existing localized messages and acknowledgements.
[Engine cases](../../tests/Sf2.Remake.Engine.Tests/PhysicalSlowTests.cs)

From `remake/`, use the [locked SDK setup](../development-and-verification.md#locked-net-workflow)
and select a task-local artifacts directory.

```powershell
& $env:DOTNET_BIN restore tests/Sf2.Remake.Engine.Tests --locked-mode --artifacts-path $artifacts
if ($LASTEXITCODE) { throw 'Locked restore failed' }
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-restore `
    --artifacts-path $artifacts --filter 'FullyQualifiedName~PhysicalSlowTests'
```

## Finite early enemy spell decisions

[Journey difficulty](../application/enemy-difficulty.md#one-change-to-attack-selection) selects
the scoring script in routed source battles. Normal uses 1/2/3/4 and Hard uses 1/2/1/4.
Super and Ouch use 2 throughout the four valid columns. Allies use column 2, including
temporary automatic turns. Only spells mask the activation nibble. Physical overflow
falls back to script 3, the only script that consumes thinking draws for scoring.
All four cap each area score at 127 before signed comparison. Legacy Normal and Focused
retain the two-choice rules, including Focused's script 2 and cap only for automatic
`source-orders` enemies attacking opponents. Raw difficulty remains zero.

**Implemented bounded capability, Standard rigor:** activated source enemies can choose BLAZE1 and
HEAL1 through the same selected action rules, movement continuation, MP publication, effects,
death cleanup and next-turn flow used by players. Decisions do not publish damage, recovery or MP.
`IBattleDecisionRule` receives the session's existing action bindings; the common decision boundary
prepares and discards the chosen action before publishing any AI movement/RNG. Missing reached
accounting, unsupported payloads and unbound terminal outcomes reject atomically. Physical and
damage spells share terminal admission; healing uses actual faction, not a priest/ally assumption.
Only allies earn EXP/gold/kills; an enemy damage spell can increment an ally's defeats through the
existing death batch. Enemy healing has no award and retains both RNG streams during construction.
Enemy BLAZE1 requires radius0: a nonzero authored radius rejects as `enemy-spell-radius` before
automatic movement, scoring RNG, MP or effects publish. Player radius variants remain supported;
this finite enemy decision does not implement the source's multi-recipient score/RNG aggregation.

The dedicated commandset byte controls ordering: SENTRY8 attempts ATTACK1, HEAL1, SUPPORT, STAY
and never pursues on its final fallback. HEALER3 is commandset2: HEAL2, MOVE_ORDER4, SUPPORT,
ATTACK3, MOVE2, STAY, with the existing block-non-movable preparation and live follow/dead-follow
promotion. HEAL2 here is an AI command whose parameter is unused; the early cleric still casts
HEAL1 (MP3, range0-1, power15). Existing6/7/9/14 movement/order paths remain in place. Ordinary
inactive standby still runs before these commands. No actor name, battle ID or reference round
selects an algorithm.

HEAL1 scans living, placed teammates with `3*HP <= 2*maxHP` and more than2 missing HP, then tries
stable descending source mover/critical-commandset priority and legal unoccupied casting stations.
The finite priority order includes healer12, mage11, archer8, hovering7, flying6, stealth4,
centaur3, regular2; critical/leader commandsets13/14 receive13. No thinking/main draw is needed.
An unreachable higher-priority target is skipped. Self-healing uses the caster's current station.
No need, insufficient MP or no legal station falls through to the remaining commands.

ATTACK scores reachable spell targets before physical targets, in reverse source processing order.
Normal PRIORITYMOD_2 uses script3's separate thinking RNG; the cleric's PRIORITYMOD_3 selects
script4's deterministic lethality/inclusive one-fifth-HP score. Stable source tie handling reuses
the physical owner: physical class preference follows the attacker's mover, while CAST_SPELL
forces the Mage table regardless of mover (`determinebattleaction.asm` @loc_34/35).
With a reachable BLAZE1 candidate, category selection
always draws main range6:2/4 choose spell when physical is also viable; otherwise physical wins.
A spell-only candidate still consumes that category draw. Insufficient MP or no reachable spell
candidate uses physical without the category draw. Actual critical/variance draws occur only in
the shared prepared damage action. The supported cleric prowess is critical1/32 with half bonus,
double1/32 and defender counter1/16, independent of the attacker's prowess.

**Confirmed static provenance:** pinned `SF2DISASM` commit
`c834c652b6862bc5679fd7f69a38a7093206efc6`, relative to `disasm/`:
`data/battles/global/aicommandsets.asm`, `aipriority.asm`, `data/stats/enemies/enemydefs.asm`
(GALAM_MAGE67/DARK_CLERIC76), `code/gameflow/battle/ai/startaicontrol.asm`,
`command/heal.asm`, its `heal/{calculatehealtargetpriority,determinehealingspelllevel,doescombatantrequirehealing}.asm`,
`command/attack/{prioritizetargets,determinebattleaction,targetprioritizationhelperfunctions}.asm`,
and `code/common/tech/randomnumbergenerator.asm`. Read these exact objects with
`git -C $pinnedSf2Disasm show c834c652b6862bc5679fd7f69a38a7093206efc6:disasm/<relative-path>`.
The accepted [Battle05](../../../docs/research/chapters/grans-opening/battle05-initialization-and-first-control.md)
and [Battle06](../../../docs/research/chapters/grans-opening/battle06-opening-and-first-control.md)
owners distinguish static availability from natural first casts. Those natural routes/timing remain
**Unknown**. This engine capability does not import Battle05/06, implement higher-rank enemy spells,
item AI or all AI. DISPEL/SUPPORT and silence use the finite owner above.

[Enemy decision tests](../../tests/Sf2.Remake.Engine.Tests/EnemySpellDecisionTests.cs),
[session tests](../../tests/Sf2.Remake.Engine.Tests/EnemySpellSessionTests.cs) and
[private binding test](../../tests/Sf2.Remake.Engine.Tests/EnemySpellAdmissionTests.cs) own changed
positions/order/MP/need/blocked stations, priorities/RNG, shared effects, failure atomicity and
next control. The [native recipe](../development-and-verification.md#enemy-spell-observation)
uses a small [authored package](../../content/authored/enemy-spells.json). Recovery projection now
switches caster/recipient on their real faction side; supplied private visuals select their matching
ally/class or enemy/actor dictionary. Authored gestures and private resource admission remain separate.

## Finite player attack spells

**Implemented bounded capability:** learned elemental spells and DESOUL use the existing
`IBattleActionRule` query/admission/preparation seam. `HealingSpellDefinition` and `IHealingRule`
continue to own healing only. Separate immutable `AttackSpellDefinition` operands and
`Sf2AttackSpellAction` own offensive spell legality, target resolution and construction;
`SessionAction.AttackSpell` preserves that distinction through selection. No new scheduler,
dispatcher, effect language or mutable state authority is introduced. Existing transaction and
later-failure prefix rules remain in force.

BLAZE1 costs2, range1-2, radius0, power6; BLAZE2 costs6, range1-2, radius1, power10;
BLAST1 costs2, range1, radius0, power6. Power is an input to damage, not final damage.
A living player ally must know the selected rank and afford the cost. The living, placed,
initialized, non-neutral opponent center must satisfy the range from the provisional destination.
Radius uses Manhattan distance around that center, independently of caster range; recipients are
sorted by deployment processing order (the private reader maps original combatant slots to that
order). Dead, absent, allied and neutral occupants do not receive the attack. Unsupported caster
statuses/AI and reached unknown accounting reject explicitly. Queries consume neither RNG stream;
confirmation rechecks the same admission and constructs without publishing speculative changes.

[DESOUL 1/2](hostile-spells-design.md#desoul-12-implementation-and-evidence) uses the source
STATUS draw and a typed zero-HP death reaction. It shares ordered targets, MP, drops, kill
EXP and outcomes. The elemental path below owns critical, variance, damage EXP and hit motion.

The [spell-resolution contract](../../../docs/design/contracts/battle/spell-resolution.md) owns
resistance, truncated quarter adjustment, 1/32 critical, two downward variance draws, proportional
and lethal EXP contributions capped at49, battle halving and the shared two-draw award. A promoted
physical definition supplies the existing5/4 power/effective-level operand; this does not implement
promotion services. Damage ignores physical defense/land/dodge/double/counter. Each target retains
its unrelated supported status. Per-target ordinary item-drop construction remains before the next
target and award. Prepared state carries movement/RNG/gold/custody; MP/HP/EXP are still unapplied.

The existing scene publishes one MP payment after one cast announcement, then ordered damaging
reactions/results/deaths, one award, later growth/learning, field removal and next control. Stale
commands/waits cannot repeat payment or damage. Later credit/growth failures retain the paid and
applied prefix and retry only the pending phase. Modern fire/wind drawing and bilingual shared
cards/messages provide functional delivery, including private admitted casts; no original magic
animation, hardware timing or effect-asset acquisition is claimed.

**Confirmed static provenance:** pinned `SF2DISASM` commit
`c834c652b6862bc5679fd7f69a38a7093206efc6`, relative to `disasm/`:
`data/stats/spells/spelldefs.asm` (three selected records), `spellelements.asm` (BLAZE FIRE,
BLAST WIND), `sf2enums.asm` (FIRE bits6-7, WIND bits0-1),
`code/gameflow/battle/battleactions/castspell.asm` (`spellEffect_Blaze`, `spellEffect_Blast`),
`calculatespelldamage.asm` (`battlesceneScript_CalculateSpellDamage`, `AdjustSpellPower`), and
`code/gameflow/battle/battlefield/buildactionrangegrids.asm` (`BuildSpellRangeGrid`). `data/stats/allies/stats/allystats04.asm`
learns BLAZE1 at1/BLAZE2 at5; `allystats01.asm` learns BLAST1 at10. These are source rules,
not a pre-voyage level ceiling or proof of natural opportunities. The contract distinguishes its
BLAZE H3 evidence from adjacent static-supported BLAST behavior; full natural reach/timing stays
**Unknown** and does not start a runtime-acquisition queue.

[AttackSpellTests](../../tests/Sf2.Remake.Engine.Tests/AttackSpellTests.cs),
[session tests](../../tests/Sf2.Remake.Engine.Tests/AttackSpellSessionTests.cs) and
[admission/composition tests](../../tests/Sf2.Remake.Engine.Tests/AttackSpellAdmissionTests.cs)
exercise the actual engine, including changed resistance/seeds/levels/stations, failure atomicity,
multi-target death/growth and a supported connected outcome/growth/drop/return/re-entry composition.
`BattleDefinition.WithOutcome`/`WithDeployments` preserve all capability fields during those existing
Content replacements; actor growth/equipment replacements preserve resistance. The
[verification recipe](../development-and-verification.md#player-attack-spell-observation) owns actual
native inputs and resource limits. The [early enemy decision slice](#finite-early-enemy-spell-decisions)
adds BLAZE1/HEAL1 and records its own enemy selection boundary.

### Odd Eye

The bound enemy spell ODDEYE 1 costs zero MP, targets a center one to three tiles away and
affects opponents within Manhattan radius one. Its TYPE_ATTACK property allows casting while
silenced. The Bolt effect uses a 1/8 critical roll per recipient. The ordinary attack-spell
action applies enhanced power and lightning resistance, orders recipients and delivers each
result. In a controlled encounter the two allies took 25 and 12 damage. The beam selector
is 31. Native message 320 and beam playback remain open.
[Bound spell and session](../application/battle40-odd-eye.md#odd-eyes-beam)

### High-rank elemental Magic

[Issue #2162](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2162) uses Standard rigor
for the private learned player boundary across Content, Domain, the ordinary Magic loop and cold
Continue. BLAZE 4, FREEZE 3–4 and BOLT 3–4 use the established attack action from the live learned
book. Existing lower ranks, ninja spells and item-origin casts use their existing operands.
Enemy high-rank tactics and retail effect playback are separate capabilities.
[Presentation coverage](../godot/spell-presentation.md#attack-magic)

| Spell rank | MP | Center distance | Manhattan radius | Base power | Element |
| --- | ---: | --- | ---: | ---: | --- |
| BLAZE 4 | 10 | 1–2 | 0 | 40 | Fire |
| FREEZE 3 | 12 | 1–3 | 1 | 18 | Ice |
| FREEZE 4 | 12 | 1–3 | 0 | 50 | Ice |
| BOLT 3 | 20 | 1–3 | 2 | 25 | Lightning |
| BOLT 4 | 20 | 1–3 | 0 | 60 | Lightning |

**Confirmed static.** The pinned source spell table and element table supply exact private tuples
and silence properties for all four ranks of these families. The existing resistance and promoted
power terms apply before variance. BOLT 3 and 4 share the lightning 1/8 critical roll with BOLT 1
and 2. The newer ranks add no effect state.
[Spell records](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm) ·
[Element mapping](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spellelements.asm) ·
[Resolution](../../../docs/design/contracts/battle/spell-resolution.md)

The audit found two independent admission constraints. The private binder checks the pinned
source tuple and publishes an immutable attack definition. The Domain validator expresses
the supported shape by family, rank and element, including the existing enemy gate.
The actor's learned book owns availability. Menu and range drawing read the encounter's
definition while the action rechecks its target and resolves actual recipients. The shared
continuation applies payment, damage, death and rewards in order. Save rebuilds the encounter
definition and restores the packed book, expanded ranks and live vitals. Keeping these
responsibilities avoids a separate spell registry, effect executor or save field.
[Private binder](../../src/Sf2.Remake.Content/Scenarios/PrivateAttackSpellBindings.cs) ·
[Domain validator](../../src/Sf2.Remake.Domain/Gameplay/Sf2/AttackSpellDefinition.cs) ·
[Continuation](../../src/Sf2.Remake.Application/Runtime/Battles/BattleSceneContinuation.cs) ·
[Restore](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleRestore.cs)

[High-rank Battle26 observation and reproduction](../development-and-verification.md#high-rank-elemental-magic-observation)
owns the actual controlled casts and their limits.

## Offensive battle consumables

The Item menu binds Shining Ball and Blizzard from the held slot, with one adjacent opposing
target. The shared damage rule supplies element resistance, critical and downward variance,
damage EXP, kill credit, gold and ordered drop evaluation. Promotion affects EXP eligibility.
The held effect uses its base power and skips MP, learned rank and silence cast checks.
A lethal effect checks drop capacity before compacting the chosen slot. Consumption performs
the existing stat refresh and the item scene returns through ordinary reaction, EXP and turn
completion. Held copies remain ordinary custody in Field and Caravan.
[Original rules and ordinary remake observations](offensive-items-design.md#ordinary-remake-observations)

## Power and Protect Ring Use

Battle Item → Use prepares ATTACK1 for Power Ring and BOOST1 for Protect Ring from
an eligible holder's actual slot. Both bypass MP and Silence. ATTACK uses its independent
`0xC000` stored and last-applied counter operands. BOOST shares the friendly support action.
After the targets are constructed, an intact item takes one wear draw. A damaged copy
still applies its effect, then leaves that exact slot without entering Deals. Worn damaged
rings retain their passives until removed. Shop Repair clears the broken bit in place.
[Rules and ordinary observations](equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction)

## Opening field inventory and use

The [Standard field-preparation agreement](../application/opening-session-lifecycle.md#implemented-field-preparation)
owns the finite #1422 outcome, original static policy and scope. `BattleInventory` shares immutable
four-word Add/Remove semantics; `BattleEquipment` shares class/slot choices, loadout changes and
derived attack. Battle callers retain their existing position, turn and profile admission. Application
field transactions consume carried members directly and publish only through `GameSession`.

Field Give supports self/change-hands and explicit full-pack exchange, including source return-slot
adjustment after compaction and same-slot unequip. Give/Drop recompute through the live equipment
accessor; retained progress and source words agree. Rare Drop uses the existing saturating Deals
counter and preserves receipt flags. Unknown custody stays unknown and rejects a rare discard.

`FieldRecovery` consumes separately admitted effects. HEAL/Medical Herb/Healing Seed have original
NoEffect without cost or gameplay RNG. Antidote consumes even on no effect; DETOX1 pays its admitted
MP cost with a zero clamp, even on no effect or low MP. Joined defeated/full-HP members can receive
poison cure; it neither revives nor increases HP. Unrelated status bits, EXP and seeds survive.
These are field caller rules, not battle target/EXP rules. Original runtime timing/reach remains
Unknown. Rings/curses, stat boosters and later effects have no field consumer in this slice.

## Authored Jaro victory recruitment

**High rigor:** [Issue #1371](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1371)
joins retained party resources, activation, membership caches and resumable outcomes. The bounded
outcome is an ordinary authored win, visible recruitment, reserve membership and usable field return.
The source-backed priority is ordered state preservation, including failure/retry prefixes; private
Battle32/Moun, original media/timing, physical alias reconstruction and wider party services are
non-goals. This is a child of the [six-family closure scope](special-mechanics-design.md#current-closure-scope).

**Confirmed static:** the accepted [Battle32 outcome owner](../../../docs/research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md#physical-population-aliases-and-logical-jaro-state)
and its [victory tail](../../../docs/research/chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md#victory-seed-after-loading-and-completion-tail)
use SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`. Direct joins are
`data/battles/entries/battle32/cs_afterbattle.asm` commands38/39/45,
`code/common/scripting/map/mapscriptengine_2.asm:csc08_joinForce`,
`mapscriptengine_1.asm:csc54_joinForceAi`, `code/common/stats/battleparty.asm:JoinForce/LeaveBattleParty`,
and `code/gameflow/battle/cutscenes/afterbattlecutscenesend.asm:EndAfterBattleCutscene`.
The zero AI operand clears only bit2 and never calls JoinForce. JoinForce sets joined, rebuilds lists,
then conditionally activates below12; it leaves preheld over-capacity membership intact. Leave clears
active55 and writes only combatant X=-1, without rebuilding lists or changing joined23/resources.
The common JoinForce0 rebuild precedes clear432/set532. Static order does not prove natural timing.

**Implemented authored boundary:** `jaro-victory.json` uses the existing ordinary outcome selection,
healing and saved return anchor. `JoinPartyMember` preserves an already retained actor, including a
dead actor, inventory and progress. Typed `ClearOutcomePartyAi` changes only activation bit2;
`LeaveOutcomeBattleParty` clears only active membership. Neither rebuilds lists. The unchanged
outcome tail joins0 and rebuilds before completing the battle. Held532 skips the entire recruitment
suffix, with no membership repair. Already joined does not suppress first-completion ceremony.

The party returned by `BattleOutcome` already discards battle coordinates. Reserve membership and
absence from the returned authored map are the observable removal here. There is no raw X/Y state,
transient X-only emulation, permanent Jaro follower or promised next active turn. Original physical
following and full Battle32/Moun composition remain unbound.

Acceptance uses actual `JaroVictoryTests` and `JaroVictoryProgramTests`: converted/unconverted,
joined/unjoined, dead/live, capacity below/at/above12, other activation bits, resource preservation,
stale/wrong input, incomplete waits and failures/retries after join, AI clear and leave. The
[session owner](../application/session-and-programs.md#jaro-victory-program-continuation),
[content admission](../content/profiles-and-trust.md#authored-jaro-victory-admission) and
[verification recipe](../development-and-verification.md#jaro-victory-authored-observation) own
interfaces and execution. Preserve prior failures, #1047 Unknowns and the #638 pause. Rollback is
this finite admission/package if acceptance fails; do not change shared source rules or weaken evidence.

## Authored poison after-turn

**High rigor:** the finite poison slice joins action publication, timed notices, death accounting,
outcome and queue ownership. Its acceptance boundary is standalone authored status0/POISON2 with
fixed2-HP damage, the finite sleep/silence composition above, exactly-once ordered completion and preserved failure
prefixes. It reuses the existing action, field-death and outcome owners; no general status scheduler.

**Confirmed, static:** pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`disasm/code/gameflow/battle/battleloop/processafterturneffects.asm` (`0x24242..0x2448A`)
skips an initially dead actor, emits307, calls `DecreaseCurrentHp` with `POISON_DAMAGE=2`, emits308
on zero HP, records the dead actor and calls `UpdateCombatantStats`. `sf2enums.asm` defines
`STATUSEFFECT_POISON=2` and damage2. Common `stats/combatantstats_2.asm` clamps HP at zero.
Poison alone has no derived-stat modifier, so ordinary ATT-only equipment and admitted growth retain
current HP and recompute their existing values without a new status refresh implementation.

`battleloop_1.asm @IsBattleEnd` runs the defeated hook/action death/count pass first; an action outcome
skips after-turn. It then runs after-turn, death/count and queue advance, with no second defeated hook.
`battleloop/processkilledcombatants.asm` increments the dead ally's defeats or the retained
`BATTLESCENE_FIRST_ALLY` kills for a dead enemy, then clears position/status and refreshes stats.
`battleactions/battleactionsengine_1.asm` initializes that context when a scene is built; no-scene STAY
retains it. `IncreaseKills` returns for a negative source index (explicit FF sentinel). Poison neither
invents an attacker nor grants EXP/gold/drop rewards. `countremainingcombatants.asm` counts placed
living units and forces zero allies for zero-HP leader; defeat precedes victory.

`PoisonTurnRules` supplies fixed clamping and eligibility. In an opted-in encounter, pure poison allows movement, physical,
admitted healing/items, Give, free Equip/Drop and growth. Sleep and silence may combine with poison
through the finite lifecycle above; other mixed statuses, poison infliction, DETOX/cure,
regeneration and buffs remain outside this poison profile. Content uses
an explicit standalone opt-in and initial retained credit; [admission](../content/profiles-and-trust.md#authored-poison-admission)
and [execution](../application/session-and-programs.md#poison-after-turn-continuation) own those boundaries.
Private initialized low status bits do not enable this capability: the physical, source-AI and
reached-growth boundaries keep their existing Unsupported failures. `PoisonTurnTests` reproduces
that path through the actual `NewBattle` initializer using project-authored counterexamples.

**Unknown:** natural original reach, hardware/message timing and general mixed-status lifecycle.
The static rules and authored engine tests do not close these gaps or #1047's retained Unknowns.
Reproduce the bounded engine behavior with `PoisonTurnTests` and `PoisonSessionTests`; the
[native recipe](../development-and-verification.md#poison-authored-observation) owns actual delivery.

## Authored battle discard

**Standard rigor agreement:** standalone authored Drop is a bounded extension of existing packed
loadout, live equipment, custody and typed delivery owners. Select an exact held slot, refuse
protected items or confirm/cancel, then publish removal/compaction and any rare Deals addition once.
Result reveal/ack returns the same actor to the same ActionChoice and movement preview. Drop commits
no movement, action cost, STAY, after-turn, outcome/defeated hook, reward or RNG. Acceptance is varied
actual rule/session behavior, adapter builds, one ordinary-input native witness and exact-head CI.
No generic inventory framework, second authority or field/service/persistence expansion is admitted.

**Confirmed (static):** pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`, relative to
`disasm/`, `code/gameflow/battle/battlefunctions/battlefunctions_2.asm`
`@ItemMenuChoice_Drop` through `byte_25066`: slot cancel returns to the item submenu; equipped-curse
refusal precedes unsellable refusal. The selected packed word and selected slot are distinct operands.
Confirmation-no returns `@StartBattleMenu`. Yes calls `RemoveItemBySlot`, tests the saved item's RARE
bit, conditionally calls `AddItemToDeals`, displays the result and returns `@StartBattleMenu`.
`code/common/stats/itemstats.asm` `RemoveItemBySlot/RemoveAndArrangeItems` shifts later words,
appends Nothing and invokes `UpdateCombatantStats`. The battle caller does not use `DropItemBySlot`
to supply its guards. `code/common/stats/dealsinventory.asm` `AddItemToDeals/GetDealsItemInfo` masks
identity and increments the selected independent nibble up to15; reaching15 still permits removal.
`data/stats/items/itemdefs.asm` identifies0 as CONSUMABLE,61 as WEAPON|RARE and113 as RARE|UNSELLABLE.
Reproduce with `git -C <pinned-upstream> show c834c652:disasm/<named-file>` and the named symbols.
The [battle caller](../../../docs/design/contracts/battle/battle-functions-control-flow.md),
[Deals contract](../../../docs/design/contracts/party/caravan-and-deals-state.md) and
[economy synthesis](../../../docs/design/synthesis/themes/progression-and-economy.md)
remain the consumed contract routes; these are static claims, not natural-route/timing observations.

`BattleDiscard` validates the live actor, supported words, exact slot/word and selected metadata.
Unsellable113 is carryable but refuses removal. Rare61 needs observed custody; null stays Unknown,
never known-empty. `BattleItemCustody.AddDeal` preserves other entries and enemy onceFlags. Shared
`BattleEquipment.RemoveItem` compacts exact words and refreshes ATT from the actor's current base
plus remaining equipped contribution once. Spells, immutable definitions, resources, positions,
queue and seeds remain unchanged; range, subsequent equip/use and growth read the current loadout.
An overlapping enemy-drop catalog must agree about rarity. Four held slots bound selection to O(4);
publication copies the existing actor list O(N), with no new acquisition or unbounded work.

The [admission owner](../content/profiles-and-trust.md#authored-battle-discard-admission),
[session owner](../application/session-and-programs.md#battle-discard-selection-and-completion) and
[native recipe](../development-and-verification.md#battle-discard-authored-observation) own execution.
Modern feedback and menu cancellation are authored interactions. Names/arena/weapon bonus/range
operands are example content. Curses, rings, broken/status effects, wider item use, field/Caravan/shop
services and wider private imports remain Unsupported in this authored boundary. The product binding
and persistence extension below is separate. **Unknown:** natural original
reach and original presentation/timing; the twelve #1047 Unknowns and #638 pause remain unchanged.

## Connected battle discard agreement

**Standard bounded implementation; existing High inventory/save consistency:** product New Game and
Continue explicitly enable the existing `BattleDiscard` transaction through connected Battles01–07.
`OpeningLoadoutBindings` binds live equipment, Give, then Discard; `PrivateFieldPreparation.Discard`
shares only the admitted field catalog's identity/name/RARE/UNSELLABLE metadata. Battle selection,
refusal, confirmation, removal and result remain the battle caller's rules above. The standalone
reader guard and controlled callers without this product binding remain unchanged.

The finite catalog is exact ordinary ATT-only weapons, exact CONSUMABLE records and Mithril123.
Confirmed static provenance remains the pinned S2 battle caller above, independently inspected for
this binding; `data/stats/items/itemdefs.asm` declares Mithril123 RARE without UNSELLABLE. The battle
caller checks equipped curse before unsellable, then removes before the rare Deals addition. Field
`DropItemBySlot` is not evidence that battle Drop has the same caller policy. No cursed/ring/broken
word or other unsupported equipment becomes admitted: those states explicitly reject before mutation.
Protected Sky Orb113 remains tested in the authored subset and is not added to the product carry
catalog. This does not implement a curse lifecycle or claim a reachable cursed product item.

Acceptance covers ordinary/equipped/rare removal, cancellation, live-slot and repeated-input refusal,
one committed receipt, same ActionChoice/preview and no turn/RNG suffix. Outer movement Cancel must
retain committed words, equipment and Deals. Known rare custody gets one saturating entry, preserving
all once-flags; missing custody refuses. `ConnectedBattleDiscardTests`, existing `BattleDiscardTests`/
`BattleDiscardSessionTests` and `BattleDiscardPersistenceTests` reproduce these actual engine rules.
Equipped and rare variants survive settled-Movement v2 record/codec restore, an actual attack/victory,
field custody and field save/restore. Codec round-trip is in memory, not physical slot-store I/O.

The [explicit admission](../content/profiles-and-trust.md#connected-battle-discard-admission),
[session continuation](../application/session-and-programs.md#battle-discard-selection-and-completion),
[capability](../capability-status.md#connected-battle-discard-and-deals) and
[native input recipe](../development-and-verification.md#connected-battle-discard-observation) own
the connected boundary. Reuse one read-only world and the existing localized Godot consumer. Four
slots bound transaction work to O(4), with existing O(N) state copies; no acquisition, new authority,
schema, save revision, comparator or seven-battle replay. Later campaigns, Battle Search, Deals
purchase, new item effects, full curse behavior, original natural reach/timing and human aesthetic
acceptance remain outside this slice. Existing #1047 Unknowns and #638 pause are unchanged.

## Early classes and ranged physical attacks

**Implemented capability, bounded:** SDMN/KNTE/WARR/PRST/MAGE/ACHR/THIF physical definitions
map to source class bits 0/1/2/4/3/5/10. Archer and Mage retain distinct mover identities even
though their supported terrain costs equal Regular. Enemy physical target class preferences select the
source Regular/Flying/Archer/Mage table by the attacker's mover; a Mage physical definition does
not implement BLAZE or spell AI. THIF's fixed prowess uses critical 1/16 plus quarter damage,
double 1/16 and counter 1/32. Other admitted profiles keep double/counter 1/32.

Player query, confirmation, physical construction and counter validation use the live equipped
minimum/maximum range. Enemy physical candidates query that same selected rule's range and target
set, scan the existing row-major diamond, retain the origin when already in range and otherwise
choose the first cheapest unoccupied reachable station. The scan includes every distance between
the two bounds; bow 2-2 cannot attack from distance1. Existing movement costs, occupancy, commandset
6/7/9/14 ordering and fallback remain authoritative. Range-only AI queries do not require reward
consumers until a reachable attack exists. Source MOVE's existing unsupported cost-domain boundary
remains explicit; this slice does not replace that source branch or its failure contract.

ATT-only ordinary enemy gear is immutable loadout metadata, not a player equipment menu. Fresh
initialization adds a truncated quarter to source base ATT once, twice on Super, before
applying equipment once. Reject byte overflow before applying the equipment cap of 200.
Without an equipment definition the adjusted byte can exceed 200. Player equip/unequip stays free and refreshes the live base once;
carried slot words, gold, growth and both RNG channels retain their existing transaction boundaries.
`BattleEquipmentDefinition.InertItems` binds additional bare carried identities. Initialization and
ordinary AI share that item admission; it grants no ATT/range contribution, equip choice or Use action.
The private content binding selects only the already admitted Power Ring (19), after placement
`AddItem` clears its equipped bit. Equipped/broken ring words and unbound identities still reject.
Unknown usable items, broken/cursed gear and unsupported effects still reject; the
[finite enemy BLAZE1/HEAL1 extension](#finite-early-enemy-spell-decisions) owns the admitted spell decisions.

**Confirmed static:** pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`, paths
relative to `disasm/`: `data/stats/allies/classes/classdefs.asm` rows0-5/10;
`data/stats/allies/allystartdefs.asm` Kazin/Slade; `data/stats/items/itemdefs.asm` records45/72/73/85/103;
`data/battles/global/landeffectsettingsandmovecosts.asm` mover1/2/8/11;
`data/battles/global/aipriority.asm`; `code/gameflow/battle/battlefield/determineattackposition.asm`
`DetermineAttackPosition` (`0xC71A..0xC7F2`), AI `command/attack.asm`,
`battleloop/initializecombatants.asm:InitializeEnemyStats`, and
`code/common/stats/updatecombatantstats.asm:UpdateCombatantStats`. The latter initialize current
stats before applying equipped contributions. [Battle05 research](../../../docs/research/chapters/grans-opening/battle05-initialization-and-first-control.md)
owns actual enemy/start composition; these definitions do not establish natural reach or timing.

[early-ranged.json](../../content/authored/early-ranged.json), `EarlyRangedPhysicalTests` and
`EarlyClassAdmissionTests` exercise actual actions, live equipment, changed valid levels/content,
source commandsets, illegal/atomic refusal and controlled pinned early definitions. See
[admission](../content/profiles-and-trust.md#early-physical-definition-admission) and
[native reproduction](../development-and-verification.md#early-ranged-physical-observation).
Full Battle03-07 story, Kazin/Slade recruitment, new private scene assets and original presentation
are separate admissions/Unknowns, not consequences of these capabilities.

## Authored battle weapon equipment

`BattleEquipment` operates on existing `SourceLoadout` slot words. An explicitly opted-in actor has
one immutable starting base ATT; `BattleActorProgress.BaseAttack` takes over after growth. The live
first equipped admitted weapon contributes ATT, clamped to 200. Unarmed contributes zero and uses
range 1. `BattleGrowthRules`, actor reconstruction, physical query/target/resolution and
`BattleActionResolution` validation consume this live contribution/range. Counter range belongs to
the actual counterattacker. Profiles without mutable equipment retain their frozen definition/growth
behavior. Neither repeated confirmation nor growth stacks the old bonus.

Eligibility uses weapon type and the source class bit (`1 << classId`). Offers preserve carried slot
order and duplicate identities. One to three eligible weapon slots include Unarmed sentinel 4.
Four eligible weapons fill the source menu's Unarmed cell. An actor with only an eligible ring can
open Equip to choose its ring.
Selecting a slot clears only admitted weapon equipped bits and sets the chosen slot's bit128. No
inventory removal, compaction, item transfer, other flags, resource payment, movement commit or turn
consumption occurs. Broken weapons, unsupported worn effects, multiple equipped weapons,
wrong-class initial equipment, unsupported classes/status/control and inconsistent live ATT
reject explicitly. The [static ring agreement](ring-equipment-design.md#remake-loadout-actions-and-stats)
owns the independent ring choice, post-status stats and compatible Continue.

When Main Back ends action selection, movement reach is still weighted from the committed turn
origin. A preview in range resumes Movement at that cell. If changed equipment reduced MOV below
the preview's cost, the existing movement continuation delivers the validated path in reverse.
The gear change survives, and the player reselects with the current budget. While the action
menu is open, the already confirmed stop follows the ring agreement above.
[Battle menu return contract](../godot/battle-ui-composition.md#main-back-and-movement-reselection)

**Confirmed static provenance:** SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`, relative to
`disasm/`: `code/common/stats/itemstats.asm:GetEquippableWeapons/GetEquippableItemsByType`,
`IsItemEquippable/IsWeaponOrRingEquippable`, `GetEquippedWeapon`, `EquipItemBySlot` and
`UnequipItemBySlotIfNotCursed`; `code/gameflow/battle/battlefunctions/battlefunctions_2.asm`
`@CheckItemMenuChoice_Equip`, `sub_24C4E`, `CreatePulsatingAttackRangeGrid`, `EquipNewItemInBattle`
and `loc_24C44`. The source pre-fills the fourth menu cell with Unarmed/slot4, then overwrites entries
sequentially. It restores old preview equipment before the final equip helper, and returns to
`@StartBattleMenu`. The source's cursed refusal exists but is outside this admitted subset.

The [item-definition contract](../../../docs/design/contracts/party/item-definition-data.md),
[level refresh](../../../docs/design/contracts/party/level-up.md#confirmed-current-and-derived-stat-refresh)
and [equipment synthesis](../../../docs/design/synthesis/themes/progression-and-economy.md#carried-gear-becomes-an-equipped-contribution)
own original metadata/refresh evidence. Pure immutable candidate calculation is the remake's preview
implementation, not an observation of original UI timing. `BattleEquipmentTests` and
`BattleEquipmentSessionTests` reproduce engine behavior with varied base stats, masks, names, ranges,
slots, nonzero growth, invalid state and current counter equipment. The original natural route and
full equipment/status fidelity remain **Unknown**.

Connected Battles01–07 now opt into this same rule through their product content binding. The
source class masks and ATT-only ordinary weapon metadata remain Content's trust responsibility;
field-only controlled bindings and enemies do not acquire mutable equipment. The
[connected agreement](../capability-status.md#connected-battle-equipment-agreement) owns supported
entry, v2 record restore/field return and residual exclusions. This adds no Domain algorithm.

## Authored AURA group healing

`HealingSpellDefinition.Targets` distinguishes Single, AuraRadius and AuraAllAllies. Ordinary
HEAL/Herb keep their existing scalar behavior. AURA is a finite family; authored IDs are references,
not legality predicates. Source order comes from existing `Initialization.SourceCombatants`,
independently of Prism, processing order or actor names.

| Level | MP | Center range | Radius | Power |
| --- | --- | --- | --- | --- |
| 1 | 7 | 0–3 | 1 | 15 |
| 2 | 11 | 0–3 | 2 | 15 |
| 3 | 15 | 0–3 | 2 | 30 |
| 4 | 20 | 0 | dedicated all-ally scan | full missing HP per target |

AURA1–3 select a living placed non-neutral teammate center using the provisional caster position.
Inclusive Manhattan radius selects living placed non-neutral allies, sorted by source index.
AURA4's range-zero center is self, still selected through the non-neutral grid. Its later slot 0–29
scan includes every living placed ally, including neutral/distant allies. Dead/unplaced actors never
recover. Source grid writes in increasing index order; production admission already forbids living
cell overlap and out-of-map placement, so invalid-memory overwrite behavior is not emulated.

Recovery is min(power, missing HP); AURA4's power 255 sentinel resolves each target's missing HP.
An AURA encounter admits maximum HP 1–32767: bsc0B interprets its delta as signed, and IncreaseAndClampWord
also checks the sign of currentHP+delta. Higher domains are Unsupported rather than emulated.
The ally priest contributes max(10, floor(25*recovery/maxHP)) per target to one accumulator capped at 25.
Full HP still contributes 10. The progression owner emits ordered `healing-exp-contribution` facts
(target, accumulator before/after), then one range 16 plus/minus pair and one award, without teammate
halving. Credit/growth retain their later boundaries.

**Confirmed static provenance:** SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`data/stats/spells/spelldefs.asm` AURA rows and these paths under `code/gameflow/battle/`:

- `battlefunctions/battlefunctions_2.asm:ProcessBattleEntityControlPlayerInput` spell MP/range/choice branch;
  `battlefield/buildactionrangegrids.asm:BuildSpellRangeGrid/ApplyRelativeCoordinatesListToGrid`;
  `battlefield/buildtargetsarray.asm:BuildTargetsArray`;
  `battlefield/populatetargetslist.asm:PopulateTargetsList/PopulateTargetsListWithAllAllies`.
- `battleactions/sorttargets.asm:battlesceneScript_SortTargets`;
  `battleactions/battleactionsengine_1.asm:WriteBattlesceneScript`;
  `battleactions/createbattlesceneanimation.asm:battlesceneScript_PerformAnimation`;
  `battleactions/castspell.asm:spellEffect_Heal`.
- `battleactions/earnexp.asm:battlesceneScript_CalculateHealingExp/battlesceneScript_AddExpAndApplyHealingCap`;
  `battleactions/giveexpandgold.asm:battlesceneScript_GiveExpAndGold`;
  `battlescenes/battlesceneengine_0.asm:bsc0B_executeAllyReaction/bsc0F_giveExp`.

The signed addition owner is `code/common/stats/combatantstats_3.asm:IncreaseAndClampWord`.
Reproduce inspection with `git -C <registered-upstream-checkout> show c834c652b6862bc5679fd7f69a38a7093206efc6:disasm/<path>`.
The accepted [AURA contract](../../../docs/design/contracts/battle/spell-resolution.md#confirmed-aura-target-and-accumulation-subset)
retains bounded H3 geometry/accumulation evidence. These joins establish structure, not natural
original casting or presentation timing; engine tests are not original-game evidence.

### Private learned AURA ranks

Standard rigor applies to #2233's bounded AURA2–4 connection. Content binds all four pinned
source definitions to the existing recovery, progression and scene continuation. Karna learns
the ranks at effective levels 33, 41, 55 and 60 for PRST/VICR. VICR applies integer 5/4 power
before the missing-HP cap for ranks1–3; rank4 retains its full-recovery sentinel. Real faction,
control, neutral bits, provisional geometry, source-slot ordering and dead/unplaced exclusions
retain their existing rules. Enemy ranks above 1 remain unsupported.

**Confirmed in the remake.** The private packed-book test admits all four source ranks.
Vicar behavior cases cover rank2/3 scaling and rank4 recovery above 255 HP. Existing radius,
cancellation, insufficient-MP and session tests cover the unchanged rules. The ordinary-input
engine_private_aura_observation.gd observes controlled PRST60 Karna casting rank2 for 11 MP
(50→39) and rank3 for 15 MP (50→35), healing Bowie and herself with one 25 EXP award each.
A disposable copy of the accepted Vicar Battle26 ready save, with a legal VICR40 book
(effective60), casts rank4 for 20 MP (57→37), presents nine living placed allies in source-slot
order and grants 24 EXP. All return to a usable action menu. Independent title Continue and
resave preserve complete decoded post-cast data. The scene reads existing bound fairy resources.

Reuse registered derived/issue2232/pre-voyage-detox-v1 as a complete unit with world, main
scenes, entry and six opening inputs. Its existing 174-file closure is 361,493,189 bytes.
This code binding consumes the existing resources and requires no content successor.

Private derived/issue2233/review holds controlled inputs, launch script, reports, saved
comparison and reproduction instructions. The probe uses SF2_AURA_RANK=2/3/4, worktree-local
SF2_AURA_START and fresh SF2_OBSERVATION_OUTPUT. SF2_AURA_CONTINUE=1 selects the disposable
Vicar save; SF2_AURA_COLD_ONLY=1 continues and resaves without casting. Use the locked Debug
build and installed Godot with --headless --audio-driver Dummy --fixed-fps 60 --resolution 1920x1080.

**Completed failures.** Initial SDK execution lacked the target pack; locked restore resolved it.
The cold observer raced loading, held a freed save panel and used an obsolete menu index.
It now waits for panel state and selects the named Save entry. Failed reports remain in the
private review. Successful runs retain 2–6 ObjectDB exit warnings under paused #1716.

**Unknown.** Natural high-level acquisition, enemy higher ranks, exact hardware timing and human
visual acceptance. Controlled inputs retain the Battle26/Pacalon boundary.

## Jaro conversion and source ally commandset6

The [scope agreement](../capability-status.md#authored-jaro-conversion-agreement) admits one authored
composition. `ConvertBattleActor(enemySlot, allySlot)` binds two existing logical actors through
`SourceCombatants`. It reads retained enemy placement, writes enemy currentHP0/absent placement,
copies only coordinates to the ally, and leaves each actor's definition, maximums, MP, stats,
loadout, status and activation intact. Dead allies remain dead. A null retained coordinate stays
absent; it is never replaced with the enemy definition's fresh starting coordinate.

`MapPartyMembership.Rebuild` uses the shared story flags. Conversion sets joined, rebuilds the list
snapshot, conditionally writes active below12, then explicitly writes active regardless of capacity.
The list can therefore lag the active flag. This named source operation permits thirteen active
flags without changing general party capacity. The alias copy runs last and can fail after those
committed writes. `JoinBattleForceAi(nonzero)` preserves the activation word OR4 across JoinForce's
joined/list/conditional-active writes, then publishes it. Zero clears only bit2 and does not join or
rebuild. These are the source subroutine/opcode orders, not an atomic roster transaction.

`BattleDeploymentDefinition.SourceAllyControl` explicitly selects live activation bit2 as the
player/automatic authority. The immutable strategy is `source-ally-physical`; ordinary authored
control retains its earlier meaning. Queue generation still uses live placement/HP/agility, and
sleep/dead-entry handling remains in ordinary turn flow. No enemy slot is substituted into the queue.
The [finite MUDDLE consumers](hostile-spells-design.md#public-rank-2-admission) can use this
activation-driven ally strategy when its existing physical profile is admitted. Temporary control
of a player ally and scripted writes to the activation bit have separate entry conditions.

**Confirmed static clarification:** at pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`, relative to `disasm/`:

- `code/gameflow/battle/ai/startaicontrol.asm:StartAiControl` sends allies directly to
  `@HandleAiCommandset` with6, skipping enemy checked-word clear, activation/standby, special-attacker,
  dead-follow promotion and path-mode preprocessing.
- `data/battles/global/aicommandsets.asm:AiCommandset06` orders ATTACK1, HEAL1, SUPPORT, MOVE1, STAY.
  `ai/command/support.asm:aiCommand_Support` immediately fails for an ally.
  In `ai/getnextuseableaiaction.asm`, `GetNextUsableAttackItem` requires equipment or AI-use
  permission after the battle usability check. `GetNextUsableHealingItem` requires AI-use
  permission except for Healing Rain. A bare Angel Wing or Healing Seed qualifies for neither
  [item scan](../../../docs/research/battle/battle-ai.md#item-filtering-and-asymmetry).
- `ai/command/attack/prioritizetargets.asm:AdjustTargetPriorityForAttackByDifficulty` selects Script3
  for an ally at difficulty0. Opponent targets follow ascending source slots; reachable priorities
  draw thinking RNG in reverse order. `PhysicalTargetRules.ScriptThree` is reused only for that raw
  score. `ai/command/attack/determinebattleaction.asm:@MultipleTargets` bypasses enemy >=15 class
  preference for allies. The raw-max cohort is collected backwards; the final signed movement
  comparison selects greatest movement, replacing equal values. Output priority caps at15. Selection
  draws no additional RNG. `ai/command/attack.asm:@ValidTarget_Attack` skips the enemy-only LastTarget write.
- `ai/command/move.asm:aiCommand_Move` targets living placed opponents. Its post-sort enemy-bit test
  reads the final cost in d0, not the mover ID. The shared `AiMovementRules.Pursue` is reused only for
  complete0..127 raw target costs, stable nearest-target order, approach and legal occupancy. No
  attack runs HEAL1/SUPPORT failure then MOVE1 without RNG. Unreachable/128 costs remain Unsupported.

**Remake scope.** Peter and converted Jaro retain the activation-driven physical strategy.
It accepts bare carried IDs 0–126 and empty slots (127). Equipped or damaged words still
require admitted gear, with damage limited to breakable gear. The strategy keeps the items
and applies ordinary equipment effects. It requires a physical profile, empty source spell
slots (63) and no learned spells. Item selection, including Healing Rain, remains outside
this strategy. [Temporary ally turns](hostile-spells-design.md#temporary-ally-commandset-06)
retain their own item and spell choices. Neutral occupancy, global auto-battle and nonzero
source difficulty remain outside the authored conversion profile.

The abbreviated AI paths above share `code/gameflow/battle/`. The accepted
[conversion research](../../../docs/research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md#logical-conversion-membership-and-physical-aliases)
and [AI contract](../../../docs/design/contracts/battle/battle-ai-decision.md) retain original evidence.
`JaroConversionTests`, `BattleRegionProgramTests` and `SourceAllyAiTests` exercise actual remake
behavior, including changed IDs/slots/state, prefix failures and automatic-to-manual transition.
Natural original scene reach, original alias timing and original presentation remain **Unknown**.

## Hidden-enemy reset and source regions

**Confirmed static source:** SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`, relative to
`disasm/`: `code/gameflow/battle/battleloop_1.asm`, `battleloop/initializecombatants.asm`,
`battleloop/populateenemyspawns.asm`, `battleloop/triggerregions.asm`, `battleloop/spawnenemy.asm`,
`battleloop/clearaimemory.asm` and `ai/startaicontrol.asm` (the latter paths share
`code/gameflow/battle/`). The [research owner](../../../docs/research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md#regions-checked-bits-hidden-appearance-and-reappearance)
retains original provenance and natural-reach limits. Engine tests prove the remake implementation.

`BattleActorState.Initialized` selects zero effective maximum HP when dormant; initialized maximum HP
still comes from definition/progress. It is not a second numerical maximum. Fresh source initialization
parks modes2/3 with mode bits alone; controlled input explicitly declares its state/activation.
`BattleSpawnRules.Populate` scans explicit enemy source slots, independently of processing/display
order. Dead actors require a held non15 primary or secondary region; primary wins. Activation bits
are set before mode2's maxHP0 test. Mode3 has no maxHP test. Ordinary death preserves initialized
maximum HP; it never invokes spawn reset.

Reset tests the declared enemy bound and every retained coordinate, including self/dead occupants.
Success reloads HP/MP, [adjusted attack](../application/enemy-difficulty.md#enemy-att-through-a-battle),
status, loadout, placement and original
orders, preserving the passed activation word and external `AiMemory`/`LastTarget` arrays. Refusal
sets dormant/HP0 and absent placement without clearing activation or region history, so a later
eligible reset may succeed. The complete reset list is committed before any appearance; subsequent
candidates see earlier successful placements. The reset restores admitted placement gear
and spells. A blocked reset retains the previous inventory and attack base.

`SourceRegionGeometry` implements the source dominant-axis signed integer projection for coordinates
0..47, where products fit the sign-extended low word. Division truncates toward zero. Triangles use
1/2/3; quads use 1/2/4 then3/2/4. Edge1→2,3→1,3→2 preserve immediate in-bounds returns, exception
branches and comparisons with the opposite vertex. The instruction sequence, rather than its comment,
is authoritative: negative projection uses `move #1,ccr` and returns2; zero denominator uses
`ori #1,ccr`, retains Z and returns3. This deliberately differs from ideal polygon geometry and
retains degenerate/reversed/integer-edge behavior in the admitted finite domain.

`BattleRegionState.Tested` persists across rounds. Living placed enemies supply activation calls;
without one, geometry is not evaluated. Positive signed-HP allies supply candidate points. Held
flags never clear on a false result. Existing ordinary source AI clears the checked word before its
activation/standby work; an authored Stay policy does not imitate that source call. Fresh encounters
start with explicitly empty region state. `HiddenSpawnTests` and `HiddenSpawnSessionTests` exercise
these rules and their ordinary scene/return consumers, including state retained after later failure.

## Burst Rock

An active kind-32 enemy with ring occupants can explode or take MOVE1 and Stay. The same
pass builder handles lethal final rock hits from a physical attack, damaging spell or prior
explosion. The scene delivers the original attack and receipts, then removes each exploder at
its animation completion. Death accounting and return to control run once for the root turn.
See [Burst Rock rules and managed acceptance](burst-rock-design.md) and the
[authored encounter](../../content/authored/burst-rock.json).

## Finite Prism laser

`PrismLaserDefinition` binds each actor to an explicit source combatant slot (allies 0–29,
enemies 128–159). Slots must agree with any supplied initialization slot map. Each shooter has a
fixed ray direction (0 right, 1 up, 2 left, 3 down) independent of display facing.
`PrismLaserDecision` serves Prism Flowers (93) and [Zeon Guards (38)](../../../docs/research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md)
under automatic enemy control. Initialized shooters require STARTING deployment, unconditional
15/15 regions and a non-SWARM commandset. They can fire with activation bit 0 clear. Sleep and
stun skip the turn before decision. Silence, stat counters and MUDDLE 1 allow a shot or Stay,
then use normal after-turn processing. [MUDDLE 2](hostile-spells-design.md#muddle-2-automatic-action-design)
requires a separate automatic strategy. Conditional activation and special control remain unsupported.

**Confirmed static source:** SF2DISASM pin `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`code/gameflow/battle/battlefunctions/executeindividualturn.asm` (`ExecuteIndividualTurn`),
`ai/startaicontrol.asm` (`StartAiControl`, `ProcessLineAttackerAi`), `battlefield/buildtargetsarray.asm`,
`getlaserfacing.asm` (`GetLaserFacing`), `battleactions/battleactionsengine_1.asm`
(`battlesceneScript_DetermineTargetsByAction`, `battlesceneScript_InitializeActors`),
`battleactions/battleactionsengine_2.asm` (`battlesceneScript_ApplyActionEffect`),
`battleactions/inflictdamage.asm` (`battlesceneScript_InflictDamage`), `battleloop/processkilledcombatants.asm` (`ProcessKilledCombatants`) and `code/common/stats/combatantstats_2.asm`
(`IncreaseKills`). See [source targeting, damage and presentation](../../../docs/research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md).

Decision scans one cardinal ray over 48×48 tactical coordinates, omitting HP 0, absent/off-grid
and neutral-bit-3 actors. It chooses the nearest eligible ally or Stay without movement or RNG.
Preparation rebuilds targets from both factions in slot order regardless of the old focus. Walls, terrain,
ordinary range and rendered crop do not stop the ray. On and off the ray, occupants use
`SilenceRules.SupportedInBattle` with the encounter's poison policy. Sleep, stun and valid confusion
leave occupancy and damage unchanged. A confusion flag without a counter, eligible overlap, edge
origins, malformed HP, unknown activation words and unsupported kinds still reject.

With normal initialization, the laser reads each enemy's declared priority nibble as installed by
`BattleInitializationRules`. Ordinary occupants can carry the primary (OR 1) or secondary (OR 3)
activation written by `BattleActivationRules`. Neutral bit 3 still excludes an occupant. The laser
preserves these words through decision and damage. The authored encounter without initialization
continues to start with word 0. Before an initialized flower checks its ray, it clears the shared
region-tested mask and preserves all triggered region flags. After either Stay or a shot, the
next round can check the allies' current positions and activate a previously missed region.
[Activation and first-turn dispatch](../../../docs/research/chapters/moun-nazca-grans/battle36-activation-and-first-turn-dispatch.md#the-later-ai-reset-is-a-different-boundary)

Each ordinary target receives base16 minus two main-stream `RNG(3)` results, with minimum1 before
HP clamp. The same range is used twice and the stream continues in sorted order; thinking RNG is
unchanged. Construction writes only its RNG, preserving HP/MP/status for reaction playback. The
calculated amount remains distinct from actual HP loss. It never enters ATT/DEF, land, resistance,
MP, dodge/critical, counter/double, reward or item-drop algorithms. Existing reaction-motion RNG
runs later at its own boundary; this is not a claim about total original animation RNG.

The accounting source join is explicit: action6 writes FIRST_ALLY=FF in InitializeActors;
ProcessKilledCombatants calls IncreaseKills for an enemy death, but IncreaseKills tests the signed
byte and returns for FF. `BattleDeathCredit(null)` therefore means **known no ally**; a null context
means **unknown**, while a context containing an ally retains ordinary scene credit. Laser entry
replaces prior credit even with zero targets. Ally deaths increment their own defeats; enemy deaths
and leader sweeps remove without kills, EXP, gold or invented drops. Unknown credit still rejects
before death publication. Ordinary physical and healing validators keep their own target rules.

`PrismLaserInitializationTests` moves onto and off the ray. After either decision a new region
can trigger next round while an earlier flag stays set. From `remake/` with the
[configured SDK](../development-and-verification.md#locked-net-workflow) after locked restore, run
`& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --no-restore --filter FullyQualifiedName~PrismLaser`.
[Campaign tests](../../tests/Sf2.Remake.Engine.Tests/PrismLaserCampaignTests.cs) use the selected
world for Battle36, Battle43 and Battle00. Off-ray Power Ring or enemy silence permits Stay.
On-ray BOOST survives damage. Both paths reach the next action menu.

`PrismLaserTests` and `PrismLaserSessionTests` exercise the rule and actual automatic/scene/field
consumers, including empty reconstruction, changed IDs/order, stale completion and retry after a
later accounting failure. The authored [host observation](../evidence/development-verification-records.md#prism-laser-authored-observation)
establishes usable modern delivery; natural original reach and hardware fidelity remain **Unknown**.


## Finite physical-action item drops

`EnemyItemDropRules` is a fixed SF2 physical-construction service. Its evidence owners are the
[combat contract](../../../docs/design/contracts/battle/combat-resolution.md) and
[Taros action-drop custody](../../../docs/research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md#taros-sword-action-drop-custody),
including `sf2-enemy-item-drops-v1` and `sf2-enemy-item-drop-behavior-v1`. **Confirmed static source:**
pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`code/gameflow/battle/battleactions/{battleactionsengine_1,dropenemyitem}.asm`,
`code/common/stats/itemstats.asm` (`GetItemSlotContainingIndex`, `RemoveItemBySlot`, `AddItem`),
and `data/stats/items/itemdefs.asm`. Source inspection distinguishes the helper's mutation from
the generated `displayMessage` commands; authored observations do not prove natural original reach.

After each first/second/counter effect, the helper requires ally actor, enemy target, local target
death, matching source battle/combatant slot and an actually held mapped item. Rows retain their
order, including continuing past a matching battle/slot row whose item is absent. The first matching
inventory slot wins. Actor names, processing order, `Physical.Leader` and enemy-definition identities
do not select a drop. Taros Sword110, Iron Ball102 and Counter Sword68 alone draw `RNG(32)` and require
zero; this occurs before testing the once bit. Other admitted items, including rare Achilles61,
do not draw. The RARE attribute controls only fallback.

A clear once bit is set, the enemy's slot is removed/compacted, then a living actor receives the
masked identity in its first empty slot. Enemy equipped/AI/broken status is not received; there is
no automatic equip or other-ally search. Dead/full recipients route rare items to independent
per-item Deals counts capped at15, while non-rare items are discarded. The source emits dropped
message396 and received message395 only after successful direct receipt. Fallback creates no
message/acknowledgement. Leader sweep never invokes this action helper.

Construction retains immutable inventory/custody and the ordered RNG/removal/receipt facts before
end EXP/gold construction and later HP/status/reward playback. `BattleActionResolution` validates
the helper's exact finite effect suffix after each reaction and its resulting state; it does not
accept arbitrary inventory writes from a replacement physical rule. Re-evaluation is pure candidate
validation, not a second publication or RNG stream. Queries do not construct actions. A later wait,
credit, growth or outcome failure retains the accepted prefix and cannot repeat these writes.

`EnemyItemDropTests` and `EnemyItemDropSessionTests` reproduce the actual rule/session behavior.
The [Content owner](../content/profiles-and-trust.md#authored-item-drop-binding) closes admission to
the supported metadata; [Application](../application/session-and-programs.md#battle-item-custody-and-receipt-playback)
owns cross-mode custody. This is physical-only authored receipt support, not private Battle18,
general item acquisition/equip, shops or cross-session persistence.

## Finite enemy-leader cleanup

An authored v8 encounter can bind `LeaderCleanupDefinition` through the
[closed Content binding](../content/profiles-and-trust.md#authored-leader-cleanup-binding).
It maps Bowie and each enemy source slot explicitly. Enemy128 is the defeated-hook gate;
`Physical.Leader`, processing order and Taros enemy-definition88 are separate identities.
`BattleOutcomeRules.DefeatedHook` requires living Bowie and a zero-HP gate. An admitted
defeated program can [remove a pending field death](defeated-death-queue.md) before
the leader sweep. Held completion skips the program and proceeds to the sweep.

`BattleDeathBatch` retains action positive-to-zero deaths in reaction order, then appends every
positive-HP enemy in source-slot order, including already-unplaced actors. Forced entries are
explicitly distinguished from action deaths. The sweep never changes HP or constructs attacks.
At accepted field exit, each enemy entry credits a kill when the retained context contains an ally;
known-none laser custody suppresses that increment. Allied action deaths credit their own defeats. The existing capped counter policy clears placement/status.
Admitted sleep, silence and poison have no stat modifier to recompute; wider stat/status refresh remains unsupported.
Only the original action earns damage/end EXP and death gold; the sweep adds no EXP, gold or drops.
Outcome counts placed living combatants after cleanup and checks allied defeat first.

**Confirmed static support:** the [Battle18 outcome owner](../../../docs/research/chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md#outcome-selection-and-shared-battle-boundary)
anchors pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`. Under
`disasm/code/gameflow/battle/`, `cutscenes/battleendcutscenesstart.asm:ExecuteBattleCutscene_Defeated`
and `battleendcutscenesend.asm:loc_47C48` own eligibility and the source-slot append;
`battleloop/processkilledcombatants.asm:ProcessKilledCombatants` owns spin/exit, kill-or-defeat
bookkeeping and removal. `battleloop_1.asm` performs defeat-before-victory after each killed-list
pass and calls the defeated hook only at the first checkpoint. `battlefunctions/executeindividualturn.asm`
clears the death list each turn; its no-action/dead branches do not initialize first-ally custody.
`battleactions/battleactionsengine_1.asm:battlesceneScript_InitializeActors` assigns that custody
from the admitted scene's initial ally (including the ally target of an enemy physical attack).
These static facts do not establish original natural reach or hardware timing.

### Casualty, reward, custody and outcome review

**Confirmed static.** The scene return position table can move combatants off the map and zero
enemy HP. The original accounting pass still walks the retained killed list and clears status
and coordinates for each entry. The first count after cleanup gives allied leader loss priority
and exits before after-turn work when terminal. The table's other removals and the separate
leader sweep have their existing source-specific rules.
[Original lifecycle](../../../docs/design/contracts/battle/battle-control-lifecycle.md#death-worklists-and-combatant-cleanup) ·
[Pinned scene return table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/cutscenes/afterenemyleaderdeathpositions.asm) ·
[Pinned killed-list processing](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleloop/processkilledcombatants.asm)

**Confirmed in the remake.** In the controlled connected encounter, the confused enemy selects
its own leader as the BLAZE 2 center. The protected slot-128 caster and then the carrier in
slot 130 reach zero HP in reaction order. Scene return hides slot 130 before field exit. The
previous position guard skipped that entry and left status `0x10` on the dead carrier. The
retained batch now processes an already-unplaced casualty, including eligible kill or defeat
credit. The field-exit token owns once-only delivery. Replaying its completion
leaves the accepted snapshot intact.
[Protected target relation](hostile-spells-design.md#identity-control-and-target-relation-review) ·
[Death batch](../../src/Sf2.Remake.Domain/Battles/Rules/BattleDeathBatch.cs) ·
[Field exit](../../src/Sf2.Remake.Application/Runtime/Battles/BattleFieldDeathContinuation.cs)

The cast pays MP once. It awards no player EXP, growth, gold, kills or drop. The carrier keeps
its item until the roster exits, and the return preserves the ally pack and Deals. The paired
ordinary carrier case exercises construction-time pack receipt or rare Deals fallback and its
once bit. The ally same-side physical hit still earns the half-EXP damage award, with EXP credit
and any growth owned by scene reward playback. After terminal cleanup the connected case emits
one victory, grants no further battle control, writes the completed/unlocked flag changes once,
and accepts a field move. The Prism control kills the allied leader and enemy gate in one action
while the firing enemy survives. It reaches defeat and skips the sweep. The outcome rule also
prioritizes allied leader loss when the living enemy count is zero.
[Progression stages](#implemented-progression-and-outcome-policies) ·
[Carrier control](../../tests/Sf2.Remake.Engine.Tests/EnemyItemDropSessionTests.cs) ·
[Leader-loss control](../../tests/Sf2.Remake.Engine.Tests/PrismLaserSessionTests.cs) ·
[Field return](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs)

Use the [locked .NET environment](../development-and-verification.md#locked-net-workflow) from
`remake/` to reproduce the directed cases.

```powershell
$project = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
$filter = ('MuddleConfusedTurnTests', 'EnemyItemDropSessionTests', 'PrismLaserSessionTests',
    'LeaderCleanupTests', 'BattleSceneTests' | ForEach-Object { "FullyQualifiedName~$_" }) -join '|'
& $env:DOTNET_BIN test $project --configuration Release --filter $filter `
    -p:RestoreLockedMode=true -p:UseSharedCompilation=false -nodeReuse:false
```

**Unknown.** Natural original leader collateral, hardware timing and a legal action that kills
the allied leader and last placed enemy together remain open. This boundary ends at usable
field return. Status lifetime and save/restore have their own review slices.

## Finite Taros physical effectiveness

The optional `BattleDefinition.TarosEffectiveness` binds one admitted encounter to explicit source
identities. `Gameplay/Sf2/TarosEffectiveness` owns the source-specific definition88/weapon61 tests;
logical `ActorRef` identity and enemy-definition identity are separate from deployment order, name,
map, package and presentation. Content binds Bowie to an ally, enemy definitions to enemy actors,
and weapon item types. Absence of the binding leaves the ordinary physical rule unchanged.
The [authored package](../../content/authored/taros-effectiveness.json) is a controlled semantic
example, not a private Battle18 import. Its numerical ATT is already supplied; this does not add
an equipment/stat-refresh or equip-menu service by itself. The separate
[mutable authored equipment binding](#authored-battle-weapon-equipment) now supplies that bounded interaction.

At `Sf2PhysicalAction.Prepare`, compute one initial ineffective operand from actor, initial target
and live `BattleActorState.SourceLoadout`. Scan slots in order for equipped bit128, non-NOTHING
masked identity and the admitted weapon type. Only the bound Bowie with first equipped weapon61
satisfies the initial conjunction against definition88. Carrying61, another equipped actor,
an earlier equipped different weapon or a changed live loadout matters. Broken bit256 does not
change the masked identity; this getter does not recheck equip classes. Doubles reuse the operand.
Counter construction passes a cleared operand; separately, a mapped Taros original attacker
cannot be countered. Taros as original target can counter when the existing survival/status/range
and rolled-toggle checks allow it. The policy is physical only; it adds no spell/item immunity.

**Confirmed static source ordering:** at SF2DISASM
[`c834c652b6862bc5679fd7f69a38a7093206efc6`](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions),
`battleactionsengine_1.asm:WriteBattlesceneScript` initializes and calls
`determineineffectiveattack.asm` once. Its second-attack block retains the toggle; the counter
block clears it. `isabletocounterattack.asm` reads the original actor through a5 for the Taros
prohibition. `code/common/stats/itemstats.asm:GetEquippedWeapon/GetEquippedItemByType` owns the
live slot/type scan. The [original research owner](../../../docs/research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md#bowies-equipped-achilles-gate-and-its-lifetime)
retains provenance, Battle18/F112 context and original natural-reach limits.

| Reached physical step | Ineffective consequence |
| --- | --- |
| `attack.asm` / `determinedodge.asm` | Dodge comes first and wins; its existing status skip remains. A dodge does not emit ineffective. |
| `calculatedamage.asm` / `determinecriticalhit.asm` | Calculate and draw critical before the damage helper. Retain the draw; do not display a critical-damage result for an ineffective return. |
| `inflictdamage.asm` | Definition88 plus the initial toggle emits message289 and returns before counter halving, two spread draws, damage EXP, HP/death and kill/gold. Emit `Ineffective` with unchanged HP/MP, amount0, no damage status write or recoil. |
| `attack.asm` / `inflictailment.asm` | The target survives, so supported sleep-critical ailment can still be scheduled after the ineffective message. No new resistance/immunity predicate is inferred. |
| `determinedoubleandcounter.asm` | Surrounding double/counter draws still occur. Retain the current sticky counter flag and finite first/second/counter dispatch. |
| `battleactionsengine_2.asm:End` / `giveexpandgold.asm` | A surviving eligible ally still receives the normal two end-EXP draws and minimum1, even with zero accumulated damage EXP. An ineffective result does not fabricate kill/gold or suppress this source award. |

Sleep is a later script operand, not a construction-time live status mutation:
`sf2battlescenemacros.asm:executeEnemyReaction/executeAllyReaction` write to a6; the later
`battlescenes/battlesceneengine_0.asm:bsc0A/bsc0B` calls `SetStatusEffects`. Therefore newly scheduled
sleep cannot remove an already constructed second dodge draw or legal counter. Ineffective has no
damage status write, so subsequent ineffective playback does not clear earlier sleep. Existing
ordinary damaging reactions retain their independently constructed status operands.

`TarosEffectivenessTests` covers source-identity and live-slot variations, exact construction RNG,
double/counter lifetime, source-supported sleep, real command/scene waits, duplicate delivery and
reward-failure prefix retention. Existing `SleepAndFlyingTests` preserves the construction/playback
split. The [native recipe](../development-and-verification.md#taros-authored-observation) checks the
actual Godot message, HP delivery and resumed input. Full Battle18, all-action immunity, drops/Deals,
private leader cleanup and Caravan remain outside this physical implementation; original natural/hardware behavior
remains **Unknown** at its existing evidence boundary.

## Finite EGRESS action

The same finite retreat continuation also accepts Angel Wing through `Sf2ItemAction`, the ordinary
item-slot action. `BattleDefinition.RetreatItems` holds admitted item definitions separately from
healing items. Content keeps source ID4 in the SF2 binding: CONSUMABLE / EGRESS1 / range0, no equip
flags/effects; absent Wing definitions do not affect existing Herb/EGRESS packages. No MP or learned
spell is required for item use, and any living actionable player ally may confirm self. Query/cancel
is provisional. Confirmation revalidates control, selected packed word and target; preparation
compacts exactly the selected slot, preserving all survivor bits/order and appending127. Validation
allows only that loadout delta and selected movement: no MP/HP, reward, reaction or RNG writes.
`ItemRetreatPayment` and `SpellRetreatPayment` explicitly distinguish the two costs; Wing never uses
a dummy spell or an ordinary recovery scene. Existing Herb preparation/reaction/reward is retained.

Authored v7 items admit `"effect":"consumable-retreat"` with power0 and minimum/maximum range0.
The [source/payment join](../application/session-and-programs.md#paid-retreat-and-field-return) and
[Wing reproduction](../verification/field-programs.md#battle02-angel-wing-and-walking-retry) own the
staged return, controlled initial input and limits. Acquisition, equip/break/curse transactions and
wider item effects remain Unsupported.

`Sf2RetreatAction` implements the existing `IBattleActionRule` boundary for admitted retreat spells.
`BattleDefinition.RetreatSpells` is separate from healing definitions. Private Battle02 admission
checks source EGRESS1/base 10, cost 8, range 0/radius 0, power 0 and
`TYPE_SPECIAL|TARGET_TEAMMATES|AFFECTEDBYSILENCE`; other effects remain explicit Unsupported offers.
The source special action bypasses ordinary CastSpell, so its metadata does not introduce a Silence
gate. Sleeping/dead/unplaced/non-player actors cannot acquire control through this action.

The action requires an actually learned spell and self target. Query does not prepare or draw RNG;
confirmation repeats admission against live MP and target. Finite validation permits only selected
movement in prepared state, with no reaction, reward, inventory, resource or RNG mutation. Application
then owns exactly one payment and the separate retreat continuation. Malformed candidate resources
or RNG reject before payment. Mixed healing/retreat offers preserve learned spell order.

Authored v7 spell input can use `"effect":{"kind":"retreat"}` with explicit `mpCost` and zero minimum/
maximum range; it needs an admitted field outcome route to return. Private bindings retain their
source checks and only admit Battle02. The two finite payment cases share the existing continuation.
[Payment/return](../application/session-and-programs.md#paid-retreat-and-field-return)
and the [capability agreement](../capability-status.md#battle02-egress-implementation-agreement) own
staged delivery, recovery and exclusions.

Domain owns deterministic calculations and immutable state transitions. Application selects one
immutable composition and owns when each prepared effect is published. Content admits data;
Godot presents semantic choices and effects. Start with [architecture](../architecture.md) for
assembly/state authority and [profiles](../content/profiles-and-trust.md) for admission.

## Scope and Fixed Services

The independently accepted finite [#617 scope](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/617)
supports replacing admitted HEAL/physical/Herb/Stay algorithms, automatic decisions, progression,
ordinary outcomes and source-story policy through compiled C# composition. External typed programs
provide conditional story authoring. Rebuild and start a new session; there is no hot reload,
runtime class discovery, general effect language, plugin sandbox or live rule switch.

Refresh, activation/control, movement-cost tables, field motion/text/music and battle-scene logical
services remain fixed source-specific algorithms. They are deliberate exclusions, not evidence
that all gameplay policy is replaceable. Broader replacement needs a separate scope decision.
Save/load, new effects/statuses/outcomes and complete game coverage are outside this boundary.
Compile-free extensible scripting remains **Unknown** as a future requirement.

The implementation used High rigor because rules, RNG, source compatibility and presentation share
commit boundaries. Its current agreement is the finite behavior and exclusions here; completed
dispatch/resource estimates remain in [the historical plan](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1c4c786a6e2c630e1cfadf4daa88dbd7687caa19/remake/docs/architecture.md#replaceable-gameplay-logic-plan).
[#438](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/438) still awaits UI/UX discussion;
semantic affordances do not choose its layout/art. #638 remains paused and Chinese substantive
synchronization remains deferred.

### Implemented HEAL seam

[`SessionRules`](../../src/Sf2.Remake.Application/Runtime/SessionRules.cs) retains one internal
[`IHealingRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IHealingRule.cs), adapted to the common finite
action interface, for the session's lifetime.
[`RuleCompositions`](../../src/Sf2.Remake.Application/Gameplay/RuleCompositions.cs) owns the default
SF2 and the two authored factories; its `ForGame` method is the ordinary host's compile/restart
selection. Source-start and definition/start overloads retain explicit composition without
mutable selection. Default direct starts use SF2. Diagnostic rule identity is separate from Content
profile and never chooses arithmetic in dispatcher/query/view.

[`Sf2HealingRule`](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2HealingRule.cs) owns source admission
and preparation; the single [scalar](../../src/Sf2.Remake.Domain/Gameplay/Sf2/HealingRules.cs) and
[target helper](../../src/Sf2.Remake.Domain/Gameplay/Sf2/HealingTargetRules.cs) are shared with Herb.
[`AuthoredHealingRules`](../../src/Sf2.Remake.Domain/Gameplay/Authored/AuthoredHealingRules.cs)
implements capped/proportional award A and injured-only half-missing/no-award B. The default
source class/award assertions remain independent of the demonstrations.

`GameSession.QueryBattleChoices` returns immutable session/revision/actor/stage/destination facts,
spell labels/presentation/range and ordered same-side living candidates with enabled/reason data.
Query runs no preparation or RNG and retains no future seed. The actual view consumes these spell
choices through the common action query described below. Confirmation
rechecks the selected rule and private cast capability, then `ValidateHealing` checks the existing
resolution before `Begin`: only selected movement/main construction RNG, bounded target recovery,
caster MP cost and later caster progress are permitted. Foreign state, queue, thinking RNG,
accounting, definition and observation effects cannot be published by malformed HEAL output.
Construction random facts must form a complete `BattleRandom` main-seed chain; their count,
purpose names and ranges belong to the selected rule. SF2's two range-16 EXP draws are asserted at
its own behavior boundary, rather than imposed on every HEAL implementation.
Unexpected selected-rule errors report `InvariantFailure` with rule/operation context, without
exposing exception details. Expected rule errors retain their existing categories. Source unknown
EXP remains a reached preparation failure; selection does not prematurely spend or require it.

The existing scene owns cost, HP, EXP, fairy work and later growth. Growth consumes the then-current
seed. A reached later growth failure retains the earlier committed resources, progress, token and
queue; no whole-action rollback or successful release is implied. The cursor's source operations
are unchanged. [Verification](../verification/battles.md#replaceable-heal-observation)
owns engine assertions and the bounded actual A/B observation. Original timing and additional action families remain outside this HEAL seam; the selected
AI/progression seams below and [story policy](../application/session-and-programs.md#source-story-policy)
have their own finite replacement boundaries.

### Implemented semantic actions

[`IBattleActionRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IBattleActionRule.cs) consumes the finite
`BattleActionRef` (Stay, HEAL spell, physical, or inventory slot). Each selected implementation owns
its action offers/admission, ordered target candidates, target admission and preparation.
`SessionRules` binds one immutable instance per admitted family; the accepted HEAL strategy uses an
adapter to this interface, without a second calculator. `IPhysicalActionRule.EstimateDamage` supplies
the existing AI estimate as well as the same rule's preflight and eventual action preparation.

[`Sf2PhysicalAction`](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2PhysicalAction.cs) and its single
[`PhysicalStrikeRules`](../../src/Sf2.Remake.Domain/Gameplay/Sf2/PhysicalStrikeRules.cs) own source strike,
reversal/double/counter and land-protection policy. The movement-cost table stays in
`BattleTerrainRules`. [`Sf2ItemAction`](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2ItemAction.cs) owns the
admitted Herb calculation and source numeric item decoding; Content trust and the inventory model
are unchanged. [`Sf2StayAction`](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2StayAction.cs) prepares ordinary
player Stay. Standalone scalar comparisons use explicitly named source-default convenience entries;
production entry, scene, movement and program continuations always pass the selected composition.

`QueryBattleChoices().Actions` orders physical, learned spells, actual inventory slots, then Stay.
Offers carry the action reference, label, presenter kind, range, empty state and enabled/reason data;
targets retain the rule's order, including disabled candidates. `Spells` and `Items` are derived
projections of those same offers. Empty packed source slots remain raw and unchanged in live state,
while the view receives semantic Empty/label data. Unknown or unsupported slots retain a diagnostic.
Selection remains provisional; `SelectBattleAction`, `ChooseAction`, `SelectSpell` and `SelectItem`
join the same admission path. Confirmation rechecks the live envelope, selected actor, destination,
action, target and supported scene before one common preparation/validation call. Godot cycles query
results and formats labels; it does not infer target factions or mask item words.

`BattleActionResolution.Validate` permits only the finite existing publications: selected movement
and main construction RNG, one selected consumed slot/compaction for Herb, and physical death gold;
HP/MP/reward/death accounting and queue consumption retain their later owners. It verifies immutable
state identity, complete main-seed chains, bounded ordered reactions, eligible reward recipients and
matching construction facts. It does not impose a source draw count on replacement algorithms.
Malformed or throwing rules fail before construction publishes; unknown accounting still rejects at
its reached source boundary. A failed post-movement preparation retains the earlier decision and
movement delivery, stops the automatic continuation, and publishes no damage or queue consumption.

The current `SourceEnemyAi`/`AttackThenApproachAi` policies pass the selected physical rule through
estimate, discarded preflight and actual post-movement execution. Their priorities, movement,
activation/memory and thinking RNG are preserved through the selected decision seam below. Reward,
growth and outcome policy use the selected seams below. The [verification owner](../verification/battles.md#semantic-action-selection-observation)
records actual choices/presenter checks and independent source-stage RNG expectations.

### Implemented automatic decisions

[`BattleStrategyRef`](../../src/Sf2.Remake.Domain/Battles/State/BattleStrategyRef.cs) is a content key,
independent of control/faction/processing order. Content parses the key without selecting C# code.
[`SessionRules`](../../src/Sf2.Remake.Application/Runtime/SessionRules.cs) snapshots an explicit composition
into an immutable key-to-rule map; session start checks every encounter, including dead/unreached
actors and battles that programs may enter later. Unknown, duplicate and missing bindings reject
before a session publishes. Selected deployment/start admission retains the physical-only empty
spellbook/item/MOV restriction and source initialization requirement; common status, faction, order,
provenance and supported source commandset/loadout guards remain at their existing boundaries.

[`IBattleDecisionRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IBattleDecisionRule.cs) receives the live
immutable battle, actor and the same selected physical calculator used by player/query/scene work.
The scheduler calls the resolved rule; it owns neither target scoring nor strategy-name branches.
Source `AttackThenApproachAi`/`SourceEnemyAi`, scoring/priority and standby/pursuit helpers live in
`Domain/Gameplay/Sf2`. [`Sf2ClassRules`](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2ClassRules.cs) is the
single named-class/source-ID mapping used by AI and private growth admission; AI rank remains in
`PhysicalTargetRules`. Shared decreasing-cost walk/move-string primitives remain in `BattleMovement`.

The finite `BattleAutomaticAction.Validate` authority admits only the selected actor's decision
memory/last target/activation and carried thinking draws, plus the existing tested-region clear.
It preserves definition/deployments, positions, resources, main seed, queue/round, accounting and
unrelated actors. Routes require matching endpoints, adjacent traversable steps within MOV budget,
an unoccupied destination and a live opposing physical target. Source occupancy/commandset policy
still belongs to the selected source rule. `QueueOnly` expresses the existing no-action Stay result;
it requires the unchanged battle and origin-only route, then consumes one queue entry without an
action publication. Source MOVE1 origin Stay retains ordinary movement/action completion instead.

A selected physical target receives one discarded preflight before movement. Thinking and decision
memory publish once with the route, while actual physical construction waits for movement completion.
No preflight's future main seed is retained, no completion reruns thinking, and the same physical
instance handles estimate/preflight/execution. Throwing rules or malformed decisions become typed
InvariantFailure with identity/operation; unsupported source capability stays explicit. Failure
before decision publication retains earlier actions and the current queue item; a later construction
failure preserves the committed decision/delivery. The accepted HEAL release distinction between
same-step rejection and a subsequent automatic failure is unchanged.

`RuleCompositions.AuthoredFirstLegal()` and `AuthoredLowestHp()` bind the same `authored-priority`
reference in [`decision-rule-demo.json`](../../content/authored/decision-rule-demo.json) to different
ordinary C# algorithms. FirstLegal selects the first reachable physical target by processing order;
LowestHp selects lowest current HP with that same stable tie. Both use selected physical range/target
admission, the existing movement grid/preview and the common presenter; neither copies source scoring.
These are authored demonstration policies, not fidelity profiles or added source action families.
`ForGame()=>Sf2()` is the restored default. [Verification](../verification/battles.md#replaceable-automatic-decision-observation)
owns rebuild/restart selection, actual consumer recipes and independent RNG expectations.

### Implemented progression and outcome policies

`SessionRules` retains one [`IBattleProgressionRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IBattleProgressionRule.cs),
[`IBattleOutcomeRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IBattleOutcomeRule.cs) and
[`IOutcomeReturnPolicy`](../../src/Sf2.Remake.Application/Runtime/Exploration/IOutcomeReturnPolicy.cs).
The progression policy computes eligible physical/counter, HEAL and Herb awards, gold/counters,
credit and growth. SF2 arithmetic lives under `Domain/Gameplay/Sf2`; action preparation no longer
calculates source award draws before consulting a replacement. Half-missing HEAL still has no reward.
The common action and AI preflight receives the same selected policy, validates its finite output
on discarded state, and never publishes preview resources or RNG.

Credit precedes EXP text; growth follows acknowledgement using the then-live seed, including HEAL
fairy work. Common validators constrain actor identity, allowed state mutations, matching facts,
admitted spell mappings and a complete main-seed chain. Source caps and numerical draw schedules
belong to source assertions. Malformed/throwing policies report `InvariantFailure` with identity and
operation. A reached credit/growth/death/outcome failure retains the current stage, prior commits,
token and queue. Program policy faults retain the accepted cursor; retry resumes without replaying
acknowledged text or credit. Existing unsupported AI stop behavior is unchanged.

The source outcome policy owns leader-loss precedence and the defeated hook. The source return
policy selects programs/anchors, living/immortal recovery, completed-flag skip, join/flag decisions
and defeat gold. `BattleOutcome` and `ProgramRunner` still publish and execute the existing stages.
One validated finish decision precedes join/flag publications; no later policy call can discard that
partially published tail. No new continuation state or generic effect interpreter is introduced.

**Standard rigor agreement — carried items and return recovery:** the bounded outcome removes
duplicated item/member admission from common battle rules. Existing immutable equipment content owns
inert carry permission; `IOutcomeReturnPolicy.CanRecover` owns return-recovery eligibility and must
give the same answer for the same deployment, input actor and `all` request. The SF2 policy retains
living/all-member recovery and its source-immortal members 7/28; its `Heal` uses the same predicate.
Common return validation independently limits changes to eligible allies' bounded HP/MP and removal
of temporary sleep/silence bits. Poison, actor identity, inventory, growth/accounting, activation,
gold outside its existing defeat stage, RNG and retained context remain protected. Ineligible allies
and enemies cannot change during recovery. This introduces no new SF2 resurrection rule or item
effect and does not change save compatibility, target scoring or battle-entry revival semantics.

Acceptance is executable in
[`EnemyCarriedItemTests`](../../tests/Sf2.Remake.Engine.Tests/EnemyCarriedItemTests.cs) and
[`PartyRecoveryContextTests`](../../tests/Sf2.Remake.Engine.Tests/PartyRecoveryContextTests.cs): varied
authored encounters vary item identity and weapon possession, initialize through the common session,
carry/drop once without gaining effects, and reject unbound/flagged words. The private-input case
uses authenticated source definitions with controlled Power Ring placements on armed/unarmed enemies;
it does not claim those placements naturally occur in those encounters. Recovery covers source
living/all/immortal behavior, the same action with selected members 1/23, and atomic refusal of
unowned resource/context changes at the program cursor. After the
[protected environment setup](../development-and-verification.md#locked-net-workflow), run
`uv run sf2 verify engine` and `uv run sf2 verify adapter`. For focused correction runs, select these
test classes with the .NET `--filter` option; load registered private inputs and set
`SF2_REQUIRE_PRIVATE_TESTS=1` to require the source-binding case. Natural-route, native presentation
and original timing evidence remain with their existing owners.

`AuthoredProgressionOutcome()` demonstrates fixed7 eligible awards with no award draws and a
saturating10-gold defeat cost. It preserves source growth and ordinary return machinery. The two
small public v8 packages reach real victory/growth and defeat from ordinary field interaction;
their bounded admission and exclusions are in [trust](../content/profiles-and-trust.md#authored-growth-and-ordinary-outcomes).
The [native recipe](../verification/battles.md#replaceable-progression-and-outcome-observation)
uses the same packages under both factories and observes real return movement. This is authored
replaceability evidence, not new original-game or private-route evidence. `ForGame()=>Sf2()` remains
the default. The [source-story compatibility seam](../application/session-and-programs.md#source-story-policy)
has its Application owner.

### Selected module and composition design

**Accepted design:** keep the four assemblies. A gameplay module is an
ordinary set of C# source implementations under `Domain/Gameplay/Sf2` and
`Application/Gameplay/Sf2`, selected by explicit construction. New authored variants live beside
that module under `Gameplay/Authored`; they are project-authored examples, not original-fidelity
profiles. No separately distributed binary or third-party plugin API is required.

The existing assembly friendship already permits Application/Content/tests to use Domain internals.
Use narrow internal strategy interfaces under `Domain/Battles/Rules` and
`Application/Runtime/Exploration`, instantiated by the gameplay module. Engine executors call those
interfaces; only composition/default factories reference concrete SF2 implementations. Domain never
references Application, Content, Godot or reference verification. The Application module can combine
Domain rules and Application story policy using the existing inward dependency. Content decodes
validated definitions, not executable C# names or factories.

A single immutable `SessionRules` composition in Application holds the selected Domain rule bundle
and story policy. `GameSession.Start` accepts it and retains it for the session; default overloads
delegate to one explicit SF2 factory. That default is a composition decision, never a branch
inside arithmetic, dispatch, query, scheduler or view. Existing direct-start callers keep working;
Godot's root and standalone battle-view source starts use the same composition. New project-authored implementation files
and their composition factory can be compiled in the existing projects. A caller selects a factory
before start, not a package-name switch during play. There is no mutable global current profile.

Retain a diagnostic identity for the selected composition independently of the content's format/trust
profile. The authored demonstrations select a C# factory in ordinary startup composition and
rebuild; they need no new package schema or runtime selector. Authored variants must not be reported
as SF2 fidelity. A private source entry keeps its admitted default rule/resource contract; it cannot
silently select an authored fallback. Immutable action/AI content keys resolve once against the
selected bundle, with missing/duplicate bindings rejected at start, not discovered through reflection.

Do not create empty policy interfaces for future families. A new seam needs an actual consumer;
retire the replaced implementation with its final caller. Ordinary
private helper functions stay private. The source modules are independently editable/selectable;
they are not assembly-enforced isolation or a security sandbox. A fifth gameplay assembly would
force currently internal state/transition/program types into cross-assembly contracts without a
current binary-distribution need. If that need becomes real, replan and amend ADR0011's production
assembly section, ADR0017's preserved outer architecture, and ADR0019's four-assembly direction
before changing references. This selected source-module design needs no reversal of those ADRs.

```text
Godot composition -> Content admission -> definition + explicit start
                 -> selected SessionRules -> one GameSession
GameSession executors -> narrow rule contracts -> chosen C# implementations
chosen implementations -> existing numerical/state primitives
GameSession -> ordered state/scene projection -> Godot -> completion token
```

### Implementable API and transaction boundary

HEAL, finite actions, AI, progression/outcome and the linked source-story seam are implemented. Reuse the existing state, reference,
command, resolution, wait and failure types; do not add copies whose only purpose is forwarding.

| Seam | Inputs/result and owner | Required behavior |
| --- | --- | --- |
| HEAL rule | Internal `IHealingRule`: spell admission, target query/check and preparation over `EngineBattleState`, `ActorRef`, provisional `MapPosition`, `SpellRef`, optional target; preparation returns the existing `BattleActionResolution`. | The same selected implementation owns query and confirm legality/formula. No RNG in queries. The default implementation is `Sf2HealingRule`; shared scalar/target helpers have one owner. |
| Action selection (implemented) | `BattleSelection.ActionReference` and `SelectBattleAction` carry a typed action reference and immutable option/target data. `GameSession.QueryBattleChoices` returns choices for its current session/revision/actor/stage/origin, selection step, enabled status and `SessionFailure` reason. | Options carry stable action/spell/item identities, display labels, supported presentation kind and ordered candidate `ActorRef`s/range. Preserve `SelectSpell`/`SelectItem` as semantic inputs while callers migrate. Query is disposable; `CommandEnvelope` and confirm remain authoritative. |
| Action preparation/application | Selected action implementation returns existing prepared/reaction/reward structure; engine preparation validates it before `Begin`. Existing scene continuation and publication apply it. | Validate actor/target references, destination, supported reaction/consumer, HP/MP bounds and permitted field changes. Reject unrelated actor/queue/definition/story changes and malformed effects before publication. Do not execute string observations or accept arbitrary callbacks that mutate the session. |
| AI (implemented) | Internal `IBattleDecisionRule` consumes the immutable battle/actor plus selected action rules; returns the existing `BattleAutomaticAction` shape with candidate state, path and target. | Stable tie order and separate RNG streams; no hidden strategy state. Memory/last target/activation stay in actor/region state. Scheduler owns turn/wait/publication, not strategy selection or target scoring. |
| Progress/outcome (implemented) | Selected progression functions use current actor, award, copied seed and existing effects; selected outcome policy uses current battle/story plus admitted outcome content. | Keep credit, later growth, outcome check and story return as separate calls at their existing commit seams. Policies choose rules/results; generic runner executes the continuation. |
| Source story operation (implemented) | Internal `ISourceStoryPolicy` takes the current definition/snapshot, `SourceStoryInstruction` and `ProgramLocation`, returning only a finite entity-retirement candidate or a `BattleRuleException`. | Only the source-specific instruction family delegates. Generic branch/call/return/wait does not ask a rule-name registry. Missing support fails at the exact PC; policy cannot advance/publish the facade or supply arbitrary active/story state. |

An enabled query option means eligible for preparation under the known prerequisites, not a promise
that every reached random-dependent branch is supported. Query and confirm share those prerequisite
checks; confirm additionally constructs and validates the action. For example, a reached growth branch
may still reject during preparation without publishing its speculative draws. Keep that diagnostic
distinct from a stale or illegal selection. Queries must not run the whole scene, consume RNG, or
cache a prepared result whose seed could later be mistaken for live state.

Action preparation uses the existing typed result, not a universal effect algebra. Its result needs
structural validation because an injected implementation can return an impossible transition even
when trusted project code is not malicious. Validate allowed deltas at this real authority boundary;
do not copy whole state into a new editable request object or add a separate validation service.
For HEAL, prepared deltas are selected-actor movement and construction main seed only; reactions may
change the selected living target's bounded HP, spell cost the selected actor's MP, and reward the
selected actor's progress at the declared later phase. Preserve other actors, thinking seed, queue,
accounting, definition identity and selection ownership. The action slice extends this finite validation to
physical/item construction's existing inventory/gold/death obligations, not arbitrary property writes.

At every call, rules receive immutable definitions/state and local RNG values. Use `BattleRandom`
for deterministic draws; only the rule determines which draw is required and its stable iteration
order. Preserve existing ushort/byte widths, signed comparisons, truncation, saturation and explicit
unchecked source arithmetic. No wall clock, host RNG, unordered collection iteration or persistent
rule-object state may influence results. The local preflight result is discarded. Later growth/AI
must consume the then-current seed at the owning boundary; storing a preview's future seed is wrong.

Failures before preparation publishes preserve state, provisional selection, RNG and observations.
Stale session/revision/actor input rejects before rule invocation. Selection changes may increment
revision but never spend resources or random draws. At a later scene/program boundary, failure keeps
earlier accepted commits and the live wait/cursor/queue; it does not rewind already displayed effects
or rerun a spent award. Map expected rule errors to the existing IllegalCommand/UnsupportedCapability
categories; an invalid implementation result or unexpected rule exception becomes InvariantFailure
with rule identity, operation and existing field/PC context. Catch only around the selected rule call,
not the entire host, and preserve the last committed snapshot. Do not convert failure into Stay or
successful completion. Direct adapter errors remain AdapterError.

Content admission owns schema, references, provenance and known unsupported definition shapes.
Rule admission owns learned action, faction/target/range/resources and accepted class policy.
Application joins that result with implemented reaction/scene capability before starting an effect.
For example, HEAL4 cannot become supported by deleting `healing-animation`; the query must expose
Unsupported and confirm must enforce the same boundary. Private missing cast resources never use
the authored gesture fallback. Actual delivery failure holds the pending token and exposes an adapter
failure. Godot consumes options/targets/semantic inventory and scene requests; it may format labels,
cycle options, and select an existing presenter by effect kind, but cannot decode source inventory
bits, choose factions/ranges, calculate effects, or branch on strategy/module names. That is the #438
interface handoff; it specifies no layout, artwork or new input-device requirement.

### Action admission, construction and payment review

**Confirmed (original static).** The player menu builds the attack grid before showing or
accepting a physical target. Its target array skips living occupants with the neutral bit set.
Magic Back returns to a selection menu before a cast is committed. HEAL 1 has the Silence
property and costs 3 MP. The separately accepted BLAZE 1 replay confirms the common cast
sequence pays before the Silence branch. The offensive consumables enter by held slot and
retain Item origin throughout the effect. [Player action branches](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefunctions/battlefunctions_2.asm#L123-L287) ·
[Attack grid](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefield/buildactionrangegrids.asm#L25-L57) ·
[Neutral gate](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefield/buildtargetsarray.asm#L60-L90) ·
[HEAL row](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm#L24-L30) ·
[Cast order](../../../docs/design/contracts/battle/spell-resolution.md#confirmed-silence-cast-gate-and-cost-order) ·
[Action construction](../../../docs/design/contracts/battle/battle-action-construction.md#top-level-action-pipeline) ·
[Item routing](offensive-items-design.md#original-rules)

**Confirmed (remake engine).** The manual Attack regression initially offered a living, in-range
neutral opponent as enabled. The default Domain physical rule now applies the manual grid's
neutral gate to both its target list and target validation. Selection rejects the neutral
opponent with `physical-target` and keeps the same snapshot. A distinct ordinary opponent
remains eligible and takes its single prepared hit during scene delivery. The neutral gate
belongs to the manual Attack path. Automatic selection keeps its own roster and admission.
[Physical rule](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2PhysicalAction.cs) ·
[Physical regression](../../tests/Sf2.Remake.Engine.Tests/BattleActionChoiceTests.cs)

**Confirmed (remake engine).** Query, selection, Back and target rejection preserve the live
battle, including both RNG streams and inventory. HEAL 1 stays enabled under Silence when
affordable. Back retains the provisional stop, and confirming the cast prepares a scene with
no reaction or construction draws. The action message acknowledgement moves MP from 20 to 17.
Repeating that acknowledgement is rejected, and settlement keeps the wounded ally at 9 HP.
The later Silence lifecycle owns its own main RNG draw. The normal HEAL control retains the
staged MP and HP effects. [Silenced and canceled HEAL](../../tests/Sf2.Remake.Engine.Tests/SilenceSessionTests.cs) ·
[Ordinary HEAL scene](../../tests/Sf2.Remake.Engine.Tests/BattleSceneTests.cs)

For a zero-MP holder, the chosen offensive consumable at slot 2 leaves its duplicate in slot 0.
Confirm publishes the exact slot consumption and the construction main seed, keeping target HP
unchanged until the scene reaction. Repeated Confirm is rejected during the active scene.
Completing the scene produces one damage event, preserves the compacted pack and leaves the
thinking seed and MP intact. [Offensive item checks](offensive-items-design.md#engine-behavior-checks) ·
[Choice](../../src/Sf2.Remake.Application/Runtime/Battles/BattleChoices.cs) ·
[Confirm](../../src/Sf2.Remake.Application/Runtime/Battles/BattleCommandDispatcher.cs) ·
[Resolution](../../src/Sf2.Remake.Domain/Battles/Rules/BattleActionResolution.cs) ·
[Scene delivery](../../src/Sf2.Remake.Application/Runtime/Battles/BattleSceneContinuation.cs)

Reproduce with `uv run sf2 verify engine` after the
[locked SDK setup](../development-and-verification.md#locked-net-workflow). For the focused
selection filter the engine project to `BattleActionChoiceTests`, `SilenceSessionTests`,
`AttackItemSessionTests`, `BattleSceneTests` and `EngineSessionTests`. The original natural reach
of these controlled states and original animation/input timing remain **Unknown** in this review.
The next slices own casualties, rewards and status lifetime.

### Rule author workflow and diagnostics

Start from the implemented contract and an existing example in the four production assemblies:

| Author's change | Contract and example | Selection |
| --- | --- | --- |
| HEAL eligibility, targets, recovery or award preparation | [`IHealingRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IHealingRule.cs), `Gameplay/Authored/AuthoredHealingRules.cs` | Pass the implementation as the healing argument in `SessionRules`; the finite action adapter uses that same object. |
| Physical, item or Stay offers/targets/preparation | [`IBattleActionRule`/`IPhysicalActionRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IBattleActionRule.cs), `Gameplay/Sf2/Sf2PhysicalAction.cs`, `Sf2ItemAction.cs`, `Sf2StayAction.cs` | Bind the corresponding constructor argument. Keep query, confirm and physical estimate/preflight on the selected implementation. |
| Automatic priority/decision | [`IBattleDecisionRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IBattleDecisionRule.cs), `Gameplay/Authored/AuthoredBattleDecisionRules.cs` | Bind the content's `BattleStrategyRef` once in the explicit factory's decision list; unknown/duplicate bindings reject at start. |
| Credit, counters, gold or later growth | [`IBattleProgressionRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IBattleProgressionRule.cs), `Gameplay/Authored/AuthoredBattleProgressionRule.cs` | Pass `progression:`; preserve the separate credit and live post-scene growth calls. |
| Victory/defeat/hook and recovery/return choice | [`IBattleOutcomeRule`](../../src/Sf2.Remake.Domain/Battles/Rules/IBattleOutcomeRule.cs), [`IOutcomeReturnPolicy`](../../src/Sf2.Remake.Application/Runtime/Exploration/IOutcomeReturnPolicy.cs), `Gameplay/Authored/AuthoredOutcomeReturnPolicy.cs` | Pass `outcome:` and/or `outcomeReturn:`; common programs, scene/queue and staged publication remain the consumers. |
| Story branch, call, flag, text and wait | [External typed-program authoring](../application/session-and-programs.md#authoring-conditional-programs) | Change admitted JSON and restart. Both demo files run through `AuthoredStory()` without changing runner or view. |
| Source-only retired scratch compatibility | [`ISourceStoryPolicy`](../../src/Sf2.Remake.Application/Runtime/Exploration/ISourceStoryPolicy.cs), `Gameplay/Sf2/Sf2StoryPolicy.cs` | `sourceStory:` selects the named policy. `AuthoredStoryPolicy` rejects this family; it is not a custom-opcode extension language. |

Implement a C# rule under the existing `Domain/Gameplay/Authored` or `Application/Gameplay/Authored`
module as appropriate. Reuse numerical/state primitives and an admitted reaction/presenter family.
The rule receives immutable state and returns only the contract's finite candidate. It must not keep
future state/RNG in object fields or mutate the session. Ordinary integer widths, deterministic
ordering and the separate seed channels still matter. Unsupported effects require a separately
scoped capability change; deleting a capability guard or returning a source-name string cannot add one.

Add an explicit factory in [`RuleCompositions`](../../src/Sf2.Remake.Application/Gameplay/RuleCompositions.cs).
For example, a new HEAL implementation can use
`new("my-game", new MyHealingRule(), SourcePhysical(), SourceItem(), SourceStay(), sourceStory: new Authored.AuthoredStoryPolicy())`.
Other optional constructor arguments select the seams above. Their defaults remain SF2; choose each
intended variant explicitly. A project author changes `ForGame()` to that factory for the ordinary
host, or passes it to `GameSession.Start(source, rules)` in a behavior test. The same composition is
retained throughout the session. Content's `ruleProfile`, package IDs and strategy keys do not discover
or instantiate C# classes. There is no runtime environment switch or mutable policy setter.

Write small engine assertions for changed valid actors/states/content, not just the demonstration
endpoint: query/confirmation agreement, allowed candidates, exact RNG/commit boundaries, malformed or
throwing selected rules, and stale/duplicate completion. Run the affected engine tests and adapter
build with the [protected locked workflow](../development-and-verification.md#locked-net-workflow).
Build the existing Godot project in Debug, then restart the ordinary host with its admitted input.
Rebuilding does not replace a running session's rules; JSON is read/admitted once as well, so content
edits also need a fresh start. Use the existing short observer for the affected presenter/flow.
Restore the intended default factory and rebuild before freezing a source-default candidate.
No new assembly, language, installation, view setter or probe case is needed to choose a factory.

Diagnose at the boundary that owns the failure:

| Result | Meaning and next inspection |
| --- | --- |
| ContentError before start | Inspect package shape, all references, provenance/profile and start input. A rule cannot repair rejected Content. |
| IllegalCommand | Inspect the current envelope session/revision/actor, selected action/destination/target and enabled/reason query. A previous query is not authority to confirm. |
| UnsupportedCapability | Inspect the precise rule or consumer capability: source accounting, admitted spell/item/status, source story context or missing private scene binding. Keep the guard and unmet boundary explicit. |
| InvariantFailure with rule identity/operation | Inspect the selected implementation and finite result at the named commit seam; source-story diagnostics also name the exact program/PC. Earlier committed effects, live token and caller context remain. Exception details are not published. |
| AdapterError | Inspect actual projection/resource/delivery and adapter errors. A pending completion token remains pending; do not report successful delivery to unblock it. |

## Battle State and Numerical Rules

The engine implements internal Domain RNG, ordinary priest healing arithmetic, turn-order generation
and Manhattan action range, with a dedicated engine unit project and scoped verification entries.
`Gameplay/Sf2/PhysicalStrikeRules`, `BattleRewards` and `Sf2PhysicalAction` own ordinary physical construction,
settlement and atomic state transition. `Sf2PhysicalAction` constructs at most three source-ordered
hits on temporary HP, carries sticky reaction decisions and aggregates one ally award before publication.
Both player commands and `EnemyPhysicalDecision` use the same session-selected physical calculator; `BattleActionCommitter` is
the single publication/queue-consumption mechanism. Automatic advancement catches failures at each
enemy ACTION, preserving earlier commits and retaining the failed enemy's queue entry. The semantic
attack-then-approach strategy scores all reachable physical targets in reverse processing order and uses
shared `PhysicalTargetRules` for signed raw-priority cohorts, class selection and movement ties.
The existing class definition supplies source identity only for admitted named classes; missing
identity rejects a reached critical comparison. Regular movement fixes the class table; content
cannot supply an independent rank. Source thinking, scoring and selection have one production owner.
`AttackThenApproachAi` sequences that decision and its zero-target continuation: unavailable
HEAL1/SUPPORT fail, then MOVE1 succeeds with movement or origin Stay. `Gameplay/Sf2/AiMovementRules` owns source stable cost and radius station selection;
shared `BattleMovement.Walk`/`MoveString` retain the decreasing-cost route primitives used by movement
and source pursuit/standby. The existing movement commit and action publisher apply
the chosen destination once. MOVE1 draws no RNG and leaves last-target memory and resources unchanged;
physical rewards are required only on the reached attack branch. The authored
`AttackThenApproachAi` profile requires a complete set of target costs in 0–127.
Source enemies use the ordered pursuit rule below. Private region activation retains the bounded [private-entry contract](../content/profiles-and-trust.md#private-initialized-common-battle).
Shared strike/reward functions remain the calculation owners. Semantic observations carry both actor and target for reversal. Dead combatants retain
identity/HP/kill-and-defeat accounting but have no
battlefield position; occupancy and presentation read that authoritative state.
The [current M1 boundary](../../../docs/decisions/0019-state-and-content-driven-remake-engine.md#current-m1-implementation)
adds movement/cancellation, common session/content admission and connected authored battles.
Profile-specific snapshots, fixed import checks, endpoint handlers and old Godot battle dispatch
were retired with the reference runtime at
[M5](../../../docs/decisions/0019-state-and-content-driven-remake-engine.md#current-m5-implementation);
The [historical audits](../evidence/retained-comparisons.md#historical-implementation-and-audits) retain their exact old claims. Current responsibility and capability owners govern further work. Public/private trust and the accepted composed 8D/H4
milestone remain distinct from the unsupported broader capabilities in this migration.

Encounter deployments own explicit `BattleFaction` and unique integer `ProcessingOrder`; intrinsic
actor definitions and session starts do not duplicate those roles. The definition sorts deployments
once for stable round RNG, AI candidates and adapter selection. Runtime actors derive faction/order
from their deployment; queue entries identify actors by `ActorRef` with a nullable sentinel. Faction drives
healing/opposition/rewards independently of order. Deployments also own `BattleControl` separately from
`BattleStrategyRef`; intrinsic actor definitions carry neither assignment. Player requires no strategy;
automatic actors select an immutable content key resolved in `SessionRules` before start. Private source orders remain
SourceOrders and use the bounded source standby/activation/set6/set7 continuation. Shared deployment validation at Content
admission and reusable start preserves ally/player and enemy/automatic bounds plus physical/spellbook/
MOV requirements. All encounters, including unreached/dead deployments, bind against the selected composition. The
advancer invokes the resolved decision without policy-name switches or a missing-binding Stay fallback. The native view projects each actor’s current AI memory and immutable source anchor; there is no second control copy.
Actor definitions separately own numerical `Agility` (0–127) and boolean `ExtraRoundAction`.
Live-start capacity and shared generation consume explicit eligibility; only private Content decodes
the raw source byte's low seven bits and high-bit eligibility. The ordinary three draws and optional two draws at the
truncated five-sixths basis retain source arithmetic and signed sentinel ordering. The existing
advancer consumes both entries without an additional scheduler or physical double/counter changes.

`PhysicalCriticalRule` owns the two supported immutable chance/bonus definitions; Content selects
one from explicit semantic fields rather than a packed prowess number. Every actual hit, including
reversed counters, reads its attacker's selected rule. The scalar strike calculator already takes
mathematical operands and remains unchanged, as do its private source mappings. Other
physical fields retain their existing semantic ownership; no generalized profile system is introduced.

`BattleTerrain` holds immutable surface and independent protection; layout glyphs resolve through
explicit local definitions. `BattleTerrainRules` interprets them for the currently admitted
regular/healer/Centaur/hovering movers and target land reduction. Content/start, preview/commit, AI pursuit/scoring
and physical hits use that owner. Temporary opponent blocking changes only a fresh per-cell cost
array; friendly traversal and occupied stopping remain movement policy. Godot projects surface into
existing placeholder colors without supplying gameplay properties.

`WeightedMovement` consumes decoded signed cell costs, preserving its one first-admission/LIFO bucket
algorithm with logical row boundaries; the original flat-storage probe across a row seam is not
reproduced. Private Content maps the selected raw terrain to these semantic surfaces while retaining
the complete source encounter for later consumers.

### Source enemy pursuit

**Confirmed** in the pinned source. After target selection, `aiCommand_Move` clears
temporary obstructions and builds a reverse cost grid from the target with budget 128.
`BuildMoveString` starts at the mover with a preliminary budget of four. An unreached
origin reads as `FFFF` (−1). Subtracting four clamps the stopping cost to zero.
The first neighbor scan rejects negative cost words and compares finite costs against
−2, so it emits only the `FF` terminator. The caller explicitly sets Stay and
returns success. A reached origin supplies its finite cost to the ordinary descending
walk, including cost 128 at the budget boundary.
[Move-string builder](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefield/buildmovestringfunctions.asm#L315-L536) ·
[MOVE command](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/ai/command/move.asm#L282-L365)

**Confirmed** in the remake. A target can score 255 on the restricted forward grid
and still yield a finite reverse approach. A nonempty approach uses the legal grid
and occupancy to choose a stop. An empty approach completes the action at the
mover's origin. On open terrain a target 64 cost-two steps away produces movement,
while moving it one more step away produces Stay even with a reached neighbor.
[Engine cases](../../tests/Sf2.Remake.Engine.Tests/SourceEnemyAiTests.cs) ·
[Battle41 session](../application/battle41-ancient-tower.md#victory-and-church-return)

### Movement, terrain and occupancy review

[Issue #2199](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2199) covers the
common movement boundary through the admitted Battle26 path. The original evidence includes the
pinned movement-cost table, static player and standby occupancy calls, and the retained controlled
weighted-grid observations. Main Back at the retained preview follows the remake's
[battle menu return contract](../godot/battle-ui-composition.md#main-back-and-movement-reselection).
[Original navigation](../../../docs/design/contracts/battle/battlefield-navigation.md) ·
[Original terrain costs](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/battles/global/landeffectsettingsandmovecosts.asm)

- **Common grid and placement.** The mover class selects the terrain cost, and the budget is twice
  current MOV from the committed turn origin. Actual faction blocks opposing traversal in the
  ordinary grid even when MUDDLE changes offensive target selection. A living teammate's cell can
  be in range but cannot be confirmed as a stop. Dead and unplaced actors do not occupy cells.
  The paired Stone Court cases cross a friendly brush cell with Regular at cost five and Hovering at
  cost four, reject the occupied stop, and reach the same free stop through manual movement and
  automatic physical approach. Both hold the mover's committed position through intermediate
  presentation. Manual range queries and preview leave resources and both seeds intact.
  [Movement rules](../../src/Sf2.Remake.Domain/Battles/Rules/BattleMovement.cs) ·
  [Corridor cases](../../tests/Sf2.Remake.Engine.Tests/BattleMovementQueryTests.cs)
- **Cancellation and live MOV.** Main Back resumes at an in-budget preview with the original
  origin and no return delivery. Reopening and closing the menu spends no extra budget. Removing
  a MOV ring can make the preview unaffordable. Main Back then reverses the validated preview
  path, retains the ring change and allows reselection from the origin with current MOV. The
  ring case observes the reverse delivery, original placement and unchanged seeds.
  [Equipment and movement cases](../../tests/Sf2.Remake.Engine.Tests/AttackItemSessionTests.cs)
- **Source automatic routes.** Standby propagates terrain reach separately from its occupied-stop
  check. Its decreasing-cost walker can retain an earlier direction and deliver an actual path
  costing more than the stop's propagated cost. A varied MOV 2 standby case reaches a free
  cost-four stop by a cost-five route through an occupied brush tile. The decision previously
  failed with `decision-rule-failure` because admission substituted the ordinary opposing-occupancy
  grid for the standby grid. Carrying the selected grid permits admission to reconstruct the exact
  route with current terrain and MOV. The continuation places the actor only at the free stop
  and consumes no additional RNG. The existing fixed-slot cases still pursue the living slot and
  Stay after death cleanup. Unknown or never-placed bindings remain outside the admitted MUDDLE 2
  profile.
  [Standby regression](../../tests/Sf2.Remake.Engine.Tests/SourceEnemyAiTests.cs) ·
  [Fixed-slot cases](../../tests/Sf2.Remake.Engine.Tests/MuddleConfusedTurnTests.cs) ·
  [Movement delivery](../../src/Sf2.Remake.Application/Runtime/Battles/BattleMovementContinuation.cs)

Run `uv run sf2 verify engine` for the authored corridor, equipment, standby and fixed-slot cases
and the retained weighted-grid comparisons. These engine observations cover logical placement and
delivery. Original runtime coverage of the specific standby crossing, its natural-story exposure,
and wider route equivalence and rendered timing remain **Unknown**.

## Ordinary Medical Herb battle action

The common battle session accepts `SelectItem(slot)`, `SelectTarget(actor)` and `Confirm`
from ordinary action choice. `Cancel` returns to provisional movement. Item reselection
clears the previous target. Invalid slots, empty inventory, unsupported item effects,
dead/opposing/out-of-range targets and failed reward/growth admission publish no partial
movement, HP, inventory or RNG change. Reusing an old command envelope cannot consume twice.
The shared target validator measures from the provisional destination, including self-targets.

`BattleActorState.SourceLoadout` is the live ordered four-slot loadout. Definition loadouts
supply initial content only; explicit `BattleActorStartInput.SourceLoadout` carries later
state. Growth retains that live inventory while changing learned spells, and `BattleOutcome`
passes it into the exploration party on both victory and defeat. Resource resets heal HP/MP
without replenishing items. `item-consumed` records the original item word in `Before` and
the chosen zero-based slot in `After`; the resulting snapshot exposes the arranged inventory.
HP recovery now executes through the [Medical Herb scene](../godot/battle-scenes.md#medical-herb-scenes),
after construction has consumed inventory. EXP/growth and turn release wait for their scene commands.
Application owns single-side target/actor switching; SFX113 and the source NONE/Nothing selection do
not imply fairy or physical recoil draws. There is no separate inventory service or field inventory UI.

### Original source and effect boundary

**Confirmed static:** the pinned SF2DISASM revision
`c834c652b6862bc5679fd7f69a38a7093206efc6` supplies these dependencies beneath `disasm/`:

| Source / symbol | Consumed rule |
| --- | --- |
| `data/stats/items/itemdefs.asm`, item 0 at `table_ItemDefinitions` (`0x16EA6`) | Medical Herb is CONSUMABLE, with no equip effects; use spell HEALIN-1 and item range 0–1. |
| `data/stats/spells/spelldefs.asm`, HEALIN-1 | Base ID 16, MP cost 0, teammate healing, range 0–1, radius 0, power 10. |
| `code/gameflow/battle/battleactions/useitem.asm`, `battlesceneScript_UseItem` (`0xBBB8`) | Select the held item definition, unpack use spell and delegate to its spell effect. |
| `castspell.asm`, `spellEffect_Heal`; `calculatespelldamage.asm`, `AdjustSpellPower` (same battleactions directory) | Recovery is `min(power, missing HP)`. Item actions skip the spell-only promotion multiplier. HEALIN recovery has no variance draw. |
| `earnexp.asm`, `battlesceneScript_CalculateHealingExp`; `giveexpandgold.asm`, `battlesceneScript_GiveExpAndGold` | Ally healer classes contribute `min(25, max(10, floor(25 * recovered / maxHp)))`; other classes contribute zero. Same-side actions skip battle halving. Two range-16 draws add/subtract one on zero, with final minimum one. |
| `breakuseditem.asm`, `battlesceneScript_BreakUsedItem` (`0xBBE6`); `code/common/stats/itemstats.asm`, `RemoveItemBySlot` / `RemoveAndArrangeItems` | Non-equipment consumes without a break roll, shifts subsequent full item words down one slot and appends NOTHING (127). Identity lookup masks the low seven bits; retained words preserve flags. |

The [item-definition](../../../docs/design/contracts/party/item-definition-data.md),
[spell-definition](../../../docs/design/contracts/party/spell-definition-data.md),
[spell-resolution](../../../docs/design/contracts/battle/spell-resolution.md) and
[action-construction](../../../docs/design/contracts/battle/battle-action-construction.md) contracts
own the accepted boundaries. **Confirmed native:** the
[original herb observations](../../../docs/research/chapters/grans-opening/map3-messenger-acceptance.md#native-herb-observation-and-completed-branch-recovery)
and winning continuation record the reached item/slot/HEALIN/consumption family. Their bounded
HP facts include 6→11, 9→12, 3→12 and 4→11; these are missing-HP clamps, not four different
item powers. `MedicalHerbTests` checks those minimal facts separately from controlled RNG cases.
It does not relabel authored tests as an original trace replay.

Private Content admits Medical Herb and the separately bounded [Seed/Antidote extension](#finite-purchased-supplies-and-detox1) into this item family.
Other carried item IDs remain visible but reject as `item-effect`; equipped weapons are
not herbs. The current class model admits PRST/VICR/MMNK healing EXP and the existing non-healer
classes. [Promotion](../application/church-promotion-design.md#master-monk-promotion),
[recovery items](recovery-items-design.md), equipment, Give/Drop and field/battle saves use their
current bounded owners; this original herb baseline does not expand them. AI healing-item
choice remains outside this baseline. Exact original presentation timing remains Unknown. This does not close the
continuous H4 milestone or establish successful native-original cancellation.

## Authored battle Give and exchange

**High rigor agreement (#1363):** two live loadouts, current equipment contributions, movement
and resumable action completion share existing authorities. Implement standalone opted-in Give
with donor-slot, adjacent-recipient and full-pack return-slot selection. Confirm publishes the
finite mutation; authored feedback resumes into ordinary STAY completion exactly once. Cancel
before confirmation is free. Reuse SourceLoadout, BattleEquipment and GameSession, without a
second inventory authority. Acceptance is changed-state rule/session tests, actual adapter build,
one ordinary-input transfer/exchange witness with later equip/use/control, and exact-head CI.

**Confirmed (static):** pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`disasm/code/gameflow/battle/battlefunctions/battlefunctions_2.asm`
`@CheckItemMenuChoice_Give` through `@EndGiveAction`: ordinary battle Give removes the donor
before adding to the recipient. Exchange saves the selected words, removes donor then recipient,
adds the recipient's saved item to the donor, then the donor's saved item to the recipient.
`disasm/code/common/stats/itemstats.asm` `RemoveItemBySlot/RemoveAndArrangeItems` compacts
following slots and calls `UpdateCombatantStats`; `AddItem` fills the first empty identity slot
and masks to identity/broken bits, so receipt never auto-equips. This is the battle caller's
order; the field caller differs.

`disasm/code/gameflow/battle/battlefield/buildactionrangegrids.asm`
`BuildSpellRangeGridForItemGive` uses the teammate grid and `SpellRange1`;
`disasm/data/stats/spells/spellranges.asm` defines offsets (0,1), (1,0), (0,-1), (-1,0),
excluding self/diagonals. `buildtargetsarray.asm` filters zero HP, neutral activation bit and
unplaced coordinates. The completed Give writes STAY and exits player control.

Only the giver needs [player control](../../../docs/design/contracts/battle/battle-functions-control-flow.md#actor-and-controller-route).
A living, deployed adjacent ally can receive or return an item while muddled, asleep or stunned.
Give preserves the recipient's status, validates both status words and loadouts, and checks both
selected items for equipped curses. Movement stays provisional until commit. Result text is authored.
Standalone content excludes cursed, ring and broken items, field services and frozen profile changes.
Connected bindings own private admission and persistence. Carrying grants no use or equip rights.
**Unknown** original reach, presentation, timing and wider status behavior. #1047 and #638 remain unchanged.

### Connected battle Give agreement

**Standard implementation (#1647), retaining High inventory/save consistency:** product New Game and
Continue admit the existing Give transaction for connected Battles01–07 through the explicit opening
binding. Its catalog reuses admitted field carry identities: ordinary ATT-only weapons, exact
`CONSUMABLE` records and Mithril. Carryability grants neither Equip nor Use. Rings, cursed equipment,
broken words, unselected identities and other equipped effects reject before any transfer. Both live
four-slot loadouts, current base ATT, target adjacency and selected words remain authoritative.
The standalone opt-in and field-only controlled bindings are unchanged; battle Drop is separate.

The pinned Give caller above checks equipped curses on both selected words; its unsellable check is
in Drop, not Give. This finite catalog does not implement general cursed-item handling. Equipped
ordinary weapons may be transferred/exchanged; removal refreshes current ATT/range, receipt is
unequipped, and current progress carries the same loadout. Preview/cancellation/rejected stale offers
are free. Confirmation publishes once; actual result reveal/acknowledgement runs exactly one existing
Stay suffix. Receipts, Deals, gold and gameplay seeds do not change in the transfer prefix.

Acceptance uses actual engine behavior for ordinary/full transfer, cancellation, illegal slots,
no recipient, stale offer, restricted items, equipped removals, later Equip and exactly-once suffix;
v2 record restore at settled Movement, actual attack/victory, field custody and field save/restore.
The record codec runs in memory and does not prove disk I/O. The
[connected native recipe](../development-and-verification.md#connected-battle-give-observation)
checks ordinary connected input and localized projection. Later battles, new item effects, original
natural reach/timing and human visual acceptance remain outside this outcome. Four slots bound local
work to O(4); existing actor copy/target query is O(N), with no acquisition or new comparator.

## Private learned summons

SORC uses the shared offensive action, target selection and read-only action-footprint query.
DAO/APOLLO/NEPTUN/ATLAS divide promoted power by the actual eligible recipient count,
then apply source integer resistance, critical and variance rules independently per target.
NEPTUN critical denominator is16; the others use 32. This changes no Godot damage rule.

| Spell | MP1/2 | Power1/2 | Range1/2 | Radius | Resistance |
| --- | --- | --- | --- | --- | --- |
| DAO | 8/15 | 18/40 | 1–2 / 1–2 | 1 | WIND |
| APOLLO | 10/17 | 23/50 | 1–2 / 1–2 | 1 | FIRE |
| NEPTUN | 12/19 | 30/61 | 1–2 / 1–2 | 1 | ICE |
| ATLAS | 14/23 | 35/73 | 1–2 / 1–3 | 1 | NEUTRAL |

**Confirmed** source terms: pinned `c834c652` `spelldefs.asm`, `spellelements.asm`,
`castspell.asm` and `calculatespelldamage.asm`. The existing
[calculation-seam evidence](../../../docs/design/contracts/battle/spell-resolution.md#confirmed-damage-pipeline)
is narrower than natural dispatch. Both source learning schedules and cold saved books
are admitted. DAO1 has the bounded native pilot; higher ranks remain native **Unknown**.
[Promotion, saves and reproduction](../application/church-promotion-design.md#sorcerer-promotion).
