# Fairy Woods time trial

The optional Map23 → Map24 / Battle44 challenge uses the existing campaign flow from
[#2470](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2470).
[#2471](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2471) adds a timed
result and a best time for each journey. The [campaign agreement](remaining-campaign-risk-baseline.md)
applies. This bounded change uses Standard rigor because the same value crosses battle,
dialogue and two save boundaries. The selected content, rewards and encounter rules stay fixed.

## Timing and records

* Fresh Battle44 entry starts at zero. Each actual step serviced by
  `BattleSessionView.AdvancePacing` counts once, including tactical decisions, movement
  and scenes. Every 60 steps advances one displayed second. Suspension, system menus,
  inspection and reading waits add no steps. Speed-up counts each serviced step and
  skipped work adds nothing. Presentation choices can therefore affect the time.
* Application owns the counter in `StoryState.FairyWoods`. A clock step keeps the same
  revision, decision and wait. The round panel shows minutes and seconds during decisions.
  The Map24 dialogue view supplies English and Chinese text for the invitation (60000)
  and result (60003) while retaining the selected package's waits, choice and return.
* `BattleOutcome.Begin` freezes whole seconds once on ordinary victory. The first timed win
  sets the best. Only a lower displayed time replaces it. Defeat, paid retreat, Debug victory
  and attempts with no serviced steps leave the best alone. Each retry clears the result
  and starts a fresh clock. The [source comparison](../domain/special-mechanics-design.md#fairy-woods-spawning-and-result-state-have-different-lifetimes)
  explains the deliberate difference from the original callback.
* Save to keep the record. A field or Church save with a best uses v18. A battle save
  with a best or active clock uses v19, including any partial second as part of the step
  count. Both retain existing targeting and any paid Mithril orders. Other writes keep
  their previous format. Old in-progress Battle44 saves finish unranked. Older readers
  reject v18/v19 as unsupported, so keep a separate earlier slot for rollback.

**Confirmed in managed cases.** `FairyWoodsTimeTests` and the trial cases in
`BattleSaveReturnTests` cover first, tied, slower and faster times, retry, ordinary victory,
defeat, retreat, Debug exclusion, an untimed legacy save, and record carry into another battle.
The return fixture uses the Battle44 identity on a small authored battle. It restores 119
steps through v19, advances to two seconds, and reads back the surviving best through v18.

**Confirmed in native Debug.** Use the [early village flags](battle19-village.md#return-after-creed)
with a controlled campaign start at Map23 (30,24), first twelve active, initialized party,
Chinese instant text. Right opens the timed invitation. Accept to see the clock in the
round panel. Movement and action selection advanced with stable revisions. System menu
and inspection held the step count, then normal play resumed. In English, Debug Auto
Victory showed the unranked result and the next invitation still had no best.

**Confirmed in a separate [native timed victory and cold Continue](../evidence/mid-late-showcase-e2e.md#battle44-fairy-woods).**
An ordinary leader kill set the first record. Witch Continue restored the v18 field
save and the next invitation showed the same best. The retry started at zero without
repeating rewards. Native v19 battle Continue remains **Unknown**.
The earlier verification below covers the underlying challenge before timing.

## Flow and deliberate variation

The ordinary Map23 entrance at (31,24) loads Map24. The invitation shows the best time
or a blank record. No and a fresh Cancel at the choice return to Map23 (30,24), Left.
Yes sets F444 and requests the source battle entry. Battle44 retains all fifteen enemy
placements, fourteen regions (including the triangle), STARTING/HIDDEN/literal3 modes,
and Bubbling Ooze's leader completion. It does not require all enemies to appear or die.
Both village setups in the [post-Creed pair](battle19-village.md#return-after-creed) use the
same Map24 entry. Declining returns to the village population selected by F762.

Victory sets F544 through the ordinary outcome. The authored result acknowledges completion,
clears F544 for another attempt and returns to the village at (30,24), Left. Defeat and paid
retreat use the current Egress register; the selected Map23 destination is (61,4), Up.
Accepting the invitation does not choose a new Egress point. Ordinary resource payment,
healing, rewards and roster carry remain with their existing owners. A fresh attempt uses
new encounter/region/spawn state; a battle Continue restores the captured attempt.

## Source and finite engine additions

Original claims come from the pinned
[Battle44 research owner](../../../docs/research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md),
SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6` and the registered USA ROM.
The producer retains the existing source and ROM identity checks.

* `AiCommandset04` is HEAL3 → MOVE_ORDER5 → SUPPORT → ATTACK2 → MOVE3 → STAY.
  It reuses the existing mode2 movement and action primitives, without LEADER's subsequent
  MOVE_ORDER2 or another healing/support pass after attack.
* Blue Shaman's silence prowess uses chance4, no damage bonus, and double/counter32.
  Existing silence variants have different double/counter rates and are not substitutes.
* Enemy AURA1–3 uses existing faction/radius healing; enemy AURA4 remains excluded.
  `DetermineHealingSpellLevel` retains the original five-bit shift and unmasked packed key.
  The registered ROM spell table at `0x176A6..0x1796E`, stride8, gives HEAL/AURA rank2
  costs5/11, rank3 costs10/15, and rank4 cost20. Keys `$A0/$A1` are absent and
  `GetSpellDefinitionAddress` falls back to HEAL1/cost3. Small wounds with packed AURA3
  therefore need15 MP for that probe; large wounds probe20 then the missing key.
  Existing target priority, movement, random draws and actual spell payment are unchanged.
* Exact body bindings add Blue Shaman102=(43,1), Mist Demon50=(22,3), Orc Lord22=(10,2).
  These pairs were checked at ROM `0x1F914 + enemyId*2` against the fixed source IDs.
* Enemy Healing Rain reuses the existing source-validated item8/FullPartyHp binding,
  same-side targets and consumption. The first-enemy half-HP gate precedes spell healing;
  the existing self fallback remains. Only the fixed automatic Ordinary enemy is added,
  without enemy experience or general enemy item use.
* MUDDLE2 reuses the support action. The first stored support entry controls admission;
  MUDDLE1, ATTACK and BOOST do not become automatic support actions. MUDDLE2 needs three
  affected targets; DISPEL needs two contributors. The last highest center wins before the
  final occupied-station check; a failed winner does not fall back to an earlier center.
  See [the source AI owner](../../../docs/research/battle/battle-ai.md#support-admission-and-reachable-scoring).
* Spawn reset restores the fixed book/items and applies the existing difficulty/equipment
  attack calculation once. Save reconstruction distinguishes the constructor ATT retained
  by fresh empty hidden slots from an initialized operand retained by a failed literal3 reset.
  It checks the corresponding loadout/activation/status state; existing save formats remain.

## Current capability closure

This table is a static inventory of the actual candidate's ten species and fifteen enemy
slots. **Confirmed** consumer admission covers all rows; it does not mean every action or
animation has occurred in native play. Expanded ranks retain their packed source books.
Body pairs are sprite/palette. E means equipped; STARTING, HIDDEN and 3 are source modes.

| Species / slots | Commandset / spawn | Spell book / items | Physical / body |
| --- | --- | --- | --- |
| Bubbling Ooze16 / 0 | LEADER / STARTING | AQUA2 / none | Silence, double32/counter16; leader cleanup / 0,2 |
| Blue Shaman102 / 1 | HEALER5 / 3 | AURA3, BLAST4 / Holy Staff E, Healing Rain | Silence, double32/counter32 / 43,1 |
| Zombie8 / 2 | ATTACKER2 / 3 | none | Poison, double32/counter32 / 6,0 |
| Mist Demon50 / 3,4,8,13 | ATTACKER1 or 2 / HIDDEN or 3 | MUDDLE2 / none | Silence, double32/counter16 / 22,3 |
| Lesser Demon45 / 5,6,14 | ATTACKER2 / HIDDEN or 3 | BLAZE3, BOOST2 / none | 150% critical32, double32/counter16 / 24,1 |
| Orc Lord22 / 7 | ATTACKER2 / 3 | DISPEL / Heavy Lance E | 150% critical8, double32/counter16 / 10,2 |
| Master Monk82 / 9 | HEALER1 / HIDDEN | HEAL4, DISPEL / Brass Knuckles E | 125% critical4, double8/counter16 / 41,2 |
| Dark Soldier18 / 10 | ATTACKER2 / HIDDEN | ATTACK / Large Axe E | 150% critical32, double32/counter16 / 5,1 |
| Dark Madam70 / 11 | ATTACKER2 / 3 | FREEZE2 / Power Stick E | 150% critical32, double32/counter32 / 37,1 |
| Harpy44 / 12 | ATTACKER2 / 3 | DISPEL / none | Poison, double32/counter32 / 25,0 |

The downstream consumers are the ordinary source AI and action admission, spawn/reset,
scene construction and field death, battle continuation, outcome/field return, and current
save reconstruction. The candidate now reaches these through the production `GameSession`.
Remaining coverage gaps are explicit below, including individually witnessed native
Rain/MUDDLE2 playback and combinations not covered by the small behavior assertions.

The cross-consumer boundary applies to all ten rows: their definitions, packed books,
equipment, prowess and body bindings pass the actual content reader; the live session
constructs all fifteen slots. Scene admission resolves the bodies and shared spell/healing
resources, but does not prove every runtime animation branch. Round3 Capture/Restore and
native cold load include the entire actor collection, not only the active combatant.
The small spawn/save assertions cover fresh equipped hidden state, occupied first appearance,
appearance, and failed literal3 reset; they are not an exhaustive cross-product of ailments,
item consumption, AI memory and repeated death for every species.

Static outcome inspection confirms that victory clears F444 through
`Sf2OutcomeReturnPolicy.Finish` / `BattleOutcome.Continue` before the result clears F544.
Thus a post-victory invitation is not bypassed by a stale unlock; native fresh retry also
starts at round1 with the hidden slots uninitialized. Defeat and retreat receipts retain F444 under the existing outcome
rules; their subsequent reentry must be distinguished from a fresh post-victory invitation.
No additional production defect has been established by this closure review. Outstanding
negative admission checks now reject enemy Rain with missing/wrong FullPartyHp binding and
other enemy items through AI selection, automatic decision validation and actual action
preparation, without consuming inventory. No additional production paths are required.

## Prepare a private candidate

Load `local/private-inputs.ps1` in the launching shell. Use the registered shared tools and
inputs read-only. All output directories below must be fresh checkout-local ignored paths.
`<base-gameplay>` is the retained `media/gameplay/hassan-talk-v1`; `<base-catalog>` is
`media/display-catalog/campaign-zh-cn-base-v1/world.zh-CN.json`. Reproduction uses this fixed
predecessor pair, not the already-mounted current selection. Do not change canonical metadata or the four-role selection.

```text
uv run --locked --with pillow==11.3.0 python -m sf2tool.remake_battle_scene_content --rom <registered-rom> --upstream <pinned-source> --battle 44 --campaign-selection remake/content/private/pre-voyage-opening.json --output local/issue2470/scene44
uv run --locked --with pillow==11.3.0 python -m sf2tool.remake_battle_scene_content --rom <registered-rom> --upstream <pinned-source> --field-death-base local/issue2470/scene44/battle-scenes.json --campaign-selection remake/content/private/pre-voyage-opening.json --output local/issue2470/scene44-field
uv run --locked --with pillow==11.3.0 python -m sf2tool.remake_fairy_woods_content --base <base-gameplay> --upstream <pinned-source> --canonical <registered-canonical> --rom <registered-rom> --assets <registered-product-assets> --graphics <registered-graphics> --scene local/issue2470/scene44-field/battle-scenes.json --catalog <base-catalog> --output local/issue2470/candidate
```

Among168 base files only `world.json` differs; five added members are
`inputs/battle44/{placement.json,scene.json,terrain.bin,battle-scenes.json}` and
`fairy-woods-zh-CN.json`. No base file is missing. The prior encounter entries, all base
scene files (including Battle26), and existing Chinese catalog rows are unchanged by direct
comparison. Map24 reuses Map23's
identical source atlas. Missing field sprites86/149 use registered graphics. Scene assembly
reuses complete current ally/equipment animation rows and their matching raster banks, plus
shared spells/healing/menu resources. It preserves Battle44's enemies, forest/background,
terrain selection and field-death bindings. Same-key differences are checked explicitly.
Battle26 content is not overwritten. Prepared/extracted assets remain local and private.
The final three commands were run from fresh directories without scratch content patches.
The fresh candidate passes the actual `OpeningNewGameReader` and paired catalog consumer.
Its gameplay inputs and all scene/resource members match the retained incremental candidate.
The only difference is an additional existing source pin for
`disasm/data/battles/spritesets/spriteset44.asm` in world provenance; old source pins are unchanged.
The final private candidate is `local/issue2470/fresh-candidate`; corresponding intermediate
directories are `fresh-scene44` and `fresh-scene44-field`. Substitute those fresh names in the
three commands above when reproducing the reviewed candidate. Preserve the earlier candidate
and failed runs; do not invoke obsolete scratch visual-patching scripts.

For a candidate run override `SF2_PRIVATE_EXPLORATION_CONTENT` with its `world.json` and
`SF2_DISPLAY_CATALOG` with `fairy-woods-zh-CN.json`; retain the current opening, entry and
main battle-scene selections. Use the ordinary
[debug launcher](../verification/debug-port.md#development-default) with a fresh isolated
external run directory, silent audio and hidden native desktop.

## Verification boundary

`FairyWoodsTests` exercises ordered AI, point/pursuit/Stay fallbacks, physical silence delivery,
enemy AURA selection/payment, Rain threshold/consumption, MUDDLE2 selection and actual status
resolution, winner-station failure, equipped spawn restoration, and dormant save reconstruction
with corrupt/mixed operand rejection and invalid enemy item rejection. Existing HiddenSpawn/HiddenSpawnSession and
BattleRegionProgram checks own occupancy retry, mode differences and ordered appearance.
No probe/helper test suite or new save format is introduced.

The explicit pre-session party is a controlled acceptance fixture, not player history:
three active allies use level20/HP120/baseATT110/DEF90/AGI80 and2000 starting gold, with the
ordinary current roster, action rules and formation. The weak defeat fixture changes only
pre-session HP/ATT/DEF. Neither fixture edits captured save history or invokes automatic victory.
This fixture predates the remake timer.

Rain and MUDDLE2 use unchanged host consumers: `BattleSceneState.IsAura` includes FullPartyHp
and sequences recovery targets; ordinary item gestures/messages and recovery reactions remain
shared with ally Rain. `BattleSceneView.DebuffSelector` maps MUDDLE2 to the existing selector9
and requires the existing debuff raster group. Scene44 carries those admitted donor resources.
No new host seam was added; individual native Rain/MUDDLE2 playback remains **Unknown**, rather
than requiring another battle solely to obtain those actions.

| Boundary | Current evidence | Limit / independent review |
| --- | --- | --- |
| Content and languages | **Confirmed:** fresh actual consumer accepts27 encounters and paired Chinese catalog with zero diagnostics; native English invitation and Chinese60000–60003, with no text fallback. | No full language matrix or public asset distribution claim. |
| Ordinary entrance / refusal | **Confirmed:** native Map23 entry, fresh/repeated Cancel, village return and reentry. Actual production session choice holds at Release, refuses held/repeated answers, then fresh Cancel returns without F444 or gold change. | The native semantic port sends discrete input; held-input evidence comes from the actual session commands, not a claimed keyboard hold. |
| Battle and hidden state | **Confirmed:** production session ordinary actions, eight spawn resets and natural leader victory; native leader victory and fresh retry from round1 with dormant hidden slots. | Rain/MUDDLE2 actual resolution is tested in Domain; individually witnessed native playback remains Unknown as explained above. |
| Victory return | **Confirmed:** native result returns Map23 (30,24), Left; next move and Talk1692 work. Gold2000→2330 remains2330 across interaction, Save/Continue, refusal and fresh retry. A second native completion clears F444/F544 again and retains4480 gold across next movement. | Different legal fights earn different ordinary kill rewards. No seed-equality or fixed-final-gold oracle; no debug victory. |
| Defeat / retreat | **Confirmed:** production sessions return Map23 (61,4), Up; defeat2000→1000 gold, retreat retains2000 and pays MP8→0 before return healing. Existing return code retains F444 for these outcomes. | No repeated native defeat/retreat; existing shared host seam and actual session receipts establish the finite return boundary. |
| Save / Continue | **Confirmed:** v6 battle round3 Query/Capture/Restore; native battle Save and new-process explicit-save load agree on actor/queue/regions/gold/actor state. Post-victory field Save then new-process ordinary Witch Continue restores Map23 (30,24),2330 gold and flags; next invitation works. | Battle cold uses the explicit-save launcher; field cold uses the ordinary menu. Controlled fixture lineage and absent historical-record boundary remain explicit. |
| Presentation | **Confirmed:** original and representative HD mode at1920×1080; sprite86/149 appear with HD96×96 bindings; trial enemy scenes use valid Original fallback while ally bodies use HD. Complete donor ally rows remain unchanged. | No screenshots, all-species/4K matrix or audiovisual parity claim. Native07/08 report two ObjectDB instances leaked at ordinary process exit; no runtime presentation failure was recorded. |
| Delivery | **Confirmed:** final engine gate3462 passed/51 skipped, Release adapter and selected tool builds0 warnings/errors, fresh consumer, public lint/design-contract/research-index checks. The clean committed planner has no unclassified path. | Actual CI and independent Draft PR review own final integration; local private acceptance grants no publication rights. |

The committed engine-scope plan is reproduced with
`uv run sf2 verify plan --scope engine --base origin/main --head HEAD`. Producer changes and
their exact planner registration have engine semantics; no research extraction behavior changed.
It selects engine-unit, adapter-build, research-public, private-admission-build,
live-inspection-build and h4-comparison-build. These local checks pass; compile-only tooling
gates do not attach to a process or replay research. The accepted-main advance contains only
documentation routing/publication changes and does not invalidate the product observations.

The retained candidate pair, preparation intermediates, checkout-local caches/builds/environments,
and external task runs total about1.265 GiB against the1.5 GiB budget. Compact semantic logs are
about1.12 MiB against8 MiB. Shared immutable inputs/tools and tracked repository assets are
outside that disposable-retention boundary. Preserve those outputs until independent review;
the native slot has been released for the next owner.

Native consumers and drivers have exited through ordinary Quit and the serial native slot is
released. The325 import-generated UID files were transferred unchanged, preserving relative
paths/lengths under ignored task scratch after all consumers stopped. Preserve all failed runs,
the incremental and fresh candidates, isolated saves and generated import files until review.
Original natural reach, hardware timing and audiovisual parity remain **Unknown**.

## Selected publication

The current [Elven Village repair pair](battle19-village.md#selected-repaired-pair) preserves
Map24, Battle44 and all four authored invitation lines. The following records the original
Fairy Woods publication and its predecessor recovery boundary.

The first Fairy Woods four-role selection used `media/gameplay/fairy-woods-v1` with
`media/display-catalog/campaign-zh-cn-fairy-v1`. Opening and entry retain their existing
revisions. The pair is assembled from the independently accepted fresh candidate; it does
not depend on a writable worktree. All 173 gameplay members and the separately selected
catalog match that candidate byte for byte. Within canonical storage, 167 unchanged regular
files reuse the immutable Hassan predecessor through NTFS hard links; the changed world,
five added members and separate catalog are independent copies. No file links to scratch.
The publication adds 121,324,676 copied bytes, below its 160 MiB allocation allowance.

The public projection contains 2,855 rows. Expanding grouped consumers before comparison
preserves every preceding binding and adds 1,435 bindings, including Battle44 consumers of
shared artwork; a changed grouped row is not a removed asset. The common resolver finds
12 Debug inputs and 200 Windows delivery files totaling 429,769,509 bytes, all within the
canonical media entity. Actual production content/catalog readers accept 27 encounters with
zero diagnostics. This verifies selected inputs; it is not a new Windows export, new native
playthrough, or a player-install upgrade. Native evidence above is retained by direct byte
comparison with the independently published candidate.

To recover, restore gameplay `media/gameplay/hassan-talk-v1` and display catalog
`media/display-catalog/campaign-zh-cn-base-v1` together, regenerate `current-media.tsv` from
that selection, and review the change. Both predecessors remain available. A later catalog
publication must preserve authored text IDs 60000–60003 as well as all preceding translations.
A save already inside the new optional encounter requires this content; rollback does not
claim that an older package can load an unsupported Battle44 save.
