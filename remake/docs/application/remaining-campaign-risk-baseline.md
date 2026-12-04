# Remaining campaign from the Caravan landing

The [remaining campaign](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1818)
has two current boundaries. The [formally selected pair](battle31-pacalon-return.md#formal-selected-pair)
reaches Battle31 and a controllable rain-state Pacalon return. Accepted private chapters extend
through the south Map53 exit, the Map77 zone and the Red Baron opening. In a separate managed
session, Bowie moved and chose Stay before one `DebugWinBattle` started the normal victory
program. Lemon left at (35,64). The party returned to Map77 and walked one tile. Repeat victory
with F537 held skipped the scene. Paid EGRESS returned control at Roft's recorded church.
[Lemon and the field return](battle37-red-baron.md#lemons-departure-and-return-to-map77)

Managed local starts cross the Map77/66 border in both directions and follow Map66's Y9
request through Geshp's opening and the first action menu. A standalone Battle38 session
reveals three hidden rocks and returns control after an explosion. From a separate start,
controlled Battle38 victory plays Geshp’s aftermath and restores Map66 walking. A completed
repeat skips the scene. Paid EGRESS and leader defeat return to Roft. A separate
Battle39 start loads the Ancient Shrine approach and returns control after the Hydra attacks.
From a local start, the Y28 step selects Battle39 and plays the full opening through the first menu.
Separate managed cases return to walking on Map66 after controlled Battle39 victory and at Roft after
paid EGRESS or leader defeat. Local Map41/42 sessions carry the received Force Sword through the opening of Devil's Head and Lemon's join. The open head admits Map28. Local starts cover both falls, doors and return to Map41. The northern door admits Map54, plays Odd Eye's opening with F440 held and reaches the first menu. Standalone Battle40 returns control after a White Dragon strikes Bowie. [Odd Eye](battle40-odd-eye.md)
[Geshp](battle38-geshp.md) · [Ancient Shrine approach](battle39-ancient-shrine.md)

The [campaign feature trace](../capability-status.md#campaign-feature-trace) gives the
verification level for each handoff. Battle32 has native Jaro, battle and field save/cold
Continue witnesses. Moun has managed victory and restored-town sessions, plus native observations
of the opening. The Nazca, Roft and Prism Flowers chapter owners distinguish managed travel and
debug-triggered victories from observations of individual adapter operations. A natural
consecutive journey from Pacalon to the Red Baron remains **Unknown**.
[Late-campaign writers and consumers](../content/campaign-flags-late-campaign.md)

The Battle31 selection retains Battle30's limited cold-battle identity and observer failure,
Battle31's failed third observer attempt, and the Map36 crash after cold Continue and ordinary
Quit. The crash cause remains **Unknown**. Readback of the original product saves against the
selected inputs was managed. The Battle31 owner identifies its rollback pair and compatible
saves. [Battle30](battle30-mitula-shrine.md#shrine-implementation-and-verification-boundary-2566) ·
[Battle31](battle31-pacalon-return.md#formal-selected-pair) ·
[Map36 shutdown](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)

## Starting a chapter slice

Implementation uses **Standard** rigor by default. Use High for a named coupled release or
material persistence risk. Main-gate prepares the Issue, settles the ordinary entry, affected
behavior and minimum acceptance, dispatches directly, then independently reviews the frozen
delivery. At acceptance it checks the chapter owner, flag index, capability trace and current
risk against the result. Formal package selection is a separate integration decision.
[Task ownership](../../../docs/operations/github-project-governance.md#mainline-stubs-and-the-dispatcher) ·
[Minimum feature acceptance](../development-and-verification.md#minimum-sufficient-feature-acceptance)

Use the [chapter implementation checks](../../../docs/operations/github-project-governance.md#design-driven-remake-issues)
against the current [role selection](../content/metadata/selection.json). Name the ordinary
action that enters the slice, the selected setup or encounter and the first affected action after
the scene or return. When a flag changes within a visit, check the next affected action in that
same visit. Use a fresh entry or return to check a selector that runs at admission.

Start with a compatible, disposable predecessor when it supplies the needed state. Otherwise use
the [campaign flag and chapter tables](../content/campaign-flags.md) and the
[current pre-session start](../verification/debug-port.md#preparing-a-progression-start) to
prepare legal party, custody, resources, position and story conditions together. Drive the
ordinary trigger from there and label the prior history as controlled. For a persistence claim,
use a save-eligible start, the current ordinary Save route for that state and its applicable
cold Continue path. Report an explicit debug load as such. Record the actual start, exercised
action, resulting control and any save that the next slice can use. Historical regional slots
and key bindings describe earlier observations.

## Caravan landing continuation witness

**Confirmed** through ordinary English and Simplified Chinese play. The post-Taros `taros-shrine` slot starts at Map12 (11,8). The party can board on Map69, drive west, land at Map68 (57,27), walk left and save at (56,27) under `southwest-parmecia`. A fresh process continued there and reboarded. Both snapshots retained eleven members, three living, their equipment and resources, 9,174 gold, F64/F65 and the raft moored at Map69 (28,55). Those values identify this witness. A different legal party must carry its own values forward. [Taros victory](taros-caravan.md) · [Walking, driving, Save and Continue recipe](caravan-travel.md) · [Historical field save selection and reconstruction](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/43ada325c14b860cb10aa219e4d6179986b36f44/remake/src/Sf2.Remake.Application/Gameplay/Sf2/Sf2OpeningRestore.cs)

Controlled comparisons exercised vehicle selection with a different berth and with each F64/F65 combination. The authored Jaro observations exercise combatant transfer and outcome handling. The [later Battle32 native chains](battle32-jaro-moun-approach.md#preserved-results-and-native-closure) exercise the private caller from controlled starts. The earlier Caravan-only package marks Battle19 unavailable, records the village tile as a warp frontier and omits Map23. The [Battle19 chapter package](battle19-village.md) supplies both routes. To reproduce that check in the Caravan recipe's `campaign01/world.json`, select `world.maps` by `id`, then inspect Map68's `battle`, `events` and `layout[y][x]`. The [campaign selection](../../content/private/pre-voyage-opening.json) and [encounter producer](../../../src/sf2tool/remake_exploration_battles.py) own the input boundary. [Vehicle comparisons](caravan-travel.md#saving-and-returning-to-the-raft) · [Jaro conversion](../capability-status.md#authored-jaro-conversion-agreement) · [Jaro victory](../capability-status.md#authored-jaro-victory-agreement)

## Chapter handoffs

The original column describes **Confirmed** static selectors at the named sources. The remake
column gives the delivered player action or the next unresolved handoff. Chapter owners retain
the start and end of each actual run.

| Stage and player goal | Original dependency | Remake handoff and remaining scope |
| --- | --- | --- |
| 1 · Land, visit Elven Village, help Elric and consult Creed | Map68 branches independently to Map23 and Battle19. Elric opens the way through Fairy Cave. The Fairy, recruit offer and Oddler departure at Creed have separate conditions. [Pond and cave](../../../docs/research/story-content-coverage.md#elven-village-harpy-pond-and-fairy-cave) · [Creed choices](../../../docs/research/chapters/southern-travel-creed/creed-return-fairy-and-recruitment-choices.md) | The two bilingual histories proceed through the village/battle fork, Fairy Cave, Desktop, Floor World, Willard, restoration and consultation. They leave Creed with different recruited companions and reach the mine exterior. The English history finishes its outstanding Battle19 on the way. [Feature trace](../capability-status.md#campaign-feature-trace) · [Recruitment](creed-recruitment.md) · [Stage 1 save audit](../evidence/creed-stage1-engine-save-audit.md) |
| 2 · Open North Cliff, meet Mitula and revisit Pacalon | The Cannon and Dynamite open the cliff. Battle30 completion selects rain-state town and castle setups. The castle offer sets Frayja following and arms Battle31. [Cliff](../../../docs/research/chapters/northern-travel-mitula/north-cliff-opening-and-rohde-recruitment.md) · [Rain and returns](../../../docs/research/story-content-coverage.md#tristan-mitula-and-restored-rain-returns) | Selected content includes the north road, bridge, Tristan and its caves, shrine exterior/interior, optional Taya/Skreech, rain-state services and Battle31. Fixed castle retreat preserves the saved church. Frayja still follows on the controllable Pacalon victory return. [Battle29](battle29-mitula-exterior.md) · [Rain visits](battle30-mitula-shrine.md#rain-return-implementation-and-acceptance-2573) · [Battle31](battle31-pacalon-return.md#formal-selected-pair) |
| 3 · Reach Moun, fly the Nazca ship and continue on Grans | The Map74 zone reads F527/F811/F532. Jaro's conversion, Frayja's recruitment and Zynk's following have separate lifetimes. Actual Orb custody and F836 gate departure. The crash arms Battle36. The Red Baron zone on Map77 reads F537. [Moun](../../../docs/research/story-content-coverage.md#moun-jaro-and-the-nazca-approach) · [Ship to Roft](../../../docs/research/story-content-coverage.md#nazca-ship-optional-dojo-and-roft) · [Grans return](../../../docs/research/story-content-coverage.md#grans-return-prism-flowers-lemon-and-geshp) | Candidate chapters cover Jaro, restored Moun, the Orb and post-crash Map75 return, Dojo/Sheela, Mud Men, Roft/Zynk and the Prism Flowers field return. Controlled Battle37 victory restores Map77 walking after Lemon leaves. Local field starts cover both Map77/66 scrolls and the Map66 zone through Geshp’s first battle menu. A controlled victory returns walking control on Map66 after the aftermath. A separate Y28 step reaches the first Battle39 action menu. Controlled victory restores Map66 walking, while paid EGRESS and leader defeat return to Roft. The remaining stage goal is to reach the shrine from an inherited late-Grans save. [Chapter-by-chapter evidence](../capability-status.md#campaign-feature-trace) · [Battle37 return](battle37-red-baron.md#lemons-departure-and-return-to-map77) |
| 4 · Defeat Zeon, return to Granseal and see the credits | The Force Sword route leads through Devils Head and the tower. F443 and a later Map59 scan can admit Battle43 after Battle42. Victory admits the ending, sealing, later town and chamber choice, credits and finale. [Final tower](../../../docs/research/story-content-coverage.md#force-sword-devils-head-and-the-final-tower) · [Epilogue](../../../docs/research/story-content-coverage.md#epilogue-credits-and-the-hidden-battle) | From controlled field starts the party obtains the Force Sword, opens Devil's Head and recruits Lemon. Inside Map28 local starts cover the two falls, northern door and southern return. At the northern door a local party with the Force Sword reaches the complete Odd Eye opening and first menu. Standalone play covers ordinary combat. Both region programs return control with the changed Map54 layout. The outcome, Map56, credits, completion storage and post-credits behavior remain open. [Odd Eye](battle40-odd-eye.md) Final campaign acceptance follows an inherited party to credits, checks completion after restart and records the separate bonus disposition. [Force Sword and Lemon](battle39-ancient-shrine.md#the-force-sword-and-devils-head) |

## Risks in blocking order

| Player boundary | Evidence available and unresolved check |
| --- | --- |
| 1 · Settle Battle40 and resume the campaign | Controlled Battle39 victory returns to Map66. Paid EGRESS and leader defeat return to Roft. From local field starts the party can receive the Force Sword, open the head, recruit Lemon and walk again. The labyrinth restores walking after either fall and returns the party to Map41. The northern marker admits Battle40 with F440. All 29 opening lines and the temporary layout restoration precede the first action menu. A [separate Battle40 start](battle40-odd-eye.md) reaches the next battle menu after a White Dragon strike. Both region scenes change the active board and reach another player input. A native run observes the first scene and its returned action menu. Continuous travel from Geshp’s return, natural victory and drops, native beam presentation and save inheritance remain open. [Labyrinth](battle39-ancient-shrine.md#inside-devils-head) · [Force Sword and Lemon](battle39-ancient-shrine.md#the-force-sword-and-devils-head) · [Battle39 settlement](battle39-ancient-shrine.md#battle39-settlement-and-walking-control) · [Geshp outcome](battle38-geshp.md#geshps-aftermath-and-return-to-map66) |
| 2 · Extend the selected campaign beyond Battle31 | Keep each candidate's actual gameplay/catalog pair, affected reader bindings and evidence tier explicit when selection advances. The selected pair supports its named saves. Roft Record has managed coverage, with Roft cold Continue and inherited later campaign saves still **Unknown**. [Selection and rollback](battle31-pacalon-return.md#formal-selected-pair) · [Roft](battle35-roft-return.md#roft-on-foot) |
| 3 · Carry a changed force, items and progress through later Grans | Moun and Roft distinguish physical following, joined, active and restored populations. Follow the remaining route with the state its next caller reads. Battle35's occupied Mud Man and completed-entry upgrade timing, natural late drops and unobserved defeat/Wing paths retain their individual boundaries. [Party and story states](../content/campaign-flags-late-campaign.md) · [Battle35 repeat sampling](battle35-roft-return.md#completed-re-entry-and-hidden-upgrade-sampling) · [Battle36 returns](battle36-prism-galam.md#battle36-victory-and-paid-retreat) |
| 4 · Read, act, save and return on the actual client | Inspect changed controls, text or presentation at the affected native consumer. A managed receipt establishes only its named rules, selections or codec restore. The Map36 Quit crash and Battle32 ObjectDB warnings remain separate from the observed gameplay. [Bilingual consumers](../capability-status.md#bounded-bilingual-localization) · [Map36 issue](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577) · [Battle32 native results](battle32-jaro-moun-approach.md#preserved-results-and-native-closure) |
| 5 · Finish the game and restart | Continuous late-Grans travel through the tower, ending and restart remains a future player goal. Completion storage, a character save and admission to the bonus battle have distinct consumers. [Ending storage](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md) |

## Battle19 and the village fork

**Confirmed** from the pinned original source. The two entries have independent predicates. A walking attempt on a `$1400` marker invokes Map68's zone callback. Before first completion it requests F419 and a current-map reload. The wildcard battle row selects 19. Driving and landing have no such zone producer. Independently, the `$1000` warp at (48,30) requests Map23 (22,29), facing Right. It tests neither F419 nor F519. Map23 has no battle row and F762 selects its later population. The village savepoint (61,4), facing Up, belongs to a different return path. **Unknown** is the natural original traversal on a running console or emulator. [Walking and admission](../../../docs/research/chapters/southern-travel-creed/caravan-boarding-and-southwest-parmecia-travel.md#walking-zone-callback-and-battle19-admission) · [Village entrance and returns](../../../docs/research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#independent-map68-entrance-to-map23)

**Inferred** candidate inputs from the accepted package layout, suitable for the first ordinary attempt. From (56,27), tap Left 3, Down 3, Left 4 to (49,30). This crosses the dry river at (51,30) and lands at (50,30). Allow boarding and landing to settle. From (49,30), Left reaches the village warp without touching a walking zone. From the same fork, Up then Left 2 reaches the zone marker at (47,29). To reproduce the layout comparison, mask each selected Map68 layout word with `0x3C00`. The crossing is `0x3800`, the warp is `0x1000`, and the zone is `0x1400`. The [ordinary-input runs](battle19-village.md#from-the-landing) reproduced both branches. [Current controller](../../src/Sf2.Remake.Application/Runtime/Exploration/CaravanRuntime.cs) · [Accepted starting position](caravan-travel.md#from-the-shrine-road-to-the-far-bank)

### Historical Battle19 acceptance route

These checks describe the original Battle19 handoff. The [chapter results and reproduction route](battle19-village.md)
record the observations, original save inputs and scope.

1. Start from disposable copies of the unmodified shrine and landing slots. Give each branch and language a fresh save namespace. Follow the [shrine-to-bank route](caravan-travel.md) to check compatibility through the crossing, then cold Continue the landing copy. Record map, walking mode, facing, F64/F65, F419/F469/F519, counter, return town, berth, gold and actual force. Keep chapter predicates in content. Expand shared engine behavior only for a concrete failing consumer or a second chapter that needs it.
2. Take the village fork first with F519 clear. Read the entry state at (22,29) Right, check the default population for the inherited flags, walk to the south exit at Y30 and recover walking at Map68 (48,31), facing Down with F519 still clear. Stop this branch at usable arrival and return. This early route stops before village services and the later F762 cast. The [pond chapter](harpy-pond-approach.md) uses the independent western scroll. [Village population](../../../docs/research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#fresh-map23-population-init-and-conditional-control) · [Village exits](../../../docs/research/chapters/southern-travel-creed/elven-village-departure-through-harpy-pond-entry.md)
3. From the landing copy take the battle fork. Verify F419, first-start F469 and the actual deployed party against the 12 placement templates, 15 enemy rows, three regions and one point. Take an ordinary turn and win. Check the Orc in slot 128 and the leader-presence row for cleanup while Bowie lives. Slot 129's Shining Ball drop depends on custody and the defeating action. Check a grant only when its predicates hold. HEAL3 selection, range and the party's equipment must survive content admission. Record any unsupported action reached. [Formation, action and custody](../../../docs/research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md)
4. On victory expect F419 clear, F519 set and a fresh walking Map68. Predict the return from the first active member's final local position plus (5,19) and sampled facing, before the after-battle join. Compare that prediction, step once to settled saveable ground, use F10 → Save, quit and Continue in a fresh process. Compare the saved position and facing, names, active and joined members, HP/MP, packs and equipment, gold, flags, counter, berth and return town. Walk or reboard. Carry this slot to the next slice. A completed repeat has its own counter/RNG and level-dependent roster. It cannot certify a first victory. [Return rule](../../../docs/research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#victory-seed-and-fresh-southwest-parmecia-return) · [Repeat limits on the earlier route](desert-battle.md)
5. On separate ordinary attempts let Bowie fall and use paid EGRESS when available. Verify defeat restores Bowie and halves current gold (round down). Escape spends MP, or consumes the selected Angel Wing if testing that alternative. Both use the live return town, preserve the incomplete unlock and leave F519 clear. Check F469, the applicable raft reset, walking control and actual re-entry. A retained F419 can select Battle19 on a later Map68 admission before another marked step. Exercise a legal roster or equipment variation and both core languages. Record compact input/state and errors at each crossing. If an edit to a flag, position or inventory would be needed, retain the failing ordinary step and repair that dependency before advancing. [Loss and escape](../../../docs/research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md#defeat-or-escape-supplied-savepoint-and-raft-effects) · [Earlier ordinary failure paths](taros-caravan.md)

## Optional content and ownership

- **Stage 1.** [Rick’s Hassan Talk and deployment](hassan-rick-recruitment.md) are playable through ordinary battle action and cold Continue. The optional [untimed Fairy Woods challenge](fairy-woods.md), #2470, binds Map24/Battle44 invitation, hidden enemies, ordinary battle and returns. Its controlled acceptance does not establish a natural whole-campaign history. Timers and best records remain deferred to #2471. [Creed's initial offers/refusals](creed-recruitment.md) have ordinary native coverage, with F22 alternatives covered by controlled engine behavior. Later natural F22 revisits remain outside the recruitment observation. The [post-Creed F762 village visit](battle19-village.md#return-after-creed) has separate current-package coverage from a legal controlled predecessor. [Trial source](../../../docs/research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md) · [Optional branch inventory](../../../docs/research/story-content-coverage.md#optional-content-and-branches)
- **Stages 2 and 3.** The selected shrine and Tristan visits support optional Taya and rain-state Skreech under their distinct guards. Later candidates include the Moun Arm pickup, Dojo/Sheela and both Roft/Zynk joins from controlled visits. Claude recruitment, Dwarven Village smithing and exhaustive all-recruits histories remain open. [Mitula](battle30-mitula-shrine.md) · [Moun](battle33-moun-restoration.md#second-entrance-and-restored-town-managed-consumers) · [Dojo](battle34-nazca-voyage.md#dojo-refuge-and-sheela-recruitment) · [Roft](battle35-roft-return.md#roft-on-foot) · [Original optional branches](../../../docs/research/story-content-coverage.md#optional-content-and-branches)
- **Stage 4.** Give hidden Battle0 its own post-credits acceptance. EndGame sets the completion bit in SRAM-mapped storage, waits 10,800 VInts, then sets F400 and checks Map63's wildcard row. A normal bonus battle return resets through the start vector. Original hardware persistence and the remake's completion/bonus delivery remain **Unknown**. [EndGame caller](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md) · [Battle0 outcomes and reset](../../../docs/research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md)

Main-gate routes a missing general rule to [engine extensions #1369](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1369)
or a covered special-encounter family to [special mechanics #1370](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1370).
The [UI](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/438) and
[language](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1468) owners track affected
player-facing controls and text. HD assets, the earlier Battle15 trap, ROM block research and Wiki
publication retain their independent tracks. [HD assets](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1699) ·
[Trap](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1814) · [ROM blocks](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1819) ·
[Wiki](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1820)
