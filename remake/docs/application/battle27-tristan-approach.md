# Battle27 and the Tristan approach

## Implementation agreement

High rigor for [#2530](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2530)
under [#1818](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1818).
One journey crosses retained overworld state, enemy action selection, scene delivery, outcome and
save. The existing [campaign agreement](remaining-campaign-risk-baseline.md) and
[capability trace](../capability-status.md#campaign-feature-trace) place ordinary play through
[drought Pacalon and Map71](pacalon-first-visit.md). The assigned implementation extends a private
successor through Battle27, usable Map74, Mithril and the west bridge approach (49,31).
The current selection uses the accepted pair described in [Formal selected pair](#formal-selected-pair).

**Accepted endpoint.** Finish Battle27 through ordinary victory, usable Map74 and the west
bridge approach first. The requested Tristan doorstep needs a bridge handoff or independent evidence
of a legal bypass. Keep the doorstep acceptance open and sequence the existing
[#2532 bridge slice](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2532) ahead of that
claim if the bridge remains the chosen route. This leaves [#2531 Tristan town](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2531)
and its cave-to-Battle29 route independently scoped. F428 and bridge geometry remain intact.

## Selected inputs and actual entry

**Confirmed** by direct parse of [the four-role selection](../content/metadata/selection.json),
resolved with [the current resolver](../../../src/sf2tool/remake_media_selection.py). The observations use the selected content and consumers at `54fd9ade6e13f0af17b0e898b65f9cd4c7c861cc`.
This base includes the accepted #2529 [chapter implementation checks](../../../docs/operations/github-project-governance.md#design-driven-remake-issues). Source operands were read
at [SF2DISASM master c834c652](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6).
The registered 2,097,152-byte USA ROM passed the manifest digest. The header and computed checksums both read 8921.
The registered canonical import reports the same source and ROM identity. The pinned tree carries the terrain incbin request. Its payload comes from the ROM split. These checks establish
input identity, table facts and consumer shape. Candidate runtime results are recorded below;
they do not establish original hardware behavior or natural full-campaign reach.

| Role | Selected revision | Actual selected consumer inputs |
| --- | --- | --- |
| Gameplay | `field-search-v1` | Revision 4, 55 field maps, 26 encounter rows besides the root, main scene bank and relative dependencies. Map74 and a 27 encounter row are absent. Map23 F762, Map24/B44 and Search on Map27's two setups and Map68 are present. |
| Opening | `hd-v1` | Opening selector, its separate world/start/party/catalog and opening dependencies resolve. |
| Entry | `witch-v1` | Entry and its separate zh-CN catalog and Witch/title resources resolve. |
| Display catalog | `campaign-zh-cn-item-purpose-v1` | 2,383 world text rows and 204 names. Preserve the selected catalog's item-purpose wording and other prior increments. |

| Case | Fixed source and selected package | Phase B disposition |
| --- | --- | --- |
| Map02 → Map71 | The south row lands (22,16) Down. F530 clear selects 71, and held selects 78. The package has an executable 71 warp and an F530-held frontier. 71 and 78 have void source setup and separate layouts. Selected 71 has no fixed entities/battle, an end-only on-load program and overworld followers. | **Existing** fresh town departure. Keep F530-held Map78 closed. Retain town reentry, Map70 south and Map72 west. |
| Map71 → Map74 | Map71 north row 2 is Up scroll with retained X, Y62. Its selected body uses a warp frontier until Map74 is mounted. Layout matches the canonical 64×64 words. Walkable row-0 markers are X15–20. | **Binding** via `MapTransfer.Scroll`: retain actor state and facing, select Map74 body and lay out followers/raft. The scroll performs no battle scan and calls no Map74 init. |
| Map74 setup | One unflagged `ms_map74` (zero fixed actors, RTS init, default entity/item RTS, empty descriptions). The full 64×64 area uses palette 0, tilesets 101/102/109/110/105, main theme 1 and no flag/step/roof copies. A genuine loose Mithril row at (25,27), F169, has marker `$DC0F` and is approachable from (24,27). No chest/service. | **Binding** for the fresh map and Search, including actual item custody, empty repeat and existing full-pack path. Search targets the marked block from a facing adjacent tile. Keep side destinations as supported transitions or explicit frontiers according to the selected world. |
| Map74 ordinary zone | Walkable `$1400` at X15–20/Y61. `Map74_ZoneEvent0` writes F427, posts CURRENT reload, then F428/429/430 when F527 is clear. With F527 held and F811 clear or F532 held it returns. F527/F811 held and F532 clear requests F432 and reload. `CheckBattle` scans wildcard rows 27 then 32. | **Existing** typed source zone, flag writes, `request-current-map`, motion wait and ordered selection. Bind the late F432/32 route as unavailable. Preserve the relative order, including completed+unlocked selection clearing the unlock on that admission. Follow the ordinary field callback and shared request consumer. No counter reset, RNG, random flash or load-time admission for north scroll. The original's bytewise pending operands are outside the fidelity claim for these wildcard rows. |

The source exit order is Moun (3,25)/(4,25), Tristan (52,20), Map47 (50,31)/(52,31), south
scroll (two identical rows at Y63, in source order), and west scroll to 75.
Drought south scroll can return to the mounted 71. Preserve the F530 alternate and the late
branches as frontiers. Map74 victory uses fresh initialization, whereas the north scroll uses the
retained population. [Departure and zone source](../../../docs/research/chapters/northern-travel-mitula/pacalon-departure-to-battle27-admission.md)
· [Zone and warp consumer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapEventDispatcher.cs)
· [Transfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs)
· [Request and battle scan](../../src/Sf2.Remake.Application/Runtime/Exploration/SourceRandomBattleRunner.cs)
· [Admission](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs)

### Walking topology and the bridge seam

**Confirmed** for the registered layout and the remake walking candidate rule. Follow four-way
steps, apply the same stair pairing as the consumer, then exclude `$C000` collision. Exclude the
source warp candidates while asking for a stay-on-map path. From Map71 (22,16) a 21-step layout
path can reach (17,0) without first using another exit. From the proposed scroll arrival (17,62),
Up targets the real zone marker (17,61). These are layout checks. Moving actors, mode and input
handoff require a live witness. [Traversal](../../src/Sf2.Remake.Domain/Maps/OriginalMapTraversal.cs)

From example Map74 return (16,60), the apparent 99-step path to Tristan's walkable south neighbor
(52,21) passes through **both** (50,31) and (52,31). Removing either bridge marker cuts the route.
With both removed, flooding from every walkable tile in the Battle27 return crop X2–33/Y16–63
cannot reach (52,21). The walkable (49,31) west bridge approach remains reachable. The actual dispatcher
tests an unobstructed candidate for a warp before applying the layout collision result. Tristan
(52,20) is `$D037`, so the adjacent walking cell is the doorstep and the marked destination is a
transfer request. At (50,31) the source requests Map47 (1,8) Right. The sole Map47 battle row
uses F428, which the ordinary Battle27 admission already holds. Map47's east return leads to
Map74 (53,31). The west return leads to (49,31). Quiet Map47 exploration requires F428 clear.
**Unknown** for a legal alternative vehicle/route bypass and for native navigation after either
battle. Keep normal collision and warp priority. A debug landing east of the bridge can test a
presentation resource or coordinate, and provides no journey evidence.
[Map74 exit and Tristan selector](../../../docs/research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md#explicit-tristan-request-and-actual-admission)
· [Map47 entrance and F428](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#both-entrances-unlock-and-ordered-admission)

## Encounter capability closure

**Confirmed** from the complete `spriteset27.asm` rows and selected shared static/enemy/gold
exports. Crop (2,16,32,48), 12 formation slots, 16 deployed enemies, 4 polygons and point (15,23).
Formation uses the carried active members, HP, class, inventory and progress. The verified ROM
split `$1AF6DE..$1AF924` is 582 compressed bytes and decodes to 2,304 terrain cells, values 1–8
and 255. Original scenery selector is OVERWORLD, without a half-EXP exception. All sixteen rows
are STARTING with no row item override. There are zero neutral, upgrade, spawn, region-script or
drop records for 27. Preserve the definition equipment, point/follow references and packed books.
The source shape and current readers fit the dimensions after adding the explicit encounter pin.
[Initialization](../../../docs/research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md)
· [Activation and dispatch](../../../docs/research/chapters/northern-travel-mitula/battle27-activation-and-first-turn-dispatch.md)
· [Reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs)

| Logical IDs / type | AI and source book | Gear, movement and prowess | Actual support or gap |
| --- | --- | --- | --- |
| 128/136/142 Lizardman 19 | LEADER/ATTACKER1. Leader moves to point 0. Empty books. | Regular, Large Axe 38 (+25 ATT, 1–1). ICE weakness. 150% critical 1/8, double 1/32, counter 1/16. | **Existing** stat/physical/AI behavior. The leader cleanup selector belongs to the encounter rule. |
| 131–133 Dark Soldier 18 | ATTACKER3/1, ATTACK 1, 17 MP. 131 follows enemy9. | Regular, Large Axe. 150% critical 1/32, double 1/32, counter 1/16. | **Existing.** Keep the spell in the book, including status eligibility. Pinned `ai/command/support.asm:@CheckSupportSpell` exits via `@DoNothing` for ATTACK before target scoring. The lower ATTACK dispatch does not make this a usable normal enemy buff. Current AI's first-support selection and DISPEL/MUDDLE allowlist give the same outcome here. |
| 129/134 Wyvern 46 | ATTACKER3/2. 129 follows enemy0 and 134 has no move order. FLAME 1 with max MP 0. | Flying, unarmed 1–1. ICE weakness/FIRE major resistance. Poison critical, double 1/32, counter 1/16. | **New reachable action binding and presentation.** Existing prowess switch accepts poison with counter 1/32 only. Add this exact tuple with existing poison resolution and 1/16 counter. Add ordinary FLAME selection, effect, immunity to SILENCE and rank-1 scene. Body 26/palette 0 and map sprite 110 are required. |
| 135/137/139/143 Dark Sniper 62 | ATTACKER3, follow enemy8/5/4/0. Empty books. | Stealth Archer, Hyper Cannon 53 (+40 ATT, 2–3, rare, Use NOTHING). 150% critical 1/32, double and counter 1/16. | **Existing.** Confirm nonadjacent physical range and armed stats through the real AI and resolver. |
| 138 Wizard 72 | ATTACKER3, follows enemy4. BLAZE up to rank 3. | Mage, Flail 90 (+19 ATT, 1–1). FIRE minor resistance. 150% critical, double and counter all 1/32. | **Existing** offensive rank fallback, enhanced casting and area scene with a new encounter visual binding. |
| 130/140/141 Dark Bishop 81 | HEALER5/4, AURA 1 and BLAST up to 3. 130 follows enemy0. 140/141 follow enemy10/14 with secondary order enemy0. | Healer, Flail. 150% critical, double and counter all 1/32. Activation priority 3 (others 2). | **Existing** command order, healing/area and offensive fallback. Choose AURA with an eligible wounded enemy and BLAST when the heal branch cannot act. Secondary regions for 140/141 are 15, irrespective of their secondary orders. |

All equipped items here have Use NOTHING and ordinary ATT-only stat effects. Bind the whole carried
ally roster and its legal earlier gear, including reserve Higins when activated and Rohde's
Great Shot with Original weapon-graphic NONE. Use existing difficulty refresh and 48-wide terrain
consumers. Triggers F90–93 are initially clear for the source formation. IDs 131/133/137 have
15/15, and the equal primary/secondary regions in other rows favor primary. Keep STARTING slots
visible while their later AI activation remains conditional. The original extra slot160 alias
into deals storage is a documented source artifact. Its possible later mutation is outside
encounter acceptance and needs a separate explicit fidelity decision before any emulation.
[Source orders](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceEnemyAi.cs)
· [Order commands](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SourceMoveOrderAi.cs)
· [Physical and equipment bindings](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs)
· [Enemy healing and attack selection](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemySpellDecision.cs)

**FLAME requires its own action consumer.** Pinned `getnextuseableaiaction.asm:GetNextUsableAttackSpell`
admits the unconfused enemy's TYPE_ATTACK entry. The muddled list excludes it.
`determinebattleaction.asm` takes the ordinary spell/physical draw path, with the no-draw selector
reserved for AQUA1. `spelldefs.asm` gives FLAME17 rank 1, 0 MP, range 1–1, radius 0, power 16,
FIRE element, selector 12 and no AFFECTEDBYSILENCE. `castspell.asm:spellEffect_FlameBreath` uses
the damage consumer with a 1/16 critical draw. `createbattlescenemessage.asm` selects 278.
Present FLAME as a learned enemy cast using that action's damage/MP/LastTarget rules. The Kiwi
physical conversion has its own rate, target semantics and selector 76. The implementation admits
the exact poison/counter tuple, rank-1 packed book and enemy attack family, retaining range,
cost, silence and muddled-side boundaries. It reuses the breath raster family with variation 1
(selector 12), instead of Kiwi's variation 3 (selector 76). Playback uses the source-derived
mouth, mirrored enemy direction and `(323 + 2 * variation) / 60` duration. These are remake
playback operands; hardware timing and real-device audio fidelity remain **Unknown**.
[Attack binding](../../src/Sf2.Remake.Content/Scenarios/PrivateAttackSpellBindings.cs)
· [Book guard](../../src/Sf2.Remake.Domain/Battles/Rules/BattleEquipment.cs)
· [Spell effect](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2AttackSpellAction.cs)
· [Silence](../../src/Sf2.Remake.Domain/Gameplay/Sf2/SilenceRules.cs)
· [Scene reader](../../src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs)

## Story, presentation, outcomes and save

| Capability | Admission and evidence to carry into Phase B |
| --- | --- |
| Opening and field projections | **Binding.** Empty before hook. Set F477 before the start script, then camera speed $30 and speakers 133, 132, 128 (map sprites 82/82/83), world text 2658–2660, W1 and the single-box wait/close sequence. Source no-portrait fallback and speech command 74. Verify camera/identity resources, text closure and return to the actual initiative consumer. B26 already ships five shared enemy bodies and map sprites. Add 110 and Wyvern26/0. Confirm battle map crop and tile/background/ground, cast/idle/weapon and exit frames for all six types. Base theme 1 and shared scene/defeat music exist. Select matching bleep timer and breath cues through the actual player. Original asset fallback must cover absent HD groups. |
| English and Simplified Chinese | **Binding.** English 2658–2660 and 278 already exist in world text. Selected zh-CN has none of these four IDs and lacks enemy name 46 and spell name 17. It already has the other enemy identities, AURA/ATTACK/BLAZE/BLAST and world defeat 363. Admit 2658–2660 as `world.text` with source controls intact. The battle view already owns semantic `battle.scene.flame-breath`. Assert the FLAME scene uses it and the localized Wyvern name. Carry source 278 in the scene if the chosen consumer reads it. A catalog-only row for 278 cannot repair a battle-view dispatch. Review the needed name/spell/weapon labels against actual menus, retain selected item-purpose rows, and confirm zh-CN does not fall back for the new reached screens. |
| Victory and leader death | **Existing.** `enemyLeaderPresent` selects Bowie alive and row0 HP0, then shared cleanup of remaining foes. Keep defeat precedence, separate cleanup from action drops and use empty defeated/after scripts. Victory heals eligible members, derives Map74 position from the first active member plus (2,16), uses terminal facing, performs shared JoinForce(0) semantics and clears F427 then sets F527. F477 and admission F428–430 survive. Fresh Map74 exploration restores control with its own palette/layout/followers, without an immediate re-scan. Check a normal victory while at least one other foe lives and verify no drop/duplicate reward, one result tail and a valid ordinary next step. |
| Defeat and retreat | **Existing** for lawful carried anchors. Own route picks live Egress savepoint rather than the victory seed. Verify defeat's Bowie recovery and half gold plus 363, and paid EGRESS/Angel Wing cost/custody before field recovery. Pacalon town (41,10) Up and castle (40,5) Up are distinct live anchors. No new F527, F477 survives and an incomplete F427 survives. No retreat from arbitrary missing anchors is claimed. The original unmatched-Map74 fallback (1,1) is outside the selected church state. |
| Save/Continue | **Binding.** Current battle saves tie map and route ordinal to encounter/outcome programs, music/scene resources, actor IDs, books, regions/orders and the live church anchor. Persist a stable player input boundary. Fresh Continue must resume that turn without replaying F477, then allow an ordinary action. Also save at the fresh Map74 field handoff and Continue with F527, F428–430, actor/setup and same church anchor, then move/Search. Preserve existing route ordinals and revisions where compatible. Raw original F88 and retired format migration are outside this acceptance. |

[Opening source and speaker resolution](../../../docs/research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md#intro-flag-and-complete-three-speaker-opening)
· [Outcome source](../../../docs/research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md)
· [Outcome policy](../../src/Sf2.Remake.Application/Gameplay/Sf2/Sf2OutcomeReturnPolicy.cs)
· [Battle save route](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSaveStory.cs)
· [Display catalog consumer](../../src/Sf2.Remake.Content/Localization/DisplayCatalogReader.cs)

## Implementation ownership and integration order

1. **Authorize the encounter mechanics together.** Use `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs`
   and `remake/src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs` for the exact poison/counter
   tuple. FLAME touches `remake/src/Sf2.Remake.Content/Scenarios/PrivateAttackSpellBindings.cs`,
   `remake/src/Sf2.Remake.Domain/Battles/Rules/BattleEquipment.cs` and
   `remake/src/Sf2.Remake.Domain/Gameplay/Sf2/{AttackSpellDefinition,EnemySpellDecision,SilenceRules}.cs`.
   Reuse the existing damage executor. Plan the effect selector and message in
   `remake/src/Sf2.Remake.Application/Runtime/Battles/BattleSceneContinuation.cs` and
   `remake/game/src/Battles/{AttackSpellView,BattleSceneView,BattleSceneView.Rasters,KiwiBreathEffect}.cs`.
   Freeze the smallest set after checking reuse of the breath view without coupling FLAME to
   physical conversion. One focused engine behavior test file
   `remake/tests/Sf2.Remake.Engine.Tests/Battle27EnemyActionsTests.cs` can cover admission,
   chosen legal action, attack versus spell, silence and poison/counter effects.
2. **Mount one private successor.** Register 27 in `src/sf2tool/remake_exploration_battles.py`
   and `remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs`. Derive actual
   bytes before pinning them. Use `src/sf2tool/remake_battle_scene_content.py` for the encounter
   scene and `remake/src/Sf2.Remake.Content/Scenarios/BattleSceneContentReader.cs` for Wyvern26/0.
   Add a bounded `src/sf2tool/remake_battle27_content.py` mount on the existing selected-world
   pattern. Consume the map, program, Search, visual and dependency helpers from
   `src/sf2tool/remake_exploration_{content,maps,programs,search,visuals}.py` and
   `src/sf2tool/remake_private_package.py`. Reuse compatible source sections of
   `remake/content/private/pre-voyage-opening.json` as inputs. Recompute the Map71 north plus
   Map74 body, setup and route, scene bank, Wyvern media and relative encounter row. Treat all
   unrelated maps, programs, Search, audio and existing media as preservation checks. Use
   `src/sf2tool/remake_localization.py` if a maintained catalog selection change is needed.
   Apply a control-preserving delta to the current selected catalog. Keep package identity,
   previous encounter ordinals and working content through the patch. Confirm exact consumers
   before proposing edits to any reused helper.
3. **Integrate and select separately.** Main-gate first reviews the bridge endpoint decision and
   ownership. Align to the then-current accepted main before preparing the candidate. Order
   engine/Original presentation support before connected candidate acceptance, then any
   Map47-dependent doorstep acceptance. A subsequent release assignment owns
   `remake/docs/content/metadata/{selection.json,current-media.tsv}` and the accepted status
   update in `remake/docs/capability-status.md`. Coordinate flag lifetime evidence in
   `remake/docs/content/campaign-flags.md` and resource ownership in
   `remake/docs/content/asset-inventory.md` with their owners. Keep Tristan population,
   Battle28/29/32 implementation, rainy Map78, extended
   equipment systems and HD asset production outside the Battle27 write assignment.

### Consumers and native checkpoints

- Before using a native window, mount the explicit candidate with the production
  `PrivateExplorationReader → PrivateWorldEncounterReader → BattleSceneContentReader` route.
  Exercise the real Application session from private controlled Pacalon material matching the
  current content, using the existing scenario/debug boundary. Retain F526, F530 clear, a legal
  active force and actual gear, items and church anchor. Fresh F427/F477/F527 clear. Verify the
  two movement seams, callback flags/order, all sixteen deployments, actual first order and a
  user-controlled move/action. Verify the unsupported late branch stays closed. The fixed legacy
  private mutation probe described in the [verification owner](../development-and-verification.md#private-world-mutation-probes)
  has a different package contract. Its build gives no candidate admission result.
- Before the long native journey, use legal changed positions and HP through the existing
  scenario input to reach an actual FLAME turn, a poison physical strike/counter branch, a
  Bishop AURA/BLAST branch and the Wizard BLAZE branch with ordinary action consumers. Establish
  MP, range, reactions, scene readiness and subsequent legal input. Pick a controlled RNG only
  when necessary to distinguish a random branch. Smoke old Map23 F762, B44, affected Search and
  Chinese item-purpose rows through their existing consumer or reuse an exact unchanged admission
  with direct payload comparison.
- Reuse the owned Debug process and its normal input and observation port. First witness Pacalon
  departure → retained north scroll → ordinary zone → three acknowledged zh-CN boxes and usable
   first turn. Check Original fallback under the default presentation in the
  focused enemy scene sample. Before that run, parse the observer and verify numeric normalization, device input mapping and
  current input ownership. Observe scene, input and errors without screenshots.
- Continue a legal battle to an ordinary row0 kill with other enemies still alive, then the
  fresh Map74 result, an ordinary move, Mithril Search and west bridge approach. In a separate
  branch copied from stable input check defeat and paid retreat to the appropriate carried
  anchors. One focused Wing transaction check suffices alongside EGRESS when the common route
  has no changed behavior. Cover current-format Continue at a stable battle turn and Map74,
  with a fresh process where needed for cold load and an immediate re-save or decoded comparison.
  Accept one result path per relevant state, with no language or viewport cross-product. Check
  logs for unsupported capabilities and scene stops. Report natural full-campaign travel and
  human audiovisual fidelity as **Unknown**.

### Size and stopping point

Measured via the existing Windows input inventory without copying. The four-role closure is
428,922,311 bytes, of which gameplay is 390,505,520 bytes. World JSON is 113,158,303 bytes with
21,059,425 bytes of reader headroom (128 MiB limit). A neighboring overworld atlas plus map
definition is about 0.27 MB and the Battle26 bank is 6,845,596 bytes. Estimate one changed world
at 114–119 MB (one area, Battle27 role, small map sprite and reuse of audio), plus 4–8 MiB
for the encounter scene and below 1 MiB for other deltas. These are planning estimates. Cap world
at 122 MiB and the individual scene at its 8 MiB reader limit. Preserve at least 6 MiB of world
headroom. Replan if the new scene cannot fit without cutting a reached raster or if the audio
bindings need new production.

One gameplay+catalog candidate is roughly 396–406 MB, with a 420 MB cap and a four-role mounted
selection around 435–445 MB. Opening and entry are reusable inputs. Budget a 2 GiB worktree-local
Phase B disk ceiling for one fully enumerated candidate, one retry candidate, changed
intermediates, receipts and build state. Check actual disk use before each candidate/build. Budget
2 GiB peak for preparation, with separate measurement required for native consumption. Reuse
read-only dependencies via the existing safe assembly pattern and place any changed file in fresh
storage before writing. No export or extra publication copy is in this budget. Time is linear
in the selected payload plus bounded scene raster decode/serialization. Measure a single scene
and map before publishing or expanding. Phase A read-only audit took about 1.4 s with 242 MB
traced Python allocations. The initialization, evidence and compiled planner checks use a small
local receipt. Stop after freezing the implementation Draft; selection is a separate assignment.

## Reproduction

Load `local/private-inputs.ps1` in the command process. Run
`uv run --locked sf2 rom verify`. Inspect the four roles with
`sf2tool.remake_media_selection.debug_environment` and the relative file inventory with
`sf2tool.remake_windows_package.inputs`. Parse the selected world and display catalog and
compare the listed map/setup/slot facts to the registered canonical import and pinned Git objects.
Slice the 582 ROM bytes at `$1AF6DE` and run `sf2tool.compression.decode_stack_compressed` with
2,304 expected bytes. For the traversal check, use the selected Map71 words and canonical Map74
words, four-way candidates and stair deltas `[-63, 63, 65, -65]` on a 64-wide grid. Exclude the
two bridge markers individually and then both, when testing the Map74 west-to-east path. The
one-off replay and reduced receipt are retained with the assigned worktree's Phase A handoff.

After the direct document and link checks, run
`uv run --locked sf2 verify plan --base origin/main --head HEAD` against the clean committed head.
Use the actual scoped CI result for independent review. The implementation's narrow gates and
candidate observations follow. No normal/full research aggregate is implied by this engine slice.

## Current implementation and candidate verification

**Confirmed in the remake.** `remake_battle27_content` adds Map74, replaces only Map71's north
frontier, appends the Battle27 encounter, and extends the paired catalog from the registered full
text/name authority. It consumes the existing encounter, map, source-program, raster and package
helpers. Original source bodies and translations stay in ignored local output. Old encounter
ordinals, package identity, F762 village, B44, Search placements and item-purpose rows are retained.
Direct comparison preserved all 55 previous maps except the one declared warp, 1,395 programs,
27 encounters including the primary, 172 other files, 2,383 catalog texts and 204 names.
The successor admits 56 maps and 28 encounters; four texts and two names are added.

The capability tables above distinguish reused mechanisms, finite bindings and new mechanisms.
Their binding requirements are implemented in this candidate. One additional **new mechanism** was
found by actual consumption: BattleLoad followed by the nonempty source start program failed
`field-text-context`. The previously selected start hooks were end-only. `BattleEntryProgram`
now borrows a field projection of the already initialized combatants, using the shared
`BattleFieldProjection` also consumed by `BattleDefeatedProgram`. Entry permits only explicitly
merged text, camera, flag and finite control-flow instructions. It rejects actor/resource/lifecycle
mutation, field movement and Save; the suspended battle remains the sole combat authority.
Completion restores that battle once, merging text-service RNG only. Empty/seen introductions
keep their existing path. Defeated programs retain their distinct death-position population,
completed-world and post-action/death/result contract.

The adapter switches only on typed `IsBattleEntryScene`, once outside layout-only redraw.
It hides and disables the already prepared battle subtree, then returns the same view, session
and resources through `EnterBattle/Attach`. It does not reuse the postbattle `retainBoard` release.
Existing text input, entry skip, music and save consumers retain their ownership boundaries.

### Bounded reproduction and actual results

Load the lane configuration in the launching process. Prepare encounter 27 with
`uv run --locked python -m sf2tool.remake_exploration_battles --upstream <registered-pinned-source> --rom <registered-rom> --battle 27 --output <scratch-encounter>`.
Use `remake_battle_scene_content.build(..., 27, <pre-voyage-selection>)` and `add_field_death`
to prepare its Original scene, then run:

```text
uv run --locked python -m sf2tool.remake_battle27_content
  --base <shared-root>/media/gameplay/field-search-v1 --upstream <registered-pinned-source>
  --canonical <registered-canonical-import> --rom <registered-rom>
  --encounter <scratch-encounter> --scene <prepared-field-death-scene>
  --catalog <shared-root>/media/display-catalog/campaign-zh-cn-item-purpose-v1/world.zh-CN.json --corpus <registered-full-text-jsonl>
  --names <registered-name-jsonl> --output <fresh-lane-local-candidate>
```

Arguments above are one invocation, with paths resolved from the explicit checkout/configuration.
Unchanged assets are linked read-only; world, Battle27 scene and paired catalog are independent
writes. The retained candidate is 398,295,618 bytes; world is 113,588,655 bytes and scene is
6,867,252 bytes. World reader headroom is 20,629,073 bytes. Actual production reader admission took
about 2.8 seconds and about 1.03 GB peak working set. Lane logical inventory was about 1.39 GB
including failures, builds, environment and retry. Native FLAME observation sampled 1,520,427,008
bytes peak working set; compact external receipts remained below 16 MiB. No export was made.

**Confirmed reproducibility:** the committed producer at
`95e9c300248bf8c4fc9bfa6a9b4db20395c27990` was invoked once through the module command above
with the same fixed predecessor, registered inputs and prepared encounter/field-death scene,
targeting a previously absent `candidate-final-fresh` directory in the assigned lane scratch.
It exited 0 in 3.02 seconds, with all copy, source and budget checks enabled and no post-build
patch. Its report contains 14 new programs, 28 encounters, 2,387 catalog texts and 206 names.
The complete relative file set and streaming byte comparison against the native-tested v2
matched all 178 files and 398,295,618 bytes: no missing, extra or different files. World remains
113,588,655 bytes, scene 6,867,252 bytes and catalog 238,520 bytes. Those three changed outputs
are independent files, not links to the previous candidate or their registered inputs.
The fresh directory is the delivery candidate; v2 remains the runtime byte witness and the
rejected pre-deduplication world remains retained. Exact equality permits reuse of the existing
reader, GameSession and native evidence without another run. Full-checkout logical inventory
was 1,562,350,348 bytes before and 1,960,647,629 bytes after this fresh preparation, below 2 GiB;
free space before preparation was 42,751,115,264 bytes. The private reproduction receipt records
the exact command, commit, exit, file comparison and independent-file checks.

The controlled predecessor is current-format Pacalon Map2 (21,30) Down, joined/active members
0–11, source-initialized carried roster/loadouts, 5,000 gold and town refuge Map2. F399, F65/67/68,
F451–476 and F501–526 are held; F530/F427/F477/F527 are clear. Initial controlled RNG inputs are
305441741/305397760; ordinary world/text time remains natural. This is a legal controlled visit,
not a claim that level-1 allies naturally finished the preceding campaign. South exits to Map71
(22,16). Left twice, Up fifteen times, Left three times and Up scroll to Map74 (17,62); one more
Up enters the zone. No load-time battle setter or flag bypass is used.

| Boundary | Actual result and limit |
| --- | --- |
| Reader and all sixteen slots | Production `OpeningNewGameReader` mounted all maps/encounters/scenes; every real enemy AI produced a legal decision. Controlled actual FLAME/BLAST3/BLAZE3/AURA1 actions used 0/8/10/7 MP and selectors 12/69/65/shared healing. Actual Wyvern physical sampling exercised poison and 1/16 counter. Poison used the existing own-side physical rule against a surviving source enemy; counter used an opposing carried ally. This is changed-state rule coverage, not a natural confused turn claim. |
| Ordinary native entry | Hidden silent Debug at 1920×1080, zh-CN and HD preference: three field texts 2658–2660, entity/camera/W1 projection, then round-1 Movement. A battle Save cold-continued the same saved actor (ally-11), accepted movement and re-saved. No F477 replay. |
| Native fast entry | Actual mapped Escape at first text, with an unshown-desktop focused window. The prepared battle subtree was invisible and ProcessMode Disabled. Three W1 input/acceptance events; battle initialization, stage/resume and player-control each occurred once, same session, round 1/cursor 16 (ally-10). Natural polling/RNG differs from the ordinary run; no seed or queue equality was forced. Authored paired behavior tests hold actors, resources and queue constant across normal/skip delivery. |
| Native FLAME | Current battle input changes only legal positions, cursor 27 and controlled main seed `8 * 0x9E3779B9 + 0x1234` modulo 2^32. Ordinary Stay permits the enemy turn. Observed selector 12, Chinese breath message, Wyvern26/0 Original body fallback under HD, breath animation/reaction, death/result delivery and subsequent ally-9 Movement. The caster retains 0 MP. |
| Ordinary native victory | Controlled current battle places ally-10 at (15,20), row0 HP1; all sixteen enemies initially live. Ordinary Attack kills the leader while fifteen others live. The shared result returns to Map74 (16,60), clears F427, sets F527, retains F477/F428–430 and permits movement. No debug victory. |
| Search and bridge boundary | Up 33 and Right 8 reach (24,27); face Right and ordinary Search obtains Mithril/F169. Ordinary traversal reaches (49,31). Right requests the unavailable Map47 frontier and returns control at (49,31); F428 stays set. Field Save cold-continued that visit, accepted Left/Right and re-saved. Tristan is not reached. |
| Managed retreat/defeat | Production GameSession: EGRESS pays 8 MP, Wing consumes its carried slot, both return Map2 (41,10) Up with 5,000 gold. Ordinary Bowie loss returns the same refuge with 2,500 gold. F427/F477 survive and F527 remains clear. Castle-anchor variants and native retreat audiovisual delivery are not newly claimed. |

Seven native game launches (six planned plus one observer correction), each below 155 seconds,
one resource import and two parse-only checks were used. All owned native processes exited; no
listener remains. No screenshots, movies, foreground takeover or device audio were used.
The fast-run observer initially connected twice after reparent; its corrected repeat completed
with empty stderr. Three Save-exit runs reported two ObjectDB instances leaked at exit; origin
and impact are **Unknown**, with no observed session/presenter failure or failed save.
Battle slot summaries still show the existing unknown-location label for `map74`; field summaries
and current-format restoration work. These limits are retained for review, not suppressed.

Relevant engine behavior gate: 3,437 passed, 50 existing private-input skips; no failures.
Focused entry/defeated/end/outcome/skip regression: 78 passed, seven existing skips.
Debug adapter build passed with zero warnings/errors. Direct Python lint and preservation checks
passed. The skipped tests are not private candidate acceptance: actual reader/GameSession and
native observations above supply that boundary. Record the committed planner and remote required
checks in the Draft review receipt; a missing classification is not a passing gate.

The new producer is explicitly registered in `verification_engine_paths.REMAKE_PRODUCER_PATHS`
under the same private content boundary as the existing chapter producers. This one-line
registration changes no algorithm or workflow. Main-gate authorized engine scope plus affected
public checks and actual private consumers. Preserve the earlier generic-tooling plan as a
classification discovery. Compare both default and `--scope engine` plans and the CI selector at
the identical committed base/head; the default profile's local `public-core` is distinct from
remote `research-public`. Conservative builds selected by the registry file itself still apply.

Preserved discoveries include the initial source-prowess rejection, an incorrect probe expectation
for FLAME's zero-cost phase, raw-scene monk-sequence and duplicate-program admission failures,
the actual `field-text-context` failure, initial authored-program regression (14 failures), and
observer mistakes about nested scene projection, reading waits and menu timing. The final candidate
uses the corrected canonical program-ID merge; its earlier rejected world remains retained.
No full slow research aggregate was rerun. Full natural campaign play, hardware fidelity, human
visual/listening review, publication and the Map47/Tristan continuation remain **Unknown** or
outside this slice. Main-gate owns independent acceptance, selection and cleanup.

## Formal selected pair

The [selection](../content/metadata/selection.json) pairs gameplay `battle27-v1` with
display catalog `campaign-zh-cn-battle27-v1`. Opening `hd-v1` and entry `witch-v1` retain
their prior inputs. The producer recipe above deliberately names the retained predecessor;
using the new selected gameplay as its own base is not supported.

**Confirmed:** all 177 gameplay files match the accepted fresh candidate after excluding its
paired `world.zh-CN.json`, which is published as the independent catalog role. The 172 unchanged
files reuse immutable canonical predecessor files. The world and four Battle27 inputs, plus the
catalog, are independent regular files: 120,705,243 new bytes. No dependency points into task
scratch. The final roots have no directory links; the configured shared-media junction retains
its existing role. All 12 Debug bindings and 204 Windows delivery inputs resolve in canonical
media; the delivery closure totals 436,231,223 bytes. Only the existing world/catalog payloads
change, with four new Battle27 inputs. The generated public projection contains 2,863 rows.

The actual production readers consume this published pair: 56 maps, 28 encounters, 2,387 texts,
206 names and zero catalog diagnostics. Native results above are reused by byte identity with
the accepted fresh candidate; publication is not another native run, Windows export or player
installation. The earlier source/runtime Unknowns and shutdown warnings remain unchanged.

Rollback selects both retained `field-search-v1` gameplay and
`campaign-zh-cn-item-purpose-v1` catalog and restores their metadata projection together.
The predecessor does not contain Battle27 or Map74, so it is not a recovery target for saves
made there. This publication does not alter an already running maintenance instance or player
save. Bridge/Tristan admission remains the separate #2532 continuation.
