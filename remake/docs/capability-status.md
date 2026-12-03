# Remake Capability Status

> - **How to run or play:** [Quickstart Guide](quickstart.md) ([中文上手指南](quickstart.zh-CN.md)) · [Player Guide](player-guide.md) ([中文操作手册](player-guide.zh-CN.md)) · [Private Local Windows Candidate](windows-local-candidate.md)
> - **Architecture & development commands:** [Architecture](architecture.md) · [Development and Verification](development-and-verification.md)
> - **Historical slice agreements & acceptance chronicles:** [Historical Acceptance Records](evidence/capability-acceptance-records.md) · [Retained Comparisons](evidence/retained-comparisons.md)

This page tracks the **current** playable frontier, active blockers/gaps, and system capability
matrix on accepted `main`. Evidence tiers are kept strictly separate—**static source and content
admission**, **controlled managed sessions**, **observations in the running Godot product**,
and **natural human play** each describe a different claim.

> **Maintenance convention:** Update the affected capability row or mechanism owner when behavior
> changes; record single-run receipts and failures in the owning feature document or PR handoff. Do
> not append chronological per-slice agreements to this entry.

The [Battle31 pair](application/battle31-pacalon-return.md#formal-selected-pair) includes the
accepted [rain-return/Skreech](application/battle30-mitula-shrine.md#rain-return-implementation-and-acceptance-2573),
[Battle30/Mitula/optional Taya](application/battle30-mitula-shrine.md#shrine-implementation-and-verification-boundary-2566)
and Frayja/Battle31 content. Formal selection follows independent main-gate acceptance and merge;
preparation does not change an existing installation or player session. The original castle cold
Quit failure [#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577) remains open
with cause **Unknown**. Battle30's limited cold identity and observer failure, and Battle31's
failed third observer attempt, retain their original bounds. Canonical-input managed save
readback does not repair those failures or add new native evidence.

Accepted private chapters extend from Jaro's region conversion through Lemon's departure and the
first ordinary step on Map77 after Battle37. The [chapter trace](#campaign-feature-trace)
distinguishes managed sessions and native observations. Natural consecutive play from Pacalon
to the Red Baron remains **Unknown**.
[Late-campaign state index](content/campaign-flags-late-campaign.md)

## Current Playable Frontier & Active Gaps

- **Formally selected private campaign (local play / Windows candidate):** No hard
  pre-voyage demo wall; admitted chapter content runs from New Game through **Battle31 and
  the controllable rain-state Pacalon return**, including Mitula, optional Taya/conditional
  Skreech and temporary Frayja following. Map2's reversible south stop and Tristan's existing
  south limit remain. Map78/Battle32, Jaro, Moun and formal Frayja recruitment belong to later private candidates;
  see [remaining campaign risk baseline](application/remaining-campaign-risk-baseline.md).
- **Battle08 victory (#2411).** Natural play exposed a Map72 stop at `abcs-battle08`
  instruction 3 (`field-view-area`). With the corrected scene load, an ordinary victory from
  a controlled start showed the field at 1080p and 4K, continued through Map73 and restored
  walking control on Map7. Later chapters through Pacalon retain their checkpoint evidence.
  [Battle08 acceptance](application/battle08-new-granseal.md#acceptance-evidence)
- **Recently accepted multi-target flame fix (`#2409` / `#2413`, merged on `main` at `e67b5476`):**
  Prepared flame variations 2–4 now keep the ground flame active and cycle meteors through ordered
  multi-recipient reactions before retiring prior to wear/rewards/exit
  ([area-cast flame lifetime](godot/spell-presentation.md#area-cast-flame-lifetime-2409)); exact
  retail timing/palette, natural reach, and human visual approval remain **Unknown**.
- **Retained shutdown boundary (`#1716`, closed by user choice — not a confirmed fix):**
  Intermittent native ObjectDB exit warnings / shutdown crash boundary remains **Unknown**
  ([`#1716`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716); `#2402` released
  input binding templates on map install without resolving the broader shutdown Unknown).
- **Other retained Unknowns:** Twelve unresolved `#1047` historical comparisons, Hardware 8C /
  original natural timing, broader `#438` human visual/listening approval, and untouched
  clean-machine export execution.

## System Capability Matrix

| System area | Supported (current accepted `main`) | Known limits, open gaps & Unknowns | Rules & evidence owners |
| --- | --- | --- | --- |
| **Entry, Title, Witch & Save/Load** | 4-scene pre-title opening (`#2252`/`#2324`), Title -> Witch -> New Game (protagonist name up to 7 ASCII chars, fixed Normal) / Continue, unified **v6** settled field saves, reusable **v2/v4/v5** settled-Movement battle saves, in-game System Menu -> **Load**, `.bak` rotation & corrupt-slot recovery, read-only dev `--load-save` / `--save-output`. | No autosave, cloud sync, SRAM import, or mid-cutscene/riding/mid-action save. Natural opening timing, hardware parity, and closed `#1716` exit warnings remain **Unknown**. | [Opening lifecycle](application/opening-session-lifecycle.md) · [Battle Save/Continue](application/battle-save-and-continue.md) · [Host UI](godot/host-ui.md) |
| **Selected campaign (`Battle01`–`Battle31` / rain-state Pacalon)** | Accepted private continuous Map3–Battle01 milestone; admitted chapters through Battle02–07, Map14 departure, Battle08/New Granseal, Ribble/East Shrine, Dark Caves/Polca/Bedoe/first raft, Kraken/Hassan, Taros/Caravan, Elven Village/Harpy Pond/Elric, Fairy Cave/Devil's Tail, Creed Mansion/Desktop/Floor World/Willard/Restoration/Evil Spirit/Recruitment, Dwarven Mine, New Granseal return/Janet, Battle24, North Cliff/Rohde, North Cave/Battle25, Ketto, Battle26/Higins, first drought-state Pacalon/`Map71`, Battle27/Map74 Mithril, Battle28/Map47 with an ordinary east return, F530-clear Tristan services and Map35 caves with three chests, CURRENT transitions, Battle29/Map0, Battle30/Mitula/optional Taya, real F530 Map2/15/36 visits/conditional Skreech, and Battle31/temporary Frayja following with a controllable return and fixed castle retreat. | Map2 and Tristan retain their southern limits in this pair. The selected optional untimed [Battle44 trial](application/fairy-woods.md) retains its separate timing/record boundary. Raw Map44 zone displacement, F530/later Map14 setups, high-level upgraded Battle14/17/21 repeats, and natural whole-route timing remain **Unsupported**/**Unknown**. | [Campaign feature trace](#campaign-feature-trace) · [Pre-voyage campaign](application/pre-voyage-campaign.md) · [Remaining risk baseline](application/remaining-campaign-risk-baseline.md) |
| **Later private campaign (Battle32–37)** | Map78 and Jaro, Frayja's formal join and restored Moun, the Sky Orb voyage and crash, Dojo/Sheela, Roft/Zynk, the Prism Flowers and the Battle37 field return have accepted implementations. | Evidence spans separate controlled starts. Natural Battle37 victory, native presentation of Lemon's scene and save continuation from the return remain **Unknown**. Formal selection ends at Battle31. | [Chapter trace](#campaign-feature-trace) · [Cross-chapter flags](content/campaign-flags-late-campaign.md) |
| **Exploration, Search, Guidance & Clock** | Continuous walking/Talk, 1080p/96px shared world, same-map walking-party arrival, modern exploration clock (advances without holding `V`), Field Search & atomic item/flag custody, default-on Modern guidance (pre-voyage objective text + unclaimed field pickup glints). | Original standing/offscreen cadence, text-idle policy, and universal follower convergence remain **Unknown**. Revision-based Quit may warn after animation-only time. | [Session & programs](application/session-and-programs.md) · [Campaign Field Search](application/campaign-field-search.md) · [Objective guidance](godot/objective-guidance.md) |
| **Party, Shops, Church & Caravan** | Party Status & Prepare (Equip, Give/exchange, Use, Magic, Drop; fallen inventory access; original Field HEAL/HP-item NoEffect); Shops (Buy/Sell/Repair/Deals); Church (Raise, Cure, ordinary & special Promote with Wing/Pride/Tank/Ball/Book, Record); Caravan (overworld dry-riverbed driving, Join/Purge 12-member cap, 64-slot Depot, admitted Item actions). | Wider Caravan appraisal and Mithril smithing remain **Unsupported**. Natural pickup of several promotion items (e.g. Warrior Pride, Silver Tank) remains **Unknown**. | [Caravan services](application/caravan-services-design.md) · [Church promotion](application/church-promotion-design.md) · [Field & Shop UI](godot/field-and-shop.md) · [Profiles & shops](content/profiles-and-trust.md#ordinary-campaign-shops) |
| **Equipment, Rings, Curses & Growth Items** | `#2268` whole-game audit & Slices A–E closure across all 94 source equipment rows (85 weapons, 9 rings), signed stat ops/clamps, curses/Cure/Repair, live prowess & Gisarme cutoff, turn recovery (Holy/Mystery Staff, Life Ring), all 25 Use rows, 30 members / 59 legal member/class pairs / 26 scenes, Chirrup Sandals audio override, and permanent stat/Brave Apple growth items. | Late holders verified via controlled custody (not natural acquisition). Original CUTOFF animation and ordinary individual Use of Water/Milk/Chicken remain **Unknown**. | [Equipment audit](#whole-game-equipment-audit-and-implementation-boundary) · [Equipment design](domain/equipment-use-repair-design.md) · [Permanent growth](domain/permanent-growth-items-design.md) |
| **Battle Rules, Spells & Special Mechanics** | Common format-v7/v8 authored & private battles, replaceable C# rule seams (action/AI/progression/story policy), physical/ranged/Flying/Hovering, vertical Main menu & 3-level Back, Battle Equip/Give/Discard/Search, HEAL 1–4, AURA 1–4, DETOX 1–4, BLAZE/FREEZE/BOLT/BLAST 1–4, KATON/RAIJIN, SLEEP, MUDDLE 1–2, DISPEL, DESOUL 1–2, SLOW/BOOST 1–2, 4 summon families (DAO/APOLLO/NEPTUN/ATLAS), EGRESS/Angel Wing, Battle15 chest, private Battle18 Taros (entry, Achilles Sword immunity/eligible damage, zero-MP Taros Sword BOLT 2, first victory, Caravan, cold Continue), leader cleanup and drops. An authored Burst Rock encounter exercises autonomous and reactive explosions, ordered damage and final settlement through GameSession. Its full/compact adapter paths compile. Private callers include Battle32 region conversion/retained enemy143, Battle35 conditional Mud Men, Battle36 directional Prism laser and the untimed Battle44 hidden trial. | Battle38 encounter and native Burst Rock playback remain open. Rare Taros Sword drop was not observed on the Battle18 route. Battle35 completed-entry hidden upgrade sampling remains open. Mode-1 hidden spawning, Battle44 timer/records, non-Normal AI, wider enemy spell/item AI and arbitrary mid-action suspension remain outside these checks. Natural higher-rank training and original timing remain **Unknown**. | [Gameplay rules](domain/gameplay-rules.md) · [Taros Shrine](application/taros-caravan.md#observed-in-the-running-remake) · [Special mechanics](domain/special-mechanics-design.md) · [Private encounter evidence](#campaign-feature-trace) · [Battle interaction](godot/battle-interaction-baseline.md) |
| **Battle Presentation, Audio & Localization** | Battle01–26 fixed backdrops (`#2091`), physical/weapon-layer (`#1620`)/HEAL/Herb/death-batch scenes, prepared spell playback across all 26 scenes (Flame incl. `#2409` multi-recipient area lifetime / Freeze / Lightning / Wind / DEBUFF / BUFF / DESOUL / ABSORB / Summons / AQUA / Kiwi), 3-bus Settings → Audio (`#2361`), Battle Speed & optional hit/coin suppression (`#1650`), EN/`zh-CN` UI & pre-voyage/eastern display catalogs with bundled CJK font. | Shining Ball & Blizzard effects remain `NONE`; unmigrated dialogue falls back to English; human typography, Unicode naming, retail spell timing/palette, and hardware/human A/V approval remain open/**Unknown**. | [Spell presentation](godot/spell-presentation.md#coverage-by-family-and-rank) · [Battle scenes](godot/battle-scenes.md) · [Audio](godot/audio.md) · [Localization](application/localization-design.md) |
| **Controls, UI, Debug & Local Windows Export** | 17 remappable keyboard/gamepad actions (`Escape`/`Start` Menu, Cancel-only `X`/East), dynamic device hints, fixed 36/29 body and hint sizes, Hold speed (`1.5×`–`3×`), Run in background, Godot focus/GUI Settings, wire v2 loopback Debug port (`debug_dev.py`), and repeatable local Windows Release export (`remake_windows_package`). | Closed `#1716` native exit boundary (**Unknown**), untouched second-machine execution, non-Windows OS/controller drivers, and public distribution rights remain outside acceptance. | [Input remapping](godot/input-remapping.md) · [Debug port](verification/debug-port.md) · [Windows candidate](windows-local-candidate.md) |

---

## Current Engineering Frontier

The common state/content-driven `GameSession` is the sole runtime (the legacy reference runtime
and its `public-synthetic`/`private-local` profiles were retired at M5; last state at
[`8a581a82`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/8a581a82e297ea2947cc9837e661752163d2806d/remake/docs/capability-status.md#legacy-reference-matrix)).
On accepted `main`:

- **Campaign integration.** The selected package reaches the [Battle31 return](application/battle31-pacalon-return.md#formal-selected-pair).
  Private Battle37 sessions reach the first command from Map53 and, from a separate controlled
  start, restore walking on Map77 after Lemon leaves. The onward route to Map66 and Battle38
  admission remain unverified in managed play. [Battle37 outcome](application/battle37-red-baron.md#lemons-departure-and-return-to-map77)
- **Historical frontier agreements (`#1045`, `#1047`, `#1049`, `#1051`):** Preserved in
  [Historical Acceptance Records](evidence/capability-acceptance-records.md#battlefield-map-rendering-agreement).

## Whole-game equipment audit and implementation boundary

The [`#2268` agreement](domain/equipment-use-repair-design.md#whole-game-equipment-agreement-2268)
and [complete equipment reconciliation](content/campaign-items.md#whole-game-equipment-reconciliation)
cover all 94 source equipment definitions (85 weapons, 9 rings), all 25 nonempty Use rows, 30
source members, 59 legal member/class pairs, and 26 battle scenes (`#2270`–`#2274` independently accepted;
[resource closure](content/asset-inventory.md#equipment-closure-pilot-2274)). Late holders use
controlled custody rather than natural recruitment/acquisition; future maps, smithing, original
CUTOFF animation, broader spell-presentation gaps ([family table](godot/spell-presentation.md#coverage-by-family-and-rank)),
and closed `#1716` shutdown warnings remain separate boundaries. Per-slice witness details for
Slices A–E live in [Historical Acceptance Records](evidence/capability-acceptance-records.md#whole-game-equipment-slices-ae-acceptance).

## Campaign feature trace

Use the four lifecycle indexes for exact lookup by ID before reading chapter walkthroughs:

- **Flags:** [campaign flags](content/campaign-flags.md) — writer, consumer, lifetime, acceptance
- **Items:** [campaign items](content/campaign-items.md) — pickup, custody/depot, effects, saves
- **Places:** [campaign locations](content/campaign-locations.md) — setup, population, services, exits
- **Characters:** [campaign characters](content/campaign-characters.md) — recruitment, following, deployment

Cross-cutting runtime owners: [battle scene handoff](application/pre-voyage-campaign.md#scene-handoff-across-battle),
[staged battle return projection](godot/presentation.md#staged-battle-return),
[field story waits](application/session-and-programs.md#confirm-during-field-story-waits),
[battle decision/return matrix](godot/battle-interaction-baseline.md#one-player-decision-from-entry-through-return),
[opening flow matrix](evidence/opening-ui-gaps.md#entry-and-exploration-matrix), and
[spell family inventory](godot/spell-presentation.md#coverage-by-family-and-rank).

| Player action / campaign segment | Owning mechanism & chapter docs | Confirmed coverage vs. remaining limits |
| --- | --- | --- |
| **Pre-title opening, audio mute & Settings** | [Four-scene opening](content/presentation-assets.md#four-scene-startup-package-2252) · [HD opening banks](content/hd-rollout.md#opening-terrain-and-palette-banks-2324) · [Audio volume](godot/audio.md#volume-preferences) | 4-scene opening with Accelerate/Skip, 3-bus WASAPI volume separation (Music 0% recording), EN/`zh-CN` & Original/HD fallback. Human A/V approval pending. |
| **Grans opening, Galam, Granseal & Map14 departure** | [Pre-voyage campaign](application/pre-voyage-campaign.md) · [Optional locations](application/pre-voyage-optional-locations.md) · [Opening lifecycle](application/opening-session-lifecycle.md) | Battle01–07, optional Galam/Granseal/tower/southern-shrine rooms, quake Map4 (`#2167`), and Map14 departure covered by controlled/bilingual runs and settled v6 Save/Continue. Raw Map44 displacement & natural timing remain open. |
| <a id="merchant-entry"></a><a id="shop-transactions"></a>**Merchants, shops & transactions** | [Entry greetings](application/opening-session-lifecycle.md#church-and-shop-entry-greetings) · [Campaign shops](content/profiles-and-trust.md#ordinary-campaign-shops) · [Battle scenes equipment](godot/battle-scenes.md#equipped-weapons-from-the-campaign-shops) | Granseal F609, Galam F663, Ribble F708, New Granseal F802, Ketto, and Pacalon counters exercised (Buy/Sell/Repair/Deals/full-pack retry); Polca/Bedoe retain static bindings. |
| <a id="party-details-capacity"></a><a id="selected-item-descriptions"></a>**Party 4-slot capacity, Prepare & item descriptions** | [Member architecture](godot/ui-architecture.md#member-page-from-either-caller) · [Field & Shop UI](godot/field-and-shop.md#reproduce-four-slot-capacity-and-accounting) · [Item descriptions](godot/ui-design-language.md#selected-item-descriptions) | Shared EN/`zh-CN` 1600×900 & 1920×1080 Party/battle Member pages, Prepare Equip/Give/Use/Magic/Drop, and fixed 30px item reader verified. |
| <a id="field-investigation"></a><a id="field-pickups"></a><a id="field-pickup-glints"></a>**Field Search, pickups & unclaimed pickup glints** | [Campaign Field Search](application/campaign-field-search.md#map-and-setup-inventory) · [Objective guidance](godot/objective-guidance.md#field-pickup-glints) · [Window handoff](application/session-and-programs.md#field-windows-hidden-at-input) | Atomic item/receipt custody, full-pack retry, repeat-empty feedback, and default-on 5×5 Modern guidance pickup glints (steady under Reduced flash) exercised across Grans & Parmecia towns. Natural pre-raft East Shrine access remains **Unknown**. |
| **Battle08 -> New Granseal -> Ribble -> Polca/Bedoe -> First Raft** | [Battle08/founding](application/battle08-new-granseal.md) · [New Granseal/East Shrine](application/new-granseal-east-shrine.md) · [Dark Caves/Bedoe](application/dark-caves-bedoe.md) · [Battle13/first raft](application/polca-first-raft.md) | A controlled ordinary Battle08 victory reached Map7 and accepted the first walking step. Downstream checkpoint runs reached the Bedoe hatchling, Battle13, and the first raft water step. |
| **Kraken -> Hassan -> Desert/East Shrine -> Taros -> Caravan** | [Kraken/Hassan](application/kraken-hassan.md) · [Desert Battle14](application/desert-battle.md) · [East Shrine Panel](application/east-shrine-panel.md) · [Ribble Sword/Rohde](application/ribble-sword-rohde.md) · [Hassan–Taros road](application/hassan-taros-road.md) · [Taros/Caravan](application/taros-caravan.md) · [Rick](application/hassan-rick-recruitment.md) · [Caravan travel](application/caravan-travel.md) | Bilingual saves through Battle14–18, Battle15 optional chest, Panel/Achilles Sword/Rohde, Rick recruitment, and overworld Caravan riverbed driving. High-level Battle14/17 replacement bands remain unsupported/open. |
| **Elven Village -> Harpy Pond -> Fairy Cave -> Devil's Tail** | [Battle19/Village](application/battle19-village.md) · [Harpy Pond](application/harpy-pond-approach.md) · [Battle20/Elric](application/battle20-elric.md) · [Fairy Cave](application/fairy-cave.md) · [Battle21](application/battle21-devils-tail.md) | Bilingual histories through Battle19–21, Elric rescue, Fairy Cave rock/chests, and post-Creed Elven Village return. Upgraded Battle21 repeats remain open. |
| **Untimed Fairy Woods / Battle44** | [Trial flow and private candidate](application/fairy-woods.md) | Ordinary Map23 invitation, hidden spawning, battle, return and save through existing mechanisms; controlled fixtures, separate from natural campaign history. Timers and best records remain deferred to #2471. |
| **Creed Mansion -> Desktop -> Floor World -> Willard -> Restoration & Recruitment** | [Creed entry](application/creed-mansion-entry.md) · [Desktop](application/desktop-arrival.md) · [Battle22](application/desktop-battle22.md) · [Cotton Balloon/Floor World](application/cotton-balloon-floor-world.md) · [Willard/Battle23](application/willard-burrow-battle23.md) · [Restoration](application/creed-restoration.md) · [Evil Spirit](application/evil-spirit-consultation.md) · [Creed recruitment](application/creed-recruitment.md) · [Unchosen exit](application/creed-no-recruit-exit.md) | Bilingual cold-equal saves through shrinking, secondary-layer saves, Battle22–23, Caravan Join/Purge/Depot/Item, restoration, Evil Spirit consultation, and Creed companion recruitment/Fairy. |
| **Dwarven Mine -> New Granseal Return -> North Cliff -> Ketto -> Battle26 -> Pacalon** | [Dwarven Mine](application/dwarven-mine-cannon.md) · [New Granseal return/Janet](application/new-granseal-return.md) · [Battle24](application/battle24-north-parmecia.md) · [North Cliff/Rohde](application/north-cliff-rohde.md) · [North Cave/Battle25](application/battle25-north-cave.md) · [Ketto](application/ketto-town.md) · [Battle26/Higins](application/battle26-higins.md) · [Pacalon](application/pacalon-first-visit.md) | Bilingual saves through Cannon/Dynamite/Janet, Battle24–26, Rohde/Higins deployment, Ketto services, and first drought-state Pacalon town & castle exiting to `Map71`. |
| **Battle27 and Map74 west bridge approach** | [Battle27 / selected pair](application/battle27-tristan-approach.md#formal-selected-pair) | Controlled ordinary and fast entry, FLAME with Original fallback, ordinary leader victory, Mithril Search and current battle/field cold Continue. Retained through selected gameplay `battle31-v1`; the bridge continuation is covered separately below. Natural whole-campaign travel and human audiovisual fidelity are not established. |
| **Battle28 bridge and Tristan doorstep** | [Bridge / selected pair](application/battle28-bridge.md#formal-selected-pair) | Both bridge entrances, before/after scripts, first and repeat leader results, retained field Save/Continue and ordinary east exit to Map74(53,31), then (52,21). Retained through the selected Tristan successor and its Chinese catalog; town admission is covered separately below. Controlled native playback and published-input reader checks do not establish natural whole-route or hardware fidelity. |
| **Tristan first visit and caves** | [Town/caves selected pair](application/tristan-first-visit-and-caves.md#formal-selected-pair) | F530-clear town interactions, shops/church, ordinary walking recovery, cave CURRENT transitions and three chests, changed-visit v6 Continue and two bilingual cave-side shrine stops. Stock first-use/repair and paid battle Wing reuse existing owners. Cold native Search and returned control are observed; its receipt does not establish displacement. Map0/Battle29 and rain-state visits/Skreech are covered below; overworld Wing #2542 remains excluded. |
| **Battle29 and Mitula shrine exterior** | [Exterior / selected pair](application/battle29-mitula-exterior.md#formal-selected-pair) | Ordinary leader defeat from a controlled one-HP predecessor, 14 surviving enemies, formal Map0 return, product battle/field Save and cold Continue, door/north boundary and south return. Actual field/board projection observed at 1920×1080 and 3456×1944 with animation phases and rear wrap. Published-input readers and v6 recapture pass. Native population-source/cold camera equality, natural complete combat and hardware fidelity are not claimed; the retained start10 runtime-budget failure remains recorded. |
| **Mitula and rain-state returns** | [Battle30 and rain-return evidence](application/battle30-mitula-shrine.md) · [Current paired publication](application/battle31-pacalon-return.md#formal-selected-pair) | Shrine Battle30, optional Taya, real rain-state Map2/15/36, conditional Skreech, services and bounded product Save/Continue are retained in the Battle31 pair. Original cold-battle identity limits and observer failures remain. The Map36 Quit access violation #2577 remains Unknown, not repaired by content publication. |
| **Frayja following and Battle31** | [Battle31 implementation](application/battle31-pacalon-return.md#b-implementation-and-verification) · [Published-input readback](application/battle31-pacalon-return.md#formal-selected-pair) | Active castle offer, temporary following without recruitment, ordinary exit/full before/15 enemies, FREEZE3, legal results and fixed castle retreat. Original native battle/field product saves restore against canonical inputs with exact recapture and next Stay/South actions. The failed third native observer attempt remains recorded. This pair ends before Map78/Battle32. |
| **Map78 and Jaro / Battle32** | [Conversion and retained143](application/battle32-jaro-moun-approach.md#retained143-implementation-authority) · [Controlled native chains](application/battle32-jaro-moun-approach.md#preserved-results-and-native-closure) | Region-triggered side change, allied AI action, product battle and field saves, independent cold Continue, victory/full after, control on Map74 and reversible Moun doorstep. Earlier failed runs and ObjectDB exit warnings remain recorded. |
| **Moun / Battle33, Gyan and following Zynk** | [Battle33 victory](application/battle33-moun-restoration.md#review-correction-and-legal-victory-observation) · [Native join-name limits](application/battle33-moun-restoration.md#frayja-join-name-catalog-dependency) · [Restored town](application/battle33-moun-restoration.md#second-entrance-and-restored-town-managed-consumers) | Managed Frayja join/forced participation, legal victory, codec-restored field control, restored population, painter, Arm, shops and underground followers. The managed session reached player control after the unskipped opening. The native run displayed both translated names in the text 446 window and reached battle control. The trigger for its recorded `EntrySkip` remains **Unknown**. Native town play remains **Unknown**. |
| **Nazca / Battle34, Sky Orb and Dojo** | [Independent native battlefield](application/battle34-nazca-voyage.md#c2-independent-battlefield-presentation) · [Orb award](application/battle34-nazca-voyage.md#battle34-victory-sky-orb-and-map55-return) · [Post-crash return](application/battle34-nazca-voyage.md#post-crash-ship-and-nazca-overworld-return) · [Dojo](application/battle34-nazca-voyage.md#dojo-refuge-and-sheela-recruitment) | Managed approach, debug-triggered victory/Orb award, boarding, cockpit use, five shootdown scenes, alternate ship and walking on Map75. Separate Dojo visits exercised Sheela, church Record, codec restore and paid EGRESS. Native observations cover individual mechanisms and the standalone battlefield. Natural voyage and whole-chapter native play remain **Unknown**. |
| **Roft / Battle35 and Zynk** | [Battle35 encounter](application/battle35-roft-return.md#standalone-battle35) · [Return and payment](application/battle35-roft-return.md#battle35-victory-and-paid-egress) · [Town](application/battle35-roft-return.md#roft-on-foot) | Managed Map76 admission, four Mud Men appearing with one occupied start, debug-triggered victory and paid EGRESS. Independent Roft entry, both Zynk join routes and successful Record were exercised. Native town play, Roft cold Continue and natural battle victory remain **Unknown**. |
| **Prism Flowers / Battle36** | [Laser](application/battle36-prism-galam.md#standalone-encounter) · [Western road](application/battle36-prism-galam.md#western-road-and-opening) · [Geshp and field return](application/battle36-prism-galam.md#battle36-victory-and-paid-retreat) | Controlled managed starts cover both entrances and first menu, a directional laser hitting Bowie and a Dragonewt, debug-triggered victory/Map53 walking and paid EGRESS to Roft. Native projection and natural victory remain **Unknown**. |
| **Map53 to the Red Baron / Battle37** | [World admission and opening](application/battle37-red-baron.md#from-the-prism-flowers-field-to-the-red-baron) · [Standalone encounter](application/battle37-red-baron.md#standalone-battle-admission) · [Lemon and field return](application/battle37-red-baron.md#lemons-departure-and-return-to-map77) | Managed entry reaches the first menu. Standalone turns exercise enemy attacks. In a separate controlled case, one `DebugWinBattle` after Move/Stay starts normal victory processing. Lemon leaves at (35,64), then the party can walk on Map77 with its roster and items intact. Repeat victory skips the scene with F537 held. Paid EGRESS restores walking at the Roft church. Natural victory, native presentation and save continuation remain **Unknown**. |
| **Church Promotions & High-Rank/Hostile/Summon Spells** | [Church promotions](application/church-promotion-design.md) · [Ordinary classes](application/ordinary-promotion-classes.md) · [DETOX 2–4](domain/detox-ranks-design.md) · [Hostile spells](domain/hostile-spells-design.md) · [Offensive items](domain/offensive-items-design.md) · [Spell presentation](godot/spell-presentation.md#coverage-by-family-and-rank) | Ordinary & special promotions (HERO/PLDN/PGNT/GLDT/BRN/SNIP/BRGN/BWNT/WIZ/SORC/VICR/MMNK/BDBT/WFBR/PHNX/NINJ/MNST), DETOX 2–4, SLEEP 1, MUDDLE 1–2, DESOUL 1–2, SLOW/BOOST 1–2, 4 summon families, and attack consumables verified via Battle25/26 & controlled runs. Natural late acquisition, Tyrin native SORC play, and retail/human presentation approval remain open. |

---

## Milestone and Deferred Surfaces

| Capability | Owner | Status | Retained boundary |
| --- | --- | --- | --- |
| Continuous Map 3-through-Battle 01 milestone | Research, design contracts, and common Application/Domain/Godot | **Accepted current private milestone** | Keyboard A / modern-clock / 7C/8D/10A boundary independently accepted at [readiness owner](../../docs/design/synthesis/milestones/map3-battle01-readiness.md#accepted-current-milestone) ([review route](evidence/retained-comparisons.md#accepted-composition-review)). Historical A10/matrix reports remain Unavailable; `milestonePass=false` verdicts stay unchanged. |
| New Game, Save/Load, and Continue | [Opening lifecycle](application/opening-session-lifecycle.md) · [Battle Save](application/battle-save-and-continue.md) | **Implemented, bounded** | Title -> Witch New Game/Continue, v6 field saves, reusable battle saves, in-game System Menu -> Load, `.bak` rotation, and corrupt recovery. Arbitrary mid-action/script suspension, autosave, and SRAM parity remain out of scope. |
| Hardware 8C reference parity | Future layered observation owners | **Unknown** | Exact reached frame, palette, audio, hardware chronology, capture conditions, and tolerances remain open. |
| Legacy `public-synthetic` and `private-local` profiles | None | **Retired at M5** | Removed with the reference runtime; common host renders authored and prepared private worlds directly. |
| Field item acquisition & area descriptions | [Campaign Field Search](application/campaign-field-search.md#map-and-setup-inventory) | **Implemented, bounded subset** | [Campaign feature trace](#campaign-feature-trace) distinguishes ordinary pickups, full-pack retry, withheld callbacks, and uncertain reach. |
| Special encounters, retreat & transport extensions | [Special mechanics](domain/special-mechanics-design.md) · [Taros Shrine](application/taros-caravan.md#observed-in-the-running-remake) · [Chapters and evidence](#campaign-feature-trace) | **Implemented for the named encounters** | Private Taros immunity/weapon, Caravan travel and untimed Battle44 are in the selected route or its optional branches. Candidate chapters exercise Jaro conversion, Mud Men and Prism Flowers. Broader vehicle services, timed trial records and unobserved repeat variants remain open. |

Future diagnostic facts should extend one bounded inspector or observation model rather than adding
new matrix rows unless they cross a trust, authority, versioned-port, or stable-observation boundary
([ADR 0017](../../docs/decisions/0017-heavy-boundaries-light-internals.md)).

---

## Historical Acceptance and Slice Agreements (Moved)

Per-slice implementation agreements and historical acceptance chronicles moved to
[`evidence/capability-acceptance-records.md`](evidence/capability-acceptance-records.md) during
`#2383` Phase A (pre-split verbatim archive pinned at
[`50e4c61e`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/50e4c61e0ceedff7502104b4fe8fab340a9c336c/remake/docs/capability-status.md)).
The table below preserves every existing inbound anchor:

| Preserved anchor | Moved acceptance record |
| --- | --- |
| <a id="modern-guidance"></a>`#modern-guidance` | [Modern guidance](evidence/capability-acceptance-records.md#modern-guidance) |
| <a id="ordinary-field-time-and-save-entry"></a>`#ordinary-field-time-and-save-entry` | [Ordinary field time and save entry](evidence/capability-acceptance-records.md#ordinary-field-time-and-save-entry) |
| <a id="battle-continuation-state"></a>`#battle-continuation-state` | [Battle continuation state](evidence/capability-acceptance-records.md#battle-continuation-state) |
| <a id="finite-galam-shop-and-purchased-supply-closure"></a>`#finite-galam-shop-and-purchased-supply-closure` | [Finite Galam shop and purchased-supply closure](evidence/capability-acceptance-records.md#finite-galam-shop-and-purchased-supply-closure) |
| <a id="early-enemy-blaze1-and-heal1"></a>`#early-enemy-blaze1-and-heal1` | [Early enemy BLAZE1 and HEAL1](evidence/capability-acceptance-records.md#early-enemy-blaze1-and-heal1) |
| <a id="player-blaze1-2-and-blast1"></a>`#player-blaze1-2-and-blast1` | [Player BLAZE1-2 and BLAST1](evidence/capability-acceptance-records.md#player-blaze1-2-and-blast1) |
| <a id="bounded-bilingual-localization"></a>`#bounded-bilingual-localization` | [Bounded bilingual localization](evidence/capability-acceptance-records.md#bounded-bilingual-localization) |
| <a id="ordinary-host-lifecycle-agreement"></a>`#ordinary-host-lifecycle-agreement` | [Ordinary host lifecycle agreement](evidence/capability-acceptance-records.md#ordinary-host-lifecycle-agreement) |
| <a id="authored-jaro-victory-agreement"></a>`#authored-jaro-victory-agreement` | [Authored Jaro victory agreement](evidence/capability-acceptance-records.md#authored-jaro-victory-agreement) |
| <a id="connected-battle-equipment-agreement"></a>`#connected-battle-equipment-agreement` | [Connected battle equipment agreement](evidence/capability-acceptance-records.md#connected-battle-equipment-agreement) |
| <a id="connected-battle-give-and-exchange"></a>`#connected-battle-give-and-exchange` | [Connected battle Give and exchange](evidence/capability-acceptance-records.md#connected-battle-give-and-exchange) |
| <a id="connected-battle-discard-and-deals"></a>`#connected-battle-discard-and-deals` | [Connected battle discard and Deals](evidence/capability-acceptance-records.md#connected-battle-discard-and-deals) |
| <a id="authored-jaro-conversion-agreement"></a>`#authored-jaro-conversion-agreement` | [Authored Jaro conversion agreement](evidence/capability-acceptance-records.md#authored-jaro-conversion-agreement) |
| <a id="hidden-enemy-lifecycle-agreement"></a>`#hidden-enemy-lifecycle-agreement` | [Hidden-enemy lifecycle agreement](evidence/capability-acceptance-records.md#hidden-enemy-lifecycle-agreement) |
| <a id="prism-laser-implementation-agreement"></a>`#prism-laser-implementation-agreement` | [Prism laser implementation agreement](evidence/capability-acceptance-records.md#prism-laser-implementation-agreement) |
| <a id="leader-cleanup-implementation-agreement"></a>`#leader-cleanup-implementation-agreement` | [Leader cleanup implementation agreement](evidence/capability-acceptance-records.md#leader-cleanup-implementation-agreement) |
| <a id="taros-physical-effectiveness-implementation-agreement"></a>`#taros-physical-effectiveness-implementation-agreement` | [Taros physical-effectiveness implementation agreement](evidence/capability-acceptance-records.md#taros-physical-effectiveness-implementation-agreement) |
| <a id="battle02-angel-wing-implementation-agreement"></a>`#battle02-angel-wing-implementation-agreement` | [Battle02 Angel Wing implementation agreement](evidence/capability-acceptance-records.md#battle02-angel-wing-implementation-agreement) |
| <a id="battle02-egress-implementation-agreement"></a>`#battle02-egress-implementation-agreement` | [Battle02 EGRESS implementation agreement](evidence/capability-acceptance-records.md#battle02-egress-implementation-agreement) |
| <a id="yeel-guide-through-battle03-implementation-agreement"></a>`#yeel-guide-through-battle03-implementation-agreement` | [Yeel guide through Battle03 implementation agreement](evidence/capability-acceptance-records.md#yeel-guide-through-battle03-implementation-agreement) |
| <a id="battle02-outcome-implementation-agreement"></a>`#battle02-outcome-implementation-agreement` | [Battle02 outcome implementation agreement](evidence/capability-acceptance-records.md#battle02-outcome-implementation-agreement) |
| <a id="battle01-return-through-battle02-implementation-agreement"></a>`#battle01-return-through-battle02-implementation-agreement` | [Battle01 return through Battle02 implementation agreement](evidence/capability-acceptance-records.md#battle01-return-through-battle02-implementation-agreement) |
| <a id="battle-search-capability"></a>`#battle-search-capability` | [Battle Search capability](evidence/capability-acceptance-records.md#battle-search-capability) |
