# Battle33 and the restoration of Moun

[Issue #2600](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2600) ·
[Battle32 predecessor](battle32-jaro-moun-approach.md) ·
[Campaign agreement](remaining-campaign-risk-baseline.md) ·
[Feature acceptance](../development-and-verification.md#minimum-sufficient-feature-acceptance)

## Agreement and Phase A decision

**Standard:** validate exploration/display and battle content as separate bounded outcomes,
reusing accepted mechanisms and managed results. Controlled initial parties, flags and retained
state do not need a real Battle32 save. Only a changed transition or persistence contract needs
its own focused check. The [current feature acceptance policy](../development-and-verification.md#minimum-sufficient-feature-acceptance)
supersedes the earlier full-route/native-chain prerequisites. The Phase A preflight defines the
product boundary; its static findings are not natural-play
evidence or permission to select a package. B1 implements forced-party participation. B2 implements
physical MP drain through actual action admission and scene continuation; its controlled native
observation has the limited acceptance recorded below. Chapter composition and managed consumption now have the bounded acceptance below; natural
campaign reach, formal selection and native chapter presentation remain outside that acceptance.

The proposed player outcome is ordinary travel from Battle32's controllable Map74 through
either real Moun entrance; the source battle/exploration admission branch; Frayja's actual
recruitment and gate scene; Battle33's legal outcomes; and a controllable, saveable Moun with
its reachable surface and underground interactions. Include Gyan, Zynk, both shops, church,
painter, picture and Arm of Golem. Opening only the battlefield would expose unfinished
town consumers immediately after victory.

**Accepted staging:** first accept two bounded behavior prerequisites—forced
scene participation and the Shaman's physical MP-drain effect—then compose the chapter on
those accepted mechanisms. Keep the existing reversible Map74 western disclosure before
Map75/Nazca. Open the two Moun entrances and all Moun returns; do not introduce a new boundary
inside a service or cutscene. Nazca, Battle34, Claude recruitment and use of the Arm are out
of scope. Do not clear F433, remove residents, move a church anchor, force a save or substitute
Unsupported for a player-facing frontier. Main-gate decides the prerequisite dispatch/merge
order; Phase A does not independently authorize these code changes.

The inspected accepted predecessor is the **unselected** Battle32 final pair from
`944fd24a44185fb348299f76b27673d61587c867`: 202 members / 434,337,763 bytes,
world 102,855,261 bytes and display catalog 269,899 bytes. Formal selection remains Battle31.
Use the final Battle32 world, scenes, opening inputs and its matching catalog explicitly;
the retained failed-pilot environment recipe is deliberately not a final-pair selector.
Opening HD/Witch roles remain unchanged. Publication and rollback are separate main-gate work.

## Evidence and reproducible input boundary

Original behavior below is **Confirmed (static)** against the registered US source at
`c834c652b6862bc5679fd7f69a38a7093206efc6`, through these accepted owners:

| Original owner | Contract consumed here |
| --- | --- |
| [Initialization and opening](../../../docs/research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) | Entrance predicates, formation, Frayja, gate and before script |
| [Activation and dispatch](../../../docs/research/chapters/moun-nazca-grans/battle33-activation-and-first-turn-dispatch.md) | Sixteen slots, region, spell books, prowess and AI |
| [Outcomes and Zynk handoff](../../../docs/research/chapters/moun-nazca-grans/battle33-outcomes-and-zynk-handoff.md) | Leader/exhaustion results, payment/return and complete after script |
| [Town, painter and Arm](../../../docs/research/chapters/moun-nazca-grans/moun-town-painter-and-golem-arm.md) | F830 population, services, picture, Search and reload flags |
| [Underground, Gyan and Zynk](../../../docs/research/chapters/moun-nazca-grans/moun-underground-gyan-and-zynk.md) | Both setups, recruitment/follower distinction and returning surface |
| [Moun to Nazca](../../../docs/research/chapters/moun-nazca-grans/moun-to-nazca-and-battle34-admission.md) | Real outgoing requests and the retained western boundary |

Phase A remake-consumer observations are **Confirmed (static)** only for the accepted tree above.
They establish supported interfaces or specific missing branches, not original-game facts.
Phase A performed no ROM extraction, SDK/game build, emulator or native run. Geometry and
future resource projections are **Inferred**; natural reach, dynamic paths, presentation and
device behavior remain **Unknown** until their appropriate consumers run.

Reproduce the finite source audit with the registered configuration in the same process:

1. Verify the pinned upstream with `git rev-parse HEAD` and clean status. Resolve its root and
   `derived/canonical-map-import.json` using the local-input owner; do not invent a worktree ROM.
2. Call `checked_canonical(canonical, upstream)`, then
   `OriginalPrograms(canonical, upstream, scene_maps=[31, 39])`. Register Battle33
   `cs_beforebattle.asm`, `cs_afterbattle.asm`, and Map31/39 `mapsetups/s2_*`, `s3_*`, `s4_*`,
   `s6_*` and `scripts.asm`. Compile reachable event, description, script and **both default
   and flag830 initialization** roots. Inspect nested instructions for `native-call` and
   preserve compiler failures; a partially filled `programs` dictionary is not a clean closure.
3. Read only target metadata from the predecessor. The one world/catalog audit confirmed that
   Map31, Map39 and Map75 are absent, all prospective text IDs already exist in world text,
   and the selected display rows for the new local dialogue are absent. Do not dump world,
   PCM, raster payloads or dialogue into reports.
4. Follow the actual readers and runtime callers named below; do not copy the older research
   owners' then-current consumer-gap lists as present implementation status.

The first lowering pass produced 54 entries / 73,934 compact bytes, **including partial
failure**, not a publishable program set. `Map31_33E_EntityEvent4` rejects its direct Yes/No
caller. Remaining native seams are `joinBatParty`, `csub_4D078`'s removed-member notification,
`sub_5D73E`'s explicit portrait and the Arm's `ReceiveMandatoryItem` caller/branch shape.
Those are the retained audit results; the finite B3 picture, Arm and Girl consumers below describe
their current supported boundaries. They do not constitute a new whole-chapter closure.
A separate narrow pass included the four default/flag830 initialization roots omitted from
the first root filter: nine resulting programs / eighteen instructions, no native-call.
These counts are audit bounds, not final producer output sizes. No caller failure was treated
as a passing chapter gate.

## Travel, battle and result closure

| Seam | Required behavior and existing dependency |
| --- | --- |
| Two entrances | Map74 `(3,25)` requests Map31 `(1,12)` Right; `(4,25)` requests `(30,37)` Up. Dispatch the existing candidate warp before ordinary collision; D07C/D07D are not evidence of an unreachable doorway. |
| Admission | F433 set admits Battle33 even with F533 already set, and consumes F433. Clear433 enters exploration. Preserve actual priority in Map74's other encounter scans. |
| Intro | F483 controls before replay. An empty/skipped before still latches intro state. F483 alone does not prove a completed scene. |
| Formation | Source Battle33 crop `(0,0,32,38)`, twelve ally placements, sixteen declared enemy rows. Fresh HP/status handling and sorted active-prefix trimming reuse existing battle entry, after the forced-party seam below. |
| Before | Complete `bbcs_33`, texts2866–2875 and446, real map copies/gate, camera and timed actions. Formal join22, then source forced participation; eventually set831 and clear82. Do not recruit at the Moun disclosure or treat temporary follower82 as joined22. |
| Activation | Region0 is the left rectangle through X18, Y38. Seven declared rows reference it; remaining15 values are sentinels. Initial activation words3000 for Shaman and2000 for others are distinct from HP and actual first-turn decisions. |
| Victory | Living Bowie plus dead leader128 permits leader cleanup; legitimate enemy exhaustion also wins. Preserve end-pass poison and simultaneous-defeat priority. Do not require a particular kill, round, target or final coordinate. |
| Drop | The Mage Staff is on source slot135 / enemy7, using drop bit11. It is not story F11. Preserve actual attack-side custody, full inventory and repeat semantics. |
| After | Complete `abcs_battle33`, texts2876–2894, Object2 rock actor128 and separate Zynk26, interrupted/timed movement and quake. Set833 at the source end. This does not join26 or set follower76. Common result handling joins0, clears433 and sets533. |
| Return seed | Capture the actual first active actor's local position plus the zero crop and facing before the after scene. Cinematic `(11,11)` is not the saved victory destination. |
| Defeat / EGRESS / Wing | Reuse the current dynamic church return policy; Battle33 has no fixed override. Pay the actual spell/item or death loss, revive as required, retain already reached831/22/54. Clear433 on retreat only under the source completed-battle condition. |
| Church31 | Bind the existing source savepoint `(20,8)` Up through `churchSavepointMaps` and `savepoints`; preserve older Map2/15/36 and other admitted anchors. Do not force a new anchor before a battle. |
| Back to field | Both town exits return to Map74; legal return can encounter its existing ordered scans. Preserve completion/unlock flags rather than silently forcing exploration. |

### Frayja's forced participation is a new rule

`mapscriptengine_1.asm:csc51_joinBattleParty` resets the removed-name register to FFFF and
returns immediately when22 is already active, without calling `UpdateForce`. Otherwise it
calls `UpdateForce` to rebuild the sorted active list, tests the first N−1 members for current
HP zero, takes the first dead member, or takes the last
member without testing its HP. `battleparty.asm:LeaveBattleParty` clears that member's active
flag and calls `SetCombatantX(-1)`; it does not change combatant Y/HP, move or hide a scene
entity, or remove its physical sprite/alias. `JoinBattleParty` sets54 for Frayja. Neither flag
write rebuilds the cached lists; joined flags and resources remain intact. The replacement can
be Bowie; the ordinary Caravan rule that excludes the leader is inappropriate. Selection precedes fresh
battle healing. A normal join below capacity already activates22 and makes this seam a no-op.
With a carried13-active party, apply the same source replacement before ordinary sorted
formation trimming; do not guarantee that Frayja survives into the first twelve placements.

`MapPartyMembership.Join` already models the ordinary join/cached-list behavior;
`Deploy` requires caller-selected non-leader relief and does not implement this scene.
`MapPartyMembership.ForceParticipation` implements the source-scene rule with an explicit
removed-member result. The story runner consumes it and can bind conditional text2874 through
existing name resolution. Chapter lowering remains separate. Do not reuse item receipts as
party-replacement state or add a global dialogue
register framework or save format. The current model has no raw-RAM combatant X/Y authority:
express combatant absence through existing logical membership and later battle placement,
without moving the separate scene entity/physical alias or adding a second coordinate state.
Preserve the scene continuation, source cached-list timing and existing resource/retained143 authority.
Test active target, under-capacity join, full party/all alive, first dead, last dead and dead
leader before healing, plus13-active replacement followed by ordinary formation trim. The source
direct inactive-target path also replaces for N≥2, rather than consulting the capacity limit.
Its N0/1 DBF underflow is not a justified ordinary input;
document that original boundary instead of inventing a safe source result.

### B1 mechanism and verification boundary

**Confirmed (engine):** the typed `force-party-participation` instruction carries a member ID;
`branch-removed-party-member` selects a continuation by presence of the last replacement result.
Every force instruction resets that finite result, including the already-active no-op. The
`show-text` operand `useRemovedPartyMember` resolves it through the existing explicit-window
`{NAME}` path, including custom names and display-name bindings. Missing results or conflicting
name/item operands fail explicitly. This transient scene value adds no save field.

The Domain operation returns the pre-write lists only on the inactive path. The runner retains
the same exploration/resource object while changing flags and scene continuation; it does not
move physical entities or aliases. Existing field-control return and battle entry consume the
current membership. B1 does not change ordinary `Join` or `Deploy`. The N0/1 inactive path stops
with `forced-party-size` as an unsupported source boundary, without publishing a replacement.

The actual instruction reader, runner, text delivery and ordinary battle-entry consumer are
covered by `ForcedPartyParticipationTests`. Reproduce the bounded behavior selection with:

```powershell
# From remake/, after the registered environment and locked offline dependency restore.
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~ForcedPartyParticipationTests|FullyQualifiedName~CreedRecruitmentTests.ChoiceSeparatesJoinedDeployedAndCurrentFollowing|FullyQualifiedName~ExplorationTextWaitTests.LeaderNameComesFromCurrentActiveMembershipRatherThanMemberZero"
```

The affected behavior selection passed, and the Release adapter compiled with no warnings or
errors. The offline restore initially lacked the SDK's WindowsDesktop targeting pack; its
registered local copy resolved that failure. A Release-configured restore also rejected the
unchanged Godot lock because it omits the editor reference. The ordinary dependency restore
followed by Release `--no-restore` compilation passed. Both failures remain in task receipts;
locks were not changed. A receipt-array error after the corrected test restore also remains
recorded; its successful restore output was retained and the following compilation used it.

B1 uses only the assigned local task directory (512 MiB total, 1 MiB per evidence log), copied
required offline dependencies and existing installations. No Debug build, Godot/native run,
import, H3, candidate, media work or package selection was performed. Full Battle33 admission,
source lowering, physical MP drain and natural chapter play remain outside this mechanism's
acceptance. Independent review owns integration before the next prerequisite is dispatched.

### Complete enemy and action inventory

| Definition / source ID | Count | Map sprite / body | Book or new behavior |
| --- | --- | --- | --- |
| SHAMAN83 | 1 | 147 /43 palette0 | Wish Staff; AURA2, BLAST3; physical MAGIC_DRAIN, double1/32, counter1/32 |
| DEVIL_SOLDIER23 | 3 | 87 /2 palette2 | Great Axe, BOOST2 book; no invented buff AI |
| MUD_MAN25 | 2 | 89 /7 palette1 | Existing150% critical, double1/16, counter1/16 combination |
| CERBERUS24 | 3 | 88 /14 palette0 | Existing FLAME family and stealth movement |
| NECROMANCER_0 /101 | 1 | 137 /39 palette0 | Mage Staff, FREEZE3; distinct definition/drop from73 |
| BOW_MASTER63 | 3 | 127 /31 palette2 | Assault Shell, strict range2–3 |
| PEGASUS_KNIGHT48 | 2 | 112 /27 palette0 | Chrome Lance, flying mover |
| NECROMANCER73 | 1 | 137 /39 palette0 | Flail, FREEZE3 |

Existing `BattleEquipment.OrdinaryAiLoadout`, `EnemySpellDecision`, healing and offensive
definitions already consume AURA2/BLAST3/FREEZE3/FLAME. In particular the source-family Aura
selection may choose level1 from an Aura2 book; the book is not an instruction to force level2.
BOOST2's presence is not authorization to invent a new ordinary enemy tactic. Check actual
chosen action, rank, MP and result; do not add spell-list strings as a substitute for behavior.

Shaman physical magic drain is a distinct physical effect. Source
`battleactions/attack.asm` skips it after dodge or lethal damage; otherwise it follows ordinary
damage/critical and precedes curse recoil and double/counter scheduling.
`determinecriticalhit.asm` selects the drain ailment at probability1/4 without a damage bonus.
`inflictailment.asm:inflictAilment_AbsorbMp` calls `castspell.asm:spellEffect_AbsorbMp` only for
nonzero target MP: bounded3–5 drain, target loss and attacker recovery with maximum-MP clamp,
then the source status reaction. `earnexp.asm:battlesceneScript_AddStatusEffectSpellExp`
returns for an enemy actor, so the Shaman gains no status-effect EXP. Preserve status,
source-eligible EXP and progressive resources across double/counter reactions. This is not a
learned SPOIT cast or a new AI choice.

**Implemented, behavior-confirmed:** `PhysicalCriticalRule.MagicDrain` binds exactly Shaman's
`CRITICAL_MAGIC_DRAIN|DOUBLE_1IN32|COUNTER_1IN32` from `enemydefs.asm:SHAMAN`.
Demon's different counter1/16 profile is not admitted by this finite addition. Both the private
binding and authored reader consume the same rule. `Sf2PhysicalAction` reuses `MpTransfer`
arithmetic with a physical-resource identity after the impact and before curse recoil; it carries
both actors' current HP/MP into subsequent strikes. `BattleActionResolution` admits the exact
ordered resource pair only for a successful surviving drain strike with target MP, checks the
random draw and both clamped transitions, then continues recoil/strike admission. Ordinary
physical reactions retain their MP invariant and six-reaction ceiling; only a drain-capable
profile adds room for its paired resources. Resources never count as extra strikes.

`Sf2BattleProgressionRule` keeps the ordered damage/kill contributions and adds five status EXP
only for the eligible ally's drain debit, subject to the existing per-action cap and award rules.
Recovery grants none; an enemy Shaman gains no status EXP. Resource quantities are not damage EXP.
`BattleSceneContinuation` advances the actual pair at its current index, keeps the two combatants
displayed during recovery/recoil, and starts another physical animation only for another strike.
`BattleSceneView` uses the actor's absorb message for allies and the drained target's name/amount
for enemies. No SPOIT selector, spell payment, item use, AI choice or save schema is introduced.

`PhysicalMpDrainTests` exercises actual reader/session or source-default action admission and
delivery for trigger/nontrigger, target MP zero/low, recovery cap, miss/lethal hit, existing status,
curse ordering, double/counter progression, enemy rewards and usable subsequent input. Direct
affected verification is `dotnet test tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj
--no-restore --filter "FullyQualifiedName~PhysicalMpDrainTests|FullyQualifiedName~PhysicalCurseTests|FullyQualifiedName~EquipmentItemTests.IndraConstructsOrderedMpReactionsBeforeWearAndReturnsToControl"`
from `remake/`, with the locked SDK/offline environment and isolated outputs. Release adapter
compilation also passes. Initial local failures are retained: a nullable EXP assertion did not
compile; test starts used an invalid status spelling, unsupported enemy/player control and an
uncomposed last-enemy victory. Corrected tests use valid existing inputs/consumers, not broader
production admission. The earlier counter1/16 draft binding was corrected to Shaman's exact profile.

**Limited implementation acceptance; full native plan incomplete:** main-gate accepts the observed
physical-drain behavior, subsequent usable input and protected Godot error-recovery boundary.
The public authored `battle-mp-drain.json` is a controlled
three-actor start with main seed11997748. Ordinary Confirm → Attack → raider target → Confirm
produces one player strike, then an enemy counter: enemy HP60→53, player HP60→56, player MP10→5,
enemy MP2→7, one target-name drain message and return to input. The actual session confirms this
chain. The original full native plan requires the rendered `Swordsman was drained of 5 MP.` message,
the ordered damage/resource updates, no SpellCost/SPOIT and a usable next menu, followed by ordinary Quit.
This authored reader supplies no battle-scene sequences. The unframed physical animation phase
defaults to1/60s; serial socket polling cannot guarantee observing it. Exact two logical animation
visits remain covered by the finite session/continuation behavior check, not a native sample count.
Native samples do not establish actual sprite animation or the contents of unsampled phases.
Use the existing debug desktop/port against this same authored file; `hello` must match the
published Debug assembly MVID, and `observe scene` supplies phase/token/resources/message.
Normal `battle` inputs and the system-menu Quit confirmation own control and exit.

The revised B2 native budget was five launches, each120 seconds, cumulative480 seconds, process
family3 GiB, external evidence8 MiB with receipts128 KiB; dependency/build scratch is512 MiB.
The first three failed before gameplay input. First, a caller selected1280×720 below the existing minimum
and assumed hidden-desktop focus was false. Second, the native-PID Job membership step failed with
Windows access-denied; its receipt cannot identify which Win32 subcall failed. A non-game correction
then confirmed Job inheritance and immediate error cleanup for three processes using the queried
actual Python image, without proving the Godot chain. The sole third native launch used that image
and matched the unchanged adapter MVID, but IsProcessInJob succeeded with membership=false.
No late assignment or gameplay input followed. TerminateJobObject succeeded immediately, but the
held out-of-Job Godot process was only reaped by the110-second timeout cleanup: elapsed110.127s,
error-to-exit108.555s, exit23, timedOut=true, cleanup clean. This fails immediate-error cleanup.
The fourth directly created the registered engine in the limited Job before resume, matched
creation/hello PID and MVID, and observed both damage reactions, MP debit/recovery and the exact
target-name message. Its14 retained scene samples include player56HP/5MP and enemy53HP/7MP.
The caller then failed because it sampled no ActionAnimation phases; this does not establish
whether animations failed or polling missed them. Later next-menu/ordinary-Quit assertions were
not reached. Stop-event cleanup took0.065s; actual exit1, no timeout, Job empty, root signaled,
cleanup clean. The protected engine Job peak was307,400,704 bytes; elapsed5.271s.
The fifth retained the same fixture, seed, nine published Debug files and assembly MVID, with
only a new caller/output identity and the authorized sampling assertion correction. Both ordered
damage results, the resource pair/target-name message and final player56HP/5MP and enemy53HP/7MP
passed. Real subsequent Confirm opened the visible Main action menu; Back returned to Movement.
The caller then failed on `observe audio`'s null result before opening the system menu. This
authored start has no exploration definition or prepared audio: `GameRoot.MountSession` leaves
`_audio` null and `ReadAudioObservationJson` serializes null. The caller incorrectly indexed it;
ordinary Quit was not attempted. This is a missed nullable caller precondition, not evidence of
an audio or physical-drain product failure. The failed caller and all prior receipts remain unchanged.
Its actual exit was1 after stop-event cleanup, no timeout, Job empty/root signaled, cleanup clean,
peak311,021,568 bytes, elapsed5.176s and error-to-exit0.096s. Ordinary exit0 remains unverified.
Total native launch-to-exit upper bound is278.606s. All native stderr logs were empty. Full-family
memory for the first three remains **Unknown**; their launcher-only peaks do not prove the bound.
Keep all five failures, the non-game diagnostics and the prelaunch Python import-name error;
no full native-plan success or further launch authorization is implied.
The same Draft adds an opt-in owned mode to the existing hidden-desktop launcher: it creates the
actual executable suspended through ctypes, lets the existing Job owner configure/verify the real
creation handle, then resumes that creation thread. The prior default Popen/desktop callers retain
their behavior. Two bounded non-game checks passed: normal default exit and owned pre-resume
protection followed by stop-event cleanup (Job empty, process/thread/desktop closed). These checks
do not replace native evidence. Main-gate accepts the actual Godot suspended-creation protection
and error-recovery observations above; ordinary native Quit/exit0 and real sprite animation remain
unverified. This does not establish every generic launcher path or a fix for
[#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577). The rejected Popen desktop-attribute
proposal was never implemented. Shared-tool changes retain their own planner/required-CI scope.
No sixth launch is required for this limited B2 acceptance. Stable battle saves already
carry actor MP through `BattleSaveWire`.

## Moun's reachable exploration contract

**F830 selects population; F533 victory and F833 rock removal do not.** Both Map31 and Map39
need their actual base and F830 setups. Do not populate the surface immediately on victory.

| Surface31 branch | Required consumer |
| --- | --- |
| Base830-clear | Empty normal population, source descriptions and entrances still usable. Battle's temporary rows are not permanent town residents. |
| F830 set | Eleven fixed rows128–138, moving townspeople, priest135, painter136, Arm137 and merchants129/138. Keep original flags/actions/occupancy. |
| Weapon shop12 | Ordered Buster Sword, Great Sword, Javelin, Chrome Lance, Large Axe, Great Axe, Assault Shell, Great Shot, Guardian Staff, Indra Staff, Brass Knuckles, Iron Knuckles. Reuse actual equipment/stock definitions and existing shop service. |
| Item shop27 | Healing Herb, Healing Seed, Healing Drop, Antidote, Fairy Powder, Angel Wing; existing purchase/inventory/cancel return. |
| Church | Existing service at priest135 with real Save/record and dynamic Map31 anchor. Outcome returns must load the applicable F830 setup, not an empty fallback. |
| Ordinary dialogue | Local2032–2042 and descriptions4165–4169; girl's2040 direct bit0 Yes/No branches to2041/2042. The finite Girl caller below is lowered and has a synthetic ordinary-interaction consumer; actual town composition remains pending. |
| Painter | First interaction sets832 before the scene; No loops until Yes, rather than exiting. Complete movement/dialogue2024–2029; later2030/2031 do not replay. On load832 relocates painter to `(30,6)` Left. |
| Picture Search | At `(29,5)` with832: actual explicit portrait52, right side, unmirrored, wait180 and close. Source `sub_5D73E` is not sprite-derived portrait lookup. The explicit key/flags consumer and finite description lowering below are implemented; the actual painting asset binding and natural town reach remain pending. |
| Arm reveal | Zone `(5,2)`, only834-clear: show137 at `(8,3)` Left with SLIDE_IN effect5, then set834 after return. |
| Arm award | Description `(8,3)` requires834 and !835 and menu Search (`d6=0`), not quick C. No returns2023. Yes attempts mandatory item117 among all joined members in source order, including reserve/dead; full inventories retain retry and show2020/2023. Success receipt213 precedes835 and moving137 out of map. Never delete the entity or drop another item. |
| Arm reload | On F830 load,834 with !835 is cleared after painter setup. Item possession,835 and834 remain distinct. Preserve source combinations instead of reconciling them to an invented single truth. |

The mandatory-item operation already exists as `TryAddPartyItem`/`FieldStoryInventory`;
the missing piece is this exact source caller/branch lowering. Verify recipient selection,
receipt and resource updates through the existing consumer before extending it.

| Underground39 / transition | Required consumer |
| --- | --- |
| Base | Gyan24 at `(22,7)`, Zynk26 initially off map and seven residents128–134. Existing merchant is dialogue, not an additional shop. |
| Gyan zone `(18,7)` | Complete2053–2072 and446; ordinary join24 (active56 only below capacity, otherwise reserve), temporary follow and Zynk placement `(4,12)`. Set830 only after scene returns. Joined24 alone does not suppress the830-clear source event. |
| F830 setup | Seven residents, no fixed Gyan row. If !836, init creates Zynk `(4,12)` Up. Do not make this formal membership. |
| Zynk interaction | Under830, complete2073–2076, add follower26, then set76 and836. No joined26 or active58. Handler has no extra836 guard; ordinary talking excludes a current follower. Preserve that distinction and existing alias handling. |
| Residents and Search |2043–2052, door `(4,9)`, ground183 Running Pimento at `(10,10)` and184 Angel Wing at `(19,6)`. Preserve full-inventory/retry/repeat behavior and flags; these are not treasure chests. |
| Two stair pairs |31 `(16,8)` ↔39 `(3,21)` and31 `(27,7)` ↔39 `(14,20)`, with source arrival facings. Gyan's830 changes the surface on rebuild. Persistent follower76 is distinct from the scene-only Gyan following. |
| Town exits |31 left edge →74 `(2,25)` Down; right/bottom →74 `(5,25)` Down. Preserve ordinary74↔78 travel and earlier return seams. |
| Frontier | Keep the accepted reversible west74→75 disclosure. Map75/Nazca/Battle34 are not silently admitted. Moun exits must return input before any later encounter scan or disclosure owns it. |

## Existing consumer reuse and exact implementation candidates

Do not recreate Battle32's retained143/save machinery. `RetainedEnemySlot` resolves admitted
source encounters, rather than a closed numeric whitelist; Battle33's enemy15 Cerberus overwrites
the retained slot naturally. `PrivateWorldEncounterReader.CampaignScenes` already enumerates
every admitted source143 and includes its species/frames for Battle32. Verify33→paid return→
field/battle cold read→joined23 Battle32 reentry and a subsequent absent-slot clear; do not
add a redundant provenance flag or second actor authority. Existing13-active save compatibility
and ordinary battle entry trimming remain applicable. Forced Frayja participation must not
discard carry when rebuilding party resources.

The following identify the staged implementation owners. B1 uses row1 and B2 uses row2; later rows remain
**candidate write paths**, not granted implementation ownership. Recheck current accepted main
and competing writers before each dispatch. Preserve source files below1,000 lines;
`remake_exploration_programs.py` is already999 lines, so extract the touched finite lowering
responsibility rather than adding net growth. New chapter code owns composition, not a new
parser, save format, asset cache or validation framework.

| Order / responsibility | Exact candidate paths |
| --- | --- |
|1. Forced scene participation | `remake/src/Sf2.Remake.Domain/Maps/MapPartyMembership.cs`; `remake/src/Sf2.Remake.Application/Content/Scenarios/StoryProgram.cs`; `remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs`, `ExplorationState.cs` and `ExplorationTextRunner.cs`; `remake/src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs` and its narrow `ExplorationPartyInstructionReader.cs`; `remake/tests/Sf2.Remake.Engine.Tests/ForcedPartyParticipationTests.cs` |
|2. Physical MP drain | `remake/src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs`; `remake/src/Sf2.Remake.Domain/Battles/Rules/BattleActionResolution.cs` for actual action admission; `remake/src/Sf2.Remake.Domain/Gameplay/Sf2/PhysicalStrikeRules.cs`; `remake/src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2PhysicalAction.cs`, `SupportSpellDefinition.cs` and `Sf2BattleProgressionRule.cs`; `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs` and `AuthoredScenarioPackageReader.cs`; `remake/src/Sf2.Remake.Application/Runtime/Battles/BattleSceneContinuation.cs`; `remake/game/src/Battles/BattleSceneView.cs`; new `remake/tests/Sf2.Remake.Engine.Tests/PhysicalMpDrainTests.cs` and `remake/content/authored/battle-mp-drain.json`; `remake/game/src/Localization/GameText.Keys.cs`, `remake/game/localization/en.po` and `zh_CN.po` |
|3. Finite scene/lowering | New `src/sf2tool/remake_battle33_programs.py`; `src/sf2tool/remake_exploration_programs.py`; `remake/src/Sf2.Remake.Application/Content/Scenarios/CaravanServiceInstructions.cs` for explicit portrait flags, with the existing runner/reader paths above |
|4. Encounter/assets/composition | `src/sf2tool/remake_exploration_battles.py` finite33 / `BATTLE_INSIDE_MOUN` registration; new `src/sf2tool/remake_battle33_content.py`; `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs`; `remake/src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs`; `src/sf2tool/verification_engine_paths.py` exact producer/helper registration only |
|5. Actual content consumers | New `remake/tests/Sf2.Remake.Engine.Tests/Battle33ContentTests.cs` and `Battle33RulesTests.cs` in the same directory; existing shared behavior assertions only when the prerequisite changes their behavior |
|6. Guidance and owner | `remake/src/Sf2.Remake.Content/Scenarios/PrivatePostVoyageGuidance.cs`; `remake/game/src/Localization/GameText.Guidance.cs`; `remake/game/localization/en.po`; `remake/game/localization/zh_CN.po`; `remake/tests/Sf2.Remake.Engine.Tests/PostVoyageGuidanceTests.cs`; this document and `remake/docs/application/objective-guidance.md` |

If shared MP-transfer arithmetic needs extraction, resolve write ownership of
`remake/src/Sf2.Remake.Domain/Gameplay/Sf2/SupportSpellDefinition.cs` first. A further projection
change beyond the named continuation/view, or a different story-state carrier for the replacement
result, requires a concrete consumer finding and precise path expansion; these are not blanket
writes to adapter, persistence or protocol code. Prefer existing ordered resource reactions and
named text substitution. New tests must exercise these behaviors, not test the producer,
planner, probe or report generator.

Stage the content in this order: accepted prerequisites → finite helper lowering with no
remaining native-call → Map31/39 full profiles and services → encounter33 and scene/species →
all dialogue/catalog/portrait bindings → real entrance substitutions and guidance → actual
reader/session checks and only the affected adapter observations. This is a dependency guide,
not a requirement to replay all stages for each fix. Do not open a route while its
required consumer is still Unsupported. Keep older packages' guidance at their own boundaries.

### B3 explicit-portrait consumer boundary

**Confirmed (engine, synthetic content):** the finite `open-service-portrait` instruction accepts exactly `op`, `portrait` (0–55)
and `flags` (0–255). It cannot also select an entity or event speaker. It reads into the
existing `OpenServicePortrait`, whose optional typed flags default to zero for the
existing Caravan callers. The runner forwards those flags to the existing explicit-key
portrait service. A registered open window remains unchanged until close; the instruction
does not replace it or reset its service counters.

`MounStoryPresentationTests` uses project-authored synthetic portrait data through the
actual authored reader and `GameSession`. It verifies explicit key52 with flags0,
128 (right, unmirrored) and192 (right, mirrored), the180-tick wait, existing-window preservation,
close and restored ordinary input. The companion narrow regression is
`ServiceGreetingTests.CaravanMessagesSelectTheirOwnPortraitAndReturnThroughTheActualCaller`.
Reproduce from `remake/` after loading the registered environment and a locked offline restore:

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj --configuration Release --no-restore --filter "FullyQualifiedName~MounStoryPresentationTests|FullyQualifiedName~ServiceGreetingTests.CaravanMessagesSelectTheirOwnPortraitAndReturnThroughTheActualCaller"
```

The four new behavior cases and both existing Caravan cases passed in bounded Release runs.
The first offline restore failed on three additional SDK8.0.27 targeting packs (NETCore,
WindowsDesktop and AspNetCore); the same authorized offline source supplied them. The initial
test compile's missing namespace and the synthetic fixture's rejected empty text are retained
as completed failures. Their corrections changed only the new test, and its four failed cases
were rerun. The reader's nonempty-text rule and package locks were preserved.

The task used15 offline packages (176,869,174 bytes), isolated Release output and the existing
SDK; cumulative SDK/test execution was22.11 seconds, with a999,051,264-byte peak under a1GiB
Job limit. Every process family was reaped. No aggregate suite or native launch ran.
That consumer prerequisite did not lower `sub_5D73E`; the finite lowering below now consumes
the same instruction. Neither slice binds the actual painting asset, exercises Godot pixels
or admits the full Moun chapter. Catalog, package selection, shared story state and save format
remain unchanged.

### B3 finite picture-description lowering

**Confirmed (static and synthetic engine consumer):** the existing `graphics_helper` admits
only Map31's `sub_5D73E` with its complete seven-operation shape and portrait equate52.
A changed shape raises `Moun picture portrait helper changed`. It emits only
`open-service-portrait`52/128; the existing caller lowering retains wait180, portrait/text close
and `end-map-script`. The999-line main compiler and the accepted reader/runtime are unchanged.

The pinned source is `c834c652b6862bc5679fd7f69a38a7093206efc6`. The finite read consists of
`disasm/sf2enums.asm` and Map31 `mapsetups/scripts.asm` / `s4_descriptions.asm`.
After checking the registered source remote, exact commit and clean selected files, reproduce
with the existing Python environment, the current checkout on `PYTHONPATH`, and `upstream`
set to that verified read-only source root:

```python
from sf2tool.remake_exploration_programs import OriginalPrograms
from sf2tool.remake_exploration_search import _description_program

compiler = OriginalPrograms(
    {"resources": {"standaloneScriptPrograms": [], "initSourcePrograms": []}}, upstream
)
for name in ("scripts.asm", "s4_descriptions.asm"):
    compiler.register_file("disasm/data/maps/entries/map31/mapsetups/" + name)
entry = _description_program(compiler, "Map31_DescFunc0")
programs = sorted(compiler.programs.values(), key=lambda program: program["id"])
```

This uses project-authored empty program registries and the pinned source, not a canonical
world export. Its reachable closure is four programs / thirteen instructions with no native
operation: F832-clear returns, F832-set calls the picture scene, then both return through
the existing description wrapper. The normalized output directly equals `PictureSearchPrograms`
in `MounStoryPresentationTests`; the test exercises those instructions through the actual
authored reader and `GameSession`, using synthetic visuals and a faced description at29,5.
Both menu and quick Search preserve flags/resources, hold the picture for180 ticks when832
is set, close both windows, empty the nested caller stack and restore ordinary movement input.

The finite closure ran once (193,127 source bytes including the preparatory static read;
1,828 output bytes). Locked offline restore and the six affected Moun behavior cases passed;
run the preceding test command with filter `FullyQualifiedName~MounStoryPresentationTests`.
This proves the finite source-program/consumer agreement, not production map selection,
coordinate-table composition, actual painting pixels or natural painter progression.

### B3 finite Arm Search caller

**Confirmed (static and synthetic engine consumer):** `inventory_operation` admits the
Map31 description's `jsr ReceiveMandatoryItem` only for item117, option0, `btst #0,d0`
and `bne.s byte_5D5FE`. It reuses the existing non-forced `try-add-party-item`, receipt213,
music/input and close sequence. The success tail is separately locked to set835,
entity137, `MoveEntityOutOfMap` and `bra.s loc_5D606`; it emits `move-off-map` before
the compiler's generic hide fallback. Changed result or return shapes fail explicitly.
The existing Map06 option0 path, main compiler, reader, runtime and option1 service are unchanged.

The sole finite source run used pin `c834c652b6862bc5679fd7f69a38a7093206efc6` and only
`disasm/sf2enums.asm` plus `disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm`.
After verifying the registered root's remote, exact pin and clean selected files, reproduce
with the preceding Python recipe, registering only `s4_descriptions.asm` and requesting
`_description_program(compiler, "Map31_DescFunc1")`. The complete reachable output has
six programs /32 instructions and no native operation. Its normalized JSON equals
`ArmSearchPrograms` in `MounArmSearchTests`; the run read168,810 bytes cumulatively,
emitted4,890 bytes, and completed in0.311 seconds with an8,495,104-byte process-family peak.

`MounArmSearchTests` passes those finite instructions through the actual authored reader
and `GameSession`, using project-authored text, silent audio and visuals. Ordinary menu
Search at8,3 runs the description; quick Search does not. F834-clear and F835-set return
without awarding, and No returns2023 without changing flags, inventory or the Arm.
Full joined packs take2020/2023 without a mandatory-discard wait; a legal ordinary item
drop enables a later Search retry. Reversed actor storage still selects the first joined
member with space, including a dead reserve; unjoined space does not qualify.

Success grants117 once, exposes receipt213, waits for item music and two input boundaries,
then sets835 and changes only the Arm's four motion coordinates to0x7000. The real session
retains its entity, visible property, aliases and current-entity list. Both caller frames
return, the text window closes, subsequent Search does not duplicate the item, and ordinary
movement remains available. The population here is synthetic: it proves the retained alias
operation, not the full F830 population, reveal/reload scene or natural map reach.

Run the preceding bounded locked Release command with this narrow filter:

```text
FullyQualifiedName~MounArmSearchTests|FullyQualifiedName~NewGransealReturnTests.GiftUsesFirstJoinedCapacityIncludingDeadReserveAndFailureCanRetry|FullyQualifiedName~MandatoryItemReceiptTests.UnjoinedCapacityAndOrdinaryFullPackDoNotBecomeMandatoryReceipts
```

The nine Arm cases and four existing option0 cases passed. Four completed unsuccessful
runs remain retained: an initial fixture admission failure, its `discard-item-unsupported`
diagnosis, zero-speed rejection, and an unrelated inherited map's missing encounter.
Corrections stayed in this fixture (remove the unused discard definition, use legal speed,
and retain only its own map/program closure); no reader rule was relaxed. Final tests use
one actual session start, with temporary diagnostic reads removed.
The15 offline packages total176,869,174 bytes and were compared directly against the
authorized read-only lease. Release outputs total30,205,547 bytes; cumulative SDK execution
was38.37 seconds, with824,512,512-byte peak and all process families reaped. No canonical
content export, permanent producer-test system, asset read, catalog/selection change,
Godot/native run or full suite is covered. Actual Arm graphics, original audio, natural
chapter progression and item-menu presentation remain outside this finite consumer.

### B3 finite Girl dialogue and ordinary return

**Confirmed (static and synthetic engine consumer):** the existing direct-prompt responsibility
now lives in `remake_exploration_services.direct_prompt`; the main compiler shrinks from999
to970 physical lines. The helper preserves the admitted optional `tst.w d0`/`bne.s|w` and
`clsTxt`/`tst.w d0`/`bne.s` forms, including the latter's separate declined close/jump.
A one-time comparison against the accepted compiler used project-authored rows for both
forms and produced identical programs, without reading additional original source.

The only new bit-test admission is Map31 `s2_entityevents_830.asm:Map31_33E_EntityEvent4`:
its complete local shape is2040, direct prompt, `btst #0,d0`, `bne.s byte_5D508`,2041,
`bra.s return_5D50C`. A changed shape raises `Moun girl direct Yes/No caller changed`;
other bit-test callers remain unsupported. The original helper's Yes0 and No/Cancel−1
map to the existing `prompt-yes-no` No target. This does not emulate arbitrary registers,
change F89, or add a runtime native fallback. Reader, choice work and entity-event cleanup
are unchanged.

At pin `c834c652b6862bc5679fd7f69a38a7093206efc6`, verify the registered source root's
remote, HEAD and clean selected files, then use the existing read-only Python environment
with the current checkout on `PYTHONPATH` and `upstream` set to that verified root:

```python
from sf2tool.remake_exploration_programs import OriginalPrograms

compiler = OriginalPrograms(
    {"resources": {"standaloneScriptPrograms": [], "initSourcePrograms": []}}, upstream
)
compiler.register_file("disasm/data/maps/entries/map31/mapsetups/s2_entityevents_830.asm")
compiler.compile("Map31_33E_EntityEvent4")
programs = sorted(compiler.programs.values(), key=lambda program: program["id"])
```

The single bounded run read only that file and `disasm/sf2enums.asm`:234,813 cumulative
bytes, three programs /ten instructions, no native operation,1,729 output bytes,
0.310 seconds and8,491,008-byte process-family peak. All targets close within the result.
Normalized output equals `GirlPrograms` in `MounGirlDialogueTests`.

The actual authored reader and `GameSession` consume those programs through ordinary
`Interact`, with a synthetic entity132, text and optional portrait. Tests retain packed
event flags1: face the player on entry and do not restore the earlier facing on return.
They cover Yes, No and conditioned semantic Cancel, entry-held release, closing and return
delay before2041/2042, unchanged F89/834/835 and carried actors, portrait/text close,
caller clearing, restored entity services, repeated interaction and subsequent Move.
Four companion cases retain or close the text window before either branch according to
the two existing direct-prompt contracts. No physical controller B, actual Girl graphics,
random-walk trajectory, live F830 setup composition or natural town route is claimed.

After the bounded locked offline restore, run the preceding Release test command with:

```text
FullyQualifiedName~MounGirlDialogueTests|FullyQualifiedName~ChoiceIntentTests|FullyQualifiedName~MounArmSearchTests.RefusingReturnsControlWithoutChangingArmInventoryOrFlags
```

All14 cases (eight new, six existing) passed on the first SDK run. The initial direct Ruff
check found one103-character line; the corrected check passed and the failure remains
retained. No source closure was repeated. The15 authorized offline packages total176,869,174
bytes and were compared directly to the read-only source. Cumulative SDK time was13.39
seconds, peak810,037,248 bytes, and every process family was reaped. No aggregate suite,
new environment, assets, catalog/selection change or Godot/native run is covered.

### B3 finite Frayja participation and notification

**Confirmed (static and synthetic engine consumer):** `remake_battle33_programs` owns only
the named `bbcs_33` join/helper pair and `csub_4D078` in Battle33's `cs_beforebattle.asm`.
The compiler delegates `joinBatParty` at this exact caller, checks Frayja22 and the following
helper/textCursor2875/nextSingleText continuation, then emits forced participation and a call.
The helper checks the complete sentinel/branch/close/text2874/close/return shape. Changed
shapes fail explicitly; no general register or branch interpreter is introduced.

The helper branches directly to its return when the existing B1 result has no removed member.
Only actual replacement closes the preceding text window, resolves the actual removed member
for2874, waits for normal text completion, closes the window and returns to the caller's next
instruction. The accepted B1 party rule still owns flags, stale party-list cache, resource
preservation and scene entities. This slice does not lower the whole before scene, perform
ordinary recruitment, or bind the real2875 continuation and subsequent831/82 writes.

At pin `c834c652b6862bc5679fd7f69a38a7093206efc6`, verify the registered source root's
remote, HEAD and clean selected files. With the existing read-only Python environment,
current checkout on `PYTHONPATH`, and `upstream` set to that root, the finite closure is:

```python
from sf2tool import remake_battle33_programs as battle33
from sf2tool.remake_exploration_programs import OriginalPrograms

compiler = OriginalPrograms({"resources": {
    "standaloneScriptPrograms": [{"id": battle33.HELPER,
        "path": battle33.SOURCE.removeprefix("disasm/")}],
    "initSourcePrograms": [],
}}, upstream)
rows = compiler.source_operations(battle33.SOURCE, "bbcs_33")
index = next(i + 1 for i, row in enumerate(rows) if row["opcode"] == "joinBatParty")
caller = battle33.participation(compiler, battle33.SOURCE, "bbcs_33", rows, index)
notification = compiler.programs[battle33.HELPER]["instructions"]
```

The single bounded run read only `disasm/sf2enums.asm` and that before-scene source:
120,757 cumulative bytes,0.308 seconds and8,552,448-byte process-family peak. The two caller
and five helper instructions equal `FrayjaCaller` and `FrayjaNotification` in
`ForcedPartyParticipationTests`; the serialized output is747 bytes on the host (704 bytes
before newline conversion). No original text or asset is copied into the authored fixture.

The actual instruction reader and `GameSession` consume the emitted chain with project-owned
text/name data and a bounded continuation. Two cases cover already-active Frayja (no replacement
or2874), and replacement of dead member0 with its custom name. They check blocked continuation
during text/close work, an empty caller stack after return, next ordinary input, flags/cache,
unchanged actor resources, retained enemy143, entities and aliases. The first run passed four
of five cases; the replacement case failed an overly strong whole-world reference assertion.
Existing text input legitimately advances RNG via `PollFieldText`/`CopyTextSeed`; the assertion
now compares preserved gameplay state and retains reference identity only for the no-text path.
Both corrected cases passed on the narrow rerun; the original failed result remains retained.

After the bounded locked offline restore, use the preceding Release command with this filter:

```text
FullyQualifiedName~ForcedPartyParticipationTests.FrayjaCallerReturnsFromConditionalNotificationBeforeContinuing|FullyQualifiedName~ForcedPartyParticipationTests.TypedBranchAndRemovedNameUseTheActualTextDeliveryAndReturn|FullyQualifiedName~ForcedPartyParticipationTests.OrdinaryJoinBelowCapacityMakesForcedParticipationANoopAndKeepsJoinCache
```

The15 authorized offline packages total176,869,174 bytes and were compared directly to the
read-only source. Cumulative SDK time including the failed run is18.612 seconds, peak887,578,624
bytes; every process family ended clean with zero active processes. No source closure was
repeated. Original hardware timing, natural chapter reach, actual presentation, full scene
composition, catalog/package selection and native execution remain unverified here.

The initial clean committed planner selected engine/adapter/public partitions and additionally
`tooling-python` because the finite Python owner was not in `REMAKE_PRODUCER_PATHS`; it had no
unclassified paths. That result and the unexecuted generic `uv run pytest`, normal research
aggregate and local adapter build remain retained. The owner is now registered as one exact
producer path beside Battle32; no pattern, shared-compiler classification or existing partition
is changed. The registry edit itself retains its ordinary gate-wiring selection. Direct Ruff,
scope/private-boundary checks and a new clean committed plan cover this registration/alignment;
the unchanged Frayja product/test blobs retain the preceding source and behavior evidence.
The resulting research-scoped plan has no unclassified paths or `tooling-python`: it selects
engine-unit, adapter-build, research-public, public-core, private-admission-build,
live-inspection-build and h4-comparison-build. Independent exact-head CI and main-gate review
remain required; registration does not claim that these additional local builds were run.

### Chapter composition input boundary

Managed chapter assembly is available with the observation limits below. The finite `remake_battle33_content.chapter_content`
function connects the existing canonical Map31/39 profiles, their F830 variants, source Battle33
route and both Map74 Moun entrances, with recursive program closure checking. It does not
prepare visual assets, publish a package, change the selected entrance or bypass a reader.
The first actual consumer attempt read the registered canonical input (12,000,595 B, accepted
by `checked_canonical`) and the accepted Battle32 candidate world (102,855,261 B).

**Confirmed (current input metadata):** that world has62 maps and32 encounters, but no Map31/39
map definitions or presentation, sprites89/147/174, or portrait52; its package has no
`inputs/battle33` directory. The registered retail library separately lists Map31/39 prepared
atlas/block/layout records, the required enemy bodies and portrait/walking resources. Their
presence does not provide an admitted Battle33 placement/scene/terrain transport or a closed
chapter package. Battle33 transport generation is part of the finite assembly scope, not a
prerequisite input. The composer mounts the existing prepared resource records and preserves
the predecessor's other members; it does not render replacement map, character or audio assets.

The first attempt failed before reading upstream source: a nonnumeric predecessor map ID,
`voyage-sea`, reached a numeric-map conversion. The function now uses the existing producers'
`map-` filter. Preserve the initial failure:1.824 seconds, exit1, source reads/bytes0.
The assigned Job reported clean/active0 and8,478,720 B peak; that unexpectedly small counter
does **not** establish actual Python child memory containment or peak for the parsed input.
The selected environment's executable is a Windows Python launcher. A subsequent bounded
probe launched the actual Python3.13.14 image suspended, assigned it to the Job before resume,
and verified the child PID/image and unchanged read-only environment dependency selection.
Its24 MiB touched allocation produced44,855,296 B Job peak; exit0 and clean/active0.

**Confirmed (corrected source closure):** the same chapter metadata consumer completed in
1.256 seconds, exit0,294,359,040 B Job peak and clean/active0. It reached63 new programs with
736 instructions, both default/F830 map profiles and both entrances, with no reached native
operation or missing program. Unique source input was287,274 B; cumulative reads1,676,363 B
over311 opens, separately from the canonical and predecessor world inputs. This receipt proves the lowering closure only; candidate production and managed consumption
have their separate results below. It does not establish native acceptance.

The actual managed checks below consume the chapter package. Original tests, input failures
and resource uncertainty remain separate from those corrected runs. Natural campaign reach and
native presentation are not established by these managed observations.

The first complete candidate contains206 members and441,763,891 B; the corrected fresh
candidate contains206 members and441,918,520 B. The accepted predecessor remains read-only.
The latter's net growth is7,580,757 B, world rewrite103,091,117 B and catalog278,595 B;
compact metadata growth is168,239 B and the final new scene7,180,200 B. The34 scene rewrites
total118,474,423 B; count those separately from net growth. These are generated local
transports, not public assets.
The prepared Arm117 icon pair must be mounted in the field and retained battle scenes: a
joined item remains legal after returning to an earlier encounter. This uses the existing
`bind_field_item_icons` mechanism and entails scene rewrites as well as the world rewrite.
Neither candidate was overwritten and no third candidate has been produced.

**Confirmed (bounded production):** Battle33's placement/scene/terrain transport completed in
1.002 seconds with63,287,296 B Job peak. The first and corrected assembly runs completed in
5.390/5.516 seconds with294,133,760/294,445,056 B Job peaks. Each reported clean/active0.
They mount prepared PNGs and their original animation metadata without raster decoding or
new audio capture. The first transport read2,097,152 B ROM for identity and its finite terrain
range. Each assembly read832,866 B unique source input,2,517,508 B cumulatively, separately
from canonical/library/translation and predecessor reads.

**Current managed boundary:** locked restore and Release compilation pass. Eleven Moun
guidance cases pass, including the unchanged older-package disclosure. The actual chapter
consumer first rejected `identity-icon-binding` for117; that candidate and failure are retained.
The first corrected-selection attempt still pointed at the pilot because a mixed-separator
path replacement did not match; its identical rejection is retained as a selection failure.
An explicit fresh selection then reached `private-encounter/regions`. The region's southern
vertices are geometric edges at y38, not deployable cells inside the height38 crop; the
[accepted activation evidence](../../../docs/research/chapters/moun-nazca-grans/battle33-activation-and-first-turn-dispatch.md)
prohibits clipping them. The reader now uses the existing activation consumer's48×48 vertex
domain while keeping distinct/nondegenerate geometry, deployment and AI-point checks.
After that correction the actual reader reached `source-prowess/actor.prowess`: MUD_MAN's
`CRITICAL150_1IN8|DOUBLE_1IN16|COUNTER_1IN16` needs its exact named parameter combination.
The exact finite binding now uses the existing-rule instance with critical denominator8,
half damage bonus and double/counter denominators16; no fallback, algorithm change or changed
enemy input is used. Corrected admission of the fresh candidate passes; both retained candidates remain unchanged.

**Confirmed (managed behavior):** the actual gameplay, retained opening and entry readers
accept the four-role selection; gameplay and opening catalogs admit, and selected new Moun
dialogue/description rows resolve in zh-CN without fallback. Source-bound region geometry
also has a project-authored activation case at a crop boundary, preserving deployable rows.
The actual Map74 entrance with declared F433 runs the full before scene, joins/forces Frayja,
sets831/483, clears82 and admits Battle33. Ordinary turn input reaches Bowie's actual EGRESS,
pays8 MP and returns to the previously recorded Map15 church; an unchanged save-byte cold
read accepts the next ordinary walk. No party HP, battle seed or save payload is rewritten.

A controlled settled F830/F533/F833 visit follows Map39's diagonal staircase with East/West
input, returns to Map31, preserves party/flags, and accepts a walk after the real save codec's
cold read. The actual priest135 reaches the church service and returns to input. Merely
opening the menu retains the old anchor; successful `RecordChurchSnapshot` publication
changes it to Map31. Its original serialized bytes restore to a new session which accepts
the next walk. Preserved failed assertions cover missing F433 in the first controlled entry,
two blocked basement start cells, vertical rather than horizontal stair input, and expecting
the church anchor to change before Record. These are test-premise corrections, not changed
map layouts, collision rules or runtime workarounds.

The two candidates have206 matching members:171 are byte-identical. Direct structured
comparison proves the remaining35 differ only by the Arm117 normal/selected icon pair in
the world and34 referenced scenes. The first comparison used a too-narrow filename suffix
assumption; its failure is retained, and the correction uses the actual encounter references.
This is a preserved failed pilot and corrected fresh output, not a claim of identical reruns.
Remaining **Unknown** chapter observations include the other entrance, naturally reached
recruitment and local branches, defeat/Wing return,
all new localized tokens, and native input/pixel/audio behavior. Formal selection is unchanged.

Reproduce with the registered read-only selections and a fresh ignored destination, under
the owned process/time/storage limits (the executable names below are operator selections):

```powershell
& $ReadOnlyPython -B -m sf2tool.remake_exploration_battles --battle 33 `
    --upstream $PinnedSource --rom $RegisteredRom --output $EncounterOutput
& $ReadOnlyPython -B -m sf2tool.remake_battle33_content `
    --base $AcceptedBattle32 --upstream $PinnedSource --canonical $CanonicalInput `
    --encounter $EncounterOutput --library $PreparedRetailLibrary `
    --catalog $PairedCatalog --corpus $TextCorpus --names $NameCorpus --output $FreshCandidate
```

Set the normal private reader inputs to that candidate's world, main scene and opening inputs;
retain the formal opening and entry roles and select the candidate's paired catalog. The narrow
managed filter is `FullyQualifiedName~Battle33ContentTests|FullyQualifiedName~PostVoyageGuidanceTests.Moun`.
Use locked restore and Release build with absolute managed SDK/shared CLI home, global-tool PATH
opt-out, and task-local package/cache/TEMP/build paths. Native, adapter pixel/audio observation,
formal selection and natural campaign reach are outside this run.

The initial managed executable work used94.211 seconds, including42.279 seconds of targeted consumer
runs. Direct SDK-root Jobs observed a1,303,773,184 B maximum; all ended clean/active0.
The initial locked restore used a Python parent Job and its9,498,624 B counter does not
establish the child SDK's peak; retain that measurement limitation. Subsequent builds/tests
assign the managed executable itself before resume. The15 exact offline packages occupy
176,869,174 B and were compared byte-for-byte with their read-only lease; no download,
new environment or Godot package was used. The final managed test results are carried by
their affected paths, not replaced with a new aggregate run.
The committed planner classifies every changed path and selects engine-unit, adapter-build,
research-public, public-core, private-admission-build, live-inspection-build and h4-comparison-build.
The direct CI scope selector agrees; these additional selections are not claims of additional
local execution. Exact-head CI and independent review remain required. Changed Python files
pass Ruff. Preserve two final-check invocation failures: the real-image child did not inherit
its read-only environment launcher selection, and the direct CI selector requires exact commit
IDs rather than symbolic refs. Explicit child environment selection and resolved Git IDs pass;
no dependency install or planner override was used.

### Review correction and legal victory observation

The first exact-head public engine run completed with3,605 passes,80 skips and one failure:
`PrivateBattleEncounterTests.InvalidRecordsRejectAtTheirOwningField("region-outside", "regions")`.
Its old x12 negative sample equalled its width12 crop. Accepted region evidence and the actual
activation consumer invalidate the assumption that geometric vertices must remain inside that
crop, including an inclusive-crop restriction. Keep the existing0..47 engine geometry domain,
distinct/nondegenerate vertices, and separately strict deployment/cell/AI-point bounds. This
is an engine-consumer boundary, not a new claim of a universal hardware coordinate domain.
The same negative case now uses48; it and the two actual activation cases at crop-height and
crop-height+1 pass without adding a deployable row. No new validator suite was introduced.

Preserve the failed three-member routes with Bowie, Frayja and Jaro at supported level40,
source classes/equipment and initialization seed123/thinking456. Holding the other two at the
entrance first lost Bowie. Adding healing exposed the older field completion helper's missing
healing logical advance, resolved by reusing existing `FinishBattleScenes`. Jaro then defeated
most enemies but died while the others held the entrance, reaching the160-player-turn limit.
Advancing all three together lost Bowie. Full-party Aura targeting with entrance defense still
lost Jaro and left the leader and three enemies. These failed tactics are not product faults
or a completed after scene. At177.088/180 SDK seconds, execution stopped for resource review.

**Confirmed (distinct controlled force):** initial active members0,1,4,7,9,10,11,19,20,21,23
are followed by real Frayja recruitment22 as the twelfth. Each retains the admitted source
class and original four inventory slots, with level40 derived by `OpeningPartyInitialization`.
The classes are SDMN, PRST, MAGE, PHNK, WFMN, BDMN, BRGN, PLDN, BDBT, SORC and PGNT respectively;
Frayja retains VICR. Initialization seed123/thinking456 are fixed and growth advances the seed
normally. This differs from the failed three-member condition and does not establish naturally
reached progression. The initial story includes predecessor recruitment evidence526,724/820
and841; it does not pre-set Moun victory/after/population flags. The actual Map74 entrance runs
the full before scene and the existing join/force mechanism, rather than injecting Frayja.

Bowie, Sarah, Higins and Frayja defend the entrance; eight others advance using existing
movement range/path and enabled action queries. Healing targets living deployed allies below
half health, including actual full-party Aura targeting. Enabled attack spells and physical
attacks prefer the leader when targetable, otherwise clear blockers. Existing battle-scene
completion handles healing logical steps and acknowledgements. The case has a256-player-turn
limit and does not use a new navigation/simulation framework. No enemy, battle HP, position,
status, outcome, production RNG or serialized save is rewritten; no seed search is performed.

The first twelve-member attempt reached legal victory, Map31 and all2876–2894 after texts;
533/831/833/22/54 held,433/82 cleared, and830/26/76 remained absent. Default physical population,
twelve active members, living Bowie and the next ordinary South movement passed. Actual field
capture, original-byte codec read into a new session and identical re-encoded save bytes also
passed. A following object equality assertion failed because deserialized loadouts/known-spell
collections have different references. Keep that completed failure: build4.071 seconds,
consumer5.937 seconds; the cold session's next North action had not yet run.

**Confirmed (corrected value assertion):** the same force, seed, candidate and product code
pass the complete node after comparing actor identity/persistent scalars and item/spell content
sequences, retaining the unchanged exact-byte codec comparison. The cold session's ordinary
North move returns to the original field position and yields normal input. Build4.112 seconds
and consumer6.718 seconds both passed, clean/active0. Population checks use `AllEntities` and
entity origins; the alias dictionary deliberately retains absent characters' keys. Victory
rebuilds the default population, not the later F830 survivor population, and does not recruit
Zynk or Gyan. Natural recruitment/local branches and native chapter presentation remain Unknown.

Cumulative SDK work is197.926 seconds, including98.245 consumer seconds, within the explicitly
extended210/300 second limits. The two approved attempts after177.088 used20.838 of their30
additional SDK seconds. Every controlled Job ended clean/active0; maximum measured Job usage
remains1,303,773,184 B. Earlier restore-child attribution remains Unknown as recorded above.
No original source closure, already passing matrix, candidate production or native run was repeated.

The current producer files equal their first committed versions, but the full Python blob/AST
was not frozen when the fresh candidate was generated. Historical byte-for-byte/AST equality
is therefore **Unknown**. The known subsequent composer adjustment changes only the reported
`sceneBytes` from pre-icon encoded length to the final file's length. The preserved fresh receipt
reports7,175,782 B; the actual final scene is7,180,200 B. Receipt identities, two-candidate member
comparison and current Git objects are available; they do not retroactively establish a missing
generation-time code snapshot. Candidate contents remain unchanged.

## Assets, text and resource plan

Confirmed predecessor reuse includes all original world text rows, sprites for existing actors
and Object2, Frayja/Gyan/Zynk portraits, existing equipment definitions and music8/Town and
33/Battle Theme3. New field bindings include sprites89,147,174 and portrait52. Add Shaman43/0,
Mud Man7/1 and definition101's existing Necromancer body39/0 to finite body/name binding.
The other five species appearances already have consumers. The scene donor still needs a
fresh actual content/scene read; presence of a species name is not proof that every frame,
MP-drain reaction or exact sound/timer pair is available. No new audio capture is authorized
by this preflight; any missing pair is a separately budgeted dependency.

The broad missing display range contains94 rows;2019/2021/2022 are unused local alternatives
in the inspected reachable scripts. Plan for at most91 used new rows from2017–2076,
2866–2894 and4165–4169, plus any actually missing names. Resolve every reachable token and
name from the final catalog, including dynamic removed-member2874, item receipt213 and
generic446. Do not delete unused inherited rows. Every added authored frontier row must carry
the real `world.text` namespace. Battle32's two missing namespaces caused a whole-catalog
rejection; field fallback English is not an acceptable Chinese admission check.

All new-package figures below are **Inferred planning bounds**, not measurements or permission
to allocate them. Use the [existing package-storage owner](../content/presentation-assets.md#campaign-package-storage)
for the distinction between chapter growth, full rewrites, logical copies and physical space.

| Quantity | Planning estimate / proposed limit |
| --- | --- |
| Chapter net growth | Approximately8–12 MB: one new scene package, two maps' new payloads, small actors/portrait, programs/catalog. Pilot must split these contributions; use16 MiB as provisional growth ceiling, not a target. |
| Compact metadata delta | First partial program lowering alone is73,934 B. Two map/profile/event tables and new bindings add overhead. Propose192 KiB total new non-media metadata, reassess if pilot exceeds it without deleting source semantics. |
| World and scene rewrites | World approximately104–108 MB; new scene approximately7.2–7.8 MB. Proposed scene ceiling8 MiB; these rewrites are not chapter net growth. No stage-A pixel/PCM decode was performed. |
| Catalog | Current269,899 B; roughly10–20 KiB additional display rows/names. Existing512 KiB gameplay admission remains ample; do not enlarge the reader. |
| One complete package | Approximately443–447 MB; proposed465 MiB ceiling. Count preserved members as well as changed ones. |
| Two retained fresh candidates | Approximately886–894 MB logical; proposed930 MiB logical ceiling, separately from per-package limit. Reusing immutable files may reduce unique bytes but does not change logical accounting or prove allocated-space savings. |
| Producer / lane | Proposed60 seconds /1 GiB producer peak; lane with two candidates, isolated dependencies/builds and evidence ≤2 GiB, free disk ≥3 GiB. One pilot then one committed fresh output and direct member/byte comparison, no third candidate by default. |
| Native / evidence | Select a short observation of the changed adapter seam from a controlled start. The earlier three-process/1,000-second proposal is not an implementation gate. Use existing process protection and practical task-level storage; adjust agent estimates within the delegated ticket. |

The Phase A read budget was one existing world/catalog parse, canonical metadata and bounded
source reads, no media decode; a supplemental canonical-only init-root check did not reread the
world. Python peak was not sampled and remains **Unknown**. Only scalar receipts are retained
under the assigned task's2 MiB total /128 KiB individual limits. Later acquisition, a larger
candidate or missing necessary asset calls for proportional reassessment. These historical agent
estimates do not require a new permission for each small dependency, path, fixture or caller repair.

## Minimum sufficient acceptance for implementation

### Small behavior and actual content consumers

Main-gate and the dispatcher agree these slices before assigning remaining work. Reuse the
specific accepted results above rather than rerunning their entire prerequisites.

| Outcome | Minimum remaining implementation acceptance |
| --- | --- |
| Exploration and display | Start locally in the needed Map74/31/39 setup. Check any entrance or newly reachable interaction without an accepted actual consumer, including affected Frayja, painter/Arm, Gyan/Zynk, stairs, services and population/return behavior. Each case needs its changed result and next ordinary input, not a preceding victory or a natural recruitment history. Reuse already accepted cases. Diagnose the observed before-dialogue locale failure with the exact wait/text/display projection; fix the identified consumer or observation mismatch and observe that short display seam. Chinese fallback is not waived. |
| Battle33 content | Reuse the accepted encounter/region/Mud Man, ordinary victory/after and MP-drain behavior evidence. Use a separate compatible controlled battle start for any specifically missing rule or scene binding, with ordinary actions and return to battle input. Do not replay the104-turn route, town entry or full-party campaign to verify a local battle behavior. |
| Changed transition or persistence | No new blanket inheritance/compatibility gate. Reuse the accepted ordinary entry, victory return, paid EGRESS, church and codec/cold results. If a repair changes one of those contracts, check that affected boundary directly; an unchanged real Battle32 carry or product cold chain is not a prerequisite. |

<a id="three-necessary-native-chains-not-a-presentation-matrix"></a>

### Focused native observations

The old anchor remains for existing links. The three chained launches and the later
warm-victory/cold-field substitute are **not required for implementation acceptance**. They must
not hold up exploration or battle work, nor require a real predecessor publication. Their completed
results and failures remain evidence; unexecuted stages are not an automatic work queue.

Use a short controlled native observation only for a changed adapter seam or a concrete unresolved
display/input failure. Initialize compatible test state before the run; do not alter production
rules to manufacture success. Natural full play, physical input, hardware sound and formal package
selection are separate claims. Do not add a screenshot, language, viewport or save matrix.

### Frayja join-name catalog dependency

**Confirmed:** the admitted Moun catalog omitted `name.class/19`, although its registered
name authority contains the unique `VICR` translation and the catalog already contains
`name.ally/22`. A controlled native observation of text446 retained
`missing-name-translation` after the window became readable, including its subsequent
`MusicWait`. This does not identify the unrecorded failing window of the older warm-02 run.

`remake_battle33_content.include_names` now includes that class operand alongside Moun's
enemy names, and ordinary `compose` calls it. The focused reproduction calls this same
function with the admitted catalog, registered name authority and no additional enemy keys,
then writes `encoded(catalog)` to a fresh ignored destination. Structural comparison must
show exactly one added `name.class/19` row, unchanged inherited rows/envelope/source pin,
and unchanged input bytes. The observed catalog grows from278,595 to278,649 bytes and
from223 to224 names. This does not regenerate world geometry or media, nor select a package.

For the actual consumer, retain the matching existing world/private inputs and set only
`SF2_DISPLAY_CATALOG` to the new absolute catalog. Use the existing
`--private-campaign-start` controlled-exploration-start v1 interface: Map74 `(3,24)`, facing
South, speed32, Bowie joined/active, flags
`0,32,80,82,83,399,433,527,530,531,532,700,811`, and text settings `(2,0,0)`.
Frayja, victory and restored population are not preset. Use zh-CN settings and ordinary
South, then observe the actual published window and submit reading inputs only when ready.
Stop at the first battle player-control boundary; send no battle action. Do not print
dialogue or names: compare actual displayed names against the selected catalog in memory
and retain only boolean results and window/wait/locale scalars.

**Confirmed, limited native result:** the corrected catalog traversed the real catalog
reader and span/name consumer in the reused Debug product
`b55b56cdb72ee91cbe9cbe6ae02102bed8d76f59`, Godot module
`e210cb48-7340-4428-8131-5588fe4c7b78`. This is not a native rebuild of the newer producer
checkout. In observation-02, both translated names occurred in the actual readable text446;
two readable `MusicWait` samples at the same token, with advancing revisions, retained
zh-CN and no fallback. The window was open, stationary and fully revealed. The same session
reached actor `ally-22`, round1, queue13, `Movement` / `PlayerInput`, with battle control and
no motion. No battle command was sent. Independent display-window object identity is not
exposed by the protocol.

**Unknown / not accepted as ordinary unskipped progression:** observation-02 also exposed
an active `EntrySkip`, despite the caller sending only South and zero story confirmations.
The skip's initiating input was not captured. This run does not prove ordinary unskipped
continuation. Main-gate accepts this name repair using its actual text446 span/name evidence
together with the accepted #2640 ordinary before-to-control handoff evidence; the repair
changes no progression contract. No renderer, reader, input interface or fallback rule was changed to
hide this boundary. The retained first observation reached control but failed a caller's
extra150ms persistence requirement; the second uses successive real same-wait observations
instead of imposing a wall-clock duration on the window. Both original receipts remain.

The two focused launches lasted14.903s and14.784s. Observation-02's native Job peak was
1,722,417,152 bytes; its stdout/stderr/engine logs contained no errors or warnings. Both
roots were deliberately stopped at their observation boundary, with forced exit1 and
clean Job0/closed handles, not natural Quit success. Old catalog/authority, start bytes,
deployed DLLs, tracked sidecars and live import cache were preserved. No import, SDK build,
battle round, save/cold chain or formal package selection was performed. The combined
evidence accepts this name dependency without another native run or a skip investigation;
the initiating skip input remains Unknown, and the other remaining exploration cases retain
their existing acceptance boundary.

### Second entrance and restored-town managed consumers

**Confirmed (managed, controlled local starts):** the four `Battle33ContentTests.Town*`
behaviors consume the admitted Moun world through `OpeningNewGameReader` and real
`GameSession` commands. They reuse the accepted first entrance, battle/after, church,
staircase and persistence evidence rather than replaying those outcomes. Independent
local starts are explicit; they do not claim one naturally inherited campaign route.

| Actual composition | Checked result and next input |
| --- | --- |
| Second entrance | F433 clear; from Map74 `(5,25)` ordinary West enters the `(4,25)` door and arrives at Map31 `(30,37)` Up. South reaches the bottom exit, returning to Map74 `(5,25)` Down; East continues to `(6,25)`. |
| Gyan and population | From Map39 `(17,7)`, East enters the actual zone with F830 clear and eleven active members. Actual text446 binds member24/class15 and resolves its span in zh-CN without fallback. The scene produces joined24, active56 and830. A legal subsequent surface initialization with those actual flags/party selects the restored population, including painter136, and accepts North. |
| Zynk | A local Map39 return uses the resulting flags/party and real init, placing26 at `(4,12)`. Ordinary interaction from `(4,13)` sets76/836 and installs following, without joined26/active58; South resumes exploration. |
| Shops | Restored Map31 entity129 and138 open the actual weapon12/item27 stock lists. A controlled100-gold party buys one item0 through the ordinary shop offer/payment commands; gold and inventory change by the offer. Both services exit and accept the next South step. |
| Painter and Picture | The real entity136 conversation accepts Yes, sets832 and returns control. A local view of the resulting town uses ordinary Search at the picture, opens portrait52/flags128, closes it and accepts South. |
| Arm | An independent restored-town start without832/834/835 walks North from `(5,3)` to reveal137 and set834. In the same visit, South/East/East reaches `(7,3)`; menu Search and Yes award117, with835 still clear at receipt213 and set only after completion. West then resumes exploration. |

The ordinary join text also needs Gyan's starting GLDT name. `include_names`, called by
the real B33 composer, now selects the registered unique `name.class/15` authority entry
as well as VICR19. Calling that function on the retained #2646 catalog and writing with
the existing encoder produces one independent paired catalog: 278,649→278,703 bytes,
224→225 names, only class15 added. Structural comparison preserves VICR, every inherited
row, package/source identity and original input bytes. The actual Gyan wait carries its
own display-name binding into `DisplayCatalogReader` / `DisplayCatalog.Resolve(wait, world,
reflow: true)`; no synthetic span or binding substitutes for it.

Reproduce using registered private inputs pointing to the admitted Moun pair, with
`SF2_DISPLAY_CATALOG` selecting that fresh catalog. Restore the existing engine test
project in locked mode to task-local artifacts, then run the filter
`FullyQualifiedName~Battle33ContentTests.Town`. The bounded observation used fifteen
existing offline archives (37,127,159 bytes), current Release product/test assemblies and
no SDK installation or download. Each failing node was rechecked independently: Gyan
passed in the initial four-node run, entrance/shops in the three-node correction, and
painter/Picture/Arm in its final one-node check. No already-passed chapter suite was rerun.

Retained failures are the initial offline source-mapping rejection, invalid local starts
`Map74(4,24)` / `Map31(4,2)`, a zero-gold purchase fixture, and the Arm fixture's intervening
map reload. The latter correctly invokes the existing834 reset while835 is clear; the
final check preserves the visit and walks normally instead. No runtime rule was weakened.
All owned process families ended with clean Job0; the largest observed family peak was
1,316,163,584 bytes. The task held about 245 MB including its feed, 176.9 MB extracted cache
and 30.7 MB build output. Original candidates, #2646 catalog and native caches remain
unchanged. These results do not establish native town rendering, physical input, battle,
save/cold, natural full travel or formal package selection.

### Caller and process safeguards inherited from Battle32

Review the task caller against current APIs before its focused launch: published real view
and host session identity (not provisional attach), nullable observation shape, instantaneous
session/revision/selected actor, field fixed units384 versus battle tile units, movement-finished
and PlayerInput readiness rather than preview equality, and the exact expected speaker/portrait
window per source segment. A deliberate absent portrait must reject residual texture, not fail
because every segment was assumed to have a face. Observe action completion and queue advance;
an Automatic flag or movement-start token alone is insufficient.

When save/startup is the changed behavior, use actual save-slot/confirmation interfaces and
compare the specifically affected stable values after restore. This does not require surrounding
exploration or battle to share a naturally inherited save. Keep controlled setup, codec results
and running-adapter claims distinct.

Reuse the existing bounded launcher: assign the suspended child to its task Job and arm
deadline protection **before** process discovery, Unicode decoding or hello. Diagnostic failure
must not defeat cleanup. Bound and filter process queries by held task identities. Record real
renderer/assembly identities, stderr, actual exits, family peak and launch-to-exit time separately
from `receipt.passed`; reserve shutdown time. Record the received failure state before assertions.
Consolidate repeated caller defects and correct them within the ticket; rerun only the affected
segment. Routine repairs do not require individual permission or a fresh whole-chapter attempt.

Battle32's six unsuccessful native attempts, nine-launch budget, successful product chains and
named stable-projection limits remain in its owner. Its ObjectDB warnings, the original
[#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577) access violation,
Battle30's limited cold-battle identity and Battle31's observer failure retain their original
boundaries. Nothing in this preflight fixes, reattributes or washes those results green.

## Staging and next decision

Phase A was accepted through [PR #2601](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2601).
B1 was accepted through [PR #2603](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2603).
B2 supplies the physical-drain mechanism and controlled authored start above. Main-gate accepts
the ordered damage/MP/message/final state, real next menu/Back/Movement and suspended protection
with actual Godot error recovery. The original full native plan, including ordinary Quit/exit0,
remains incomplete; real sprite animation is also unverified. All five failed runs (including
the fifth exit1) and the exact process-budget uncertainty remain retained, without relabeling
any receipt as passed. This historical observation limit does not reopen the accepted mechanism
or impose its old full native plan on Moun's remaining slices.
Main-gate consumes task scratch, external receipts and the previous/current Debug
assembly inventory, and owns cleanup of import-generated UID files and other runtime outputs.
Neither prerequisite composes Battle33 or changes the selected package.

Moun composition and the bounded managed victory/return/codec behavior above are accepted.
The remaining implementation work follows the exploration/display and battle slices in the
current acceptance table. Main-gate and the dispatcher own that ticket scope; workers resolve
routine implementation and verification details within it. Formal selection remains separate.
