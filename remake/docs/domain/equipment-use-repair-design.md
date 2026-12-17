# Equipment rules, Use, damage and Repair

## Whole-game equipment agreement (#2268)

**High rigor.** Equipment crosses stat refresh, physical construction, Item effects,
after-turn execution, custody, class admission, presentation and persistence. A permissive
reader alone would silently omit effects or destroy the wrong held copy. The outcome is all
original equipment definitions and their necessary consumers, including late weapons and
rings. The connected campaign still stops at the first Pacalon/Battle26 boundary. Later
recruitment, maps, smithing and other acquisition services remain with the campaign owner;
legal detached inputs can validate their equipment before those routes exist. No real save
or backup is an acceptance workspace. This section owns the implementation sequence;
the [complete item reconciliation](../content/campaign-items.md#whole-game-equipment-reconciliation)
owns individual rows. Slices A–D implement static equipment, physical prowess, turn recovery and equipment Use.
Slice E completes the source-legal equipment consumer table and representative late consumers;
the complete equipment consumer scope is independently accepted, recorded in
[#2268](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2268).

The accepted equipment-E publication is `derived/issue2274/equipment-v2`, built from the accepted slice-C package.
The [E reproduction section](#complete-equipment-consumers-2274) owns its complete consumer checks.
It retains SORC **v3** and its catalog, with independent
opening and Witch selections retained. Do not substitute rejected v2, earlier v1, or a removed
producer checkout. Reuse the existing Domain/Application/Content/adapter boundaries and
registered prepared assets. No new equipment platform, second item catalog, save format,
reference runner or per-item scenario framework is proposed. Ordinary source-backed definitions
must remain independent of the controlled witnesses used to test them.


## ABSORB equipment presentation (#2309)

The current admitted SPOIT set is Misty Knuckles30, Indra Staff92, Supply Staff96 and
Demon Rod101. All retain the accepted equipment Use rule: no cast payment, target MP
loss then separately capped caster gain, selected-copy wear/destruction, EXP and return.
The [ABSORB presenter](../godot/spell-presentation.md#absorb-family-playback-2309) binds
the original no-tile warp/flash mechanism to the Item gesture using the complete #2307
package. Production-reader closure covers all four; controlled native Indra, Demon Rod
and Supply Staff observations cover actual gain, full caster and empty target, plus
settings/fallback. Historical Indra Use/Repair and whole-equipment rule evidence below
retain their own scopes. Learned SPOIT, enemy admission and natural late custody are
not implied by this presentation binding.

## Complete equipment consumers (#2274)

**Confirmed (implemented and independently accepted).** The producer joins
original starts and ordinary/special promotion destinations to the registered #2001 walking/body
library. Against pinned `c834c652b6862bc5679fd7f69a38a7093206efc6`, the owning source tables are
`data/stats/allies/allystartdefs.asm`, `data/stats/allies/classes/promotions.asm`,
`data/stats/allies/allybattlesprites.asm` and `data/stats/items/itemdefs.asm`.
Paths above are relative to the pinned repository's `disasm/` directory. The source-backed set has **94 equipment definitions, 439 class/item pairs, 59 member/class pairs,
912 member/class/equipment tuples and 557 member/class/weapon tuples**. Adding one explicit bare
row per member/class gives **616 appearance keys and 16,016 selections across 26 scenes**.
The pinned `allystartdefs.asm` has32 rows, but `sf2enums.asm` defines
`COMBATANT_ALLIES_NUMBER=30`. Rows30/31 are both RDBN and are outside the30 playable allies.
Each excluded row contributes24 legal weapons,30 equipment combinations and one bare appearance:
excluding them explains exactly61→59 member/class pairs,605→557 weapon tuples,972→912 equipment
tuples and666→616 appearance keys. Rohde and Higins do start promoted, but do not explain this
count correction; no hypothetical base-class records are added for them.

RBT29, GLM30 and RDBN31 now have named class, source prowess and AI target-priority operands
(`data/battles/global/aipriority.asm`). Late members20–29 have the necessary original start/growth,
class/mask, portrait and prepared bodies. Original effective starting level uses the class>=11
threshold, including its TORT behavior; HEAL3 initial prowess preserves the packed source rule.
No later recruitment, map, natural acquisition or complete late growth campaign is connected.
The scene's optional explicit source class distinguishes RDBN from its shared BRN body22.
All item-null rows are explicit; weapon selector255, fists and arrows retain source layering.
Rings retain the selected body. Mask-NONE items102/110 remain refused for player equipment.

Recipe11 extends the existing historical roster with30 members. Field exact snapshots and battle
records use the existing historical-roster upgrade, retaining existing party values and RNG while
adding detached late members. No save format or second equipment authority is introduced.
The two coupled persistence owners are `FieldPartySnapshot` and `SettledFieldSnapshot`; source
growth admission, class rules and target priority are dependencies of these late equipment holders.

The complete publication is `derived/issue2274/equipment-v2`; independent opening #2252, Witch
#2255 and Chinese catalog #2266 remain selected. The registered review bundle is
`derived/issue2274/review-v2` under `SF2_SHARED_INPUT_ROOT`. It contains the actual production-reader
consumer, launchers, controlled seeds, receipts and completed failure logs. From the isolated
checkout with its private configuration loaded:

```powershell
$review = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2274/review-v2'
& (Join-Path $review 'Verify.ps1') -Repo (Get-Location).Path
uv run python (Join-Path $review 'assets-check.py')
uv run sf2 verify adapter
```

To regenerate the package, select the registered pinned disassembly root as `$upstream` and
a fresh ignored destination as `$destination`, then use the existing producer (no new capture):

```powershell
uv run python -m sf2tool.remake_retail_assets --root (Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2001/retail-v1') --base (Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2272/equipment-v1') --upstream $upstream --mount $destination --family equipment
```

`Verify.ps1` stages the consumer locally and runs production `OpeningNewGameReader`, actual
equipment choices/equip and `TryAllyVisual`, checking every legal key in every scene. It compares
source code/mask/ordered effects/Use, body/palette, weapon layers, animation headers, indices,
signed frame offsets and projectile selectors; it also restores accepted field/battle records.
It checks actual selected HD dimensions, format and bytes for 27,144 body and 17,160 weapon
references, using the predecessor production reader as the accepted-content source. The raster comparison checks all260 distinct weapon
frames against the prepared 4bpp palette and newly mounted bodies byte-for-byte. The package has
174 files / 368,469,461 bytes: only world.json and Battle26 scenes change from C, a 2,715,895-byte
increment. [Asset owner](../content/asset-inventory.md#complete-equipment-successor-2274) records
the four-family pilot, measured mount/reader memory, runtime and budget boundaries.

Independent review found that v1 remapped weapon keys without carrying their HD bindings.
The strengthened consumer reproduces `weapon HD lost battle-1/weapon75/frame0` on immutable v1;
v1 and `review-v1` retain that failure and the original rule/native-family evidence. V2 copies HD
only from the same accepted item/frame, rejects conflicting donors, and leaves bare/no-layer
rows unchanged. Old 128px versus new 64px original rasters have equal normalized visible pixels;
only transparent RGB differs. Shared selectors never substitute another item's palette/art.
The v2 `redbaron-hd` ordinary-input receipt selects Great Sword64 frames0–2 with `weapon.hd=true`
and 256px textures, settles and saves, exits0 with4 retained ObjectDB warnings. Its new Red Baron
body has no prior HD variant and correctly remains Original. Existing multitype native evidence
is reused from `review-v1`; v2 changes no gameplay or adapter code.

Native `Boot.ps1` accepts `-Repo`, `-Mode`, `-Sample`, `-Journey`, `-SaveRoot`, `-Seed`,
`-Language`, `-Actor` and `-Target`. Use a fresh sample/namespace and an explicitly disposable root.
The modes are `field-cold`, `battle-cold`, `attack`, and `field-equip`. Original controlled seeds
and saved slots remain under `review-v1/seeds` and `review-v1/receipts`; v2 provides its own
`redbaron-hd.json` and `receipts/redbaron-hd`. All are private controlled records.
For example, replay a published old-field slot with `-Mode field-cold -Language en`, or the
v2 `redbaron-hd.json` with `-Mode attack -Actor ally-28 -Target enemy-12 -Language en`.
The v2 runner explicitly selects HD; earlier seeds/receipts remain in `review-v1`.
Drivers use ordinary input and read actual state/projection; they take no screenshots.

| Receipt | Observed boundary |
| --- | --- |
| old-field-en / old-battle-zh | Accepted pre-E field and battle cold Continue; recipe11 and30 members |
| robot-en3 | Robot26 body20, bare physical attack and next legal movement |
| redbaron-zh / redbaron-cold-en | Red Baron28 body22 with explicit Great Axe39 layer; attack save and fresh Continue |
| fist-en | Sheela25 MMNK body19, Iron Knuckles29 attack without fabricated overlay |
| golem-zh | Claude29 body23 bare attack and next movement |
| late-field-zh / late-field-cold-en | Controlled late holder28 equips Great Axe39 through PartyStatus, saves and cold continues |

All listed final native processes exited0. Old-field had no ObjectDB warning; battle-cold and field
equipping reported2 and attack runs4. These retained warnings remain with #1716. Earlier Robot
attempts retain malformed controlled-seed rejection and a real `ai-target-class` failure; the
source-backed priority rows corrected the latter. Seed construction/reconstruction failures,
zero-valued memory instrumentation and unavailable optional Pillow attempt are preserved too.

The completed engine run had3374 passed,50 skipped and one new fixture failure:
`HistoricalSaveRosterTests.EquipmentRosterUpgradePreservesExactVisitPartyAndRandomState`
(`field-visit-actor`). Its fixture incorrectly mixed legacy visit state; the corrected focused
party/RNG test plus affected files passed24 tests. After the native AI finding, focused
`LateEquipmentTests|TargetSelectionTests` passed73 tests. The completed broad failure is not
relabelled interrupted or overwritten with a new aggregate. Final adapter compilation and the
complete published production-reader check pass. The initial default planner selected research/tooling partitions because the new prepared-asset
producer was absent from its engine allowlist; the explicit engine-scope rejection remains in the
review bundle. Following the shared-path ownership transfer, its single path is registered in
`REMAKE_PRODUCER_PATHS`. This is a prepared remake transformer, with no new research extraction
semantics; research changes to shared producers still require their research selection. Public Ruff,
design-contract and research-index checks pass. The final clean-head `--scope engine` plan and
actual CI are recorded with the frozen PR's Git objects. No planner tests or framework were added.


Natural late recruitment/acquisition, later campaign, original full choreography #2104 and
lifecycle #1716 remain separate. Chinese rendering reuses the registered catalog and existing
fallbacks; this does not assert complete Chinese proper-name coverage. A–D effects, including
unique effects, remain their accepted mechanisms; E does not replace them with admission-only
claims. Main-gate has independently accepted the complete equipment consumer scope.

### Audit result and decisions

**Confirmed (static).** All 128 item rows in the registered static input agree with pinned
`c834c652b6862bc5679fd7f69a38a7093206efc6` `data/stats/items/itemdefs.asm` for class mask,
range, price, category flags, Use expression and three ordered effects. There are 85 weapon
and nine ring definitions, including two weapons with mask NONE. The [source/ROM contract](../../../docs/design/contracts/party/item-definition-data.md)
owns their original packing/parity. The downloaded source uses LF while the registered source
digest was made with CRLF; direct parsed-field comparison agrees. No content mismatch was
resolved by changing provenance. The registered USA ROM passes `uv run sf2 rom verify`.

**Confirmed (accepted audit baseline before slice A).** Allied Content admitted 45 weapons and six
rings. Guardian91 and Thieve's Dagger106 were already offered by connected shops but rejected
by the weapon effect filter. Iron Knuckles29 and Great Axe39 pass that filter but have no
item-specific allied row in the selected Battle26 scene. Rare ordinary ATT weapons are also
excluded by the category filter. Equipment data, admission, an appearance row, actual gameplay
and natural custody are different claims; none implies the next.

| Execution boundary | Existing authority and actual missing behavior | Decision |
| --- | --- | --- |
| Equip and refresh | `BattleEquipment` stores weapon ATT/critical only; DEF/AGI/MOV use only `RingBonus`. `WornCurse` and `RefreshCurse` recognize rings only. `PrivateFieldPreparation.Weapons` filters mixed effects and almost all rare weapons. | Extend the existing weapon terms with signed stat adjustments and curse metadata, preserving source order and per-step clamps. Reuse equip, transfer, church cure, Repair, growth and restore. Include equipped weapon and ring in curse derivation/removal; do not add an independent persistent curse authority. |
| Physical action | `PhysicalCriticalRule.IncreaseCritical` exists; double/counter changes and Gisarme cutoff do not. `Sf2PhysicalAction` reads the defender's definition directly for counter chance, so changing only attacker projection is insufficient. | Derive both actors' effective prowess from live equipment. Reuse the physical RNG/reaction/death pipeline. Model SET_CRITICAL separately from Gisarme's item-specific cutoff. |
| After-turn | `BattleActionCommitter.NeedsAfterTurn` has no gear-recovery predicate; `BattleAfterTurnContinuation.AfterCounters` proceeds directly to poison/refresh. | Add recovery terms to admitted equipment and consume them in this existing continuation, including otherwise status-free Stay. Do not put recovery in stat refresh, selection, field walking or save reads. |
| Item Use | Offensive breakable and ATTACK/BOOST/SPOIT equipment paths exist. `Sf2ItemAction`'s healing path always consumes the slot; healing/cure equipment cannot safely be added to its table. | Reuse each spell's targeting/effect implementation with explicit Item origin and one selected-slot wear transaction. Add the missing healing/cure and status/damage bindings; do not invent another spell engine or put these items into the Magic book. |
| Class and appearance | `Sf2ClassRules.SourceClass` stops at MNST28. The current world has no growth records for late members20–29; RBT29/GLM30/RDBN31 have no named class mapping and no corresponding complete scene admission. | Admit the necessary original class/party records and prepared bodies for legal controlled equipment consumers, with correct unarmed behavior. This does not connect recruitment or later chapters. Existing class variants also need a complete member/class/item key check. |

**Confirmed (static original recovery order).**
`code/gameflow/battle/battleloop/processafterturneffects.asm`,
`@ApplyHolyStaffRecovery` through `@UpdateStats`, processes Holy Staff97 HP+3, Mystery
Staff100 MP+2, Life Ring124 HP+5, then poison and final refresh. It selects actual equipped
identities, caps to maxima, and emits message356/357 only for positive recovery. Holy Staff
plus Life Ring is two ordered operations, not one +8 message. The item-table HP_RECOVERY and
MP_RECOVERY labels alone do not establish this timing. Original natural play at these seams
remains **Unknown**; no new H3 run was made for this audit.

**Confirmed (static original cutoff).**
`code/gameflow/battle/battleactions/determinecriticalhit.asm` checks the equipped Gisarme
after a successful ordinary critical draw. DESOUL immunity prevents cutoff; otherwise it sets
cutoff and clears the normal critical marker. This is additional to the item's SET_CRITICAL6.
The implementation slice must follow its damage/death/message consumers and verify immune,
nonimmune, miss and counter cases before claiming closure. Existing DESOUL spell support does
not itself implement this physical branch.

The [growth contract](../../../docs/design/contracts/party/level-up.md) confirms Ninja Katana's
source `0x94 → 0x24` double-increase behavior, including loss of the counter field. Main-gate explicitly accepted preserving that result for this equipment work; slice B retains
the lost counter field rather than modernizing the handler. Counter Sword uses `0x94 → 0xD4`; Gisarme uses `0x94 → 0x96`. Unused SET_DOUBLE and
SET_COUNTER handlers are not required by the 94 definitions.

### Finite implementation sequence

Main-gate opens and dispatches these five child outcomes serially after independent design
review. The estimates are engineering ranges, not runtime promises or permission thresholds:
roughly 4–8, 3–6, 3–6, 6–12 and 6–12 working hours respectively, including tests and review fixes.
Reassess at each handoff or if a new rule authority/save representation is required. The parent
records the independently accepted five outcomes and final checklist. The accepted audit contained no
production implementation; slice A status is recorded below. Each child updates the rows it actually completes.

1. **Static equipment, signed stats and weapon curses.** Independently make current-shop
   Guardian91 add ATT22/DEF5 and Thieve's Dagger106 add ATT17/AGI5, with real appearance,
   removal and cold Continue. Admit ordinary rare ATT/critical gear and mixed positive/negative
   stats, plus White/Evil ring passive terms; keep unimplemented Use explicit until slice4.
   Generalize existing curse custody/cure/Repair to weapons and rings. Do not admit a recovery
   or prowess item while silently dropping its unique term. Dependencies: accepted current
   source/content only. Primary paths: `remake/src/Sf2.Remake.Domain/Battles/Rules/BattleEquipment.cs`,
   `remake/src/Sf2.Remake.Content/Scenarios/PrivateFieldPreparation.cs`,
   `PrivateBattleActionBindings.cs` in that directory, and affected existing growth/field stat
   consumers. Include `EnemyEquipment` and source physical admission without applying an
   ally-only class gate to enemies or adding weapon ATT twice to initialized enemy stats.
   Extend `BattleWeaponDefinition` with optional immutable terms so existing authored
   definitions remain compatible. Apply equipped effects in actual carried-slot order, with
   each operation's source clamp, rather than a fixed weapon-then-ring order or a summed delta.
   **Confirmed (static):** pinned `UpdateCombatantStats` initializes current stats, applies status
   effects, then walks from `COMBATANT_OFFSET_ITEMS` by `ITEMENTRY_SIZE`, calling `ApplyItemOnStats`
   for each nonempty equipped slot. There is no separate weapon/ring phase.
   [Pinned loop](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/updatecombatantstats.asm#L10-L44)
   · [Existing slot-order and clamp contract](ring-equipment-design.md#original-rules-and-evidence).
   Behavior acceptance includes swapping the weapon and ring's carried positions, checking
   each intermediate clamp at zero/cap edges, mixed stats under BOOST/SLOW,
   queue unchanged by AGI equip, MOV preview/undo,
   two cursed slots/cure, failed Give/Sell/Repair, valid removal, growth/promotion and restored
   words. One ordinary Guardian shop purchase/Equip and a legal controlled negative-stat weapon
   witness suffice; ordinary Dagger shop stock must still be admitted. Mount the relevant
   existing prepared weapon selectors through the current producer; do not rework all art here.
2. **Prowess and Gisarme physical behavior.** Depends on slice1's shared weapon definition.
   Own `EngineBattleState.cs`'s `PhysicalCriticalRule`, `BattleEquipment.Physical`,
   `Sf2PhysicalAction.cs` and `PhysicalStrikeRules.cs`, with the existing reaction/message
   consumers only where cutoff requires them. Admit Counter Sword68, Ninja Katana108 and
   Gisarme109, retain ordinary increased-critical swords/arrows. Cover both attacker and
   defender equipment, counter direction, misses, immunity, lethal cutoff, reward/drop/death,
   legal class refusal and unequip/restore. Use small deterministic actual-engine cases and
   one short native cutoff/counter observation; no per-item battles or new RNG harness.
3. **Equipped HP/MP recovery.** Depends on slice1. Own `BattleEquipment` recovery terms,
   `BattleActionCommitter.NeedsAfterTurn`, `BattleAfterTurnContinuation` and its existing
   scene/message wait representation; add a focused Domain recovery rule only if it keeps the
   numerical responsibility out of Application. Admit Holy Staff97, Mystery Staff100 and Life
   Ring124. Test status-free Stay, both slots, full resources, poison ordering, dead/absent/reserve
   actors, multiple queue entries, no RNG/EXP, remove and Continue. One ordinary native turn
   using a legal controlled holder must show ordered resource/message results. Saved settled
   state must not double-apply recovery on load.
4. **All equipment Use effects and durability.** Depends on slice1 and consumes accepted slices2/3
   without modifying their semantics. Own `PrivateBattleActionBindings`, `Sf2ItemAction`,
   `EquipmentItemUse`, `Sf2AttackSpellAction`, `Sf2SupportSpellAction` and the existing healing/
   cure rule and scene consumers. Cover ATTACK1, BOOST1, SPOIT1, BLAZE2/3, BOLT1/2, FREEZE3,
   MUDDLE1, DISPEL1, DESOUL1, HEALIN1, DETOX2 and AURA2. Reuse admitted spell definitions and
   their power/radius/resistance/progression rules. Equipment Use ignores MP and Silence,
   checks current class even when bare or broken, and performs effect before one wear check.
   Healing gear must not pass through unconditional consumption. Cover failed/no-effect,
   self/multi-target, canceled/stale action, wrong class, zero MP, damaged destruction and exact
   slot compaction; preserve effect RNG → wear → reward ordering. Retain mask-NONE player
   refusal for Iron Ball102/Taros Sword110 and enemy no-wear behavior. Field Use must follow
   the original field-item table/refusal owner rather than exposing every battle spell. Native
   witnesses: one healing/cure, one status, one offensive equipment use plus Repair and cold
   Continue; existing Black/Power/Protect/Indra witnesses are regression references. #2104
   retains unimplemented original spell choreography, never an excuse to omit the Use rule.
5. **Complete class/resource consumers and final reconciliation.** Depends on slices1–4.
   Own `Sf2ClassRules`, the source party/class binding in Content, `BattleSceneContentReader`
   and existing growth/appearance consumers needed for legal late equipment holders. Bind only
   the source combat operands and minimal detached records necessary for equipment, rather than
   connecting full late-character growth journeys. Reuse
   prepared assets via `src/sf2tool/remake_retail_assets.py` and its current family modules;
   `remake_private_package` owns closure publication. Do not implement future joins, smithing
   or maps. Verify all legal source member/class/item tuples, including explicit unarmed,
   weapon/body separation and innate no-layer classes. This includes late members and current
   members' missing legitimate variants, not just RDBN weapon use. Check all existing scene
   consumers, field/battle save restoration and late-class controlled ordinary input. Publish
   one complete reusable successor from the accepted package; preserve independent opening,
   Witch, catalogs, maps and audio. The [asset plan](../content/asset-inventory.md#whole-game-equipment-resource-plan-2268)
   supplies the resource bound and pilot conditions.

Paths above describe responsibilities for dispatch, not permission for concurrent writers or
an unchecked path glob. Each child declares its exact files after tracing the affected consumer.
The same `BattleEquipment`, Content bindings, engine test files, capability and item/asset owners
are shared serial surfaces. No slice consumes unmerged conclusions; rebase on accepted main.
Tests belong in the existing equipment, physical, after-turn, item, promotion and save behavior
test owners, with at most one focused new file per genuinely new behavior. Do not test parsers,
observation drivers or planners. Run affected engine behavior tests and `uv run sf2 verify adapter`
for implementation, then the clean-head dependency plan interpreted under the current engine
policy. Documentation-only design uses document checks, not those runtime gates.

### Whole-game acceptance and compatibility

- Reproduce the 94-row source reconciliation and use the final **production reader** to inspect
  every definition, exact mask/effect/Use term and all 439 legal class/item pairs (ALL expands
  to 32 classes; NONE to zero). Inert mask-NONE definitions are retained and player-refused,
  not silently omitted from the reconciliation. Count is a completeness cross-check, never
  a substitute for actual values or behavior. Add the legal member/class mapping before
  checking appearance keys; raw scene-row presence is insufficient.
- From the final mounted package, compare every expected member/class/item key and an explicit
  unarmed key against actual reader results in all 26 loaded encounter scenes. Rings must retain
  body/weapon identity; fists and other source no-layer items must not invent a weapon overlay.
  Verify required frames, palettes, animation selectors and projectile families. Preserve
  predecessor assets and compare complete dependency closure without producer-local inputs.
- Use short ordinary input for current acquisition callers and legal detached controlled
  setups for future items/classes. Observe new effect families, damage/destruction/unarmed
  refresh, actual body/weapon projection, Save and a fresh-process Continue. Also preserve a
  prior accepted field and battle save, both languages and the independent opening/Witch.
  No real saves, screenshots, grinding or whole-campaign replay are needed.
- Existing save words encode identity/equipped/broken and existing growth/applied-status fields
  encode stat bases; definitions should reconstruct new derived effects without a format change.
  If actual evidence requires a new durable field, stop that child at the interface decision,
  explain old-save compatibility and amend this owner before implementation. Do not loosen
  validation or mutate historical saves to make the comparison pass.
- Each child records completed failures, actual CI, exact head/tree, remaining original-runtime
  Unknowns and any unavailable original spell art. The final review must leave no equipment
  rule or necessary consumer deferred under the parent. Future acquisition remains a named
  campaign boundary; original animation-only gaps remain explicitly with #2104. Neither
  boundary licenses claiming natural acquisition or original animation from controlled play.

## Whole-table equipment Use (#2273)

**Confirmed (static and production admission).** The fixed `c834c652` item table has94 equipment
rows and25 nonempty Use rows. Every such row now binds in all26 encounter definitions: ATTACK1,
BOOST1, SPOIT1, BLAZE2/3, BOLT1/2, FREEZE3, MUDDLE1, DISPEL1, DESOUL1, HEALIN1, DETOX2 and AURA2.
The source spell definitions are selected independently of possession, while actors' learned books
are unchanged. Attack and support items reuse their existing spell numerical/resistance/reward
rules. Healing equipment carries the existing `HealingSpellDefinition` through `HealingItemDefinition`;
`Sf2HealingRule.Reaction` and `HealingTargetRules` own its healing/cure computation and recipient order.
No second effect engine, save representation or Magic-book grant is introduced.

**Confirmed (engine behavior).** Current class eligibility applies to bare, worn and damaged Use.
MP and Silence do not block or pay for Item actions. HEALIN1 restores at most10 HP; equipment AURA2
uses raw15, range0–3/radius2, with source-order living allies. DETOX2 clears poison and stun, preserving
other status bits; an ineffective cure takes its existing effect RNG. Each action constructs all
effects, invokes `EquipmentItemUse` exactly once for the selected slot, then computes its existing
reward. Intact equipment takes one range4 draw; an already damaged item is removed/compacted without
that draw. Other copies retain their words. Canceled/stale/refused actions publish no wear or effects.
The scene sequences every healing recipient and displays the common damage/destruction notice before
reward, including English healing-item feedback. Hostile status Item scenes use opposing sides.

**Confirmed (static).** `AdjustSpellPower` in
`code/gameflow/battle/battleactions/calculatespelldamage.asm` applies promoted scaling only to
`BATTLEACTION_CAST_SPELL`; Item healing and offensive effects retain raw source power. The
`rjt_FieldItemEffects` table in `code/common/stats/items/fielditemeffects.asm` contains3,5,9–15,
not equipment. The existing Field capability table is unchanged and the production consumer checks
that no equipment Use leaks into it. Iron Ball102 and Taros Sword110 retain mask NONE and reject
player Use before effect/wear; the accepted enemy Taros actual-slot/zero-MP/no-wear path is unchanged.
This does not add a future enemy AI or campaign route for Iron Ball.

### D reproduction and retained boundaries

Reuse `derived/issue2272/equipment-v1` directly, with the #2266 catalog, #2252 opening and #2255
Witch selections. No asset successor is needed for this rule slice. The registered
`derived/issue2273/review-v1` holds `Boot.ps1`, `consumer/Verify.ps1`, ordinary-input drivers,
controlled seeds and receipts. Boot stages helpers into the caller's own checkout and requires a
fresh disposable save namespace. It never writes the registered package or seed. Build the Debug
adapter through the protected SDK environment before native use; Release `verify adapter` alone
does not refresh Debug playback. All source changes remain below1,000 lines per file.

```powershell
. ./local/private-inputs.ps1
$review = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2273/review-v1'
& (Join-Path $review 'consumer/Verify.ps1') -Repo (Get-Location).Path
& (Join-Path $review 'Boot.ps1') -Repo (Get-Location).Path -Mode use `
    -Sample aura-review -Journey aura-review -SaveRoot $freshExternalSaveRoot `
    -Seed (Join-Path $review 'seeds/aura.json') -Target ally-1
# Repeat only the two other representative families when reviewing them:
# seeds/dispel.json, Target enemy-1, Language zh-CN; seeds/bolt.json, Target enemy-1.
& (Join-Path $review 'Boot.ps1') -Repo (Get-Location).Path -Mode repair `
    -Sample repair-review -Journey repair-review -SaveRoot $freshExternalSaveRoot -Language zh-CN `
    -Seed (Join-Path $review 'receipts/aura02/after-action-slot.json')
& (Join-Path $review 'Boot.ps1') -Repo (Get-Location).Path -Mode field-cold `
    -Sample cold-review -Journey cold-review -SaveRoot $freshExternalSaveRoot `
    -Seed (Join-Path $review 'receipts/repair03/repaired-slot.json')
```

The three seeds derive from C's registered `controlled-vicar-recovery.json`, retaining the source
class, book and equipped weapon. Only slot2 becomes bare23 for VICR Sarah,54 for BRGN Rohde or25
for SORC Kazin; the selected holder has MP0/Silence0x200 and is swapped into queue position0, main
seed0. The two hostile witnesses place enemy1 at(5,24). These are legal **controlled** late holdings
and arranged turns, not natural acquisition. Native input confirms the existing tile, Item, slot2,
then the selected recipient; state and projection are observed without screenshots.

- `aura02`: seven recipients, including full-HP targets; Sarah HP10→25 from AURA, then accepted
  Holy/Life after-turn recovery to33. MP stays0; bare White Ring23→279 once;25 EXP. The projected
  item and wear messages precede reward. Chinese `cold-battle01` re-saves identical complete decoded
  battle `data`, without replaying Use or recovery.
- `dispel01`: Rohde's Grand Cannon54→310 despite the spell failing against enemy1; MP0 remains0,
  enemy status stays0 and1 EXP is awarded. Chinese item/ineffective/damage feedback completes.
- `bolt01`: Kazin's Evil Ring uses BOLT2, enemy1 HP37→17, MP remains0, ring25 remains intact.
  That historical witness used the primitive effect; current original BOLT binding is described below.
- Repair continues from the actual AURA save through normal Stay turns, Bowie's EGRESS to Map36,
  and the Pacalon merchant. Canceling the1250 quote preserves8747 gold and279. `repair03` confirms
 7497 gold and23, saves in the castle, and English `cold-field01` re-saves identical complete
  decoded field `data`. `repair02` preserved the canceled quote but its driver reselected an intact
  slot, so it did **not** repair; the corrected run starts from that retained field save.

Verification: the initial engine project run passed3353 tests with50 existing private-input skips.
The affected equipment/healing/Taros run passes56 cases after correcting its one test-input failure;
two additional mask-NONE cases pass separately. Adapter Release/Debug builds pass. The production
reader checks all94 rows/25 Use bindings in26 encounters, field exclusion, inherited A/B/C appearance
keys, SORC books, independent opening/catalog and prior field/battle saves. The owning reconciliation
command passes128 pinned item rows/94 equipment/439 static class pairs, and the registered ROM verifier
passes. These checks do not perform E's exhaustive legal member/class/body verification.

Retained failures: `equipment-first.log` contains one DESOUL test-definition failure (the test supplied
MP cost0 instead of source8); the corrected targeted run passes while Item still pays no MP.
`consumer-all.log` contains the observer's incorrect expected Use count24; source enumeration is25
and corrected admission passes. The first native launcher failed before Godot because of an unset
local path variable. `repair01` could not resolve the observer's relative LegacyFight script and was
explicitly stopped before action; the fixed observer uses its own script directory. Successful Use
and Repair processes exit0 with two or four ObjectDB warnings; both cold-only runs exit0 without
warnings. Retain these logs and the earlier #1716 access-violation evidence; this slice does not
investigate or close lifecycle behavior.

**Unknown / remaining:** natural original equipment Use at these seams was not newly observed;
source-static evidence remains distinct from controlled remake input. Independent original effect
choreography remains #2104. E supplies the independently accepted legal late holders and exhaustive
body/weapon keys; future acquisition/recruitment/maps remain owned by the campaign. #2268 records
the accepted whole-game equipment scope.

## Equipped turn recovery (#2272)

**Confirmed (implemented and bounded remake observation).** All85 weapons and nine rings now
have passive definition admission, including the two player-refused mask-NONE weapons. Holy
Staff97 adds ATT29/HP3, Mystery Staff100 ATT39/MP2, and Life Ring124 HP5. Existing class masks,
equipped words and source nonbreakable constraints apply. Equipment Use is implemented by D below;
exhaustive legal body/class closure is independently accepted in E and recorded under #2268.

The Domain `EquipmentRecoveryRules` calculates each capped delta from the live equipped weapon
or ring and current vitals. `BattleActionCommitter.NeedsAfterTurn` admits an otherwise status-free
Stay when a positive delta exists. The existing `BattleAfterTurnContinuation` runs weapon HP,
weapon MP, ring HP, poison and final stat refresh after the existing status counters. Recovery
commits before its356/357 notice, matching the pinned source; matching presentation completion
advances to the next step without applying the same recovery twice. Holy plus Life therefore
shows two independent deltas, regardless of carried-slot order. Full resources produce no notice.
No new queue, clock, persistence field, RNG draw or EXP award is introduced. Dead/off-board/reserve
actors cannot recover; query, equipment change, refresh and save/load do not invoke the turn rule.

The small [engine behavior cases](../../tests/Sf2.Remake.Engine.Tests/EquipmentRecoveryTests.cs)
exercise both carried orders, both resources, individual caps, poison ordering, empty-status Stay,
multi-entry turns, stale completion, free refresh/removal, dead/absent/reserve actors and fabricated
broken-word refusal. All9 cases pass. The engine run passed3353 with50 existing private skips;
adapter Release and Debug builds passed. This retains A/B behavior in the same engine run.

Direct inspection of pinned `c834c652b6862bc5679fd7f69a38a7093206efc6`
[`ProcessAfterTurnEffects`](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleloop/processafterturneffects.asm)
confirmed recovery writes before each positive-delta message and poison afterward. This is static
original evidence, not original natural runtime evidence; original reach/timing remains **Unknown**.

### C reproduction and retained failures

Load `local/private-inputs.ps1` in the invoking PowerShell process and use the existing controlled
SDK environment, `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`, `UseSharedCompilation=false` and
`nodeReuse:false`. Run `uv run sf2 verify engine`, `uv run sf2 verify adapter`, then a Debug adapter
build for native play. Subsequent test-only correction used the engine project with
`--configuration Release --no-restore --filter FullyQualifiedName~EquipmentRecoveryTests`.
The clean-head default plan has no unclassified paths. Its engine interpretation uses
`uv run sf2 verify plan --scope engine --base origin/main --head HEAD`: this is an equipment
consumer/asset mount change, with no research extraction or harness semantics change. Engine,
adapter, PrivateAdmission and LiveInspection builds and the selected public ruff/design-contracts/
research-index checks passed. No normal Python research/full profile or H3 run is required here.

The immutable `derived/issue2272/review-v1` registration holds `Boot.ps1`, `consumer/Verify.ps1`,
runner, controlled seed and receipts. `derived/issue2272/equipment-v1` is the complete package;
the unchanged #2266 display catalog and independent #2252 opening/#2255 Witch remain selected.
Boot stages only helpers into checkout-local scratch and requires a fresh external disposable
save root/namespace. The source seed is A's `battle-91-seed-v2.json`. On its detached copy, ally1
receives the accepted VICR progress/loadout from
`derived/issue1956/vicar-review/receipts/vicar-heal101/after-action-slot.json`; both live and progress
item words become `[225,252,0,127]`, HP10, MP5, ATT77, status0 and queue cursor0. Other state is
retained. Re-encode the UTF-8 payload with the existing save-envelope digest; do not modify either
registered input. Late possession and this arranged turn are **controlled**, not natural acquisition.

```powershell
. ./local/private-inputs.ps1
$review = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2272/review-v1'
& (Join-Path $review 'consumer/Verify.ps1') -Repo (Get-Location).Path
& (Join-Path $review 'Boot.ps1') -Repo (Get-Location).Path -Mode recovery `
    -Sample recovery-review -Journey recovery-review -SaveRoot $freshExternalSaveRoot `
    -Seed (Join-Path $review 'seeds/controlled-vicar-recovery.json')
& (Join-Path $review 'Boot.ps1') -Repo (Get-Location).Path -Mode battle-cold `
    -Sample cold-review -Journey cold-review -SaveRoot $freshExternalSaveRoot -Language zh-CN `
    -Seed (Join-Path (Get-Location) 'local/issue2272/review/receipts/recovery-review/after-action-slot.json')
```

`recovery02` uses title Continue, Enter to confirm the current tile, Space to select Stay and
Enter to commit. Ordinary scene projection shows Sarah HP10→13 with3 HP, then13→18 with5 HP;
MP5, EXP, both RNG seeds, gold8747 and round1 remain unchanged. Next input belongs to ally4.
Save and independent Chinese `cold01` Continue/re-save preserve the entire decoded `data`,
including resource values and worn words. Reader verification resolves eight added legal
member/class/item appearance keys in all26 scenes, retains A/B keys, SORC growth/books, independent
opening and catalog, and restores the accepted prior field/battle samples. This is not an extra
per-item native battle or a claim that all E combinations have been mounted.

Retained failures: `engine-first.log` records a compile-only local-variable shadowing error;
renaming the new sequence local fixed it before the passing engine run. Native `recovery01`
used W instead of the configured Space Stay binding and stopped at ActionChoice; no recovery
occurred and the observer exited2. Corrected `recovery02` exited0 with four ObjectDB warnings;
`cold01` exited0 with two. Both retain console, resource/message observations and saves. These
shutdown warnings do not resolve or resume #1716; B's independent post-save access violation
remains its separately recorded failure. No real player save, screenshot, new original capture,
mainline chapter or lifecycle investigation is part of this slice.

## Static equipment and weapon curses (#2270)

**Implemented static-equipment behavior.** The connected source catalog retains
all 94 definitions and their complete class masks without requiring present custody. The passive
reader admits 80 weapons and eight rings, including player-ineligible Iron Ball102/Taros Sword110.
At the slice-A boundary Counter Sword68, Ninja Katana108 and Gisarme109 were excluded;
[B now admits them](#equipment-prowess-and-gisarme-2271). [C now admits Holy Staff97, Mystery Staff100 and Life Ring124](#equipped-turn-recovery-2272). The source metadata is retained, not used to
silently discard their unique effects. New equipment Use remains D, and full legal class/appearance
closure remains E. No future acquisition, class roster, recruitment or main campaign advance is added.

`BattleWeaponDefinition.Stats` is an optional immutable ordered list of signed operations. Legacy
hand-authored weapon definitions still use `AttackBonus`. `BattleEquipment` applies statuses first,
then each worn slot's operations in actual pack order. ATT/DEF/MOV clamp after every operation;
AGI increase preserves the current high bit and caps the low seven bits, while decrease uses packed
subtraction/clamping. Bases, live queue and save format do not change. Initial enemy ATT receives
its difficulty adjustment then its equipped operations once; growth, removal and restore use the
same calculation. Weapon range and critical increase remain in the existing physical projection.

A worn cursed weapon or ring derives the existing CURSE status. Swapping/unequipping either cursed
category is refused. Cure removes the equipped bits from both categories while preserving damage;
Give, exchange, Drop, Sell and Repair reuse their existing selected-word checks. Bare damaged
admitted gear remains repairable, including equipment whose Use is deferred. The source reader
retains all metadata only for the connected field catalog; standalone early opening inputs keep
their bounded definitions and independent #2252 opening continues to work.

**Confirmed (remake).** Small engine cases cover both pack orders at zero/200 for ATT/DEF/MOV,
multiple operations on the same stat, BOOST/SLOW ordering, packed AGI, two cursed slots and Cure
payment/refusal, and weapon Repair. Existing equipment, ring, growth, promotion, persistence,
transfer and service behavior cases cover queue retention, movement preview/undo and refresh.
The final selected run passes 402 cases, with seven private-input tests explicitly skipped.
Production-reader observation checks 80/8 admitted definitions, six deferred unique effects,
all six WIZ/SORC/VICR rod consumers and THIF Dagger keys across 26 scenes, and older accepted field
and battle saves. THIF Dagger Equip changes ATT5→22 and AGI6→11; Unarmed restores both.

**Confirmed (ordinary remake input, controlled history).** The field witness copies the registered
SORC castle save and clears Kazin's last Medical Herb solely to make one purchase slot. It retains
his class, bases, flags, gold and position. Ordinary walking reaches the Pacalon merchant, buys
Guardian91 for 2,380 gold (8,747→6,367), and Equip writes `[85,0,17,219]`. ATT is40, DEF34 and AGI41.
A fresh Chinese Continue shows those values; Unarmed restores ATT18/DEF29 and keeps the carried
Guardian. A separate registered battle-ready copy replaces the bare Indra slot with Guardian,
then ordinary Equip/attack projects SORC body `ally15-palette0/frame0` and `weapon91/frame0`.
A legal controlled Demon Rod101 copy equips through the same input: ATT68, AGI31, CURSE4 and
`[85,0,17,229]`, then returns to settled Movement and saves. It does not claim a successful
Demon Rod attack or natural custody. Independent field, Guardian battle and Demon Rod battle
Continue/re-save preserve the entire decoded data, with sequence advancing exactly once.
The published package also passes a fresh-process battle Continue with no producer selection.

### Slice A reproduction and retained failures

Verification selection: run the existing engine unit project with filter
`Equipment|Ring|Curse|FieldService|ShopService|EnemyCarried|PartyDetails|ConnectedBattleGive|ConnectedBattleDiscard|Growth|Promotion|Persistence`
(each term is a `FullyQualifiedName~` predicate), plus `uv run sf2 verify adapter`.
The clean committed-head planner uses `--base origin/main --head HEAD --scope engine`:
these Python changes only mount already-prepared remake equipment/icons and close its package;
they change no research extraction, fixture or harness semantics. Its direct public checks are
`uv run ruff check src tests/python`, `uv run sf2 design-contracts test` and
`uv run sf2 research-index test`; all pass. No full research gate or retired aggregate was run.


Load the worktree-local private-input configuration and build the current Debug adapter with
`UseSharedCompilation=false` and `nodeReuse:false`. Select `derived/issue2270/equipment-v1`, the
unchanged `derived/issue2266/catalogs-v1/world.zh-CN.json`, independent #2252 opening and #2255 Witch.
The registered `derived/issue2270/review-v1` contains the bounded ordinary-input runner, labeled
controlled seeds, consumer source and exact receipts. Its Boot copies drivers into checkout-local
scratch and requires an explicit disposable save root; it does not write the registered inputs.
Choose fresh sample/journey names. This uses existing native input/state/projection, no screenshots.

```powershell
. ./local/private-inputs.ps1
$review = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2270/review-v1'
& "$review/consumer/Verify.ps1" -Repo (Get-Location).Path
& "$review/Boot.ps1" -Repo (Get-Location).Path -Mode guardian -Sample $freshSample `
    -Journey $freshJourney -Seed "$review/seeds/field-seed.json" -SaveRoot $disposableSaveRoot
# Same journey, new sample/process, no seed: -Mode field-cold -Language zh-CN.
# Independent battle: -Mode strike -Item 91 (or 101) with battle-91-seed-v2.json
# (or battle-101-seed-v2.json), then -Mode battle-cold on that journey.
# Guardian removal: -Mode remove with the saved guardian-field-slot.json in a new journey.
```

Retained unsuccessful work is not acceptance: the initial build referenced retired `Contribution`
from three test owners; the first selected run had five failures (four obsolete cursed-item
rejection assertions and one wrong new AGI expectation). Corrected narrow runs pass. The initial
consumer caught absent late source definitions, then missing icon23, then an early independent
opening `source-indra-effect` dependency; the current catalog/asset boundaries correct these.
Native `guardian01` had a driver `Stock` lookup error despite exit0; `guardian-battle01` rejected
an inconsistent controlled loadout/progress copy before gameplay. `demon-battle01` did not produce
the requested successful-hit observation and exhausted its short route; `demon-battle02` explicitly
verifies Equip/settled save instead. Successful native runs exit0, but several retain ObjectDB
shutdown leak warnings (2–6 objects); this does not close or resume #1716. No screenshots were taken.
Original natural reach/timing and the unobserved late native equipment combinations remain **Unknown**.
The first PR CI run [45672349397](https://github.com/FrankHZ/md-sf2-reverse-engineering/actions/runs/45672349397)
completed with 3,327 passing, 50 skipped and one failure:
`FieldSearchTests.SelectedPickupGrantsCarryAndGiveWithoutAdmittingAnUnrelatedItemOrUseEffect`.
Its obsolete assertion excluded item90, named Mage Staff in the old test fixture, from the preparation
catalog. The original item90 is Flail; Mage Staff is item93. The correction removes
that exclusion while preserving pickup, Give, repeat-pickup and absent Use assertions; the case is
renamed `SelectedPickupGrantsCarryAndGiveWithoutAdmittingAUseEffect`. A direct
`FullyQualifiedName~FieldSearchTests` run passes 44 with one private-input skip. The completed
CI failure is preserved; no local aggregate rerun or production change was needed.

## Equipment prowess and Gisarme (#2271)

**Implemented.** The source reader admits Counter Sword68, Ninja Katana108 and Gisarme109,
for 83 weapons and eight rings. Both the attacking and defending live loadouts feed
`BattleEquipment.Physical`, including reversed counter strikes and the defender's counter draw.
`PhysicalCriticalRule` preserves source `0x94 → 0xD4 / 0x24 / 0x96` for the three items respectively.
The Ninja Katana handler clears counter bits; it is not an independent probability increment.
SET_CRITICAL6 is a weapon term, whereas cutoff requires equipped item109 and a successful
non-ailment critical draw against a target without DESOUL immunity. Misses never reach that check;
immunity retains ordinary boosted critical damage. Ordinary increased-critical weapons use the
same live projection. No unused SET_DOUBLE/SET_COUNTER handler or alternate RNG authority is added.

**Confirmed (static).** Pinned `c834c652` `determinecriticalhit.asm` checks equipped Gisarme only
after critical success. `inflictdamage.asm` performs counter halving and both damage-variance draws,
calculates damage EXP, then substitutes `0x8000` for cutoff and runs ordinary death/kill processing.
The remake retains the pre-cutoff amount for damage EXP, clears the ordinary critical marker,
and uses existing reaction, inventory drop, reward, death cleanup and outcome paths. The cutoff
result message remains required at every battle-speed setting. These words are derived from
live equipment and require no persistent field or save-format change. All three weapons are
nonbreakable in the pinned definitions: illegal broken save words reject rather than inventing a
Use/wear route. Removal and restoration derive base prowess again; source class masks still apply.
[Critical source](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/determinecriticalhit.asm)
· [Damage, EXP and message source](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/inflictdamage.asm).

**Confirmed (remake).** Deterministic engine cases cover both initial attack and counter directions,
actual double/counter followups at unchanged seeds, miss, immunity, lethal cutoff, ordinary critical
without cutoff, drop/once custody, gold/EXP, victory/defeat, illegal class, nonbreakable words,
unequip and reconstruction. The production reader resolves HERO0/BRN3/BRN16 Counter Sword and
NINJ5 Ninja Katana/Gisarme in all 26 scenes, preserving prior SORC/rod, opening and catalog admission.
The [asset successor](../content/asset-inventory.md#prowess-successor-2271) retains the complete package.
Full legal class/body coverage remains E; Use remains D. [C](#equipped-turn-recovery-2272) implements recovery.

The short native observation starts from a **controlled** copy of the registered NINJ promotion
battle-ready save, with late Gisarme custody, selected turn/RNG and one adjacent enemy arranged.
It is not natural acquisition, training or a later campaign claim. Ordinary Equip selects slot2,
keeps Power Ring worn, changes ATT35→77 and items to `[103,147,237,127]`. The attack renders NINJ
body26/palette0 and separate weapon109, shows “WIZARD was cut down!”, removes Wizard, awards
49 EXP/430 gold and returns to Movement. Kills advance7→8. A fresh Chinese Continue/re-save
preserves the entire decoded battle data, advancing save sequence10→11. Original natural
reach/timing and the original CUTOFF special-animation choreography remain **Unknown**; the native
witness uses the existing physical scene/reaction and explicit cutoff text, not a claim of that
additional original animation. No screenshot, real player save or #1716 change is involved.

### B reproduction and retained failures

Load `local/private-inputs.ps1`. Run the engine unit project with filter
`Physical|Equipment|Drop|Reward|Death|Outcome|MasterMonk|Ring` (each term a
`FullyQualifiedName~` predicate), and `uv run sf2 verify adapter`. Use controlled SDK environment,
`UseSharedCompilation=false` and `nodeReuse:false`. The affected run completed with624 passing,
13 private-input skips and one failure in
`RingEquipmentTests.MovingActorUsesTheirWornSoundRingWithoutChangingWeaponOrStats`: the new
zero-term projection unnecessarily allocated a different critical-rule reference. Returning the
existing immutable rule for no equipment terms corrected it; the narrow RingEquipment/Prowess
rerun passed24. The expanded Prowess/RingEquipment selection passed26 with one new EXP
expectation failure; its corrected single-case rerun passed, as recorded below. Same-seed actual
double/counter transitions and pre-cutoff EXP arithmetic are covered. These are preserved
completed failures, not interrupted full suites.

Earlier new-test corrections retain their TRX: first build had nullable assertion overload errors;
`prowess-second` had two occupied controlled-position failures; `physical-affected` passed100 and
failed one enemy kill-counter expectation; `prowess-extended` passed9 and failed two incorrectly
expected pre-cutoff counter amounts plus an outcome setup that retained another enemy. Corrected
`prowess-corrected` passed12. `prowess-exp-final` passed26 and failed a new expected award that omitted the selected
halved-EXP option; the corrected expectation is10, not20. No production validation was relaxed. Native `cutoff01` completed
but incorrectly selected the English ordinary-damage text (32768); `cutoff02` verifies the corrected
cutoff message route. Both exit0; attack runs retain six ObjectDB shutdown warnings and cold
Continue retains two. These warnings do not close or resume #1716.

The stable `derived/issue2271/review-v1` holds the source-based reader, controlled seed, short
ordinary-input runner and retained receipts. The Boot stages helpers into checkout-local scratch
and requires a fresh disposable namespace. Build the Debug adapter before native playback.
Select the complete B package, the unchanged #2266 catalog and independent #2252/#2255 opening/Witch.

```powershell
. ./local/private-inputs.ps1
$review = Join-Path $env:SF2_SHARED_INPUT_ROOT 'derived/issue2271/review-v1'
& "$review/consumer/Verify.ps1" -Repo (Get-Location).Path
& "$review/Boot.ps1" -Repo (Get-Location).Path -Mode strike -Sample $freshSample `
    -Journey $freshJourney -Seed "$review/seeds/controlled-ninja-gisarme.json" `
    -SaveRoot $disposableSaveRoot
# Same journey, fresh sample/process, no seed: -Mode battle-cold -Language zh-CN.
```

The Python change only mounts prepared remake weapons, with no research extraction/fixture changes.
The clean-head plan therefore uses `uv run sf2 verify plan --base origin/main --head HEAD --scope engine`.
Interpret selected checks under the current engine policy; no full research or retired aggregate
suite is implied. Required public checks and actual CI are recorded in the frozen PR handoff.

## Accepted Use and Repair through first Pacalon

This High-rigor design for [#1952](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1952)
covers ordinary Battle Item → Use, the exact slot that survives or is destroyed, the merchant
Repair transaction, and cold Continue. Action construction, stat refresh and persistence meet at
the same loadout. A mismatch can lose gear, advance RNG, or charge gold without repairing the
selected copy. Power Ring, Protect Ring and Indra Staff use the implemented battle and Repair loop.
Indra Staff uses the admitted WIZ/VICR and [SORC progression](../application/church-promotion-design.md#current-rod-consumers). The accepted [ring slots](ring-equipment-design.md),
[status refresh](support-spell-status-design.md), [offensive item origin](offensive-items-design.md#remake-item-action),
[promotion and rebind](../application/church-promotion-design.md), and
[Deals and shop return](../godot/field-and-shop.md#hassan-deals-and-cold-continue) supply the dependencies.

## Original equipment and callers

**Confirmed** below means static at the fixed USA baseline unless a retained observation is
named. Reproduce by joining `data/stats/items/itemdefs.asm` weapon/ring rows with nonempty
`useSpell` to `data/stats/spells/spelldefs.asm`, then checking the reached shop inventories,
map items, ally starts and the enemy drop table through Battle26. For each pinned source link,
`git show c834c652b6862bc5679fd7f69a38a7093206efc6:<path>` in the pinned upstream
checkout reproduces its source, including the pre- and post-call branches. The existing spell
and turn fixtures give the ROM, emulator and controlled boundaries for those observations.
[USA identity](../../../manifests/roms/sf2-us.json) ·
[Item definition contract](../../../docs/design/contracts/party/item-definition-data.md) ·
[Drop table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/battles/global/enemyitemdrops.asm#L26-L83) ·
[Shop inventory](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/items/shopinventories.asm#L99-L133)

| Equipment | Source rule and ordinary reach | Design boundary |
| --- | --- | --- |
| Power Ring (19) | ALL classes, ATT +5 worn, ATTACK 1 on Use. Battle10 drop, once bit 4. Jaha's legal receipt and Battle26 equipped Continue are recorded. | First implementation. |
| Protect Ring (20) | ALL classes, DEF +5 worn, BOOST 1 on Use. Battle21 drop, once bit 8. Peter's legal receipt and Battle21 equipped Continue are recorded. | First implementation. |
| Quick Ring (21), Running Ring (22), Chirrup Sandals (126) | Source `NOTHING` Use. Quick's BREAKABLE flag supplies no effect or reachable damage roll. | Retain ordinary Use refusal. Sandals acquisition and audio belong to [#1962](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1962). |
| Taros Sword (110) | Battle18 enemy BOLT 2 and potential rare drop. Mask NONE refuses player Use even from an intact bare slot. Enemy Use bypasses ally breakage. | Preserve the accepted Taros path and player refusal. |
| Black Ring (24) | Battle26 drop, once bit 10. WIZ/SORC only, including bare BLAZE 2 Use. Ordinary WIZ promotion is available. | Equip, BLAZE 2 Item Use, wear and Repair are admitted. [Worn equipment and physical curse](ring-equipment-design.md#black-ring-admission-and-physical-curse). |
| Indra Staff (92) | Pacalon weapon shop 10 sells it for 3,200. WIZ/SORC/VICR, weapon ATT +25, physical range 1, BREAKABLE, SPOIT 1 on Use. A legally promoted Kazin or Sarah can use it in the original at this frontier. | The remake admits Equip and battle Use from WIZ/VICR/SORC. The [SORC successor](../application/church-promotion-design.md#current-rod-consumers) supplies the shared current-rod appearance closure and its separate Equip/physical/cold witness; the Use/Repair observations below retain their original WIZ scope. |

**Audit baseline before slice A: Guardian Staff (91).** The current SORC v3 world stocks it in
`loc-54b1a` (Map06 `s2_entityevents_701.asm`), `loc-5d2c4` (Map25
`s2_entityevents.asm`) and `map2-entityevent7` (Map02 `s2_entityevents.asm`). It is not
merely a future source definition. Inspection of this package's world, ally start rows
and encounter placements found no initial held 91; arbitrary player saves are not covered
by that inspection. The retained Karna rite/action/cold witness instead holds Power Stick
89, equipped word 217. [Exact receipt evidence](../application/ordinary-promotion-classes.md#vicar-ordinary-reproduction)

The static definition is WIZ/SORC/VICR, ATT +22 and DEF +5. Current
`PrivateFieldPreparation.Weapons` filters it out through
`PrivateBattleActionBindings.HasSupportedWeaponEffects`, which accepts ATT/critical
weapon effects but not `INCREASE_DEF`. Thus `BattleEquipment.Choices` omits its slot;
a forced field/battle Equip command rejects with `equipment-slot`. An already equipped
loadout rejects with `equipment-nonweapon` in `BattleEquipment.ValidateLoadout`; direct
source physical admission uses `source-equipment-effects`. These are code-path findings,
not a new native Guardian observation. Mixed-effect weapon admission and its stat/save
closure belong to [#2268 current equipment reconciliation](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2268)
under this owner; #2266 does not implement it.

The reached shop/drop/grant join yields three scoped player effects including the conditional
Indra Staff, plus Black Ring under its own issue. Later rows include the White Ring and Demon Rod
beyond the Dry Stone crossing, Valkyrie on the Prism Flowers map, the later Mage Staff drop and
smith weapons. The later village checks cover [Search grants](../evidence/dwarven-village-access.md#managed-play)
and [delivery and optional equip](../evidence/dwarven-village-smith.md#native-service-and-cold-continue).
A definition, enemy-held word or future ally start alone grants no player custody.
[Ring rows](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/items/itemdefs.asm#L213-L281) ·
[Indra row](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/items/itemdefs.asm#L943-L951) ·
[Pacalon merchant](../application/pacalon-first-visit.md#town) ·
[Dry Stone crossing](../content/campaign-items.md#story-items-and-mithril) ·
[Retained ring inputs](ring-equipment-design.md#implemented-behavior-and-ordinary-input)

### Selection and effects

**Confirmed.** Battle Item Use carries the full held word and selected slot into the action.
Both hover range and confirmation call `IsItemUsableByCombatant`. A weapon or ring must match the
holder's **current** class. Neither equipped nor broken is a gate. The equipment helper compares
the Use byte against `$FF` even though the no-spell byte is `$3F`. The later item range builder
explicitly skips `SPELL_NOTHING`; the empty target list returns to selection. Preserve refusal
without exposing an inert row as castable. Use takes its targeting terms from the spell row. The
Item scene path bypasses the Magic MP and Silence setup and still passes normal actor-control and
inaction checks. A canceled target returns to the action menu. No plan has yet committed. Use
`PopulateTargetsListForItemUse` and the accepted support target rules for living, placed combatants,
the confirmed movement stop, and source processing order. [Menu slot return](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/menus/itemmenu.asm#L155-L165) ·
[Use selection and cancel](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefunctions/battlefunctions_2.asm#L343-L449) ·
[Eligibility](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/itemstats.asm#L667-L704) ·
[Sentinel and source range](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefield/buildactionrangegrids.asm#L73-L151) ·
[Magic and Item setup](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/initbattlesceneproperties.asm#L115-L144)

| Effect | Center and recipients | Construction, reaction and refresh |
| --- | --- | --- |
| ATTACK 1 | Living teammate at distance 1–3, radius 0. The holder cannot self-center. | Write ATTACK bits `0xC000` before checking the previous ATTACK counter. Fresh target succeeds without an effect draw, with one full-word reaction and +5 status EXP contribution. An active target consumes one range-8 draw against threshold 8 and always fails the reaction. The write survives. The current ATT still uses its previous applied counter until that target refreshes. |
| BOOST 1 | Teammate or self center at distance 0–1, radius 1 diamond around that center. A neighboring teammate can be outside center range. | Same construction and per-target recast behavior using BOOST's separate `0x3000`. Reuse the existing BOOST support effect, including fresh and failed targets in sorted order. The item does not enter the Magic book. |
| SPOIT 1 | One living opponent at distance 1–2, radius 0. | Roll range 3 then add 3. Drain the lesser of that amount and the target's current MP. The recipient's MP gain is capped at its own max MP. Target then user react, preserving status; zero MP still takes the draw, reactions and +5 status EXP contribution. There is no HP damage, power scaling or status resistance gate in this effect. Current Item consumers are Misty Knuckles, Indra Staff, Supply Staff and Demon Rod. |

**Confirmed.** ATTACK's magnitude is `floor(base ATT × applied counter / 8)`. It uses earned
base before weapon and ring contributions and the live ATT cap. For base 41, weapon +10,
Power Ring +5 and three applied counters, current ATT is 71. At one counter it is 61. BOOST
uses the same fraction of base DEF and numeric AGI, then the existing SLOW and equipment
rules apply. Protect Ring's +5 is outside the fraction. ATTACK, BOOST and SLOW coexist, with
independent counters; each living queue owner's completed entry processes SLOW → ATTACK →
BOOST, then recovery/poison and final refresh. ATTACK subtracts `0x4000` without RNG and gives
expiry message 350 at 1 → 0. A self-BOOST may have already reached two by the next input.
Death cleanup and normal return/entry clear the temporary fields through their existing
boundaries. Keep completed battle effects through settled battle Save. [Spell rows](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm#L122-L160) ·
[ATTACK construction and controlled observation](../../../docs/design/contracts/battle/spell-resolution.md#confirmed-attack-1-construction-subset) ·
[BOOST and after-turn evidence](support-spell-status-design.md#original-rules-and-evidence) ·
[SPOIT row](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm#L346-L352) ·
[SPOIT reactions](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/castspell.asm#L522-L575) ·
[Original stat refresh](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/updatecombatantstats.asm#L10-L94) ·
[Original tick order](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleloop/processafterturneffects.asm#L118-L162)

### Damage, destruction and custody

**Confirmed.** Construction visits every target and its drop seam before checking the item
once. A valid but ineffective recast still reaches this check. If turn inaction or zero
targets exits before the loop, no durability check runs. On ally Use of breakable equipment,
an intact slot takes one main RNG draw with range 4. Zero sets the broken flag in that slot
and queues smoke feedback. A nonzero draw leaves the word alone. An already broken slot
reaches its effect and then is destroyed without a range-4 roll. The remove helper compacts
the actual slot and refreshes the holder immediately during construction; it does not run
the Discard or Deals helper. Other held words move intact. Prepared target reactions play
after construction, so a self-target's queued reaction sees the already removed item. The
fresh break helper sets only the flag. Worn gear contributes before and after damage since
refresh and Equip check identity, category, class and equipped bit. Destruction removes only
the selected copy's contribution. A failed recast on an untouched target keeps the earlier
applied counter across the scene until that target actually refreshes.

Original pack words use `0x007F` for identity, `0x0080` for equipped and `0x8000` for broken.
For Power Ring, worn intact is `0x0093` and worn damaged is `0x8093`. Direct AddItem keeps
identity and damage while clearing equipped. The original Depot stores identity bytes, so
Deposit or exchange into it loses damage and retrieval is bare intact. Deals counts by
identity too. These existing custody boundaries differ from direct Give or merely carrying
a word through Save. Preserve them explicitly so a Depot round trip does not masquerade
as a Repair witness. Original Sell checks price and curse without a damage-bit gate. The
accepted remake Sell slice covers unbroken gear and currently refuses broken words. Keep
that Sell boundary in this slice and document it with the implemented capability.
[Use dispatch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/useitem.asm#L8-L22) ·
[Target loop and damage order](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/battleactionsengine_1.asm#L76-L131) ·
[Damage and destruction](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/breakuseditem.asm#L8-L59) ·
[Original pack helpers](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/itemstats.asm#L175-L305) ·
[Remove and refresh](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/itemstats.asm#L507-L527) ·
[Depot storage](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/caravaninventory.asm#L10-L25)

**Confirmed.** Per-target effect draws precede damage RNG. The normal living-ally award follows
the durability branch. Every fresh ring reaction contributes 5 (total capped at 49). The
same-side flag exempts these buffs from halving, including in a marked battle. Then the
range-16 EXP plus and minus draws run in order, with minimum 1 for an admitted no-effect
action. The current generic Item status-award branch halves in a marked battle. Reuse the
friendly support reward terms for the two ring effects. SPOIT targets the other side and
uses the corresponding status award. [Award source](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/giveexpandgold.asm#L32-L73) ·
[Remake award owner](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2BattleProgressionRule.cs)

### Merchant Repair

**Confirmed.** Repair selects a joined member and held slot. Price is the definition's
unsigned list price shifted right two, so 750 per ring and 800 for Indra. An intact item is
refused before confirmation. After Yes, check gold (equality is enough), then test the equipped
curse refusal, then decrease gold and clear only broken on that slot. No stock-membership,
empty-slot or class gate applies. A full pack and bare gear are valid. Cancel, insufficient
gold and refused curse branch before payment. Accepted Repair and refusal loop to the selection
screen; cancel there goes back to the shop menu. `RepairItemBySlot` clears the bit in place and
does not refresh numeric stats, consistent with the passive contribution staying through damage.
The UI must refresh the slot's broken indicator and gold from the new state.

The source compares `GetEquipmentType`'s result with `ITEMTYPE_BIT_WEAPON` rather than
`EQUIPMENTTYPE_WEAPON`. Both constants equal 1 in the pinned source, so that dispatch still
reaches the weapon branch. Curse means the **selected equipped slot** and a cursed definition;
a bare cursed copy is not refused by that branch. Black Ring uses the same merchant transaction.
The original helper's intact branch writes `d1` while its output comment names `d2`.
The ordinary caller gates intact first and does not depend on that helper result.
[Shop Repair source](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/menus/shop/shopactions.asm#L327-L435) ·
[Equipment type constants](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/sf2enums.asm#L1091-L1155) ·
[Damage-bit helper](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/itemstats.asm#L245-L273)

**Inferred.** An out-of-turn ATTACK target at applied count 1 can be recast to stored count
3 and still strike using count 1 until a real refresh. This follows the retained construction
write and the same reaction boundary established for BOOST. A reward level-up or holder
removal can refresh its own actor before the next turn. The natural original
ring damage → Repair → SRAM round trip remains **Unknown**. See the remake observations
below for the separate native and controlled boundaries.

## Remake decision and implementation order

1. **Status and stat authority.** Extend the existing `BattleStatCounters` with ATTACK and
   reuse the actor's last-refresh operand for all three timed fields. Factor the friendly
   counter write/recast in the existing support effect; ATTACK and BOOST keep separate masks,
   range, stats and text. Keep `BattleActorState.Attack` as the current resolved value and
   compute it at the shared stat refresh from the actual base, applied ATTACK and worn loadout.
   Preserve explicit initialized enemy ATT where that existing path owns it. Use the same
   calculation for candidate equipment previews, removal, growth and reconstructed saved ATT.
   Applied bits survive construction-only changes and clear at actual refresh. In particular,
   preparing a selection or inspecting a record may not refresh it. Extend the existing
   after-turn expiry, death and return owners with ATTACK in source order.
2. **Item origin and one slot transaction.** Use the Item command and full-word origin
   proposed for offensive consumables. Content joins an explicit finite item effect and
   breakability term to the accepted equipment and spell records; Domain uses these typed
   terms and current class. Carry revision, actor, confirmed position, slot and full expected
   word through validation. Re-resolve the target set on commit. Keep a single prepared action
   with target writes, reactions, wear outcome, reward and seed in that order. Validate it
   before publication and publish exactly once. Model wear as retain, mark damaged or compact
   removal on the resulting pack. Share the existing removal/refresh and status-reaction
   paths. Reuse the existing scene waits for item name, targets, ineffective/wear feedback,
   reward and expiry. A mutation is computed from the validated slot once; a scene
   acknowledgement cannot repeat it. The item origin skips the spell cost stage entirely.
   Folding these effects into Magic would apply book, MP, Silence and cost-refresh behavior.
   A second effect implementation would duplicate the existing BOOST recast and reward paths.
3. **Repair and carry.** Reuse `ShopWait` and its Member → Slot → Confirm → Result path with
   `ShopOffer`'s full word and slot. Add Repair results to the existing view and translations.
   Quote from trusted catalog terms, then on Yes revalidate the wait, member, slot, full
   word and price. Resolve affordable/cursed before preparing the single party replacement.
   Commit payment and clearing the bit in one publication, preserving status, worn state,
   slot order, flags and other custody. A cancelled offer, stale token/word, no damage,
   unsupported term or failed check spends zero gold. Dismissing a completed Repair result
   goes back to Repair selection; leaving the shop resumes its ordinary program. Permit
   damaged admitted gear through Equip, Give and return/restore. Apply the documented
   identity-only Depot and rare Discard custody rules where used. Audit unrelated slots in
   each selector so one damaged word cannot disable acting, swapping or using a different
   item with the same pack.
4. **Indra consumer.** Use the accepted WIZ/VICR progression and bind the single weapon
   and its MP-transfer effect. Share Item admission, target centers, wear and Repair.
   Carry the ordered MP reactions through the existing scene and status EXP, including
   an empty enemy or a full recipient. Equip and Use check the live class mask. Repair
   uses the existing held-slot transaction at 800 gold.

The ring and staff slices use the accepted Item origin, Deals transaction, permanent
growth, shared support awards and target centers.

### Black Ring attack item and wear boundary

**Confirmed (fixed USA source).** BLAZE 2 targets at range 1–2 with radius 1 and base power 10.
Item Use takes these spell terms but skips learned-book, MP and Silence admission and uses the
base spell power. The ordinary Use class check applies to both intact and broken words, worn
or bare. The source scene visits its ordered targets and drop helper before applying breakability
once to the selected slot, before EXP. On the fresh branch a zero draw on range 4 marks the slot
broken. A successful use of an already broken copy removes that slot and refreshes the holder.
Broken equipped gear can be treated at Church and then repaired. For the one selected damaged
Black Ring, Repair charges 1,250 gold, clears only damage on the bare word, and refuses while it
is worn. Preserve the accepted battle carrier drop versus leader-cleanup distinction.
[BLAZE 2 row](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm#L226-L232) ·
[Item spell dispatch](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/useitem.asm) ·
[Spell power adjustment](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/calculatespelldamage.asm) ·
[Post-target wear call](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/battleactionsengine_1.asm#L108-L130) ·
[Slot damage and destruction](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/breakuseditem.asm#L5-L45) ·
[Battle26 custody](../application/battle26-higins.md)

The existing attack consumable admitted only adjacent single-target damage and always removed
its slot. Support equipment embedded its effect definition in the wear result, which would
have attached support-scene behavior to BLAZE 2. Extracting the slot, word, and wear result into
`EquipmentItemUse` gives both callers one eligibility and wear rule. BLAZE 2 owns targets,
damage and drop order. Its item payment runs wear once after the ordered drop handling and
before reward. The same validator checks the full live word and slot using the shared wear
rule. Support effects keep their own scene routing, and both origins reuse the existing
equipment-wear message. Ordinary consumables still compact their selected slot after damage.

**Confirmed (controlled remake).** WIZ can use a bare or worn copy with zero MP, an empty book
and Silence. An unpromoted MAGE is refused at Use and Equip. With duplicate rings, only the
selected word gains damage or is destroyed. Reuse of a damaged ring spends no wear draw,
compacts the slot, and refreshes ATT and CURSE if it was worn. The existing Repair transaction
clears the damaged bit for 1,250 gold and refuses a worn cursed selection. Natural original
Black Ring wear and exact original presentation timing remain **Unknown**.

**Confirmed (current presentation).** Black Ring uses the normal item gesture and delivers the
BLAZE 2 damage, results and wear notices with zero MP cost. The [flame-family presentation](../godot/spell-presentation.md#flame-family-playback-2293)
binds BLAZE2/3 Original/HD graphics by the actual equipment selector. Controlled Black Ring
and Atlas Axe casts retain their Item sequence, selected-copy wear and ordered damage/reward
return. Shining Ball remains a NONE consumable. Other families retain their own presentation boundaries.
[Equipment effect reuse](../godot/spell-presentation.md#follow-up-order) ·
[Scene consumer](../../game/src/Battles/BattleSceneView.cs)
[Attack-item admission](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2ItemAction.cs) ·
[Damage and payment ordering](../../src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2AttackSpellAction.cs) ·
[Shared wear computation](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EquipmentItemUse.cs) ·
[Repair transaction](../../src/Sf2.Remake.Application/Runtime/Exploration/ShopService.cs)

### Persistence

Retain the remake's existing normalized bit `0x0100` for broken. Original upper bits
are translated at import. The four words remain the pack authority. A worn Power Ring
changes 147 → 403 → 147 across damage and Repair, or is removed on broken reuse.
A worn Protect Ring changes 148 → 404 → 148. A worn Indra Staff uses 220 → 476 → 220.
Bare Indra uses 92 or 348. Normalize any source import at its boundary;
do not persist an extra wear field. Keep legacy bare and worn words byte-for-byte, and
preserve existing invalid-word bounds. Widen the equipment-specific validator only for
admitted breakable gear and its legal equipped forms. No AI-only flags enter ally words.
Give preserves damage but clears equipped at the receiver, and identity-only custody stays
in its existing representation.

Existing field formats store the four words already. Battle v2/v4 can carry damaged gear
with no active timed effect. Extend v5's timed mask and optional `lastRefreshCounters` to
include ATTACK with the same settled validity rule per field: it either equals stored bits
or represents applied 1/2 with stored 3 after a failed recast. Absence means all stored
counters apply. Reject the timed bits on retained allies and in v2/v4. Validate the existing
saved current `Attack` against the applied operand and loadout without simulating a new
refresh. Keep v5's class-mode term, v2/v4 writers where appropriate, legacy field readers,
recipe and atomic slot publication. Verify an old slot with the new reader. Earlier readers
can refuse newly supported timed or damaged states at their guards; recovery uses the
existing explicit backup path. Full settled battle Continue retains actor and pack, queue,
seeds, class, statuses and effective stats. Field Continue after retreat and after Repair
retains gold, gear and custody with temporary stats cleared.
[Battle save agreement](../application/battle-save-and-continue.md) ·
[Wire recipe](../../src/Sf2.Remake.Content/Persistence/BattleSaveWire.cs) ·
[Detached restore](../../src/Sf2.Remake.Domain/Battles/State/BattleContinuationRestore.cs)

### Candidate owners for implementation

All source paths below are relative to `remake/` except the localization preparation
path. Review ownership and changed valid states on the implementation baseline.

| Slice | Exact candidate files and seam |
| --- | --- |
| Status, stats and save | `src/Sf2.Remake.Domain/Battles/Rules/BattleStatCounters.cs`, `BattleEquipment.cs` in the same directory; `src/Sf2.Remake.Domain/Battles/State/EngineBattleState.cs`, `BattleContinuationData.cs`, `BattleContinuationRestore.cs`; `src/Sf2.Remake.Domain/Gameplay/Sf2/SupportSpellDefinition.cs`, `SilenceRules.cs`, `BattleGrowthRules.cs`; `src/Sf2.Remake.Application/Runtime/Battles/BattleAfterTurnContinuation.cs`, `BattleUnitProjection.cs`; `src/Sf2.Remake.Application/Runtime/Persistence/BattleSave.cs`, `BattleSaveStory.cs`; `src/Sf2.Remake.Application/Gameplay/Sf2/Sf2OutcomeReturnPolicy.cs`, `src/Sf2.Remake.Application/Runtime/Exploration/IOutcomeReturnPolicy.cs`; `src/Sf2.Remake.Content/Persistence/BattleSaveWire.cs`. Check effective ATT existing damage, growth, projection and action validator consumers. |
| Item, Content and scene | `src/Sf2.Remake.Domain/Gameplay/Sf2/Sf2ItemAction.cs`, `Sf2SupportSpellAction.cs`, `Sf2BattleProgressionRule.cs`; `src/Sf2.Remake.Domain/Battles/Rules/BattleActionResolution.cs`, `IBattleActionRule.cs`, `BattleInventory.cs`, `BattleGive.cs`, `BattleDiscard.cs`; `src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs`, `PrivateSupportSpellBindings.cs`, `PrivateBattleDefinitionReader.cs`, `PrivateBattleScenarioReader.cs`; `src/Sf2.Remake.Application/Runtime/Battles/BattleChoices.cs`, `BattleCommandDispatcher.cs`, `BattleSceneContinuation.cs`, `BattleActionCommitter.cs`, `BattleAdvancer.cs`; `game/src/Battles/BattleSceneView.cs`. Reuse existing menu projection and effect data. Change a consumer when the accepted path lacks the required behavior. |
| Repair and field carry | `src/Sf2.Remake.Application/Runtime/Exploration/ShopService.cs`, `FieldInventory.cs`; `src/Sf2.Remake.Application/Content/Scenarios/ShopDefinition.cs` and `src/Sf2.Remake.Content/Scenarios/ShopInstructionReader.cs` if the offer requires repair admission terms; `game/src/Exploration/ShopServiceView.cs`; `game/src/Localization/GameText.Keys.cs`, `DisplayNames.cs`, `game/localization/en.po`, `game/localization/zh_CN.po`. Use the stable identity catalogs, with a bounded update via `src/sf2tool/remake_localization.py` only for a missing name. |
| Acceptance | Extend the actual behavior in `tests/Sf2.Remake.Engine.Tests/SupportSpellActionTests.cs`, `RingEquipmentTests.cs`, `ShopServiceTests.cs` and `BattleSaveContinuationTests.cs`, or use one focused equipment-use test file there for the new action. Update [campaign items](../content/campaign-items.md), [capability status](../capability-status.md), [ring owner](ring-equipment-design.md), [gameplay rules](gameplay-rules.md) and [shop owner](../godot/field-and-shop.md) for the admitted behavior. |

## Acceptance and budget

**Controlled engine behavior.** Exercise both ring effects from legal bare and worn items,
including a silenced zero-MP user, a legal moved stop, an out-of-range or self-ATTACK center
and BOOST neighbors outside the center-selection range. Try target cancellation, a stale
full word with unchanged item ID, wrong class, no spell and no target. Compare state and
seeds on rejection. Cover fresh success and active recast, with distinct ATTACK/BOOST/SLOW
bits and applied operands, and living-owner tick/expiry order. Use distinct contributions
to verify the next real strike reads effective ATT, including one recast followed by cold
Continue. Vary weapon and ring occupancy across damage, equip, growth and self-target
destruction. With controlled seeds assert the actual order of recast draws, one range-4
draw for an intact multi-target Use, and award draws, including a miss then smoke. Prove
a broken reuse applies its effect then removes one slot with no wear draw or Deals entry.
Use duplicates and a worn item after the selected slot so removing by identity fails the
case. Repair a worn and a bare copy in a full pack, with exact and insufficient gold,
intact and stale slots, cancellation, cursed-bare and cursed-equipped outcomes using
authored terms, and repeated confirm/dismissal. Assert that no rejection alters unrelated
words, passives, custody, RNG or gold. Include legacy v2/v4, v5 with an ATTACK divergence,
and field/battle reconstruction of a damaged word before repair. These tests use actual
engine entry points and controlled inputs.

**Ordinary remake input.** Reuse the English worn Power Ring Battle26 slot from the
[ring review](ring-equipment-design.md#battle-continue-after-worktree-cleanup), and Peter's
worn Protect Ring Battle21 slot from the same accepted ring slice. Verify live owner and
pack on entry. Use the first reachable holder turn and a valid target. Observe one
cancel/reopen, projected range, localized reaction and control return for each supported
effect across those histories. For the short Repair witness, prefer the Power Ring
Battle26 branch. Target an adjacent ally, and on natural smoke save at settled Movement
and cold Continue. Then use the existing paid EGRESS route to Map36 and walk south into
Pacalon town for the merchant. Confirm a decline then accept 750 gold on the real held
slot, observe the word and passive, exit to ordinary control and Save → Quit → cold
Continue. Check the intact word, gold, class, custody and playable input. Peter's
Battle21 branch checks BOOST and retained item; use it as the alternate ordinary repair
branch if it damages first and a reached merchant is available via its established return.
One successful natural damage-to-Repair sequence is sufficient. Exercise a second Use
after natural damage on a scratch fork of the saved damaged slot if reachable in the
same budget. Do not remove the only copy on the Repair branch. Reuse that legal damaged
checkpoint for the other language's retail-style Repair input and cold Continue, with its
own writable slot; locale change is no evidence of a second independent acquisition.
[Pacalon visit and shop](../application/pacalon-first-visit.md#town) ·
[Church and EGRESS anchors](../application/pacalon-first-visit.md#church-and-continue)

The original generator gives 16,384 of 65,536 next states to each range-4 result. Expect
one damage per four intact completed uses under the uniform-state model. Eight varied
attempts give about 90% under an independent-draw approximation, which is a planning
estimate for deterministic gameplay, not a coverage guarantee. For the damage witness, stop at the first damaged checkpoint or eight intact uses total
across the two legal branches, whichever comes first. Budget one ordinary action per effect
within that cap, including a first use of the other ring if the first action damages gear. Replaying the same seed and inputs gives the same result. Advance through ordinary
turns and vary legal targets; do not edit slots, seeds or RNG to force the player witness.
If the cap yields no natural damage, publish the normal Use observations, controlled
damage and Repair outcomes, and leave the natural loop **Unknown**. No new original H3
run is proposed. [Original generator](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/tech/randomnumbergenerator.asm#L10-L25)

Reuse the stable Pacalon world (~102 MB read-only), battle scenes, names and catalogs, and
the current debug installation. The two retained battle slots are about 41 and 37 KiB.
Budget up to eight copied or generated slots at 64 KiB each plus less than 1 MiB of compact
state/input/projection/error receipts. Load the existing world once per necessary process;
new campaign-package output is zero. Measure the two seeds and check catalog coverage
before running. If an identity or scene is missing, locate the smallest required content
update and re-estimate before generating it. Use one serial debug owner. Observe state,
input, projection and errors without screenshots. Preserve exit results separately from
save verification. [Stable setup and catalog route](../application/pacalon-first-visit.md#continue-after-worktree-cleanup)

Implementation checks use `uv run sf2 verify engine`, `uv run sf2 verify adapter` for the
changed views, and the ordinary suffix above. On a clean committed head use
`uv run sf2 verify plan --base origin/main --head HEAD` and record exact-head CI.
The first implementation uses those checks, with affected engine tests in
[`EquipmentItemTests.cs`](../../tests/Sf2.Remake.Engine.Tests/EquipmentItemTests.cs),
[`RingEquipmentTests.cs`](../../tests/Sf2.Remake.Engine.Tests/RingEquipmentTests.cs) and
[`ShopServiceTests.cs`](../../tests/Sf2.Remake.Engine.Tests/ShopServiceTests.cs).

## Implemented ring loop and ordinary reproduction

Register the [existing private game inputs](../application/pacalon-first-visit.md#continue-after-worktree-cleanup),
use the `issue1966/content/package` world and scene handoff with the accepted bilingual catalogs,
and copy one slot per attempt into an independent normal save namespace. Use the Battle26
`hit01` and Battle21 `protectcold01` lineages from the
[ring review](ring-equipment-design.md#implemented-behavior-and-ordinary-input). Read the running
host's state, input, projection and errors. Drive the normal command, target and acknowledgement
pages using the installed Confirm, Cancel and direction bindings.

- **Power Battle26, English.** From `hit01`, advance to Jaha's round 3 turn. Open Item → Use
  on his worn Power Ring and cancel at the target page before reopening and choosing Sarah.
  The ordinary item scene applied ATTACK1, projected Sarah's ATT 69 and +17 change, and gave
  Jaha 5 EXP. Jaha's MP held at 0 and the word stayed 147. The action returned to Movement.
- **Protect Battle21, Chinese input.** From `protectcold01`, advance to Peter's round 11
  turn. Use the worn ring on Peter and cancel/reopen before confirming the center. The
  ordinary item scene displayed AGI +10, DEF +13 and equipment damage, with 5 EXP and
  unchanged 0 MP. The first completed use changed slot 2 from 148 to 404. Save from
  settled Movement. Fresh v5 Continue restored 404 in slot 2, BOOST `0x2000` and resolved
  DEF 48 and AGI 35. The two histories used two intact actions in total. On a separate
  copy of the damaged slot, Peter reused it in round 12. The recast's ineffective message
  preceded the destruction message and 1 EXP. Slot 2 became 127 and play returned to
  Movement. Keep the original damaged checkpoint for Repair.
- **Repair, English and Chinese.** Cold Continue the damaged Battle21 slot and advance
  through ordinary turns until Bowie can cast EGRESS. Arrive in New Granseal (Map 6), face
  up at (16,11) and talk to the item merchant. Open Repair → Peter → slot 2. The quote is
  750 gold. Cancel returns to member selection at 13,244 gold. Reopen and confirm, leaving
  12,494 gold. Dismiss the result, Back out and leave to field control.
- **Save and cold Continue.** New Granseal in this return has no settled save anchor. Exit
  south via (20,31) to Map 73, board the Caravan at (55,61) and cross to Map 68. From
  (55,61), take Down 6, Right 2, Down 2, Right 1, Down 2, Right 1, Down 17, Left 2 and
  Down 1 to disembark at (57,27). Move left to (56,27) and use the host's Save → Save and
  Quit. For fresh Continue, detach the producing scratch, load the copied repaired
  slot with the registered inputs and driver dependencies, re-save, then move left.
  The field record retained 12,494 gold, Peter's class 9 and pack `[62,148,127,127]`,
  with the temporary effects cleared on EGRESS. English and Chinese Continue and
  re-save prompts matched their launch languages. Each fresh process accepted ordinary
  movement to (55,27). Re-saves preserved the allies, active roster, flags, Deals and Depot.

The controlled engine tests cover destruction after the effect with no extra wear draw,
last-applied ATTACK across v5 Continue, and Repair refusal/atomicity. A naturally divergent
ATTACK Continue remains **Unknown**. This loop uses the installed assets and existing save
formats. Black Ring's curse/Use and ordinary class promotion keep their respective owners.

## Indra Staff reproduction

Use the registered `derived/issue1952/indra-v1` package and the existing English/Chinese
catalog and input settings. Take the WIZ field seed
`derived/issue1956/wiz-review/receipts/kazin-rite01/promoted-slot.json`. Start via title
Continue in a fresh save namespace. This reuses the accepted promotion and leaves its
source slot untouched. [WIZ reproduction](../application/ordinary-promotion-classes.md#wiz-ordinary-reproduction)

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$inputs = $env:SF2_SHARED_INPUT_ROOT
$package = Join-Path $inputs 'derived/issue1952/indra-v1'
$env:SF2_PRIVATE_EXPLORATION_CONTENT = Join-Path $package 'world.json'
$env:SF2_PRIVATE_BATTLE_SCENE_CONTENT = Join-Path $package 'main-scenes.json'
$env:SF2_PRIVATE_ENTRY_CONTENT = Join-Path $package 'entry/entry.json'
Get-ChildItem -LiteralPath (Join-Path $package 'opening-inputs') -Filter '*.json' -File |
    ForEach-Object { [Environment]::SetEnvironmentVariable($_.BaseName, $_.FullName, 'Process') }
```

Use the [private launcher and settings route](../application/pacalon-first-visit.md#continue-after-worktree-cleanup)
for the remaining registered inputs, Debug host and separate writable slot. Select the
Indra package paths above after the base input settings. The package mount adds four
prepared weapon rasters and eight appearance rows to the 1,654,870-byte Battle26 scene.
The resulting scene is 1,669,930 bytes. Other package files stay identical. The observed
slot copies total about 270 KiB. [Mount command and prepared inputs](../content/presentation-assets.md#prepare-and-mount-retail-resources)

1. Leave the castle south via (20,31). Face up at (9,10) in Pacalon town to speak to the
   weapon merchant. Sell one of Kazin's Herbs to free a slot, then Buy Indra Staff for
   him. The quote is 3,200 and the resulting pack is `[213,17,0,92]`. The English stock
   selection shows the MP-absorption description.
2. Take the [Ketto repeat route](../application/ordinary-promotion-classes.md#wiz-ordinary-reproduction)
   into Battle26 and save at Movement. In the observed suffix Sarah and the other
   allies hold near the starting area and Kazin advances north. On his round 2 turn,
   use Equip at the legal stop (7,22). The worn word is 220, physical range is 1,
   and ATT is 43. Choose Item → Indra Staff, cancel the target selection, reopen
   and confirm enemy-12 one tile away. The English scene displays WIZ body 21 palette 2
   and the staff. The enemy's MP goes 11 → 8. Kazin is already at his maximum of 55,
   and the message reports the 3 MP removed. The first intact use naturally damages
   the staff to 476, awards 5 EXP and returns to Movement.
3. Save at Movement and cold Continue in a fresh process. Re-save and compare the
   decoded v4 data. The observed data matched completely, including 476 and the enemy's
   current MP. Use a separate copy of the pre-repair slot to repeat Item → Indra Staff
   on the next Kazin turn. The Chinese scene showed enemy-13 MP 38 → 34, followed by
   the destruction message. The slot becomes 127, Kazin's unarmed body remains visible,
   ATT falls to 18, and the action returns to Movement.
4. On the Repair copy, advance to Bowie's normal EGRESS and return to Map36. The
   field v6 record still contains the worn damaged word. Return to the same Pacalon
   merchant, choose Repair → Kazin → slot 4, cancel the 800-gold quote once, then
   confirm it. The Chinese shop projected 5,914 → 5,114 and the repaired word 220.
   Leave, take the north warp at (19,0) to the castle, save and quit. Fresh Chinese
   Continue and re-save retained WIZ, the complete party packs, gold, formation and
   custody. A subsequent move crossed back into town.

The [engine tests](../../tests/Sf2.Remake.Engine.Tests/EquipmentItemTests.cs) cover bare
and worn legality, unpromoted refusal, cancellation, ordered MP reactions for a capped
caster and empty target, one damage draw and exact-slot destruction with no wear draw.
The [shop engine test](../../tests/Sf2.Remake.Engine.Tests/ShopServiceTests.cs) covers
the 800-gold transaction at exact funds with a duplicate staff. Battle Use was
observed on WIZ. VICR has controlled engine coverage, and SORC is a retained source
mask bit in that historical witness. Current whole-equipment admission also includes
Misty Knuckles, Supply Staff and Demon Rod; the [ABSORB binding](#absorb-equipment-presentation-2309)
owns their current presentation. Learned SPOIT remains outside admission.

## Black Ring reproduction

Use the same registered `indra-v1` and display catalog as above. The read-only sources are
the accepted Battle26 receipt for item 24 with once bit 10, the `wiz-review` post-promotion
battle slot, and the `Sf2IndraReview` final Map36 field slot. The following forks place that
receipt in a legal WIZ pack under controlled conditions. The title Continue, merchant,
Church and battle actions run through the ordinary player inputs.

| `SF2_RING_CASE` | Read-only starting record and changes on the disposable copy |
| --- | --- |
| `battle-damage` | `derived/issue1956/wiz-review/receipts/kazin-cast01/after-action-slot.json` (v4). Set `data.battle.cursor` to the round 2 queue entry for ally-4, already at (5,22). Set `mainSeed` to 131072. Set Kazin's MP to 0, ATT to 21, status to 0 and item slot 2 to bare word 24 in both `loadout.value.items` and `progress.value.sourceLoadout.value.items`. Include 10 in `data.battle.custody.onceFlags`. |
| `battle-destroy` | Same v4 source and changes, using worn damaged word 408, ATT 31 and status 4. |
| `battle-cold` | Byte copy of the actual `battle-damage` output. |
| `battle-description` | Copy either v4 starting fork. Open Item and highlight slot 2. The observer checks damage and target area, the equipped ATT bonus and the existing bilingual destruction warning when the damaged bit is set. It stops before using the item. |
| `field-church` | The final v6 `slot1.json` from [Indra Staff reproduction](#indra-staff-reproduction), registered under `derived/disposable-saves/Sf2IndraReview/6c5f4a5f1dd84a5b8333d9f0ccf03f1a/indra-review/sf2-opening`. Set ally-4's `data.party.allies` slot 2 to 408 and status to 4. Set `data.party.gold` to 8747 and include 10 in `data.party.onceFlags`. Move the settled `data.visit.actors` player slot 0 to (40,5), copying the 384-unit tile position into `motion.x`, `motion.y` and their respective destinations. Keep facing up. |
| `field-repair` | Same v6 input, gold and once flag as above, with bare damaged word 280 and status 0. Keep the original (20,30) landing, one tile from the castle's south exit. |
| `field-repair-worn` | Same landing and gold as the Repair fork, with word 408 and status 4. |
| `field-cold` | Byte copy of the actual `field-church` output. |

Use the [private launcher route](../application/pacalon-first-visit.md#continue-after-worktree-cleanup)
and the [Indra package selection](#indra-staff-reproduction). Mount the registered
`derived/issue2001/catalogs-v1/world.zh-CN.json` through `SF2_DISPLAY_CATALOG`.
For each fork use a fresh ignored receipt directory and an external disposable save
root and namespace. Copy the chosen source into slot 1 there. For a changed record, decode
the save envelope's base64 payload and edit the listed fields on that copy. Preserve the
UTC `savedAt` string (PowerShell 7.5 `ConvertFrom-Json -AsHashtable -DateKind String`).
Encode the edited UTF-8 payload and update the envelope's uppercase SHA-256 from those
exact bytes, using the [existing format](../../src/Sf2.Remake.Content/Persistence/OpeningSaveJson.cs).
For the cold cases start a fresh process and namespace using the published slot from
the preceding run. Keep app data, logs and temporary outputs local to the worktree.

Build the Debug adapter with the [locked SDK workflow](../development-and-verification.md#locked-net-workflow).
Use `{"formatVersion":1,"textMode":"instant","language":"en"}` or replace `en` with `zh-CN` in
the ignored settings file. With the isolated paths and the case selected above, launch:

```powershell
$env:SF2_RING_LANGUAGE = 'en' # Match the settings file. Use 'zh-CN' for Chinese.
$env:SF2_SAVE_CASE = $env:SF2_RING_CASE
$env:SF2_SAVE_REPORT = Join-Path $receipt 'native.json'
& $env:GODOT_BIN --headless --fixed-fps 60 --audio-driver Dummy --resolution 1920x1080 `
    --path remake/game --script res://probes/engine_black_ring_observation.gd -- --input-settings $inputSettings
```

The [observer](../../game/probes/engine_black_ring_observation.gd) checks the native exit, state
and projected menu and scene messages. Allow 45 seconds per serial process. Inspect the report
and stderr because a script error may occur before a check. No screenshots are used.

**Confirmed (bounded Godot input).** In Battle26, Kazin's English and Chinese Equip previews
showed Black Ring and ATT 31. Confirmed Equip changed 24 → 152 and ATT 21 → 31. Removing the worn
ring produced the localized refusal. BLAZE 2 Item Use dealt 12 HP to the Lesser Demon at zero MP,
then changed 152 → 408, awarded EXP, and returned control to the next ally. A fresh Continue
retained the worn damaged word and CURSE. In the separate broken-ring fork the Chinese cast
showed the destruction message, removed that slot, and cleared CURSE before the next input.
The Church quoted and charged 1,250, retained the damaged word as 280, and cleared CURSE.
After leaving the Church and saving at settled field input, cold Continue retained Kazin's
slot, status and the 7,497 gold balance. At the Pacalon weapon shop, the Chinese Repair
quote for a bare damaged copy charged 1,250 and restored word 24. The English worn-copy quote
and result refused Repair, retaining word 408, CURSE and the entire balance. Item detail shows
fire damage and the one-tile target area. A damaged copy shows the existing destruction warning
once in each language. An intact copy omits it. The earlier English detail observation failed
only its missing-warning assertion.

Observed attempts retained the harness failures for date normalization, an unsafe temporary slot
selection, packed-word comparison and outdated menu inputs. The legacy v3 promotion record's
Continue had already reported `field-visit-actor-origin` before the first player input. It
allowed Cure and later refused the v6 write for the same binding reason. This is the existing
legacy reader boundary for a reconstructed visit whose actor origin cannot be established for
the current snapshot. The v6 field fork allowed treatment followed by settled Save.
[Legacy reader and writer cutover](../application/opening-session-lifecycle.md#reader-and-writer-cutover) ·
[#2049](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2049)

Attempts to save immediately inside the Church could still meet pending ambient motion. The first shop path reached the correct merchant, but its observer
read the wrong projection key for the owner row. Successful processes exited zero. Some emitted ObjectDB shutdown
warnings under the existing [exit issue](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716).

## DEBUFF equipment presentation

The [shared family playback](../godot/spell-presentation.md#debuff-family-playback-2280)
binds admitted Giant Knuckles31/MUDDLE1 and Grand Cannon54/DISPEL1 to original DEBUFF1
clouds. Source equipment Use selects the spell effect while keeping the Item gesture.
Controlled zero-MP, silenced holders observe ordered results, one selected-slot wear draw
and subsequent input. Effect rules, Repair, acquisition and other families keep their
existing owners; this is not blanket completion of equipment spell choreography.

The [BUFF presentation](../godot/spell-presentation.md#buff-family-playback-2282) binds ATTACK/BOOST equipment effects to the source Item gesture, flash and PSH. Power Ring, Protect Ring, Valkyrie and Wish Staff have direct native consumers; one payment/wear and the existing end-turn recovery remain authoritative here.


## Recovery equipment presentation

[Equipment recovery playback #2291](../godot/spell-presentation.md#equipment-recovery-playback-2291)
binds Holy Lance81/HEALIN1, White Ring23/AURA2 and Rune Axe43/DETOX2 to their original
Item gesture and existing fairy/mote consumers. Controlled legal holds preserve zero MP,
silence immunity, raw item healing, ordered area results and one selected-slot wear.
The second poison/stun cure notice now uses the same semantic message receiver as Magic.
Ordinary Healing Seed remains a NONE visual with consumption, not equipment wear.

The [historical AURA partition defect](../godot/spell-presentation.md#supported-historical-aura-partition-defect)
is a confirmed supported-old-save/current-package action refusal. The complete roster
witness does not resolve it; restore/source-slot reconciliation is queued separately in
[#2295](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2295).

### Freeze Staff presentation

The [FREEZE successor](../godot/spell-presentation.md#freeze-family-playback-2298) binds
Freeze Staff98 Use to original FREEZE3 art while retaining Item animation21, zero MP,
silence immunity, one wear draw and ordered damage/death/reward return. A controlled
silenced WIZ Kazin witness covers this shared consumer; natural acquisition remains Unknown.
Blizzard17 remains a consumable NONE presentation, not the table's FREEZE3 selector.

### Lightning equipment presentation #2301

The [lightning owner](../godot/spell-presentation.md#lightning-family-playback-2301) binds
Halberd83/BOLT1, Evil Ring25/BOLT2 and enemy Taros Sword110/BOLT2 to the shared original
strike/orb group. The production reader covers all26 scenes. Controlled native Halberd
and Evil Ring retain their body-specific Item sequences, zero MP and one selected-copy
wear draw; Taros retains its special sword-use caller, source body45, zero MP and no wear.
The equipment eligibility, empty player mask for Taros Sword and existing damage rules
are unchanged. Source media/composition and modern finite timing are distinct. Holy Thunder
is not admitted; its spell-table alias does not authorize a consumable animation.

### Dark Sword presentation #2307

Dark Sword (70) Use selects DESOUL variation 1 and keeps the holder's Item
animation. The 26 admitted encounters share the same reaper group as learned Magic.
The scene reads the ordered Item result to choose when to strike. The equipment action
owns eligibility, zero MP, Use during Silence and selected-copy wear.

The controlled Battle26 Lemon witness used a silenced holder at zero MP, drew wear
once for the chosen intact sword, showed one instant-death strike and returned to
a usable action menu. Natural acquisition and use remain **Unknown**.
[Published input and observation](../godot/spell-presentation.md#desoul-reproduction-and-verification)
