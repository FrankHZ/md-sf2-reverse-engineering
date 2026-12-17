# Story Content Coverage

Original story assessment (2026-10-23). **Confirmed:** accepted research owners describe a
conditional story spine from the Map3 opening through both continents, the return
to Grans, Zeon, the epilogue, credits and Battle0's reset caller. That spine has
explicit content gaps. The [Fairy Woods44 account](./chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md)
connects Map23/24 invitation, hidden/respawning formation, timer/record and returns.
The [Battle14 desert account](./chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md)
connects Map70 random requests, complete base formation, repeat upgrades, control, drops and returns.
The [Battle15 shrine account](./chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md)
connects exterior61, the complete scenes/formation/control boundary and conditional outcomes/exits.
The [Battle28 bridge account](./chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md)
covers its conditional entry, complete scenes/formation/control boundary and outcomes/returns.
It is not a complete campaign
walkthrough, an all-content denominator or proof of naturally continuous play.
**Inferred:** the chapter groupings below are a useful reading order over those
connections. **Unknown:** complete original natural chronology, all optional
branches, actual service completion/timing, hardware behavior and durable saves.

## Scope and reading rules

This owner maintains the current story-content coverage relationship for
[Epic1053](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1053),
including the bounded [remaining-gap assessment](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1212).
**Standard** rigor fits a cross-owner documentation assessment: chapters need
traceable entry/exit boundaries, conditional connections and explicit omissions.
The outcome supports selecting the next coherent research slice and prevents
static research progress from being mistaken for design or engine completion.

The denominator is the named chapter connections, the Battle0–43 omission check,
and selected optional branches below. It is **not** every NPC, text, chest,
service visit, map-state combination, combat action or return itinerary. The
[global coverage ledger](./source-coverage.md) continues to own registered
source/fixture denominators. A later unregistered prose owner does not add a
fixture, an indexed finding or a runtime observation to that ledger.

Use these distinctions throughout:

- **Confirmed static** means the linked accepted owner supports the stated
  source condition, operation or interface. The chapter summaries inherit that
  limited evidence, not every possible interpretation of the scene.
- A posted warp/reload, an admitted destination, completed initialization and
  usable control are different endpoints. Ordinary entry, retained CURRENT
  reload, scrolling and in-script scene loads can have different populations and
  caller lifetimes. A connection in the tables does not prove a walk through it.
- Joined force membership, active party, AI control, temporary following and
  rebuilt entity identity are separate. Spoken rewards are not inventory writes;
  scene actors are not the subsequent combat roster. The linked owners retain
  interruptions, supplied-state branches, repeat gates and service failures.
- Battle numbers are identifiers. They do not prove order, mandatory visits,
  unavoidable losses, geometric eligibility or accepted content coverage.
  Opening/roster/first-control/outcome research does not establish every AI action,
  boss move, legal strategy or a played battle.

