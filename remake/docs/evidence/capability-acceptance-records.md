# Remake Capability Status — Historical Slice Agreements and Acceptance Records

> - **Current playable frontier, active gaps, and system capability matrix:** [`../capability-status.md`](../capability-status.md)
> - **Pre-split verbatim source:** [`remake/docs/capability-status.md` at `50e4c61e`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/50e4c61e0ceedff7502104b4fe8fab340a9c336c/remake/docs/capability-status.md)

This page preserves historical per-slice implementation agreements, acceptance chronicles, and
pre-split milestone boundaries moved out of [`capability-status.md`](../capability-status.md) during
`#2383` Phase A. **Do not append future unrelated tickets here**—update the current capability row
or mechanism owner and keep single-run receipts in the owning feature doc or PR handoff. Retained
records below never supersede current capability limits, closed `#1716` shutdown
Unknowns, `#1047` unresolved comparisons, or hardware/natural-reach Unknowns.

---

## Whole-game equipment Slices A–E acceptance

Owned by [`#2268`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2268)
([agreement](../domain/equipment-use-repair-design.md#whole-game-equipment-agreement-2268),
[reconciliation](../content/campaign-items.md#whole-game-equipment-reconciliation),
[resource closure](../content/asset-inventory.md#equipment-closure-pilot-2274)):

- **Slice A (`#2270`):** 85 weapons (2 player-ineligible `mask-NONE`) + 9 rings; signed
  ATT/DEF/AGI/MOV after statuses in carried-slot order with source clamps; shared weapon/ring curse
  Equip, custody, Cure, and Repair. Witnesses: Guardian 91 (purchase/Equip/projection/removal/
  Continue), Thieve's Dagger 106 (reader admission/THIF/26-scene keys), Demon Rod 101 (controlled
  Equip/cold battle Continue). [Evidence](../domain/equipment-use-repair-design.md#static-equipment-and-weapon-curses-2270).
- **Slice B (`#2271`):** Live-equipment double/counter/critical prowess and Gisarme cutoff after
  critical against non-immune targets (controlled NINJ Equip/cutoff/reward and `zh-CN` cold Continue,
  weapon 109 / body 26; original CUTOFF animation **Unknown**). [Evidence](../domain/equipment-use-repair-design.md#equipment-prowess-and-gisarme-2271).
- **Slice C (`#2272`):** Holy Staff 97, Mystery Staff 100, and Life Ring 124 capped turn recovery
  preceding poison (controlled native Holy/Life notices and cold Continue). [Evidence](../domain/equipment-use-repair-design.md#equipped-turn-recovery-2272).
- **Slice D (`#2273`):** All 25 nonempty equipment Use rows via shared spell effects and selected-slot
  wear (controlled AURA2, failed DISPEL1, BOLT2, continuous Repair/cold Continue). [Evidence](../domain/equipment-use-repair-design.md#whole-table-equipment-use-2273).
- **Slice E (`#2274`):** RBT/GLM/RDBN, all 30 source members and 59 legal class bindings (557
  weapon pairs + 59 explicit bare keys across 26 scenes; 94 items retaining 439 class/item and 912
  member/class/equipment pairs; explicit Iron Knuckles 29 / Great Axe 39; Recipe 11 roster upgrade
  for old field/battle saves). Late holders use controlled custody, not natural acquisition;
  smithing/future maps remain campaign work and shutdown warnings remain `#1716`. [Evidence](../domain/equipment-use-repair-design.md#complete-equipment-consumers-2274).

## Modern guidance

Optional [pre-voyage guidance panel](../godot/objective-guidance.md#ui-language-and-persistence)
renders two paragraphs (current objective and next step) using selected EN/`zh-CN` catalogs plus
live custom companion names; Yeel Continue uses the same localized place name. The shared
`ModernGuidance` preference also controls [pickup glints](../capability-status.md#field-pickup-glints).

## Ordinary field time and save entry

Focused exploration advances without holding `V` (standing animation, followers, enabled NPCs).
System menu, direct Save, and Church-return Save share bounded motion settlement before checking
eligibility; Cancel/focus/pause/Quit interrupt cleanly; exhaustion/transition leaves a readable
Save-unavailable reason. [Contract](../application/session-and-programs.md#ordinary-exploration-clock-and-save-boundary) ·
[Observation](development-verification-records.md#ordinary-clock-and-save-entry).

- **Unified v6 field snapshot cutover (High):** New ordinary field saves write v6 (loaded setup,
  cast, working layout/roof backing, bound ambient work, registers, parked raft berth); legacy slots
  keep their readers/anchors. [Cutover](../application/opening-session-lifecycle.md#implemented-field-snapshot-cutover) ·
  [Observations](../application/pre-voyage-optional-locations.md#remaining-save-coverage).
- **Covered settled interiors:** Yeel default/post-Hawel F650 (Healing Seed receipt, Church Egress),
  [Granseal F506](../application/opening-session-lifecycle.md#granseal-f506-save-and-continue-observation)
  (Kiwi refusal/join, [house stairs](../application/pre-voyage-campaign.md#invaded-granseal-house-stairs),
  Map3 refuge), [Galam Map16](../application/opening-session-lifecycle.md#galam-town-save-and-continue-observation)
  (default/F663/F505 casts, Map16 refuge), [Hawel's house](../application/opening-session-lifecycle.md#hawel-house-save-and-continue-observation)
  (first scene/F612 revisit, Kazin link, F135), [Granseal Castle](../application/opening-session-lifecycle.md#granseal-castle-save-and-continue-observation)
  (Maps 19/20/21, CURRENT stairs), and early [Ancient Tower](../application/opening-session-lifecycle.md#tower-save-and-continue-observation)
  visits. Original standing cadence remains **Unknown**; revision-based Quit may warn after
  animation-only time.

## Battle continuation state

**Implemented Domain/Application boundary (High):** Unfinished connected battle at settled player
Movement captures/reconstructs live actor resources, partial queue, both RNG streams, AI/regions,
custody/death credit, visual aliases, and return context without replaying entry or awards
(`v2`/`v4`/`v5` formats; post-return field Save uses `v6`). Initial native observations covered
seven encounters with complete cold-restart equality before first input. Both MUDDLE ranks are
admitted at settled player Movement (controlled ally Attack/spells/Black Ring/Healing Rain/MOVE;
rank-2 suppresses healing and can pursue cleared slot; field save retains fallen ally packed word
through Raise). Arbitrary battle suspension and unknown finite music/interpreter state reject.
[Persistence agreement](../application/battle-save-and-continue.md#implemented-domainapplication-boundary-a) ·
[Native verification](../verification/battle-save.md) ·
[Rank-2 admission](../domain/hostile-spells-design.md#public-rank-2-admission).

## Battle action preview and status card readability

- **Battle action preview:** Rule-backed reach and nominal effect preview separating legal centers
  from recipients (including party-wide Healing Rain). Current-round strip withdrawn (`#2065`,
  redesign deferred; acting card and board focus identify active unit).
  [Footprint](../godot/battle-ui-composition.md#rule-backed-action-footprint) ·
  [Round order](../godot/battle-ui-composition.md#current-round-order-2065).
- **Battle status card readability:** Shared 30px unit card across Movement, decisions, targeting,
  Free Inspection, and playback; separate land-effect frame aligned 12px below.
  [Layout](../godot/battle-ui-composition.md#readable-battle-status-cards) ·
  [Visual review](../godot/ui-scene-review.md#battle-card-and-terrain-visual-review).

## Castle bedroom scene retirement and same-map walking-party arrival

- **Castle bedroom scene retirement (Standard):** Private default Map20 retires bedroom Astral 130
  after F605 via typed conditional/hide/jump programs so wide view does not show stale bedroom actor
  after Map19 F608 departure (no global NPC refresh or original all-entrance claim).
  [Agreement](../application/pre-voyage-campaign.md#castle-bedroom-cast-after-astral-leaves).
- **Same-map walking-party arrival (Standard):** Preserve entrances settle player and script-free
  physical follow chain at destination, clearing old velocity/motion waits while preserving
  independent NPCs and script-separated members. [Agreement](../application/pre-voyage-campaign.md#same-map-walking-party-arrival).

## Ordinary opening through first damaged-ship control

Historical pre-voyage campaign chain connecting title New Game / Map57 Continue through Battle01–07
and Map14 arrival (independent human-play acceptance and original natural timing remain **Unknown**):

- **Stages A–B:** Battle01/02, Yeel, Battle03 -> Hawel's house (Kazin join, diary, 6-member rev 3
  slots) -> Battle04 (physical/ranged/BLAZE, EGRESS to Map43, distinct victory/special-defeat Map17
  placements) -> prison doors, Slade follow, kitchen/maid, F663 rally -> Battle05 victory/defeat/
  EGRESS (jewel F384, Slade join F5/F37, unlock Battle06) -> F663 Buy/Sell, drawbridge -> Battle06
  first control. [Observations](../application/pre-voyage-campaign.md#galam-escape-through-battle06-first-control).
- **Stage C:** Battle06 victory -> F506 Granseal, optional Kiwi refusal/join, castle bypass,
  Astral/Lemon departure, royal following -> Map60 -> Battle07 (7-member rev 4, TORT growth, unarmed)
  -> Map58 `(13,35)` return with F507/F74/F640. [Observations](../application/pre-voyage-campaign.md#battle06-result-through-usable-tower-exploration).
- **Stage D & `#2167`:** Tower return -> castle F622/F623 -> F640 quake Map4 (Original terrain bank,
  chasm collision, settled v6 Save/Continue) -> docks boarding -> Map73 init -> Map14 `(40,8)` Left
  with F700 set. Legacy `battle07-return` anchor stays readable under [legacy rules](../application/opening-session-lifecycle.md#eligibility-and-restoration-recipes).
  [Departure](../application/pre-voyage-campaign.md#tower-return-through-first-damaged-ship-control) ·
  [Castle-to-quake (`#2167`)](../application/pre-voyage-campaign.md#castle-to-quake-handoff-from-a-player-save-2167).
- **Subsequent connected chapter owners:** [Battle08/founding](../application/battle08-new-granseal.md)
  (the [#2411 regression](../application/battle08-new-granseal.md#acceptance-evidence) covers the original Map72 stop and the corrected return to Map7),
  [year-later/Ribble/East Shrine](../application/new-granseal-east-shrine.md),
  [Dark Caves/Polca/Bedoe](../application/dark-caves-bedoe.md),
  [Battle13/first raft](../application/polca-first-raft.md), and
  [Kraken/Hassan](../application/kraken-hassan.md). Raw Map44 default-zone displacement and later
  F530/Map14 setups remain explicit frontiers.

## Finite Galam shop and purchased-supply closure

**Implemented bounded capability (Standard / High persistence):** Ordinary Buy/Sell, prices, atomic
gold/loadout updates, equipped-sale refresh, and caller return on private F663 Map16 entity135/144
(inventories 1/16), Granseal F609, and Ribble F708; static entrance coverage for New Granseal
(F802 item counter covered in return chapter), Polca, and Bedoe.
- **Purchased battle supplies:** Healing Seed (+20 HP), Healing Drop (+30 HP, 0 MP; Field NoEffect,
  Caravan refused; [source](../content/profiles-and-trust.md#healing-drop-use)), Healing Water
  (full HP), Fairy Tear (+20 MP), Healing Rain (party full HP; [observations](../domain/recovery-items-design.md#ordinary-input-observations)),
  Antidote/Fairy Powder/DETOX 1–3 ([prepared DETOX](../godot/spell-presentation.md#prepared-detox-presentation)).
- **Owners:** [service](../application/session-and-programs.md#finite-galam-shop-transactions) ·
  [admission](../content/profiles-and-trust.md#finite-galam-shop-admission) ·
  [rules](../domain/gameplay-rules.md#finite-purchased-supplies-and-detox1) ·
  [observation](development-verification-records.md#galam-shop-and-supply-observation).

## DISPEL1, finite SUPPORT and silence

**Implemented bounded capability:** Player/enemy DISPEL1 (5 MP, opposing radius, resistance/known-spell/
recast gates), source SUPPORT (>=2 scored recipients), physical silence prowess (`1/4`, no damage
bonus), silenced spell selection paying MP before NoEffect, and sleep/silence/poison composition.
Authored EN/`zh-CN` witnesses on `silence-watch.json`; pinned Dark Smoke reaches shared admission;
prepared DEBUFF (`#2238`/`#2280`: DISPEL, SLOW1–2, MUDDLE1–2, SLEEP1, Giant Knuckles/Grand Cannon)
and BUFF (`#2282`: BOOST1–2, ATTACK equipment) playback mounted. Wider SUPPORT/spell AI and
hardware timing remain **Unsupported**/**Unknown**.
[Rules](../domain/gameplay-rules.md#finite-dispel-support-and-silence) ·
[Admission](../content/profiles-and-trust.md#silence-and-support-admission) ·
[Observation](development-verification-records.md#silence-observation).

## Early enemy BLAZE1 and HEAL1

**Implemented bounded:** Source `SENTRY8` and `HEALER3/2` decisions execute BLAZE1/HEAL1 with
Normal priority scripts 3/4, separate thinking/main RNG, and physical/Stay/pursuit fallbacks;
authored EN/`zh-CN` witnesses on `enemy-spells.json`; pinned Galam Mage/Dark Cleric bindings.
Wider enemy spells, item AI, and non-Normal difficulty remain **Unsupported**.
[Rules](../domain/gameplay-rules.md#finite-early-enemy-spell-decisions) ·
[Admission](../content/profiles-and-trust.md#early-enemy-spell-admission) ·
[Observation](development-verification-records.md#enemy-spell-observation) ·
[Prepared BLAZE1](../godot/spell-presentation.md#prepared-blaze1-presentation).

## Player BLAZE1-2 and BLAST1

**Implemented bounded:** Learned player attack spells (query/selection, opponent center/radius/
order, MP payment, elemental resistance/critical/variance, damage/death/drop, EXP/learning, next
control) plus controlled high-rank elemental casts (Battle26 BOLT1/HEAL4; controlled WIZ Tyrin
BLAZE4, FREEZE3–4, BOLT3–4), controlled AURA2–4 ([owner](../domain/gameplay-rules.md#private-learned-aura-ranks)),
and DETOX4 ([owner](../domain/detox-ranks-design.md#detox-4-area-and-field-admission)).
- **Prepared playback closures (all 26 scenes):** Flame (`#2293`: BLAZE1–4, KATON1–3, equipment
  BLAZE2/3; multi-recipient area lifetime updated in [`#2409`](../godot/spell-presentation.md#area-cast-flame-lifetime-2409)), Freeze (`#2298`:
  FREEZE1–4, Freeze Staff 3), Lightning (`#2301`: BOLT1–4, RAIJIN1–3, equipment BOLT1/2, enemy
  Taros Sword), Wind (`#2306`: BLAST1–4, Dark Bishop BLAST3), Kiwi breath (`#2316`), AQUA1–2
  (`#2315`). Shining Ball and Blizzard remain `NONE`. Static mounting does not prove natural reach
  or original timing.
- **Owners:** [Rules](../domain/gameplay-rules.md#finite-player-attack-spells) ·
  [Admission](../content/profiles-and-trust.md#attack-spell-admission) ·
  [Observation](development-verification-records.md#player-attack-spell-observation) ·
  [High-rank observation](development-verification-records.md#high-rank-elemental-magic-observation).

## Early physical classes and ranged weapons

**Implemented bounded:** KNTE/MAGE/ACHR/THIF physical definitions extending SDMN/WARR/PRST, live
equipment 1–1 / Short Spear 1–2 / Wooden Arrow 2–2 range and counters, THIF `1/16` double, source
commandsets 6/7/9/14, and [weapon-frame composition (`#1620`)](../godot/battle-scenes.md#weapon-frame-composition-1620)
(`layer1` behind body, `layer2` in front). Authored EN/`zh-CN` witnesses on `early-ranged.json`.
[Rules](../domain/gameplay-rules.md#early-classes-and-ranged-physical-attacks) ·
[Admission](../content/profiles-and-trust.md#early-physical-definition-admission) ·
[Observation](development-verification-records.md#early-ranged-physical-observation).

## Bounded bilingual localization

**Implemented M1 and M2a–M2g (bounded):** EN/`zh-CN` switching via Settings with bundled licensed
CJK font (no system fallback), canonical save/RNG identity unchanged, explicit English fallback
notice for unmigrated text, and 7-char ASCII naming preserved. Covers Settings, authored
FieldTextWait, semantic HEAL, Church/Search (`M2a`), entry/slots/Save/Quit/recovery + 6 entry IDs
(`M2b`), Party/Prepare (`M2c`), battle menus/status (`M2d`), Give/Discard/retreat (`M2e`), story
controls/choices/return notices (`M2f`), and semantic battle feedback (`M2g`). Original image
lettering and unapproved nouns remain English; human typography and Unicode naming remain out of
scope. [Localization design](../application/localization-design.md#implemented-m1-boundary) ·
[Host verification](../verification/host.md#localized-entry-and-save).

## Current playable and presentation boundary

Historical opening-loop acceptance milestones before full campaign expansion:
- **Opening lifecycle & composed acceptance:** Genuine opening New Game (Bowie-only party, fresh
  content admission), local save history/Continue, and composed Map3 -> Battle01 -> Save -> Quit ->
  cold Continue acceptance. [Opening lifecycle](../application/opening-session-lifecycle.md) ·
  [Composed acceptance](opening-loop-acceptance.md) · [Host verification](../verification/host.md#opening-new-game-observation).
- **Field preparation (`#1422` / [PR #1429](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1429)):**
  Party Status -> Prepare (Equip/Unarmed, Give/exchange, Use, Magic, Drop; fallen inventory access;
  original Field HEAL/HP-item NoEffect; Antidote/Fairy Powder/DETOX 1–4). [Icons](../godot/field-and-shop.md#prepare-command-icons) ·
  [State/policy](../application/opening-session-lifecycle.md#implemented-field-preparation).
- **Opening Search (`#1423`) & Map40 Search:** Five-map [branch inventory](../content/opening-branch-inventory.md)
  with atomic item/flag custody, full-pack retry, and Map40 Mithril admission. [Limits](../application/opening-session-lifecycle.md#implemented-opening-search).
- **Opening Church (`#1424`):** Ordered Raise and poison/stun Cure with exact/insufficient funds,
  confirmation, and battle defeat -> paid Raise -> Save -> cold Continue. [Policy](../application/opening-session-lifecycle.md#implemented-opening-church).
- **Accepted presentation baseline (A/B/C/B8/E):** 1080p/96px world geometry, continuous
  exploration/Talk, dialogue, reachable tiles, status cards, and Party Status. Broader `#438`
  aesthetic approval remains separate. [Presentation owner](../godot/presentation.md).

## Ordinary host lifecycle agreement

**Standard rigor (`#1375`, closes audit F1):** Eight compact authored witnesses cover initial round
programs/appearances, connected `ActiveBattle` field-owned load/start, direct battle victory/field
return, ordinary control, terminal defeat, and stopped-program diagnostic without second lifecycle
state. Audit F2 Content object-shape repair integrated in
[PR #1378](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1378); F3 remained open.
[Presentation](../godot/presentation.md#ordinary-godot-host) ·
[Observation](development-verification-records.md#ordinary-host-lifecycle-observation).

## Authored Jaro victory agreement

**Implemented bounded authored suffix (`#1370`):** Ordinary win -> join 23 + ceremony -> clear AI
bit 2 -> leave active membership -> common `JoinForce(0)`/list rebuild -> clear F432/set F532 ->
usable field control. Private Battle32/Moun, natural reach/timing, and original ceremony remain
gaps. [Rules](../domain/gameplay-rules.md#authored-jaro-victory-recruitment) ·
[Session](../application/session-and-programs.md#jaro-victory-program-continuation) ·
[Observation](development-verification-records.md#jaro-victory-authored-observation).

## Authored poison lifecycle

**Implemented finite subset:** Standalone status 2 deals fixed 2 clamped HP after eligible action
(including automatic standby) with damage/exhaustion notices, ordered removal, and defeat-first
outcome (no poison RNG/EXP/gold/drop). [Rules](../domain/gameplay-rules.md#authored-poison-after-turn) ·
[Observation](development-verification-records.md#poison-authored-observation).

## Authored battle discard

**Implemented standalone authored subset:** Explicit `battleDiscard.items` (Herb 0, Achilles 61,
protected Sky Orb 113) with free return to same ActionChoice/preview, rare Deals cap 15, and outer
Cancel retaining inventory/Deals. [Rules](../domain/gameplay-rules.md#authored-battle-discard) ·
[Observation](development-verification-records.md#battle-discard-authored-observation).

## Authored battle Give and exchange

**Implemented standalone authored subset:** `battleGive: true` slot -> cardinal adjacent ally ->
full-pack exchange -> result -> ordinary STAY suffix. [Rules](../domain/gameplay-rules.md#authored-battle-give-and-exchange) ·
[Observation](development-verification-records.md#battle-give-authored-observation).

## Authored battle equipment agreement

**High rigor standalone authored subset:** Inspect eligible carried weapons, preview ATT/range,
equip or choose Unarmed, return free to ActionChoice. [Rules](../domain/gameplay-rules.md#authored-battle-weapon-equipment) ·
[Observation](development-verification-records.md#battle-equipment-authored-observation).

## Connected battle equipment agreement

**Standard implementation / High save/custody boundary:** Free weapon equip in connected
Battles01–07 (`E` / installed binding, ranges `1–1`, `1–2`, `2–2`, `2–3`, live ATT/DEF/AGI/MOV,
field/battle Continue). Also admits:
- **Rings (`Power`, `Protect`, `Quick`, `Running`) & Chirrup Sandals:** Separate ring category in
  the 4-word pack across Field, Caravan, and Battle; Power/Protect Item Use, wear/destruction,
  merchant Repair; Chirrup Sandals movement-audio override (prison checkpoint Search/Equip/v6
  Continue/Battle05/Depot confirmed; [route](../content/special-equipment-reach.md#remake-controls-and-reproduction)).
- **SPOIT1 / ABSORB weapons:** Indra Staff, Misty Knuckles, Supply Staff, Demon Rod (WIZ/VICR/SORC
  Equip, SPOIT1 Use, wear, 800-gold Repair, [ABSORB `#2309`](../godot/spell-presentation.md#absorb-family-playback-2309)).
- **Black Ring:** WIZ/SORC Equip (`ATT +10`, physical curse, custody protection, Church Cure,
  BLAZE 2 Use, wear, Repair). [Black Ring](../domain/equipment-use-repair-design.md#black-ring-reproduction) ·
  [Physical curse](../domain/ring-equipment-design.md#physical-curse-reproduction) ·
  [Connected observation](development-verification-records.md#connected-battle-equipment-observation).

## Connected battle Give and exchange

**Implemented finite product binding (Battles01–07):** Reuses Domain/Application Give and localized
Godot view (`G` / installed binding); equipped removals refresh ATT/range; in-memory v2 codec
restore and controlled Map57/Battle01 EN/`zh-CN` native witnesses. Rings/curses/broken words refuse.
[Agreement](../domain/gameplay-rules.md#connected-battle-give-agreement) ·
[Observation](development-verification-records.md#connected-battle-give-observation).

## Connected battle discard and Deals

**Implemented finite product binding (Battles01–07):** Reuses Drop and localized `BattleDiscardView`
(`R` / installed binding); rare Mithril enters Deals (cap 15); free return to ActionChoice/preview;
in-memory v2 codec restore and controlled Map57/Battle01 EN/`zh-CN` native witnesses.
[Agreement](../domain/gameplay-rules.md#connected-battle-discard-agreement) ·
[Observation](development-verification-records.md#connected-battle-discard-observation).

## Authored AURA agreement

**High rigor authored subset (`#1359`):** `UnpromotedPriest` AURA 1–4 ordered recovery (max HP
1–32,767, O(N log N) over 30/32 actors), shared capped healing EXP, and next-turn control. Also
tracks private Battle19 enemy AURA1 ([`#2317`](../godot/spell-presentation.md#enemy-aura-recipient-handoff-2317)),
learned allied AURA1 engine coverage, and Battle26 SLOW 1/2 & BOOST 1/2 casts with battle v5
Continue ([support spell design](../domain/support-spell-status-design.md)).
[Rules](../domain/gameplay-rules.md#authored-aura-group-healing) ·
[Observation](development-verification-records.md#aura-authored-observation).

## Authored Caravan agreement

**High rigor authored subset (`#1357`):** Standalone `caravan-travel.json` boarding (`mode 1` after
last suffix actor idle), cardinal river travel (no walking zones/steps), and landing (`mode 0`
after restoring live appearance/suffix/action pointers; max 5 follower rows). Private campaign
uses [Taros victory](../application/taros-caravan.md) and [overworld Caravan travel](../application/caravan-travel.md).
[Session](../application/session-and-programs.md#caravan-boarding-travel-and-landing) ·
[Observation](development-verification-records.md#caravan-authored-observation).

## Authored Jaro conversion agreement

**High rigor authored subset (`#1355`):** `jaro-conversion.json` region trigger -> played flag ->
typed scene -> conversion/join (preserving 13-member exception) -> source commandset 6 automatic
ally physical action -> player control (bounded to 62 actors / 16 regions). Private Battle32 and
original media/timing remain outside scope.
[Rules](../domain/gameplay-rules.md#jaro-conversion-and-source-ally-commandset6) ·
[Observation](development-verification-records.md#jaro-conversion-authored-observation).

## Hidden-enemy lifecycle agreement

**High rigor (`#1353` / [PR #1354](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1354)):**
Authored source-region activation, checked-word retention, candidate reset in source-slot order
(modes `0`/`2`/`3`, difficulty 0, unequipped Herb/empty loadouts, dormant effective `maxHP 0`,
refused occupied resets preserving activation), staged appearance, and walking retry (32 enemy
slots / 62 actors / 16 regions). Mode 1, private Battle44, and trial timers remain **Unsupported**.
[Rules](../domain/gameplay-rules.md#hidden-enemy-reset-and-source-regions) ·
[Observation](development-verification-records.md#hidden-spawn-authored-observation).

## Prism laser implementation agreement

**High rigor (`#1351` / [PR #1352](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1352)):**
Authored kind-93 Flower (`15/15` unconditional activation, interior origins) reconstructing both
factions in source-slot order (friendly fire + empty shot), charge/fire/settle, ordered removal
without ally kill credit, and usable control. Private Battle36, edge origins, and Burst Rock/Zeon
Guard remain **Unsupported**. [Rules](../domain/gameplay-rules.md#finite-prism-laser) ·
[Observation](development-verification-records.md#prism-laser-authored-observation).

## Battle item-drop implementation agreement

**High rigor (`#1349` / [PR #1350](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1350)):**
Authored allied physical kill removes held mapped enemy item -> living actor receipt or silent
rare-item Deals fallback, retaining inventory/once-flags/Deals across return and walking retry.
[Rules](../domain/gameplay-rules.md#finite-physical-action-item-drops) ·
[Observation](development-verification-records.md#battle-item-drop-authored-observations).

## Leader cleanup implementation agreement

**High rigor (`#1347`):** Defeating explicitly bound enemy-128 gate removes positive-HP survivors
in source-slot order via field death phases (no damage EXP/gold/drops) with genuine killed-list
bookkeeping and usable exploration; missing first-ally custody rejects explicitly.
[Observation](development-verification-records.md#leader-cleanup-authored-observation).

## Taros physical-effectiveness implementation agreement

**Standard rigor (`#1345`):** Authored controlled battle giving explicit ineffective feedback for
wrong actor/weapon and normal damage for bound Bowie with equipped Achilles (live inventory wins;
dodge/critical precede gate; end EXP still draws twice min 1; sleep ailment unaffected).
[Special mechanics](../domain/special-mechanics-design.md#taros-effectiveness-cleanup-loot-and-acquisition) ·
[Observation](development-verification-records.md#taros-authored-observation).

## Battle02 Angel Wing implementation agreement

**High rigor (`#1343`):** Living player ally uses held Angel Wing (no MP/EGRESS/Bowie restriction),
compacts selected slot once, plays feedback, returns to exploration, and walks into fresh Battle02
in same session (private admission: Battle02 with F399 held, F64/F640 clear, status-free party).
[Session](../application/session-and-programs.md#paid-retreat-and-field-return) ·
[Recipe](../verification/field-programs.md#battle02-angel-wing-and-walking-retry).

## Battle02 EGRESS implementation agreement

**High rigor (`#1341`):** Living Bowie selects learned EGRESS1, pays 8 MP once, plays authored
`authored-egress-tone-v1` + pulse/fade, returns to Map3, and walks into fresh Battle02 in same
session (private admission: Battle02 with F399 held, F64/F640 clear, status-free party; live egress
writer overrides initial map). [Session](../application/session-and-programs.md#paid-retreat-and-field-return) ·
[Recipe](../verification/field-programs.md#battle02-egress-and-walking-retry).

## Battlefield map rendering agreement

**Standard rigor (`#1051` / [PR #1052](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1052)):**
Battle01–03 draw selected map regions with one cell/actor/preview transform, tile-priority passes,
and accepted-target outline; extended by shared-plane encounter crop (Battle06/02/21) and
foreground roof/parallax (Battle05/22).
[Presentation](../godot/battle-scenes.md#battlefield-maps) ·
[Verification](../verification/battles.md#battlefield-map-observation).

## Yeel guide through Battle03 implementation agreement

**High rigor (`#1049` / [PR #1050](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1050)):**
Controlled Battle02 return walks through early Yeel, Kazin offer/following, exit/reentry, and Map66
zone request into playable Battle03 (also verified with F72/F502 clear). Pinned upstream
`c834c652b6862bc5679fd7f69a38a7093206efc6`.
- **Selected boundary:** Bowie/Sarah/Chester/Jaha (SDMN/PRST/KNTE/WARR), Huge Rat/Ooze, Huge Bat
  (Flying table 5, zero land reduction, airborne dodge 8, unarmed sprite 23/palette 0, mask `$807F`
  converting `$6000` to inert Herb 0, sleep critical row 10 chance 4/factor 0, after-turn
  `status & $C0` wake arithmetic overriding adjacent source comment), Map5/66 texts 784–787,
  authored 240 ms Boost 109/C2 + 4 white pulses.
- **Measured budget:** 94,006,868-byte world (<128 MiB), 760,791,040-byte peak RSS (<2 GiB).
  Preserves `#1047`'s 12 unresolved comparisons.
  [Session](../application/session-and-programs.md#yeel-guide-zone-request-and-sleep-continuation) ·
  [Trust](../content/profiles-and-trust.md#selected-third-encounter) ·
  [Recipe](../verification/field-programs.md#yeel-guide-through-battle03).

## Battle02 outcome implementation agreement

**High rigor (`#1047` / [PR #1048](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1048)):**
Ordinary Battle02 victory (`JoinForce(0)`, F402 clear / F502 set, Map66 return at first active
member final pos + `(16,19)` and live facing) and ordinary defeat (restore leader, halve gold, Map3
savepoint, incomplete F402 retained, same-session walk-back retry with fresh enemies). Selected
world `127,597,616` bytes (<`134,217,728`-byte bound). Twelve historical comparisons remain
unresolved and individually classified.
[Execution](../application/session-and-programs.md#battle02-outcomes-and-live-facing) ·
[Recipe](../verification/field-programs.md#battle02-outcomes-and-retry).

## Battle01 return through Battle02 implementation agreement

**High rigor (`#1045` / [PR #1046](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/1046)):**
Uninterrupted private `GameSession` from Battle01 victory -> tower return -> castle exorcism/
commission -> Jaha join -> Granseal west exit into playable Battle02 rounds (world `127,596,681`
bytes, 721,465,344 B resident / 1,007,714,304 B peak observed load; 8 finite sound captures
`28,260,736` raw bytes). Also retains the keyboard-A mandatory acceptance cutover (`ADR 0010`, C
supplemental, B/D historical/cancelled, 13 H4 children accepted as composition, `#517` Option A
reveal-tail evidence, and M5 retirement of legacy host/smoke).
[Acceptance map](../../../docs/design/synthesis/milestones/map3-battle01-readiness.md#current-required-comparison-boundary) ·
[C/D boundary](retained-comparisons.md#current-cd-settings-capture).

## Battle Search capability

**Implemented bounded authored/controlled capability (`#1649`):** Faced registered chest replaces Down
Stay with Search; actor-only item/gold/empty claim once and finish via Stay/after-turn; full/occupied
return free; battle v2 save/restore retains receipt. Ordinary Battles01–07 have no in-region chest;
Battle15 binds its optional chest ([route](../application/east-shrine-panel.md#optional-battle-chest)).
[Contract](../application/session-and-programs.md#battle-search-and-chest-return) ·
[Admission](../content/profiles-and-trust.md#battle-search-admission) ·
[Observation](development-verification-records.md#battle-search-observation).

## Battle Speed, audio volume, and local debug records

- **Local debug operation:** Opt-in loopback v2 endpoint for development and Release builds
  (contextual observations, actions, unfocused bounded playback). [Protocol](../verification/debug-port.md).
- **Audio volume (`#2361`):** Independent 3-bus Settings → Audio (Music, System & exploration,
  Battle) persisting across startup/scenes; Music 0% recording verified with WASAPI.
  [Owner](../godot/audio.md#volume-preferences).
- **Battle system Settings (`#2017`) & Battle Speed (`#1650`):** Battle system Menu opens shared
  Settings/Help (`Run in background`, `Hold speed`, `Large text`, Graphics, Modern guidance,
  Debug Auto Victory); Godot focus/GUI picking active for Settings/Help/Battle Speed. Settled
  empty-ground Options → Speed presets 0–3 map to `15/30/60 cps/instant` and optional hit/coin
  message suppression (EXP/growth/items/status/story stay required).
  [Host UI](../godot/host-ui.md#settings-from-the-battle-system-menu) ·
  [Battle Speed](../godot/presentation.md#battle-speed-and-selective-messages-1650).

## Common Authored Battle and Exploration Matrix (Pre-split archive)

Preserves the detailed M1/M2/M5 authored and private foundational capability boundaries (legacy
reference matrix retired at M5; last state at
[`8a581a82`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/8a581a82e297ea2947cc9837e661752163d2806d/remake/docs/capability-status.md#legacy-reference-matrix)):

- **Common authored battle & replaceable seams (M1/M2):** Format-v7/v8 packages separating immutable
  definitions from start resources/seeds; explicit ally/enemy faction and unique integer processing
  order (30 ally / 32 enemy); shared semantic terrain kernel; weighted preview/adjacent-segment
  movement delivery (private `79/BD` walking SFX); numerical packed AGI and 1–2 round actions;
  immutable per-session replaceable C# seams for battle actions (HEAL/physical/Herb/Stay),
  automatic decisions (`IBattleDecisionRule`/`BattleStrategyRef`), progression/outcomes, and
  conditional story/source policy (fixed refresh/activation/control, movement-cost tables, and
  field/scene services remain source-specific). [Gameplay rules](../domain/gameplay-rules.md#implemented-heal-seam) ·
  [Session & programs](../application/session-and-programs.md#source-story-policy).
- **Private Battle01–26 scenes & audio baseline:** Fixed scene backdrop table (`#2091`, Castle 8
  Battle05, Tower Interior 9 Battle07, OVERWORLD terrain); physical scenes (24 shared-main RNG draws
  per damage reaction, music 2/5, SFX 81/83/102); HEAL1–3 & enemy HEAL1 (`#2227`) scenes (MP before
  cast, 1/1/2 fairies, SFX 77/113; `bsc0B` historical timing divergence retained); Medical Herb
  scenes (mode 2 deferred HP, SFX 113, no fairy/recoil); post-action battlefield death batches (12
  turns, 3 effect-63 directions, `116/BD`, unique `81/CC` under `C6`); 6 music + 25 finite SFX PCM
  resources (door obstruction before `92/CB`, ActionChoice `65`, 9A/10A instant/reveal speech
  omission, whole-PCM overlap approximation, bounded fade `253`, finite JOIN cmd 19 endpoint 505
  with Confirm skip, Map3 cmd `12/C4` 62.30 s / 31.14 s loop; `#554` stem work abandoned).
  [Audio](../godot/audio.md#audio-boundary) · [Battle scenes](../godot/battle-scenes.md#physical-battle-scenes) ·
  [Spell presentation](../godot/spell-presentation.md#heal-spell-scenes).
- **Private Map3 -> Battle01 continuous spine:** Map3 opening (`R1`/`R2`/`R2a`, F603), castle/
  palace/Astral/tower (F604/F605, `D1` neutral service, `128/192/256` parallax, Map40), bound
  before-battle scene/windows (`BeforeBattleFinished`, Map57 Astral 2292/2293), physical camera
  tracking (`LogicalView.TargetSlot`), white palette (7 offsets, Chester 2297 W1), before-body/
  battle-loader (`mosaic`, 5 shivers, `ActiveBattle`), Battle01 entry (`bbcs_01`), and Battle01
  growth/victory/defeat return (`Map57` / `Map3` egress). [Session owner](../application/session-and-programs.md#castle-palace-astral-and-tower).