All original-source paths here are relative to `disasm/` at
[SF2DISASM master c834c652b6862bc5679fd7f69a38a7093206efc6](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm).
The root [baseline](../../README.md#pinned-original-baseline) identifies the USA
ROM. This assessment reuses accepted owners and bounded read-only source/code
inspection; it makes no fresh ROM equivalence, extraction or runtime claim.
No dialogue transcript, source asset or private payload is reproduced here.

## Four different frontiers

| Surface | Current accepted boundary | What it does not establish |
| --- | --- | --- |
| Original static story content | Chapter owners below reach ending/credits/Battle0 reset, with named gaps and conditional links. Global map/script/battle tables provide structural coverage separately. | Natural continuity, all optional content, all combat mechanics or whole-game semantic completion. |
| Original runtime observations | The [accepted original frontier](../design/synthesis/milestones/map3-battle01-readiness.md#accepted-original-frontier) records controlled R1 through the savestate-linked messenger/castle/tower route, natural Battle01 admission, selected player/AI actions, natural victory, after-program return and stable Map57 field readiness. [PR504's native result](./chapters/grans-opening/map3-messenger-acceptance.md#native-victory-and-stable-field-readiness) and [PR526's ordinary-input result](./chapters/grans-opening/map3-messenger-acceptance.md#native-post-victory-ordinary-input-result-issue-515) establish these bounded observations and the subsequent one-step Down effect. | Natural visible New/load, uninterrupted wall-time execution, all action branches, later chapters/ending, complete presentation or hardware parity. Savestate-linked original observations remain distinct from remake acceptance. |
| Design synthesis | The [story framework](../design/synthesis/themes/story-progression.md) and bilingual chapter overviews reach the epilogue and Battle00. Detailed guides through [Battle27 activation and first dispatch](../design/synthesis/chapters/northern-travel-mitula/battle27-activation-and-first-turn-dispatch.md) have a narrower scope. | The [roadmap](../design/documentation-roadmap.md#current-baseline-and-near-term-synthesis) distinguishes those overviews from detailed guides. Follow later chapters to English research for individual source conditions. |
| Remake production | The [Map3–Battle01 milestone](../design/synthesis/milestones/map3-battle01-readiness.md#accepted-current-milestone) has its own acceptance. The [private selection](../../remake/docs/application/campaign-ending-publication.md) includes the Witch farewell and Battle00 terminal. The [campaign trace](../../remake/docs/capability-status.md#campaign-feature-trace) identifies the start and evidence for each segment. | [Natural continuity, late save carryover and restart](../../remake/docs/application/remaining-campaign-risk-baseline.md#risks-in-blocking-order), coverage of a particular Windows export or evidence of original behavior. |

The [acquisition owner](./chapters/grans-opening/map3-messenger-acceptance.md#native-victory-and-stable-field-readiness)
and [research audit](./chapters/grans-opening/map3-battle01-audit.md) retain the selected winning lineage
and its failures; the accepted frontier distinguishes PR504's stable return from
PR526's later single Down read, movement acceptance and settled displacement.
These observations start at controlled R1 and validate compatible saved parents;
they are not a natural New/load flow or uninterrupted execution. Earlier
[opening](./chapters/grans-opening/map3-battle01-natural-route.md) and [seeded R2d bridge](./chapters/grans-opening/map3-battle01-admission.md)
keep their own narrower projections. R2d's seeded actor1 and the [frozen replay
failures](./methods/original-reference-replay-capability.md#current-lineage-hard-stop)
do not downgrade the later accepted natural admission/winning observations.

For the selected remake inputs and their consumers see [cross-chapter consumption gaps](#cross-chapter-consumption-gaps).
The chapter accounts below describe the original. Read their importer and engine
audits against the revisions they inspected, including any failed or partial conversions.

## Grans: opening, captivity and the first tower

**Confirmed static:** the Map3/castle/tower owners connect the opening to
Battle01 and its return. Subsequent owners connect conditional outcomes through
Yeel, Hawel's house, Galam and occupied Granseal. Caller state, setup flags,
followers, recruitment and battle admission remain separate.

| Segment and locations | Organized content / handoff owner | Connection or gap to retain |
| --- | --- | --- |
| Map3; castle19/20/21, passage40, tower57; Battle01 | [Optional interactions](./chapters/grans-opening/map3-optional-interactions.md), [castle unlock](./chapters/grans-opening/map3-castle-battle-unlock.md), [admission](./chapters/grans-opening/map3-battle01-admission.md), [turn/action chain](./chapters/grans-opening/map3-battle01-turn-control.md) through [victory return](./chapters/grans-opening/map3-battle01-victory-return.md). | Optional records are not required observed actions. Action-effect/completion/finalization owners remain reachable from the turn owner; the static spine is not original executed victory. |
| Battle01 return; exorcism/commission, Jaha; Battle02/Map66 | [Return through Battle02](./chapters/grans-opening/battle01-to-battle02-content-route.md), [Battle02 initialization/first dispatch](./chapters/grans-opening/battle02-initialization-and-first-control.md). | Conditional unlock and separate admission; complete selected static initialization/control account, not a naturally walked continuation or all-action audit. |
| Battle02 return; Yeel5/Kazin; Battle03/Map66 | [Return through Battle03](./chapters/grans-opening/battle02-to-battle03-content-route.md), [Battle03 initialization/first dispatch](./chapters/grans-opening/battle03-initialization-and-first-control.md). | Yeel guidance does not write the unlock and is not a proved prerequisite. Following is not Kazin recruitment. The selected static account separates region0/15 activation, masked bat item and completed-repeat upgrades; it is not a natural arrival or all-action observation. |
| Battle03 return; Hawel house43; Battle04 | [Hawel-house route](./chapters/grans-opening/battle03-to-battle04-content-route.md), [Battle04 opening/initialization/first dispatch](./chapters/grans-opening/battle04-initialization-and-first-control.md). | House scene recruits Kazin/writes404; Battle03's empty after-script does neither. House admission does not require proved Battle03 completion. Battle04 separates scene actors, five templates and actual party; fresh placement triggers no region. Capture dialogue does not prove forced defeat. |
| Battle04 outcomes; Galam17/16; Battle05 | [Captivity/guard admission](./chapters/grans-opening/battle04-to-battle05-content-route.md), [Battle05 initialization/first dispatch](./chapters/grans-opening/battle05-initialization-and-first-control.md). | Victory and special defeat have different consumers; escape differs. Battle05 separates six templates from actual membership, empty hooks from the field arrest, region0 standby from five15/15 enemies, and SENTRY commands from stored follow orders. No unavoidable defeat or Slade participation claim. |
| Battle05 outcomes; Galam exits18/66; Battle06 | [Jewel/Slade/escape](./chapters/grans-opening/battle05-to-battle06-content-route.md), [Battle06 opening/initialization/first dispatch](./chapters/grans-opening/battle06-opening-and-first-control.md). | Joining, current following and returned requests differ. Battle06 joins6/9/1/0 to the failed package scene, HEALER3/live-follow129, NONE versus special-order standby and conditional control. Before supplies407; no natural arrival or all-action claim. |
| Battle06 return; Granseal3/19, tower58; Battle07 | [Occupied town, optional Kiwi, royal following](./chapters/grans-opening/battle06-to-battle07-content-route.md), [complete Battle07 opening/initialization/first dispatch](./chapters/grans-opening/battle07-opening-and-first-control.md), then [Battle07 aftermath](./chapters/grans-opening/battle07-outcomes-and-aftermath-handoff.md). | Earlier before-program supplies407; victory supplies506. Seven templates do not require Kiwi. Before actors, ten enemies and five completion-gated neutrals are separate populations. After07 posts a return before later follower/flag work. |

Battles02–13 now have their own complete selected static initialization, activation and
first-dispatch accounts. Their natural-state and all-action limits
remain separate from that selected static completeness.

## Leaving Grans and establishing New Granseal

[Post-tower requests](./chapters/grans-opening/post-tower-return-through-earthquake-entry.md) connect
selected tower/castle exits to earthquake substitution of Map3 with4.
[Evacuation/docks44](./chapters/grans-opening/earthquake-town-through-docks-departure.md) separates the
boarding choice, actor reconstruction, in-script map load and Map73 request.
[Voyage/landing](./chapters/grans-opening/voyage-through-damaged-ship-control.md) follows it through the
damaged-ship Map14 context; in-script loads bypass ordinary Map14 init.
**Unknown:** walking, completed services and actual pending state, including the
docks owner's separately documented zone-table anomaly.

[Plank choices/rescue admission](./chapters/eastern-parmecia/damaged-ship-plank-through-battle08.md) lead
conditionally to Battle08/Map72. Its [initialization/upgrades/first dispatch](./chapters/eastern-parmecia/battle08-initialization-and-first-control.md)
connects13/11/4/1 to actual party/capacity, F508 type selection, sloping regions
and conditional control. Thirteen templates do not recruit thirteen allies or
require Kiwi; the prone worker is a separate completion-gated HP0 neutral. No
fresh region trigger or fixed first actor is implied.
[Outcomes/construction](./chapters/eastern-parmecia/battle08-outcomes-through-new-granseal-handoff.md)
lead through Map73 to the separate [year-later castle7 init](./chapters/eastern-parmecia/new-granseal-castle-year-later-control.md).
[Town6 introductions](./chapters/eastern-parmecia/new-granseal-town-through-peter-introduction.md) and
[Peter's castle audience](./chapters/eastern-parmecia/peter-castle-audience-through-town-return.md) cover
independent scene gates, force/AI/follower effects and town return. The spoken
gold gift is not a confirmed increase. No chapter label makes the year
transition, map handoff or first control read an observed runtime.

## Eastern Parmecia: Ribble, Polca and Bedoe

| Segment and encounters | Organized boundary | Conditional or optional relation |
| --- | --- | --- |
| New Granseal→Map73/72/69; Battle09 | [Departure/admission](./chapters/eastern-parmecia/new-granseal-departure-through-battle09.md), [initialization/upgrades/first dispatch](./chapters/eastern-parmecia/battle09-initialization-and-first-control.md), [outcomes/Ribble8 welcome](./chapters/eastern-parmecia/battle09-outcomes-through-ribble-welcome.md). | Scroll does not scan combat or rerun init. Twelve templates and F67 follower do not establish Peter's active/AI state or a fixed party. Both fresh regions miss; F509 upgrades retain the airborne defect. Victory does not itself enter Ribble. |
| Ribble→Map70; Battle10 | [Optional May/admission](./chapters/eastern-parmecia/ribble-may-through-battle10-admission.md), [initialization/first dispatch/Power Ring](./chapters/eastern-parmecia/battle10-initialization-and-first-control.md), [outcomes/East Shrine62](./chapters/eastern-parmecia/battle10-outcomes-through-east-shrine-visit.md). | May's invitation is linear, not Yes/No; F8/F40/HP/AI/following remain separate. Three fresh regions miss; F510 upgrades retain the airborne defect. Ring129 is masked unequipped at successful AddItem; conditional action drop uses actual item19/bit4 and RARE deals. Optional shrine/following is not a proved Battle11 prerequisite. The separate Battle14 random encounter is organized below. |
| Shrine return/Map69/72→cave48; Battle11 | [Cave admission](./chapters/eastern-parmecia/east-shrine-return-through-battle11-admission.md), [initialization/regions/first control](./chapters/eastern-parmecia/battle11-initialization-and-first-control.md), [outcomes/Polca13](./chapters/eastern-parmecia/battle11-outcomes-through-polca-arrival.md). | Complete12/10/4/1 is separate from scene population/Peter membership. No11 repeat substitution or special drop; four fresh regions miss, three15/15 enemies bypass standby. Fixed point0, live128 and ally0 differ; set6 lacks MOVE_ORDER and set7 NONE falls through. Darkness/presentation and crossing remain Unknown; separate Polca entry builds Oddler's scene. |
| Polca→Volcano52; Battle12 | [Optional turtle/east departure](./chapters/eastern-parmecia/polca-fairy-through-battle12-admission.md), [initialization/dual regions/first control](./chapters/eastern-parmecia/battle12-initialization-and-first-control.md), [outcomes/Bedoe10](./chapters/eastern-parmecia/battle12-outcomes-through-bedoe-entry.md). | Neither turtle nor first Oddler scene is required by the exit. Complete12/12/4/1 separates actual party from scene/templates. No repeat substitution/drop; four fresh regions miss, dual-region primary-first/sticky activation differs from NONE standby movement. Fixed point0/live128 and sets0/2/6/7/14 reach conditional control; HEALER3 is not HEAL3. |
| Bedoe10→Volcanon11→Bedoe | [King address/audience](./chapters/eastern-parmecia/bedoe-king-address-through-first-audience.md), [Volcanon/Peter](./chapters/eastern-parmecia/bedoe-to-volcanon-audience.md), [king choice/Luke](./chapters/eastern-parmecia/volcanon-return-through-bedoe-king-choice.md), [hatchling/rescue](./chapters/eastern-parmecia/bedoe-hatchling-flight-and-rescue.md). | Address/audience gates are independent; invitation is not shrine admission. Demonstration is not rescue admission; rescue is not Skreech recruitment. |
| Bedoe return→Polca; Battle13 | [Confrontation/Gerhalt](./chapters/eastern-parmecia/bedoe-return-through-battle13-admission.md), [initialization/party/neutral/first control](./chapters/eastern-parmecia/battle13-initialization-and-first-control.md), [outcomes/raft grant](./chapters/eastern-parmecia/battle13-outcomes-through-polca-raft-grant.md), [Oddler choices](./chapters/eastern-parmecia/polca-oddler-choice-and-following.md), [Luke recruitment](./chapters/eastern-parmecia/polca-departure-through-luke-recruitment.md). | Complete12/16/3/1 separates actual Gerhalt participation, prior Peter AI-bit clear and F513-gated HP0 neutral159. Same-region2/2 is134/136 following live135; fresh regions miss. Outcome installs Luke following, not joining; later init joins him. Mayor, Oddler requests and departure have independent gates. |

## Southern Parmecia: transport, the sword and Taros

[Raft boarding/southern exits](./chapters/southern-travel-creed/polca-raft-boarding-through-south-parmecia-entry.md)
separate movement request, alignment, boarding completion, mode write and
scroll/no-scroll. [Kraken/Battle16 entry](./chapters/southern-travel-creed/south-parmecia-through-kraken-battle16-entry.md)
on49 uses416 independently of raft mode. [Initialization/SWARM/first control](./chapters/southern-travel-creed/battle16-initialization-and-first-control.md)
connects12/11/0/0, exact HP-only128–138 counting, live arm orders and conditional
control; the complete intro remains at its entry owner. [Outcomes/disembarking/Hassan9](./chapters/southern-travel-creed/battle16-outcomes-through-hassan-entry.md)
separate victory transport, defeat/Egress savepoints and town population.
The [Battle14 desert account](./chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) covers Map70 requests,
ordered10-before14 admission, base formation/conditional repeat upgrades, control, drop and returns.
The separate [Battle15 shrine account](./chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md)
does not make either encounter an implicitly completed predecessor of16.

| Branch / onward encounter | Accepted owner and boundary | Remaining connection |
| --- | --- | --- |
| Hassan/Rohde; Ribble8/tree, separate Map50 chest regions | [Possession/choice caller](./chapters/southern-travel-creed/hassan-ancestry-and-rohde-caravan-choice.md), [Panel/tree/Achilles Sword](./chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md), [exterior61/Battle15](./chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md). | Recognition neither acquires nor consumes the sword; acceptance neither joins Rohde nor acquires Caravan. The separate shrine account does not prove a walk between50's regions. |
| Hassan→Map69; Battle17 | [Departure/shared outcomes](./chapters/southern-travel-creed/hassan-departure-and-battle17-outcomes.md), [initialization/first control](./chapters/southern-travel-creed/battle17-initialization-and-first-control.md). | Ordered9-before17,417 versus418, crop/local positions and empty hooks retain separate consumers. Complete12/14/2/0, F517 upgrades, actual live follows and two fresh region misses reach conditional control. |
| Map69→68→Taros12; Battle18 | [Entry/warning/opening](./chapters/southern-travel-creed/southwest-parmecia-through-taros-battle18-entry.md), [initialization/equipment/first control](./chapters/southern-travel-creed/battle18-initialization-and-first-control.md), [outcomes/Caravan](./chapters/southern-travel-creed/battle18-outcomes-and-caravan-acquisition.md). | Admission precedes shrine init. Complete12/14/5/0 separates actual party, neutral159/lookup31 and scene actors; five fresh region misses, Taros's absent-point read, item-use and Bowie-equipped61 gate remain conditional. Vehicle actor, drop, flags and return seed differ; not every tactic or a winning trajectory. |
| Optional Rick; Caravan toward19 | [Rick](./chapters/southern-travel-creed/hassan-rick-recruitment.md), [boarding/travel/landing](./chapters/southern-travel-creed/caravan-boarding-and-southwest-parmecia-travel.md). | Rick is separate optional interaction. Caravan mode lacks walking's19 zone producer; landing and later request are separate. |

## Elven Village, Harpy Pond and Fairy Cave

[Battle19 initialization/first control](./chapters/southern-travel-creed/battle19-initialization-and-first-control.md)
connects12/15/3/1, F519 repeat selection, three fresh region misses, actual live
orders and HEAL3/Shining Ball custody to conditional control.
[Battle19 outcomes/Elven Village23](./chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md)
retain no mandatory victory-before-village predicate. [Village conversations/search](./chapters/southern-travel-creed/elven-village-conversations-and-local-exploration.md)
organize items/descriptions and current-map stairs. [Departure/Harpy Pond51](./chapters/southern-travel-creed/elven-village-departure-through-harpy-pond-entry.md)
connect selected exits/scrolling to help scenes without a compulsory village
itinerary. [Approach/Battle20](./chapters/southern-travel-creed/harpy-pond-approach-through-battle20-entry.md)
connects to [initialization/SWARM/first control](./chapters/southern-travel-creed/battle20-initialization-and-first-control.md):
complete12/12/0/0, HP-only128–138 count omitting139, three thresholds3/2/1,
live orders, actual DISPEL/HEAL filters and neutral159/lookup31 versus reader63.
The separate [outcomes/Elric](./chapters/southern-travel-creed/battle20-outcomes-and-elric-recruitment.md) distinguish
admission, physical neutral, force join and lost transient following.

[Elric's passage scene](./chapters/southern-travel-creed/harpy-pond-departure-through-fairy-cave-entry.md)
conditionally changes live blocks and requests Fairy Cave32. [Rewards/returns/rock](./chapters/southern-travel-creed/fairy-cave-exploration-and-devils-tail-return.md)
have separate consumers; the hint does not open the passage. Void setup still
constructs ordinary actors. Battle44/Fairy Woods on24 is a different optional
encounter, outside this account.

## Creed's small worlds and the consultation

| Chapter boundary | Accepted content owners | Connection or omission |
| --- | --- | --- |
| Devil's Tail67/Battle21→Mansion33 | [Opening/initial roster](./chapters/southern-travel-creed/battle21-opening-and-initial-roster.md), [regions/upgrades/items/first control](./chapters/southern-travel-creed/battle21-initialization-and-first-control.md), [outcomes](./chapters/southern-travel-creed/battle21-outcomes-and-devils-tail-return.md), [Goliath obstruction](./chapters/southern-travel-creed/creed-mansion-entry-and-first-goliath-scene.md). | Entry does not automatically run Goliath's zone scene. |
| Magic door→Desktop22/Battle22 | [Shrinking/transfer](./chapters/southern-travel-creed/creed-magic-door-and-desktop-transfer.md), [arrival](./chapters/southern-travel-creed/desktop-kingdom-first-arrival.md), [King permission](./chapters/southern-travel-creed/desktop-kingdom-interactions-through-battle22-entry.md), [initialization/first control](./chapters/southern-travel-creed/battle22-initialization-and-first-control.md), [outcomes](./chapters/southern-travel-creed/battle22-outcomes-and-desktop-return.md). | Door gate is independent of earlier Goliath flag. Reward announcement is not Balloon acquisition. Nine SWARM actors, truncated HP count, valid King point0 and dual neutrals reach conditional control; natural/all-action claims remain outside it. |
| Balloon→Floor World26→Burrow27/Battle23 | [Acquisition/use/departure](./chapters/southern-travel-creed/cotton-balloon-through-floor-world-entry.md), [landing](./chapters/southern-travel-creed/floor-world-first-arrival.md), [interactions/exits](./chapters/southern-travel-creed/floor-world-interactions-and-exits.md), [Burrow/admission](./chapters/southern-travel-creed/willard-burrow-through-battle23-entry.md), [initial roster](./chapters/southern-travel-creed/battle23-initialization-and-roster.md), [activation/AQUA2/first control](./chapters/southern-travel-creed/battle23-initialization-and-first-control.md), [outcomes](./chapters/southern-travel-creed/battle23-outcomes-and-burrow-return.md). | Chest flag, custody, own-tile use and force-wide removal differ. Ring scene is not an exit prerequisite. |
| Restoration→Evil Spirit34→return | [Restoration](./chapters/southern-travel-creed/creed-restoration-and-basement-departure.md), [shrine entry](./chapters/southern-travel-creed/evil-spirit-shrine-entry-and-scene-admission.md), [consultation](./chapters/southern-travel-creed/evil-spirit-consultation-and-zone-return.md), [Fairy/recruit offers](./chapters/southern-travel-creed/creed-return-fairy-and-recruitment-choices.md), [Oddler stays](./chapters/southern-travel-creed/oddler-stays-and-fairy-handoff.md). | Current actors and future populations differ. Eight offers cover named initial/F22 alternatives, not every natural return itinerary. Narration/lore is not independently established world fact. |

## Returning for the Cannon and opening North Cliff

[Mine30/Fairy recovery/Cannon](./chapters/southern-travel-creed/creed-departure-dwarf-recovery-and-cannon-gift.md)
is an accepted **bounded part** of dwarf content. Later Village29 and smithing
have a separate [static lifecycle](./chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md) via77.
[Astral's return audience](./chapters/northern-travel-mitula/new-granseal-return-and-astral-following.md),
[inventor/Dynamite](./chapters/northern-travel-mitula/new-granseal-inventor-and-dynamite-gift.md) and
[Janet](./chapters/northern-travel-mitula/new-granseal-janet-recruitment-and-departure.md) have independent flags,
capacity and following; the audience does not check Cannon, and Janet does not
require Dynamite or Elric membership.

[Battle24 admission](./chapters/northern-travel-mitula/new-granseal-departure-through-battle24-admission.md),
[initialization/regions/spells/items/first control](./chapters/northern-travel-mitula/battle24-initialization-and-first-control.md),
[outcomes/preparation](./chapters/northern-travel-mitula/battle24-outcomes-through-north-cliff-preparation.md),
[blast/Rohde join](./chapters/northern-travel-mitula/north-cliff-opening-and-rohde-recruitment.md) and
[Battle25 entry](./chapters/northern-travel-mitula/north-cliff-entry-through-battle25-admission.md) connect Map72
to North Cave48 at separate request/consumer boundaries. Removals, effects and
caller flags are ordered partial effects, not one rollback transaction.
[Battle25 initialization/first control](./chapters/northern-travel-mitula/battle25-initialization-and-first-control.md),
[Battle25 outcomes/Ketto](./chapters/northern-travel-mitula/battle25-outcomes-through-ketto-entry.md) and
[Ketto/merchant relocation](./chapters/northern-travel-mitula/ketto-interactions-and-merchant-relocation.md)
reach departure. Shop/church entry does not complete every service or revisit.

## Ketto, Higins and drought-state Pacalon

| Boundary | Accepted owners | Retained limitation |
| --- | --- | --- |
| Battle26 admission→fresh battle→first call | [Geshp/Higins](./chapters/northern-travel-mitula/battle26-admission-and-geshp-confrontation.md), [initialization](./chapters/northern-travel-mitula/battle26-initialization-and-roster.md), [activation/dispatch](./chapters/northern-travel-mitula/battle26-activation-and-first-turn-dispatch.md). | Scene/neutral Higins, joined ally and deployed actor differ; extra-slot/deals alias is conditional. Dispatch is not an executed turn. |
| Battle26 result→Map72/71/78→Pacalon2 | [Outcomes/Higins](./chapters/northern-travel-mitula/battle26-outcomes-and-higins-recruitment.md), [fresh return/town admission](./chapters/northern-travel-mitula/battle26-return-through-pacalon-entry.md). | Return seed precedes scene staging. East scroll does no immediate battle scan;431 can select31 before town. |
| Pacalon town/castle36→Map74/Battle27 | [Town/services/exits](./chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md), [first castle visit](./chapters/northern-travel-mitula/pacalon-castle-entry-and-first-visit.md), [north departure](./chapters/northern-travel-mitula/pacalon-departure-to-battle27-admission.md). | Drought dialogue is not a quest-flag write. Optional centaur/stairs have separate lifetimes. Later Frayja is separate. |
| Battle27→Tristan15 admission | [Opening](./chapters/northern-travel-mitula/battle27-initialization-and-opening.md), [activation/first call](./chapters/northern-travel-mitula/battle27-activation-and-first-turn-dispatch.md), [outcomes/Map74/Tristan](./chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md). | Victory does not itself set428–430; a separate zone can set them together.28 is a separate bridge branch, not29. |
| Map74⇄bridge47/Battle28 | [Both entrances, complete bridge scenes/roster/control and outcome returns](./chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md). | Clear528 victory retains the after-scene through CURRENT47, including CURRENT_BATTLE28; repeat victory rebuilds explicit47. Neutral woman/B31 and Astral's scene alias differ. Dialogue/quake do not establish physical collapse or a countdown; neither table nor outcome proves natural travel to Tristan. |

## Tristan, Mitula and restored-rain returns

Design · [Mitula and the return of rain](../design/synthesis/chapters/northern-travel-mitula/mitula-and-rain-return.md)

[Tristan](./chapters/northern-travel-mitula/tristan-entry-interactions-and-exits.md) separates F530 populations,
conversations/services and cave requests. [Caves35](./chapters/northern-travel-mitula/tristan-caves-and-shrine-exterior-admission.md)
cover chests and CURRENT/external warps through Map0 admission. This route is
toward **Battle29**, not proof that Battle28 bridge was traversed or29 must
immediately follow27.

| Encounter / return | Accepted owners | Further boundary |
| --- | --- | --- |
| Battle29, exterior0 | [Opening](./chapters/northern-travel-mitula/battle29-initialization-and-opening.md), [activation](./chapters/northern-travel-mitula/battle29-activation-and-first-turn-dispatch.md), [outcomes/door](./chapters/northern-travel-mitula/battle29-outcomes-and-shrine-exterior-route.md). | Door scene and four exits differ; later admission selects30. |
| Battle30, interior1/Zalbard | [Opening](./chapters/northern-travel-mitula/battle30-initialization-and-opening.md), [activation/hidden enemy](./chapters/northern-travel-mitula/battle30-activation-and-first-turn-dispatch.md), [outcomes/Mitula](./chapters/northern-travel-mitula/battle30-outcomes-and-mitula-scene.md). | Ground Orb effects do not award inventory. No full Zalbard action audit. |
| Shrine1→Tristan→Pacalon | [Lore/search/Taya](./chapters/northern-travel-mitula/mitula-shrine-exploration-and-taya-recruitment.md), [return/Skreech](./chapters/northern-travel-mitula/mitula-return-and-skreech-recruitment.md), [Frayja/Battle31](./chapters/northern-travel-mitula/pacalon-return-frayja-and-battle31-admission.md). | Scene flag, joined/active membership and following differ. Skreech uses supplied rescue flag; Frayja follows before joining. |
| Battle31, Pacalon2→Battle32, Map74 | [31 opening](./chapters/northern-travel-mitula/battle31-initialization-and-opening.md), [activation](./chapters/northern-travel-mitula/battle31-activation-and-first-turn-dispatch.md), [outcomes/32 admission](./chapters/northern-travel-mitula/battle31-outcomes-and-battle32-admission.md). | Victory neither joins Frayja nor writes432. Later zone/scan is required; eligible27 can win first. |

## Moun, Jaro and the Nazca approach

Design · [Moun and the Nazca Ship](../design/synthesis/chapters/moun-nazca-grans/chapter-overview.md)

[Battle32 opening](./chapters/moun-nazca-grans/battle32-initialization-and-opening.md), [Jaro side-change/first dispatch](./chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md)
and [outcomes/Moun](./chapters/moun-nazca-grans/battle32-outcomes-and-moun-entry.md) separate the region
scene, enemy143/ally23 position transfer, later join and active-party removal.
Untouched fresh placements do not themselves reach the side-change.

[Battle33 opening/Frayja](./chapters/moun-nazca-grans/battle33-initialization-and-opening.md),
[activation](./chapters/moun-nazca-grans/battle33-activation-and-first-turn-dispatch.md) and
[outcomes/Zynk](./chapters/moun-nazca-grans/battle33-outcomes-and-zynk-handoff.md) lead conditionally to
Map31 exploration. [Moun/painter/Arm](./chapters/moun-nazca-grans/moun-town-painter-and-golem-arm.md) and
[underground39/Gyan/Zynk](./chapters/moun-nazca-grans/moun-underground-gyan-and-zynk.md) cover separate
interactions, awards and following. Neither rock scene nor underground following
recruits Zynk. Arm award is not Claude recruitment. [Moun→Nazca](./chapters/moun-nazca-grans/moun-to-nazca-and-battle34-admission.md)
retains population on west scroll; a later explicit55 request can select34.

## Nazca ship, optional Dojo and Roft

Design · [The voyage](../design/synthesis/chapters/moun-nazca-grans/chapter-overview.md) · [The road to Granseal](../design/synthesis/chapters/moun-nazca-grans/road-to-granseal.md)

| Boundary | Accepted owners | Conditional or missing relation |
| --- | --- | --- |
| Battle34/Cameela, Map55 | [Opening](./chapters/moun-nazca-grans/battle34-initialization-and-opening.md), [activation](./chapters/moun-nazca-grans/battle34-activation-and-first-turn-dispatch.md), [outcomes/Sky Orb](./chapters/moun-nazca-grans/battle34-outcomes-and-sky-orb-handoff.md). | Inventory/discard differs from hidden scene Orb; return rebuilds current following. |
| Boarding37→voyage75/59→shootdown→crash37→75 | [Boarding/departure gate](./chapters/moun-nazca-grans/nazca-ship-boarding-and-departure-admission.md), [voyage](./chapters/moun-nazca-grans/nazca-voyage-and-map59-arrival.md), [shootdown](./chapters/moun-nazca-grans/nazca-ship-shootdown-and-crash-handoff.md), [post-crash return](./chapters/moun-nazca-grans/post-crash-ship-and-nazca-overworld-return.md). | Scene map changes and999/unlocks have separate boundaries. Native/special-entity limits prevent calling lowered prefixes playable voyage. |
| Optional Dojo45 | [Search/church/Sheela](./chapters/moun-nazca-grans/dojo-exploration-and-sheela-recruitment.md). | Optional75 branch, not proved mandatory to Roft/Grans. |
| Map75→76; Battle35 and separate Roft38 | [Route/admission/greeting](./chapters/moun-nazca-grans/nazca-to-roft-and-battle35-admission.md), [opening](./chapters/moun-nazca-grans/battle35-initialization-and-opening.md), [activation/Mud Men](./chapters/moun-nazca-grans/battle35-activation-and-first-turn-dispatch.md), [outcomes](./chapters/moun-nazca-grans/battle35-outcomes-and-roft-return.md). | Tables do not prove whether town or35 occurs first. Completed-repeat upgrades differ from first entry. |
| Roft→Galam region77 | [Petro/Zynk join](./chapters/moun-nazca-grans/roft-town-interactions-and-zynk-recruitment.md), [Dry Stone/route/36 admission](./chapters/moun-nazca-grans/roft-to-galam-and-battle36-admission.md). | Zynk's own gates do not require35 victory. [Village29/smith lifecycle](./chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md) continues the declared77 entrance; natural traversal and exhaustive revisits remain unproved. |

## Grans return: Prism Flowers, Lemon and Geshp

Design · [The road to Granseal](../design/synthesis/chapters/moun-nazca-grans/road-to-granseal.md)

| Encounter | Accepted owners | Limits on connection |
| --- | --- | --- |
| Battle36, Prism Flowers53 | [Opening](./chapters/moun-nazca-grans/battle36-initialization-and-opening.md), [activation/control](./chapters/moun-nazca-grans/battle36-activation-and-first-turn-dispatch.md), [laser/results](./chapters/moun-nazca-grans/battle36-prism-flower-laser.md), [outcomes](./chapters/moun-nazca-grans/battle36-outcomes-and-galam-return.md). | Laser is a deeper action slice, not every action.36 completion is not a predicate of the separate37 zone/coordinate row. |
| Battle37, Red Baron77 | [Opening](./chapters/moun-nazca-grans/battle37-initialization-and-opening.md), [double-turn/control](./chapters/moun-nazca-grans/battle37-activation-and-first-turn-dispatch.md), [outcomes/Lemon](./chapters/moun-nazca-grans/battle37-outcomes-and-lemon-aftermath.md). | Aftermath does not recruit Lemon. No full Red Baron action audit. |
| Map77→66; Battle38/Geshp | [Admission](./chapters/moun-nazca-grans/granseal-overworld-return-and-battle38-admission.md), [opening](./chapters/moun-nazca-grans/battle38-initialization-and-opening.md), [spawns/control](./chapters/moun-nazca-grans/battle38-activation-and-first-turn-dispatch.md), [Burst Rocks](./chapters/moun-nazca-grans/battle38-burst-rock-explosion.md), [outcomes](./chapters/moun-nazca-grans/battle38-outcomes-and-geshp-aftermath.md). | Earlier66 encounter rows can win. Rock construction/HP restoration is not observed playback/all Geshp actions. |
| Late Yeel05, Chaz and Lemon | [Complete selected chapter](./chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md) covers both66 entrances, late residents/search, piano/stairs, both930 story branches, distinct joins and return/revisit. | Static coverage only; membership, active party, actor pose and following differ. Natural traversal, service completion and save durability remain unproved. |

## Force Sword, Devils Head and the final tower

Design · [The final tower](../design/synthesis/chapters/final-confrontations-ending/chapter-overview.md)

[Battle39 opening/control](./chapters/final-confrontations-ending/battle39-opening-and-first-control.md) and
[outcomes/Force Sword](./chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md) cover
Map66→shrine42/head41, independent attraction/extraction, selected sword use and
conditional Lemon recruitment. Map41 and [late Yeel05](./chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md)
retain separate recruitment predicates; these owners do not establish all entrances.
[Labyrinth28/40 admission](./chapters/final-confrontations-ending/devils-head-labyrinth-and-battle40-admission.md)
separates facing scripts, live copies and outgoing54 request; no persistent
puzzle-completion predicate is inferred.

| Final segment | Accepted owners | Endpoint / gap |
| --- | --- | --- |
| Battle40/Odd Eye,54 | [Opening](./chapters/final-confrontations-ending/battle40-initialization-and-opening.md), [regions/terrain/control](./chapters/final-confrontations-ending/battle40-regions-terrain-and-first-control.md), [outcomes](./chapters/final-confrontations-ending/battle40-outcomes-and-odd-eye-aftermath.md). | Conditional drops/pre-scene seed; exits28/56. No full Odd Eye action repertoire. |
| Tower56/Battle41 | [Ascent/Creed/entry](./chapters/final-confrontations-ending/ancient-tower-ascent-creed-and-battle41-admission.md), [opening/activation/control](./chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md), [outcomes/stairs60](./chapters/final-confrontations-ending/battle41-outcomes-and-ancient-tower-stairway.md). | Creed talk alone does not unlock41. CURRENT retains state;999 substitutes58 request with59. |
| Battle42/Galam,59 | [Opening](./chapters/final-confrontations-ending/battle42-initialization-and-opening.md), [hidden activation/control](./chapters/final-confrontations-ending/battle42-activation-and-first-control.md), [outcomes/43 admission](./chapters/final-confrontations-ending/battle42-outcomes-and-zeon-admission.md). | Elis aliases differ. After42 sets443; only later scan selects43, with42 first. |
| Battle43/Zeon,59 | [Initialization](./chapters/final-confrontations-ending/battle43-initialization.md), [activation/control](./chapters/final-confrontations-ending/battle43-activation-and-first-control.md), [Guard laser](./chapters/final-confrontations-ending/battle43-zeon-guard-laser.md), [outcomes/ending](./chapters/final-confrontations-ending/battle43-outcomes-and-ending-admission.md). | No full Zeon/boss action/item trajectory, new runtime or source-ROM agreement. Ending admission is not completed ending/free walking. |

## Epilogue, credits and the hidden battle

Design · [Epilogue, credits and Battle00](../design/synthesis/chapters/final-confrontations-ending/epilogue-and-bonus.md)

[Zeon aftermath/sealing/return](./chapters/final-confrontations-ending/zeon-aftermath-and-granseal-return.md) organizes
the admitted scene through shared tail, party reset and posted two-years-later
Granseal3 request. Ordinary543 init returns; posted request and earlier scene
loads differ. [Town/Astral escort](./chapters/final-confrontations-ending/granseal-epilogue-and-castle-admission.md),
[council/chamber admission](./chapters/final-confrontations-ending/granseal-royal-council-and-chamber-admission.md) and
[chamber/kiss](./chapters/final-confrontations-ending/granseal-chamber-interactions-and-ending-kiss.md) cover optional
hints, Yes/No, retained actors versus future populations, departures and credits
call. Minister hints are not the kiss prompt's tested prerequisites.

[Credits/finale/WitchEnd/EndGame](./chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md)
continues through completion storage and real Battle0 admission. [Battle0](./chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md)
separates Map63's caller from MainLoop: actual victory/defeat/admitted Egress or
Wing returns lead to start-vector reset, not exploration. Ordinary Suspend is
rejected to the menu before prompt, SaveGame,88 or WitchSuspend. Software reset
does not prove hardware persistence, resulting menus or saved later outcomes.

The original reset caller and the [remake terminal](#cross-chapter-consumption-gaps)
have separate evidence. Natural ending play and all boss actions remain unproved.

## Encounter omission check

**Confirmed static inventory:** [spritesets](./battle/battle-spriteset-data.md),
[routing/terrain](./battle/battle-routing-data.md), [global tables](./battle/battle-global-data.md)
and [cutscene data](./battle/battle-cutscene-data.md) own built table domains. Enum and
coordinate table have slots0–44; cutscene routing has a different larger domain.
Structural presence/empty hooks are not content acceptance. This check maps
**0–43** to the chapters and44 to its separate optional trial account. It does not
count documents as completion units. For remake admission and observed play see
[the consumer boundary](#cross-chapter-consumption-gaps).

| Slots | Content-account boundary |
| --- | --- |
| 0 | Hidden chapter: selected formation/control/laser/actual returns. Other boss actions remain outside it. |
| 1 | Accepted savestate-linked original route/admission, selected winning actions, victory/after-program/stable return and one subsequent Down input/effect; [current original frontier](../design/synthesis/milestones/map3-battle01-readiness.md#accepted-original-frontier). All action branches, natural New/load, uninterrupted execution and hardware/full-presentation claims remain outside that bounded acceptance. |
| 2 | [Initialization/first dispatch](./chapters/grans-opening/battle02-initialization-and-first-control.md) joins the complete4/6/0/1 declaration to fresh/suspended entry, changed joined/active/dead/capacity state, enemy refresh, no-region AI and randomized control routing. Existing entrance/outcome owners retain conditional links; natural arrival/first actor and all actions remain unproved. |
| 3 | [Initialization/first dispatch](./chapters/grans-opening/battle03-initialization-and-first-control.md) joins12/6/1/0 formation, conditional Yeel EGRESS, region0 versus15/15, masked bat item and503 repeat upgrades to the actual consumers. Natural state/first actor, unsafe airborne scan results and all actions remain unproved. |
| 4 | [Opening/initialization/first dispatch](./chapters/grans-opening/battle04-initialization-and-first-control.md) joins5/8/3/1, complete before scene/text keys, non-upgradable definitions/equipment, three regions and point/follow orders to consumers. No fresh initial trigger; two15/15 enemies bypass standby. Natural state/first actor and all actions remain unproved. |
| 5 | [Initialization/first dispatch](./chapters/grans-opening/battle05-initialization-and-first-control.md) joins6/8/1/1, empty hooks, actual party, equipped enemies/BLAZE1, region0 standby and five15/15 enemies with distinct SENTRY/follow bindings to consumers. No fresh initial trigger; natural state/first actor and all actions remain unproved. |
| 6 | [Opening/initialization/first dispatch](./chapters/grans-opening/battle06-opening-and-first-control.md) joins6/9/1/0, complete guard scene/text, actual party, Dark Cleric HEAL1/HEALER3/live-follow129, equipped Galam enemies, initially untriggered region0 and distinct NONE/special-order standby to consumers. No repeat upgrade; natural state/first actor/all actions remain unproved. |
| 7 | [Opening/initialization/first dispatch](./chapters/grans-opening/battle07-opening-and-first-control.md) joins7/10/4/1, complete confrontation/text, actual party, five F507-gated neutrals, Smoke extra turns/DISPEL, equipped Galam enemies, initially untriggered regions and distinct standby/live-follow routing to consumers. No repeat upgrade; natural state/first actor/all actions remain unproved. |
| 8 | [Initialization/upgrades/first dispatch](./chapters/eastern-parmecia/battle08-initialization-and-first-control.md) joins13/11/4/1, actual party versus thirteen templates, F508 category/level/RNG type selection, one HP0 neutral, four initially untriggered sloping regions and distinct point0/enemy128/ally0 orders to consumers. Existing before/outcome owners retain surrounding content. Natural state/substitutions/first actor/all actions remain unproved. |
| 9 | [Initialization/upgrades/first dispatch](./chapters/eastern-parmecia/battle09-initialization-and-first-control.md) joins12/11/2/0, actual party/Peter joined-active-AI-follower distinctions, F509 level/category/RNG upgrades with the airborne count0 defect, two initially untriggered ordered regions, NONE/follow standby and conditional control to consumers. Surrounding admission/outcome owners remain separate. Natural state/substitutions/first actor/all actions stay unproved. |
| 10 | [Initialization/first dispatch/Power Ring](./chapters/eastern-parmecia/battle10-initialization-and-first-control.md) joins12/12/3/1, actual May/Peter state, F510 upgrades, three initially untriggered regions and point0/live137/134/ally0 bindings to conditional control. Ring129 initialization masks declared EQUIPPED; actual item19/action targetDies/bit4/capacity/RARE deals govern custody. Natural state/substitutions/actions/custody stay unproved. |
| 11 | [Initialization/regions/first control](./chapters/eastern-parmecia/battle11-initialization-and-first-control.md) joins12/10/4/1 to actual party/scene replacement, base gear/spells/difficulty refresh, no repeat substitution/drop, four initially untriggered regions and sets6/7/9/14. Three15/15 enemies, fixed point0/live128/ally0 and NONE/follow standby remain distinct. Natural party/first actor/all actions/darkness stay unproved. |
| 12 | [Initialization/dual regions/first control](./chapters/eastern-parmecia/battle12-initialization-and-first-control.md) joins12/12/4/1, actual party/Peter, empty hooks, five base definitions/gear/HEAL2/BLAST1/FREEZE1 and no random substitution/drop. Four fresh regions miss; primary/secondary1/3 and0/1 activation, six15/15 enemies, NONE standby movement, fixed point0/live128 and sets0/2/6/7/14 remain distinct. Natural party/first actor/all actions remain unproved. |
| 13 | [Initialization/actual party/neutral/first control](./chapters/eastern-parmecia/battle13-initialization-and-first-control.md) joins12/16/3/1, Gerhalt F9/F41 versus capacity/HP, prior Peter bit2 clear, F513-gated neutral159 versus Luke membership, empty hooks, six complete base definitions/gear/prowess/BLAZE2/HEAL2/BLAST1 and no random substitution/drop. Three fresh regions miss; primary-first2/2 on134/136, NONE/follow standby, point0/live128/135 and sets2/6/7/9/14 remain distinct. Natural state/first actor/all tactics are unproved. |
| 14 | [Southeast Desert account](./chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md): Map70 request/cooldown and10-before14 scan, complete formation/empty hooks, conditional repeat upgrades, region/control predicates, Power Stick conditions and outcomes/returns/exits. Natural reach, unsafe airborne scan results, and all tactics remain outside its static boundary. |
| 15 | [Shrine account](./chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md):69/61 approach, full exterior population/opening, both50 admissions, complete scenes/formation/control boundary, hidden Golem/chest/drop conditions, outcomes and three exits. Natural paths and all tactics remain outside its static boundary; [Panel/Sword custody](./chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) retains its separate scope. |
| 16 | [Initialization/SWARM/first control](./chapters/southern-travel-creed/battle16-initialization-and-first-control.md) joins12/11/0/0, actual party/scene replacement, three complete Kraken definitions/AQUA1 and no random substitution/drop. Eight SWARM actors use thresholds5/4/2/2/3/0/0/4/1/3/0; ALLIES12−2/DBF checks exactly128–138, fresh count0. Three ordinary legs bypass it; live135/131 orders, distinct Aquatic/Kraken costs and Head double turns reach conditional control. Natural state/first actor/all actions remain unproved. |
| 17 | [Initialization/repeat upgrades/first control](./chapters/southern-travel-creed/battle17-initialization-and-first-control.md) joins12/14/2/0, ordered Map69 selection, actual party/refresh, six bases and F517 substitution. BRASS_GUNNER uses melee bounds/fallback; FLYING count0 overread remains unsafe. Both regions initially miss; only135/136 assign0, while1 is still tested. Live ally1/0/enemy141 and exact sets0/2/6/7 differ;0/6 have no MOVE_ORDER. Natural state/first actor/all actions remain unproved. |
| 18 | [Initialization/Taros equipment/first control](./chapters/southern-travel-creed/battle18-initialization-and-first-control.md) joins12/14/5/0, seven full definitions, no repeat upgrade, five fresh region misses, exact2/6/7/9/14 streams and live128/137/ally0 follows. LEADER reads absent point0 through the following header before MOV0; Taros has two round entries and equipped BOLT2 use. Bowie0's equipped Achilles gate, counter direction, conditional Sword drop/deals and neutral159/lookup31 remain distinct. Natural state/actions/loot are unproved. |
| 19 | [Initialization/Shining Ball/first control](./chapters/southern-travel-creed/battle19-initialization-and-first-control.md) joins12/15/3/1, actual party/final-CURSE refresh, six bases, F519 effective-level29+ substitution and BRASS_GUNNER/unsafe FLYING boundaries. All72 triangle substitutions miss; primary1/0/2 versus15/15, NONE/follow standby, declared point0/live128/133/135/139/140 and exact2/6/7/9/14 streams differ. Learned HEAL3/BLAST2/FREEZE2, masked Ball16 and no-RNG conditional action-drop/deals do not prove actions/loot. |
| 20 | [Initialization/SWARM/neutral/first control](./chapters/southern-travel-creed/battle20-initialization-and-first-control.md) joins12/12/0/0, actual party/final-CURSE refresh, five complete definitions/gear/poison/DISPEL/HEAL3/BLAST2/FREEZE2 and no random substitution/drop. All15/15/STARTING, zero-region cache return, exact2/6/9/15 streams and live131/129/133/136 orders differ. SWARM128/134/139 use3/2/1 and HP-only128–138 count0, omitting real139; damage bypass/re-healed wait is conditional. Neutral159 writes31/read63, separate from ally13/active45. |
| 21 | [Initialization/regions/upgrades/items/first control](./chapters/southern-travel-creed/battle21-initialization-and-first-control.md) joins12/12/4/0, six full bases, all96 fresh triangle misses, F521 selection/unsafe airborne scan, live128/131/135 and exact0/2/6/9 streams. Masked Herb/Ring custody and independent62/20 drops/once7/8 remain conditional. Existing opening/outcome owners retain scenes/returns. Natural party/repeated roster/actions/loot remain unproved. |
| 22 | [Initialization/SWARM/dual neutrals/first control](./chapters/southern-travel-creed/battle22-initialization-and-first-control.md) joins12/16/0/1, six full bases and actual party/final-CURSE refresh. Nine actual SWARM actors use thresholds1/3/6; HP-only128–138 omits139–143. Exact2/3/7/9/14/15 streams, valid King point0/live128/137/136/132/134, candidate-local HEAL3 and King extra entry differ. F522-gated159/158 write31/30 while ordinary readers use63/62. Natural state/actions/first actor remain unproved. |
| 23 | [Initialization/region/AQUA2/first control](./chapters/southern-travel-creed/battle23-initialization-and-first-control.md) joins12/12/1/1, actual party/final-CURSE, one initially missed region, live ally0 versus point0 and complete6/7/9/14 streams. AQUA2 costs0 but its packed`$68` misses AQUA1's`$28` shortcut; Willard165 gives37/30 round bases. No repeat substitution/drop/neutral/SWARM. Natural state/first actor/actions remain unproved. |
| 24 | [Initialization/regions/upgrades/spells/items/first control](./chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) joins12/16/3/1, actual party/final-CURSE, all72 fresh triangle misses, primary/secondary activation and full2/6/7/9/14 streams. F524 E34/category/retry/unsafe airborne selection, AURA1 local rank/area priority, BLAST3/BLAZE3 category choices, unreachable automatic BOOST2, masked Blizzard/Herb and independent17/0 drops retain actual conditions. No natural state/first actor/action/loot claim. |
| 25 | [Initialization/regions/follow chains/spells/items/first control](./chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) joins12/15/3/0, five full bases, all72 fresh triangle misses, equal1/1 primary priority, live128/132/133/139/142 and exact2/6/9 streams. No repeat substitution, point/LEADER/SWARM or neutral is selected. Learned ATTACK/BOOST fail SUPPORT’s early gate; AURA/BLAST/BLAZE and masked Herbs/independent133/142 once22/23 drops retain actual conditions. Admission/opening/outcome/return owners retain scope. Natural state/first actor/actions/loot remain unproved. |
| 26–27 | Separate opening/init, activation/first-call and outcome owners; first call is not an executed individual action. |
| 28 | [Bridge47 account](./chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md): both74 entrances, full before/after programs, live formation/sixteen enemies/neutral alias, first dispatch/control predicates, conditional terminal/escape/Suspend and retained/fresh returns. All tactical choices and natural traversal remain outside its static boundary; Tristan/Caves still enters0/29 independently. |
| 29–43 | Late entry/opening, activation or first-control and outcome owners. Laser/Burst Rock exceptions do not establish all-AI coverage. |
| 44, outside0–43 | [Fairy Woods trial](./chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md):23 east exit/24 invitation, complete12/15/14/1 declaration, hidden/respawn/leader terminal, timer/snapshot/record, chest availability and conditional returns. Distinct from Fairy Cave32; natural play, all tactics and persistence remain outside its static boundary. |

### Direct evidence for encounter gaps and the bridge branch

This bounded source check supplements accepted owners. The dedicated28 owner
fills its declared static content boundary; the dedicated15/14 and optional44 owners
do likewise. It does not
classify natural order/mandatory status. Actual records/producers at
the pin, rather than comment names alone, establish the following:

- **14:** `sf2enums.asm:BATTLE_SOUTHEAST_DESERT=14` and
  `data/battles/global/battlemapcoords.asm:table_BattleMapCoordinates` row14→70.
  `data/maps/entries/map70/mapsetups/s3_zoneevents.asm` routes X16–19/wildcard-Y
  to `Map70_ZoneEvent0`, supplying14 to `CheckRandomBattle`. Default10 producer
  and ordered scan are independent; no14-before15/16 sequence is derived. The
  [dedicated desert owner](./chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) now connects
  base/substituted formation, empty hooks, control, actual held-item drop and returns.
  The airborne count0 scan defect remains explicit without an invented safe fallback.
- **15:** row15→50; enum `BATTLE_SHRINE_SOUTH_OF_RIBBLE`.
  `data/maps/entries/map61/mapsetups/s3_zoneevents.asm:Map61_ZoneEvent0`
  admits `scripts.asm:cs_5C6CA` with clear730/held77. Its `setStoryFlag 15`
  precedes final follows/end; caller sets730 only on return. Before/after tables
  select `bbcs_15` / `abcs_battle15` in `data/battles/entries/battle15/`.
  Map50's no-scroll return to61 and selected chest/tree region are separate
  records. The [dedicated shrine owner](./chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md)
  now organizes the full approach/opening, scenes, battle data/control boundary,
  hidden143 and outcomes/exits. No naturally walked connection among Map50's
  storage regions, complete AI or original story-runtime observation is added.
- **28:** row28→47; enum `BATTLE_PANGOAT_VALLEY_BRIDGE`.
  `data/maps/entries/map74/mapsetups/s3_zoneevents.asm:Map74_ZoneEvent0`
  with527 clear sets427, posts reload, then sets428/429/430. Its warp table
  separately declares two47 entrances;47 declares two no-scroll returns to74.
  Before/after tables select `bbcs_28` / `abcs_battle28` in
  `data/battles/entries/battle28/`. These records do not say27 victory runs28,
  or that28 is required for35→0. The [dedicated bridge owner](./chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md)
  now organizes the complete scenes, battle data/control boundary and outcome
  effects, including the actual CURRENT return caller. That is static content
  coverage, not a new runtime observation or all-AI account.

For44, `sf2enums.asm:BATTLE_FAIRY_WOODS=44`, row44→24 and Map24 init are now
joined by the [complete optional-trial owner](./chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md).
It separates invitation wording from the actual leader sweep, seconds from callback
snapshot/record, declared chests from the USA stride5 lookup, and fresh/retry/
Suspend/outcome callers. This is static coverage, not natural or playable completion.

## Optional content and branches

Status describes the **content account**, not a gameplay completion flag.
**Confirmed** accepted means a bounded owner exists; partial means a named
adjacent question is outside scope. Absence is relative to this reviewed owner
set, not proof that no source or generic helper evidence exists.

| Branch | Current account | Missing or intentionally unreviewed boundary |
| --- | --- | --- |
| Opening extras, May, East Shrine, Bedoe demonstration/rescue, Polca choices | Accepted bounded chapter owners. | Every NPC/item/itinerary and all future consequences are not exhaustively reviewed. Independent gates must not become a mandatory quest chain. |
| Panel/tree/Sword and shrine approach | Accepted bounded [custody/tree](./chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) and [61/15 chapter](./chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md), with Rohde's possession predicate separate. |50 storage regions are not a proven continuous route; complete tactics and natural actor/service completion remain outside the static account. |
| Rick, Elric, Taya, Skreech, Janet, Rohde, Higins, Jaro, Frayja, Gyan, Zynk, Sheela | Accepted selected joining/following/capacity scenes. | Not all-recruits/all-entries census. Skreech rescue and Jaro/Frayja multi-stage transitions retain conditions; membership/following differ. |
| Creed choices/later alternatives | Accepted selected static account: [recruitment owner](./chapters/southern-travel-creed/creed-return-fairy-and-recruitment-choices.md) covers the complete shared interaction table, initial/F22 offers, refusal and actual join/follow paths for all four candidates; [restoration](./chapters/southern-travel-creed/creed-restoration-and-basement-departure.md) and [Oddler handoff](./chapters/southern-travel-creed/oddler-stays-and-fairy-handoff.md) retain setup/init alternatives. | F22's late population and offers are already explained. Natural return, ordinary contact, every travel itinerary and recruiting everyone on a naturally reached save remain unproved; they do not imply another missing recruitment scene. See the [bounded reassessment](#remaining-labels-and-next-content-task). |
| Dwarven Village29 and smith; separate mine30 | [Village29 lifecycle](./chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md) connects77 admission, seven residents/search/eighteen warps, actual smith placement/readiness/collection and exit/revisit. Earlier30 recovery/Cannon remains a separate accepted chapter via68. | Complete static account; natural access, full church/shop services, presentation and saves remain unproved. Existing helper/transaction/caller H3 retains only its bounded seams. Source interior/exterior names do not connect29 and30. |
| Arm/Claude and Magic Tunnel63/64 | [Moun Arm award](./chapters/moun-nazca-grans/moun-town-painter-and-golem-arm.md) and [Hub/Claude account](./chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md) connect acquisition boundary, both talk/item-use entries, actual removal, complete awakening/join/follow, bridge/pipe transitions and exits/revisit. | Complete selected static branch; no natural journey from Moun, custody by a fixed member, guaranteed active/following Claude, or save durability follows. |
| Later Yeel/Chaz | [Late Yeel account](./chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md) connects530/28 population selection, all late interactions/search, piano and underground scenes, Chaz talk/join/follow and return/revisit. | Complete selected static chapter; natural travel, active or following Chaz, service presentation and durable saves remain conditional or unobserved. |
| Lemon | [Red Baron aftermath](./chapters/moun-nazca-grans/battle37-outcomes-and-lemon-aftermath.md), [Map41 sword/head entry](./chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md) and [Yeel zone recruitment](./chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md#chaz-join-lemon-join-and-changed-party-states) retain their separate gates and lifetimes. | After37 does not recruit;41 and05 conditional joins are organized. F28/active60/F71/F945 differ; no all-entrances/all-recruits census follows. |
| Dojo45 and hidden Battle0 | Accepted bounded chapter owners. | Optional Dojo and special EndGame/reset caller do not close other optional encounters. |
| Battle14 | Dedicated [static encounter/repeat/outcome account](./chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md). | Natural order/state, actual airborne overread results, and full tactics/runtime remain unproved. |
| Fairy Woods44 | Dedicated [static trial/records account](./chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md). | Complete declared formation/regions and hidden/respawn/leader/timer/result/return consumers; natural play, all tactics, chest custody, exact presentation/time and persistence remain unproved. |
| Battle28 bridge branch | Dedicated [static entry/scenes/formation/control/outcome/return account](./chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md). | All action/AI decisions and natural traversal remain unproved; no physical collapse/countdown inferred from staging. |
| Late town revisits, shop/church/Caravan, promotion/equipment | Selected alternatives/services/warps where linked; [Hub63/Pipe64](./chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md) and [late Yeel05](./chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md) own those bounded returns. Global [menus](./presentation/common-menus.md), [map content](./world/map-content.md), [search](./world/field-search-control.md), [item effects](./world/field-item-effects.md) retain mechanisms. | No exhaustive late-state NPC/chest/travel census was selected. Generic service state machines already have static owners; their runtime/UI/persistence limits and production support are separate. A new content task needs a named missing selector/callback relationship, not this broad label. See the [dispositions below](#remaining-labels-and-next-content-task). |

The29 smith entry and Chaz declarations use pinned
`data/maps/entries/map29/mapsetups/s2_entityevents.asm` and
`data/maps/entries/map05/mapsetups/s1_entities_530.asm` / `s1_entities_28.asm`.
The [Claude owner](./chapters/moun-nazca-grans/magic-tunnel-hub-and-claude-recruitment.md#talk-and-explicit-item-use-custody-and-result)
now follows both Map63 entity talk and `s5_itemevents.asm:Map63_ItemEvent0`
through physical Arm removal and `scripts.asm:cs_5CBB4`, including separate
membership/active/follower lifetimes. The [Yeel owner](./chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md)
also follows actual late pointers/callbacks and all selected scene bodies;
its Chaz account extends beyond the declaration identities.

## Cross-chapter consumption gaps

**Confirmed at [9558c4b3](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/9558c4b32cf4c4bb3cb8deaa9147def28088aa92).**
Use the [engineering frontier](../../remake/docs/capability-status.md#current-engineering-frontier)
for selected content and the [campaign feature trace](../../remake/docs/capability-status.md#campaign-feature-trace)
for the start, actions and limits of each observed segment. The [chapter handoffs](../../remake/docs/application/remaining-campaign-risk-baseline.md#chapter-handoffs)
link back to the original conditions above.

- **Preparation and admission.** [`prepare_encounter`](../../src/sf2tool/remake_exploration_battles.py)
  accepts Battle00 and 02–44 (`SUPPORTED_ENCOUNTERS`). [Battle01 opening inputs](../../src/sf2tool/remake_media_selection.py)
  supply the root separately. [PrivateExplorationReader](../../remake/src/Sf2.Remake.Content/Scenarios/PrivateExplorationReader.cs)
  reads it before [PrivateWorldEncounterReader](../../remake/src/Sf2.Remake.Content/Scenarios/PrivateWorldEncounterReader.cs)
  adds the selected 44 distinct rows. [Encounter pins](../../remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleEncounterReader.cs)
  cover IDs 0–44. The controlled path without `newGame` allows only one extra row.
  The [optional Battle44 trial](../../remake/docs/application/fairy-woods.md) is untimed.
- **Region programs.** [PrivateBattleContentReader](../../remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleContentReader.cs)
  calls [`Assemble`](../../remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs)
  with `campaign: true`. Only two battles bind region scenes in the
  [source table](./chapters/final-confrontations-ending/battle40-regions-terrain-and-first-control.md).
  [Battle32](../../remake/src/Sf2.Remake.Content/Scenarios/PrivateBattle32Bindings.cs)
  requires campaign assembly. Regions 0 and 1 share F386 and Jaro's program.
  [Battle40](../../src/sf2tool/remake_battle40_content.py) uses F387 and F388 for
  two [layout changes](../../remake/docs/application/battle40-odd-eye.md#region-scenes-and-live-drawing).
  Standalone 40 without a mounted story retains unsupported placeholders.
  Other IDs receive no region program and can still have activation regions.
- **Execution.** The same assembler maps SENTRY to 8, supplies SWARM thresholds
  for 16/20/22, binds the [Taros weapon check](../../remake/src/Sf2.Remake.Domain/Gameplay/Sf2/TarosEffectiveness.cs)
  for 18 and sets laser directions for 00/36/43. See
  [source AI](../../remake/src/Sf2.Remake.Domain/Gameplay/Sf2/SourceEnemyAi.cs),
  [lasers](../../remake/src/Sf2.Remake.Domain/Gameplay/Sf2/PrismLaser.cs) and
  [Battle38 Burst Rocks](../../remake/src/Sf2.Remake.Domain/Gameplay/Sf2/BurstRock.cs).
  A remaining `native-call` in [exploration content](../../remake/src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs)
  still becomes `UnsupportedInstruction` and [stops execution](../../remake/src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs)
  if reached. Check the selected program before applying an older compiler failure.
- **Ending.** The [Witch runner](../../remake/src/Sf2.Remake.Application/Runtime/Exploration/EndingWitchRunner.cs)
  handles completion and the Map63 request. The [bonus continuation](../../remake/src/Sf2.Remake.Application/Runtime/Exploration/BonusBattleContinuation.cs)
  reaches `BattleEnded` after victory, defeat or paid retreat. The
  [terminal checks](../../remake/docs/application/battle00-terminal-design.md#connected-verification)
  cover managed outcomes and a separate native EGRESS → title → Continue.
  Natural all-boss victory and an unassisted run from
  New Game through title remain **Unknown**.

**Historical scope.** At [06fd758e](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/06fd758ea660ec7ebefc70d15b7d255a582d4f82/docs/research/story-content-coverage.md#cross-chapter-consumption-gaps)
the [producer](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/06fd758ea660ec7ebefc70d15b7d255a582d4f82/src/sf2tool/remake_exploration_battles.py)
accepted only 02/03 and the [assembly guard](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/06fd758ea660ec7ebefc70d15b7d255a582d4f82/remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs)
allowed 01–03. The [encounter audits through Battle25](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/06fd758ea660ec7ebefc70d15b7d255a582d4f82/docs/research/story-content-coverage.md#remaining-labels-and-next-content-task)
preserve the conversion gaps at that revision. Later admission alone cannot
establish parity for arbitrary parties, actions, saves or presentation.

## Unknowns, retained failures and next decision

**Unknown:** complete natural original path/admission/caller state across
chapters, supplied party/HP/flags/RNG, service/wait/audio/presentation completion,
collision routes, hardware timing and cross-process/physical SRAM persistence.
Helper/runtime evidence proves only its seam. Questions stay at linked owners
under [ADR0014](../decisions/0014-static-first-runtime-evidence-after-map3-battle01.md)
and [ADR0016](../decisions/0016-remake-start-evidence-deferral.md); no automatic
emulator/capture/comparison/per-NPC closure queue is created.

The [special mechanics owner](../../remake/docs/domain/special-mechanics-design.md#current-support-and-the-real-gaps)
retains #1047's **twelve completed unresolved comparisons**: nine old-start
full-fade-state cases, selected seed, first actor and activation rejection.
[Retained comparisons](../../remake/docs/evidence/retained-comparisons.md) and
chapter owners preserve older failures/Unknowns. They are not interrupted runs,
passes or a repair queue. Battle0's accepted Suspend correction preserves the
original author/main/CI PASS that missed that exclusion; the focused correction
does not validate unrelated source content.

The dedicated Battle14/15/28/44, Village29/smith, Hub63/Claude and late
Yeel/Chaz/Lemon accounts in the tables above cover their declared static
branches. Their runtime, design, production and save limits remain explicit;
those limits do not reopen the same static content tasks.

## Remaining labels and next content task

This is an incremental review within the chapter/encounter/selected-branch
denominator above. **Confirmed** below describes the inspected owner and source
boundary. A new task needs a concrete missing source or caller and a product
outcome. Unassessed categories remain open.

| Remaining label | Disposition and semantic evidence | Consequence for planning |
| --- | --- | --- |
| Creed late return/recruitment | **Confirmed:** `data/maps/mapsetups.asm` selects Map33's baseline last for F22, overriding F786. Baseline `s1_entities.asm` declares the four recruits; `s6_initfunction.asm:byte_5ABEE` still independently gates their placement on F784 and each joined flag. `s2_entityevents.asm:Map33_EntityEvent3–6` tests F22 before F787. The complete offers/successes, layout copy and current/fresh actor differences are already in the [recruitment](./chapters/southern-travel-creed/creed-return-fairy-and-recruitment-choices.md), [restoration](./chapters/southern-travel-creed/creed-restoration-and-basement-departure.md) and [handoff](./chapters/southern-travel-creed/oddler-stays-and-fairy-handoff.md) owners. F22 is Frayja's joined flag: [Battle33's join consumer](./chapters/moun-nazca-grans/battle33-initialization-and-opening.md#keyed-texts-join-ceremony-and-actual-replacement-rule) connects `data/battles/entries/battle33/cs_beforebattle.asm:join ALLY_FRAYJA` through JoinForce. | No additional four-recruit scene investigation is justified by the old partial label. F22 is not a Battle22-completion gate. Existing Map33 exits to34/67 and the accepted return selectors do not prove a natural late journey, collision access or four successful recruitments on one save. Keep those runtime/itinerary questions at their owners. |
| Early encounter initialization | [Encounter accounts](#encounter-omission-check) and the detailed notes below distinguish formation templates, live parties, activation and first dispatch through Battle25. | Natural arrival, a fixed first actor and every tactical action remain unproved. Check [current consumers](#cross-chapter-consumption-gaps) separately. |
| Town revisits | **Confirmed:** named changed populations already occur in the chapter owners, including [restored Pacalon/Frayja](./chapters/northern-travel-mitula/pacalon-return-frayja-and-battle31-admission.md#fresh-towncastle-lifetime-and-restored-population), the F22 Creed alternatives, Hub63 and late Yeel above. Pacalon's F530 selector changes the castle entity/event pointers while shared init tests joined22; it is a real selected return account, not just a first-visit label. | Do not reopen those selected returns. No full-map/state comparison was made to identify every other late NPC/chest/service variation. The residual census is intentionally unassessed: its state combinations and user outcome are not specified by this denominator. No concrete additional town chapter is recommended from that absence alone. |
| Generic services, promotion/equipment | **Confirmed:** [common menus](./presentation/common-menus.md#static-service-menu-state-machines) owns the complete built eight-source service state machines, including Church promotion selection/item removal/SetClass→Promote and Caravan Join/Depot/Item/Purge. Its [caller inventory](./presentation/common-menus.md#static-service-menu-state-machines) retains all69 direct transfers and selected bounded return observations. [Common stats](./party/common-stats.md), [field items](./world/field-item-effects.md) and [smith29](./chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md) retain their helper and local lifecycle boundaries. | No new generic service inventory is warranted by a town's call to ShopMenu/ChurchMenu/CaravanMenu. Original UI/service completion, persistence and unobserved callers stay Unknown; actual service implementation is a consumer task. This does not assert all equipment/promotions or every location's eligibility has been semantically exhausted. A future local account must name the omitted caller/state relationship. |

The Pacalon check uses `data/maps/mapsetups.asm:msMap 36`,
`map36/mapsetups/pointertable_530.asm`, `s1_entities_530.asm`,
`s2_entityevents_530.asm` and shared `s6_initfunction.asm` under
`data/maps/entries/`. The service check uses actual ShopMenu, ChurchMenu and
CaravanMenu selectors under `code/common/menus/` and their accepted complete
statement/caller owners, not filenames as evidence of service completion.

### Battle02 initialization through first dispatch

The [dedicated static account](./chapters/grans-opening/battle02-initialization-and-first-control.md)
now supplies the bounded deliverable selected by the remaining-gap review. Its
users are the content/engine maintainer and independent reviewer deciding which
original rules conversion must preserve under changed valid party state.
It includes every selected formation/AI-point/behavior row and the actual
fresh/suspended, refresh/load, activation/region/spawn, round and first-control
consumers. The four ally templates neither choose four fixed heroes nor scan
until four living actors are found: a dead active member consumes one of the
four member iterations without advancing the placement cursor; excess members
leave the active party.

### Battle03 initialization through first dispatch

The Battle03 [dedicated account](./chapters/grans-opening/battle03-initialization-and-first-control.md)
adds all twelve formation positions and six enemy rows without treating the
templates as joined members. Its first fresh region check cannot be triggered by
the actual ally formation south of region0; two enemies use inactive standby
while four15/15 enemies can enter ordinary AI. The bat's declared AI-use/drop
bits are masked by AddItem, and completed503 can upgrade enemy definitions through
the existing random-battle algorithm, including its unsafe airborne exclusion
scan. Before-program Yeel EGRESS assignment remains conditional on fresh entry
and clear453. None of this establishes natural state or an actual first actor.

### Battle04 opening through first dispatch

The [dedicated account](./chapters/grans-opening/battle04-initialization-and-first-control.md) connects
all5/8/3/1 operands and the complete before program to scene loading and later
combatant-derived rebuilding. Capture dialogue does not write capture status or
force defeat. Fresh ally positions cannot trigger any of the three regions,
including region2's slanted edge; two15/15 enemies bypass standby while the other
six use its actual predicates. Point0, ally0 and enemy128 are distinct order
targets. Battle04 misses the random-upgrade selector, even with504 set. Scene
Lemon does not become an enemy deployment or a required active member.

### Battle05 initialization through first dispatch

The [dedicated account](./chapters/grans-opening/battle05-initialization-and-first-control.md) connects
all6/8/1/1 operands and empty before/start hooks to actual party initialization,
CASTLE metadata, four equipped enemy definitions and the first conditional
dispatch. Six placements do not recruit Slade. Fresh ally positions cannot
trigger region0;128/134/135 use its special-order standby stop, while129–133
bypass standby through15/15. SENTRY8 has no follow-movement command despite
two stored FOLLOW_ENEMY0 orders; its ATTACK1 can still construct an attack
path. BLAZE1 availability is separate from first-action selection. Battle05
misses the upgrade selector even with505 set.

### Battle06 opening through first dispatch

The [dedicated account](./chapters/grans-opening/battle06-opening-and-first-control.md) connects all6/9/1/0
operands and the complete before scene/text to actual party initialization,
OVERWORLD metadata, Dark Cleric HEAL1 and equipped Galam enemies. Scene Slade
is not membership; scene soldier128 is not battle cleric128. Before writes407,
while victory writes506. Fresh ally placements trigger no region0; five15/15
enemies bypass standby, while cleric128's special-order stop differs from the
three NONE/0/15 enemies' conditional local movement with STAY. HEALER3 is not
HEAL level3; its stored FOLLOW_ENEMY1 binds129's live position. Battle06 misses
the random-upgrade selector even with506 set.

### Battle07 opening through first dispatch

The [dedicated account](./chapters/grans-opening/battle07-opening-and-first-control.md) connects all7/10/4/1
operands and the complete28-key confrontation to Map58/TOWER_INTERIOR metadata,
actual party and combatant-derived rebuilding. Seven templates do not recruit
Kiwi. Before clears83 only if executed; scene133–135 are Galam-sprite actors,
not a Dark Smoke spawn mechanism. The actual completion-gated neutral table
loads five HP0 actors independently of the before aliases. Fresh ally positions
trigger no region; six15/15 enemies bypass standby, while two NONE/region
Smokes permit conditional local STAY movement and two special-order followers
stop until activation. Follow orders bind live129/133/136; point0 is unused.
Dark Smoke AGI13+128 supplies extra round entries, with DISPEL SUPPORT separate
from physical silence prowess. Battle07 misses the actual upgrade selector.


### Battle08 initialization through first dispatch

The [dedicated account](./chapters/eastern-parmecia/battle08-initialization-and-first-control.md) connects
all13/11/4/1 operands to Map72 area`(1,32,32,30)`, actual joined/active/dead
membership and capacity, refreshed enemies and one F508-gated HP0 worker.
It reuses the complete35-command before owner, preserving F6/HP-aware Kiwi
relocation and actual speaker130, and leaves all outcomes/construction with
their existing owner. Thirteen templates neither recruit thirteen members nor
replace general JoinForce's below12 active rule. F508 enables the actual random
upgrade selector at effective level18 for ordinary inputs; per-slot category,
bounds/exclusions/retry and RNG precede definition copy, not every round.

All thirteen fresh positions miss all four sloping regions under the original
integer projection/CCR branches. Six assigned-region special-order enemies
stop on inactive standby; five15/15 enemies bypass it. Point0, enemy128 and
ally0 are distinct destinations. Primary/secondary activation does not itself
swap orders; dead-follow promotion and NONE have their actual consumers.
No fixed first actor, natural party, substitution, region crossing or all-action coverage follows.

### Battle09 initialization through first dispatch

The [dedicated account](./chapters/eastern-parmecia/battle09-initialization-and-first-control.md) connects
all12/11/2/0 operands to Map69 area`(0,0,48,32)`, actual membership/refresh,
empty hooks and no neutral population. Peter F7 joined, conditional F39 active,
combatant AI bit2 and F67 follower have separate producers/consumers; templates
and map following establish no natural party or first actor. F509 enables
per-slot upgrades from ordinary effective level19, with actual categories,
bounds/exclusions/shared retry/RNG before definition copy. Both Bat slots use
the airborne count0 scan defect; no safe substitution result is invented.

All twelve fresh positions miss both ordered regions under signed integer
projection/CCR. Region-assigned NONE permits conditional local standby movement;
non-NONE follow stops inactive standby; three15/15 enemies bypass it. Live enemy128
and ally0 remain distinct from nonexistent point0; first dispatch is conditional
player/AI/no-action with correct opponent-control polarity.

### Battle10 initialization, first dispatch and Power Ring custody

The [dedicated account](./chapters/eastern-parmecia/battle10-initialization-and-first-control.md) joins
complete12/12/3/1 to Map70 area`(0,0,32,32)`, actual party/refresh, empty hooks,
no neutral and independent410/460/510/88. May8/40/HP/AI/transient following and
Peter7/39/AI/follower67 stay separate from templates. F510 upgrades begin at
ordinary effective level20; actual category/bounds/exclusions/retry/RNG precede
definition copy. All three Bat rows retain the unsafe airborne count0 scan.

All12 fresh positions miss three ordered regions under integer projection/CCR.
Assigned point/follow orders stop inactive standby; NONE permits conditional
local movement; five15/15 enemies bypass it. Point0(17,25), live137/134 and ally0
are distinct; set6 has no MOVE_ORDER while sets7/9 attempt their actual streams.
First dispatch remains conditional player/AI/no-action, without a fixed actor.
Witch129's successful AddItem masks declared Ring EQUIPPED/drop bits and returns
unequipped19, so no fresh Ring ATT+5 or automatic support use follows. Conditional
action-drop requires actual held19/targetDies/ally actor/enemy129, once-bit4 and
recipient capacity; dead/full recipient uses Ring RARE deals, with saturation.
This is neither generic death cleanup nor an automatic victory reward.

### Battle11 initialization, regions and first conditional control

The [dedicated account](./chapters/eastern-parmecia/battle11-initialization-and-first-control.md) joins
complete12/10/4/1 to exact Map48 trigger15,26/crop27×32, row11-before25,
independent411/461/511/88, actual party/healing/refresh and scene-to-battle
reconstruction. Existing admission owns all34 opening records/seven texts and
Plane-B; outcomes/Polca remain with the adjacent owner. Scene Peter/three enemies
and old-man following do not establish battle members or a fixed natural party.

The real random list omits11: its upgrade entry restores the original definition
before level/category/exclusion/RNG processing even with511 set. All placement
items are NOTHING, and the independent drop table has no11 entry. Hobgoblin's
Middle Axe/LEADER14 is neither special loot nor a leader-death victory rule.
All12 fresh positions miss four ordered regions under integer projection/CCR.
Three15/15 enemies bypass standby; assigned follow stops it, assigned NONE allows
conditional local movement. Fixed point0(15,4), live128 and ally0 differ. Set6
has no MOVE_ORDER; set7 NONE first fails MOVE_ORDER1 then tries its remaining
stream; sets9/14 reach their actual modes. First actor/control remains conditional.

Natural state, actions, darkness, timing and persistence remain Unknown.

### Battle12 initialization, dual regions and first conditional control

The [dedicated account](./chapters/eastern-parmecia/battle12-initialization-and-first-control.md) joins
complete12/12/4/1 to sole Map52 wildcard/crop32×32, independent412/462/512/88,
empty dispatch hooks, actual party/healing/refresh and rebuilt battle entities.
The four searching-scene NPCs and Peter/follower states do not establish the
battle roster. Existing admission and leader-outcome/Bedoe owners retain their
scope. The random list and special-drop table omit12; no512 repeat substitution
or Battle10 airborne upgrade processing follows.

All12 fresh positions miss all four ordered regions by actual integer projection/
CCR. Cloud129 uses1/3, Witch131/Hobgoblin137 use0/1, three others2/15 and six
use15/15. Primary hits win; secondary hits set both bits and remain sticky.
NONE standby can construct local movement. Fixed point0(22,8) and live128 differ;
sets0/2/6/7/14 reach conditional control. Monk HEALER3 is commandset2 with HEAL2
and BLAST1, not HEAL3; its actual AI selects HEAL1 while testing the unmasked
HEAL2 operand's5 MP cost. Weapons, spell getters, prowess, difficulty and no-drop
consumers are explicit, without a fixed first actor or performed action.

### Battle13 actual party, neutral entity and first conditional control

The [dedicated account](./chapters/eastern-parmecia/battle13-initialization-and-first-control.md) connects
complete12/16/3/1 and sole Map13 wildcard/crop32×32 to independent413/463/513/88,
empty hooks, actual party/healing/refresh and scene-to-battle replacement.
Gerhalt F9/conditional41 still needs active capacity/life/placement; Peter's
Volcanon join plus selector0 clears only AI bit2, conditional on that producer
being reached. Luke's F513-gated neutral159 at16,13 has max/currentHP0 and neutral
bit3, independent of ally10 membership or F75 following. Its separate physical
entity is written to mapping offset31, while fresh combatant159 mapping63 staysFF.
It is no seventeenth ordinary enemy or guaranteed deployed Luke. Admission and aftermath/later join
retain their own complete scenes and endpoints.

The random list and independent drop table omit13. Six full base definitions
retain gear, resistance/prowess and BLAZE2/HEAL2/BLAST1; Black Monk's selected
healing helper returns HEAL1 while testing the unmasked HEAL2 operand's5 MP cost.
All12 fresh positions miss three ordered regions under72 triangle substitutions.
Same-region2/2 on134/136 hits primary first and does not select a secondary order;
138 is1/15/NONE. NONE permits conditional local standby movement, assigned follow
stops inactive standby, and five15/15 enemies bypass it. Point0(9,24), live128 and
live135 differ; all sets2/6/7/9/14 reach conditional control without a fixed actor.

### Battle16 Kraken SWARM, live orders and first conditional control

The [dedicated account](./chapters/southern-travel-creed/battle16-initialization-and-first-control.md) connects
complete12/11/0/0 and sole Map49 wildcard/crop30×30 to independent416/466/516/88,
actual party/healing/refresh and scene-to-battle replacement. The full intro,
raft/Luke producers and leader/outcome/Hassan boundary keep their own owners.
Random/substitution and independent special-drop tables omit16. Full definitions
Leg10/Arm59/Head87 retain resistance/prowess, no gear, AQUA1 and Head AGI153.
Head's unknownByte0 is not a replacement enemy ID.

Zero regions/points causes no polygon work or assigned-region activation, but
15/15 normal AI bypasses standby. Eight SWARM actors use the selected11-byte
threshold table; the three ordinary legs133/134/138 use set6 directly. ALLIES12
minus2 yields DBF10..0, exactly11 HP-only checks over128–138, fresh count0.
No undeclared phantom deaths follow from the generic wrong-subsection comment.
Damage bypasses waiting; full healing can restore it. STAY/empty movement and
normal-path tested-cache clearing are distinct. Complete15/6 streams consume
live135/131 arm orders conditionally; ordinary AQUATIC water costs and special
Kraken approach costs differ. Head's two round entries do not guarantee first
action/control. No natural state/actor/target/action is asserted.

### Battle17 repeat upgrades, live follows and first conditional control

The [dedicated account](./chapters/southern-travel-creed/battle17-initialization-and-first-control.md) connects
complete12/14/2/0 to ordered Map69 row9-before17, crop0,31/30×32 and independent
417/467/517/88. Existing Hassan/random-zone/raft/Rohde/outcome owners keep their
boundaries. Twelve templates differ from actual joined/active/dead/capacity/HP/
AI/gear refresh; intermediate status differs from final equipment-derived CURSE.
All fourteen enemy rows and six complete definitions retain gear/spells,
resistance/prowess and movement, without performed-action claims.

F517 admits actual level/category/RNG selection before definition copy.
BRASS_GUNNER Launcher60 explicitly selects melee0..35, with eligible ordinary
candidates60..185 failing signed bounds and returning60 after two draws. It is
not an archer-table upgrade. Gargoyle FLYING count0 reaches the unsafe65,536-byte
exclusion scan; no guaranteed base or successful substitution is invented.
The independent special-drop table omits17; added NOTHING preserves base gear.

All48 finite triangle substitutions miss both regions. Only135/136 assign0;
unassigned1 still participates in region testing/cache. Those two assigned
ally0 follows stop in inactive standby; the other twelve15/15 enemies bypass it.
Live ally1 on128–130 differs from template1/point1;131/132/135/136 use ally0,
and139 follows live141. Complete0/2/6/7 streams distinguish stored follows from
actual MOVE_ORDER consumers:0/6 have none. Monk's selected HEAL2 input can return
HEAL1 while checking5MP. Base round/control and repeated definitions remain
conditional; there is no fixed first actor, action or usable-input promise.

### Battle18 Taros equipment, regions and first conditional control

The [dedicated account](./chapters/southern-travel-creed/battle18-initialization-and-first-control.md) joins
complete12/14/5/0, Map12's wildcard row and independent418/468/518/88 to actual
party/refresh, seven full base definitions and conditional first control.
Entry/warning/before, sword/Rohde producers and outcome/Caravan owners retain
their scope. There is no repeat upgrade. The fresh HP0 neutral159 declaration
writes lookup31, while logical159 reads63; a sprite is not a working mapping.

All96 triangle substitutions miss all five regions, including type3 triangles
and region2's negative projection. Primary-first activation/cache and NONE
versus live-follow standby differ from the seven15/15 actors. Complete2/6/7/9/14
streams retain live128/137/ally0 follows. Taros's LEADER prepass precedes MOV0
and reads the absent point0 through spriteset19's12/15 header. Equipped110 can
select BOLT2 item use without learned spells/MP cost or enemy breakage; that is
not a performed cast. Monk's HEAL2 input retains the HEAL1/check5MP behavior.

The initial script requires Bowie0, ATTACK, target type88 and equipped61;
F112 and the damage toggle have separate lifetimes. Double retains the toggle;
counter resets it, but actual swapped-pointer validation excludes Taros-origin
attacks, so no ordinary bypass follows. Sword loot needs actual held110,
ally-caused target death, range32 zero and clear once-bit24 before removal and
inventory/rare-deals handling. Two Taros entries do not fix actor order or loot.

### Battle19 repeat selection, Shining Ball and first conditional control

**Confirmed:** the [complete account](./chapters/southern-travel-creed/battle19-initialization-and-first-control.md)
joins Map68's sole wildcard19/crop5,19/48×32 and independent419/469/519/88 to
actual party/final-CURSE refresh and12/15/3/1. The Caravan and outcome/village
owners retain scenes, travel/request and return boundaries. Six full definitions
include Orc12, High Priest79 and Dark Madam70 with real gear, HEAL3/BLAST2/FREEZE2,
resistance/prowess and movement/priority versus row activation. F519 selection
starts at E29 and uses original movement/category/bounds/exclusions/retry/RNG;
Launcher is melee fallback, Gargoyle count0 remains unsafe. Base stats/turns do
not establish a repeated roster.

All72 signed-projection/CCR triangle substitutions miss. Tested cache differs
from persistent flags; primary1/0/2 assignment, eight15/15 actors and NONE versus
live-follow standby differ. Declared point0(14,19) is valid; live128/133/135/139/140
and exact2/6/7/9/14 streams retain short-circuit/dead-target conditions. High
Priest HEAL3's current local input`$80` uses erroneous keys C0/A0/80, costs20/3/10
and nonself≥11MP promotion. The selected entry is written before station lookup;
failure carries downgraded`$40/$00` to later candidates, with HEAL1/check5 or3MP and
no further nonself promotion. Learned slots stay unchanged; a new HEAL command
rereads them. PR1245's original16f4233a mechanical PASS and the independent P2
that found this lifetime remain preserved. Slot129's successful AddItem masks
6010→0010; earlier equipped Power Stick also stops the attack-item getter before
Ball. Conditional use consumes a reached Ball slot; independent battle19/row1/
item16/bit6 requires actual target death/held item, no drop RNG, removal and
living-actor capacity or RARE-deals fallback. Leader sweep is not action loot.
No first actor/action, natural Ball use/drop or victory trajectory is established.

### Battle20 Harpy SWARM, neutral Elric and first conditional control

**Confirmed:** the [complete account](./chapters/southern-travel-creed/battle20-initialization-and-first-control.md)
joins sole Map51 row20/crop18×26 and independent420/470/520/88 to actual party,
final-CURSE refresh and12/12/0/0. The approach/request, outcome/recruitment and
Elric passage owners retain their boundaries. All24 records and five complete
Harpy44/Madam70/Priest79/Orc12/Launcher60 definitions retain gear/spells,
resistance/prowess and movement. Random-upgrade and special-drop tables omit20.

Zero regions return before geometry/cache/assignment work; all15/15 enemies
bypass normal standby and STARTING declares no wave. SWARM128/134/139 select
thresholds3/2/1; ordinary Harpies137/138 use6. ALLIES12−2/DBF10..0 tests only
HP128–138, omitting actual139 and neutral159; fresh count0. Damage bypasses the
gate and full healing may restore waiting. STAY/empty movement precedes normal
cache clearing/order work; temporary obstructions clear on every exit. Exact
2/6/9/15 streams and live131/129/133/136 orders retain dead-target promotion and
earlier-success short-circuits. No fixed point is selected. DISPEL's actual
SUPPORT/5MP/area-score≥2/station path and Priest's corrected candidate-local
HEAL3 downgrade differ from learned-slot descriptions. No actor/action is fixed.

F520-clear neutral159 hasHP0, X/Y6,6 and physical ENTNUM, but writes lookup31
while159 reads63/FF on fresh state. Its immersion/double-speed four-facing loop
does not establish rendered timing or Elric13 joined/active45/recruitment.
### Battle21 regions, repeat upgrades, item custody and first control

**Confirmed:** the [complete account](./chapters/southern-travel-creed/battle21-initialization-and-first-control.md)
joins sole Map67 row21/crop21,0/32×42 and independent421/471/521/88 to actual
party/final-CURSE refresh and12/12/4/0. Opening/outcome owners retain scenes,
leader sweep and return. All24 records and six full Skeleton17/Orc12/Harpy44/
Launcher60/Madam70/Priest79 bases retain gear/spells/resistance/prowess/movement
and Skeleton's ENHANCED field. All96 fresh signed-projection triangle cases
miss four exact regions; cache/tested flags, primary0/1/2/3 versus15/15, NONE
standby versus live128/131/135 and exact0/2/6/9 streams remain distinct.
Harpy names do not install SWARM. Learned DISPEL SUPPORT and candidate-local
HEAL3 require their actual filters, earlier success and station consumers.

F521 enables E31/category/bounds/exclusions/two-attempt upgrades. BRASS_GUNNER
uses melee and falls back; FLYING count0 remains unsafe. No repeated roster
is asserted. AddItem807F strips Herb2000 AI-use and Ring4094 equipped/drop
metadata; copied Sword/Stick remain equipped, added Ring is not and gives no
DEF+5. Actual item/HEAL/SUPPORT/attack filters and earlier-slot termination do
not establish automatic use. Separate target135 held62/once7 and129 held20/
once8 drops require an ally actor and action death; neither selected item
uses drop RNG. Removal, capacity/actorHP, Ring RARE deals, once-state and
conditional use/break/consumption/MP consumers do not guarantee loot.

### Battle22 chess SWARM, dual neutrals and first conditional control

**Confirmed:** the [complete account](./chapters/southern-travel-creed/battle22-initialization-and-first-control.md)
joins sole Map22 row22/crop9,0/30×30, independent422/472/522/88, empty hooks,
actual party/final-CURSE refresh and12/16/0/1. All28 records, point0(15,5) and
six full King89/Queen71/Bishop80/Knight14/Rook61/Pawn13 definitions retain raw
unknownByte (King0), spellPower, gear/spells/resistance/prowess/movement/AI and
refresh effects. No random upgrade/special drop or hidden/region wave selects22.

Zero regions returns before geometry/cache mutation;15/15 permits ordinary AI.
Actual SWARM132/133/135/136/137/138/139/141/142 use1/3/1/3/6/6/1/3/3. Bishop131's
table6 does not gate HEALER4. ALLIES12−2/DBF counts onlyHP0 on128–138, omitting
five actual enemies139–143. Fresh count0, damage bypass and re-healed wait remain
conditional; wait precedes normal cache clear/order promotion. Exact2/3/7/9/14/15
streams distinguish HEALER3 MOVE2 from HEALER4 MOVE1. Valid King point0 and live
128/137/136/132/134 differ; Bishop131 can promote secondary128. Learned HEAL3
retains candidate-local80→40/00 behavior; BLAZE/FREEZE/BLAST and copied equipped
gear require actual usability/MP/effect consumers. KingAGI161 gives ordinary33
plus extra score, independently of leadership/SWARM; no first actor is fixed.

F522-clear neutral159 Ponpei/158 Maid receiveHP0 and distinct physical cursors;
predecrement writes31/30 differ from ordinary readers63/62. They are not King128
or party members; both round and SWARM exclusion reasons remain explicit.
### Battle23 region activation, AQUA2 and first conditional control

**Confirmed:** the [complete account](./chapters/southern-travel-creed/battle23-initialization-and-first-control.md)
joins sole Map27 row23/crop23,14/27×16 and independent423/473/523/88 to empty
hooks, actual party/final-CURSE and12/12/1/1. All24 records/306bytes, point0(22,3)
and full ordinal Willard90(raw0)/Rat15/Ooze16 definitions retain stats, resistance,
prowess, spellPower, four items/spells and actual difficulty refresh. All copied/
row items are NOTHING. Random-upgrade, special-drop and neutral tables omit23;
halfEXP selects1 and after-leader positioning5, separately from timer44.

All24 signed-projection/CCR triangle substitutions miss region0's exact
(9,0),(9,15),(26,15),(26,0). Tested misses, persistentF90, normal AI cache reset
and later/saved positions remain distinct; extra160 is the conditional deals
alias, not another enemy. Assigned0/15 actors131–136 differ from six15/15;
NONE136 can build standby movement, while assigned live follows131–135 cannot.
Raw0 follows live ally0, not point0/enemy128;129/130 follow128 and138 follows137.
Complete6/7/9/14 streams retain prepasses, dead-target promotion, no MOVE_ORDER
on6 and earlier-success conditions; no SWARM/hidden wave/region script is selected.

Ooze learns AQUA2/`$68`, MP0/range1–1/radius0/power15/BUBBLE_BREATH variation2,
TYPE_ATTACK without AFFECTEDBYSILENCE. Ordinary enemy usability retains level2
atMP0; confused/ally whitelist excludes AQUA. Full`$68` stored in ATTACK_COMMAND_SPELL
misses exact`$28` AQUA1 shortcut: with spell/physical candidates RNG6 selects spell
on2/4, otherwise physical; spell-only still draws. Priorities/stations/paths and
earlier order success remain necessary. Willard enhanced has no learned spell.
Willard165 gives ordinary37/extra30 bases, not a fixed first actor or usable input.

### Battle24 initialization, regions, spells, items and first control

**Confirmed:** the [complete account](./chapters/northern-travel-mitula/battle24-initialization-and-first-control.md)
joins ordered Map72 admission, crop1,32/32×30 and independent424/474/524/88 to
empty hooks, actual party/dead/capacity/final-CURSE, terrain/background and
12/16/3/1. All28 records/378bytes, three exact type4 regions and point0(25,7)
remain separate from live128/134/140/ally0. Full ordinal81/62/17/45 definitions
retain raw bytes, ENHANCED99, level/stats/resistance/prowess, gear, four spells
and actual difficulty/equipment refresh. No24 neutral, SWARM or leader-cleanup
condition is selected; halfEXP1/after-position5/timer44 stay distinct.

All72 signed-projection/CCR triangle substitutions miss. Tested misses versus
persistentF90–92, primary-first/sticky-secondary activation, secondary NONE,
ten assigned actors versus six15/15, local NONE standby and live-follow
nonmovement retain their predicates. Exact2/6/7/9/14 streams/prepasses,
dead-follow promotion and earlier success do not invent a fixed pursuit.
F524 selection starts at ordinary E34, uses original mover categories/ranges,
signed bounds/exclusions and one retry; airborne count0 overread does not
promise termination or a repeat roster. Row fields survive copied-definition
changes, so original spells/gear/current stats are conditional on selection.

Bishop AURA1 uses7MP, radius1 area priorities and range0–3 station selection;
incoming local key01 stays01 across failed stations, unlike mutable HEAL3.
BLAST3/BLAZE3 retain affordable known ranks/full packed keys, RNG categories,
targets/stations and later enhanced-effect boundaries. Learned BOOST2 passes
TYPE_SUPPORT but fails SUPPORT's early exact MUDDLE2/DISPEL gate. Authored
Herb2000/6000 and Blizzard6011 lose AI/drop bits through AddItem807F. Copied
weapon can terminate attack-item search before slot1. Conditional use keeps
actual range/MP/consumption distinctions; independent slot135/133/140 held17/0,
once9/20/21 and remove/receipt/rare-deals order do not grant loot from table shape.

### Battle25 regions, live follow chains and first conditional control

**Confirmed:** the [complete account](./chapters/northern-travel-mitula/battle25-initialization-and-first-control.md)
joins Map48's exact11/25 triggers, selected crop28,0/32×32 and independent
425/475/525/88 to empty hooks, actual party/final-CURSE, terrain/CAVE background
and12/15/3/0. All27 actors/364bytes and full ordinal18/81/45/62/17 definitions
retain raw/spellPower/level/stats/resistance/prowess, four items/spells, mover/AI
and actual difficulty/equipment refresh. F525 cannot enable random upgrades;
no25 neutral/region program/point/LEADER/SWARM is selected. HalfEXP1,
after-position5 and timer44 remain separate.

All72 signed-projection/CCR triangle substitutions miss three exact regions.
Tested misses versus persistentF90–92, equal1/1 primary priority/sticky-secondary,
ten assigned versus five15/15 actors and conditional160 alias remain distinct.
Inactive assigned non-NONE follows stop standby; NONE allows local movement.
Live129/130→128,131→132→133,138→139 and141→142 use current immediate-target
positions, not fixed points/physical IDs. Exact2/6/9 streams/prepasses,
dead-target promotion and earlier success do not fix tactics. Demon130's
HEALER3 grants no TYPE_HEAL spell or item.

Dark Soldier ATTACK1 passes TYPE_SUPPORT getter but fails early full-word
MUDDLE2/DISPEL gate before MP/targets/station, as does BOOST2. AURA1 retains
7MP/area priority/local01/station; BLAST3/BLAZE3 retain full-key affordable
rank/category/station/effect boundaries. Large Axe is adjacent ATT+25;
copied equipment and AddItem807F-masked Herb2000/6000 have different permissions.
Weapon NOTHING getter termination, conditional Herb use/consumption and
independent133/142 held0 once22/23 no-RNG action drops require actual
actor/death/inventory/once/remove/receipt/capacity/deals order.

## Verification boundary

Check chapter links and incoming anchors against the [source ledger](./source-coverage.md),
design overviews and campaign handoffs. Compare producer IDs, root selection,
reader pins, program dispatch and outcome handling at the cited revisions.
Preserve original Unknowns and historical failures. Follow the
[repository planner](../../remake/docs/development-and-verification.md#repository-planner)
on a clean commit with public inputs. This documentation check adds no runtime observation.
