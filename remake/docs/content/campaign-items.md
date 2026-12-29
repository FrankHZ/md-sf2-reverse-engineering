# Campaign items from New Game through Battle00

Find an item by name to trace its pickup, actual pack or storage location, use and save boundary.
For detailed pickups through first Pacalon start with [story items and Mithril](#story-items-and-mithril).
For the shrine, Moun, Nazca and the return to Grans see [late story items](#late-story-items).
Follow [items and vehicles](../../../docs/design/synthesis/chapters/story-items-and-vehicles.md) in story order or check
[receipts](campaign-flags.md#pickup-receipts-and-custody) against the
[campaign feature trace](../capability-status.md#campaign-feature-trace).

## Custody and save rules

- **Field Search.** The original checks the faced working tile's marker and current receipt. The
  first joined member with room receives the item. A full-party refusal leaves a retry available
  (the original chest path can open and then roll back). The remake publishes the grant, receipt
  and any chest block together. Search after a successful claim is empty even if the item was
  moved, dropped or used. Rows that say *selected* have a content binding. Ordinary access and
  collection are **Unknown** unless the linked chapter identifies a witness. [Original Search](../../../docs/research/world/field-search-control.md) ·
  [Remake map and marker inventory](../application/campaign-field-search.md#map-and-setup-inventory) ·
  [Current campaign selection](../../content/private/pre-voyage-opening.json) ·
  [FieldSearch](../../src/Sf2.Remake.Application/Runtime/Exploration/FieldSearch.cs)
- **Packs, transfers and storage.** For Search rewards and transferable items below, use the
  actual joined member and slot, including reserves. The remake's field Give can exchange with a
  full pack. The Caravan Depot can hold 64 items and retrieve to space or exchange with a full pack.
  Deposit removes the item from the pack and stores its normalized identity. Later story checks
  for a held item search joined packs and skip depot stock and Deals. Drop can refuse unsellable
  items and route eligible rare items to Deals, which has a separate per-item limit. Apply each
  service's guards, including its equipment and curse rules. [Original services](../../../docs/design/contracts/party/service-interactions.md#caravan-source-boundary) ·
  [Remake Depot](../application/caravan-services-design.md#current-depot-implementation) ·
  [Remake Item](../application/caravan-services-design.md#current-item-implementation) ·
  [Deals buyback and stock #1947](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1947)
- **Battle drop.** For the drops below, the battle, enemy slot, actual held identity and
  qualifying ally action have to match. The acting ally receives the item unequipped if alive
  with room. A failed delivery loses ordinary items and can send rare items to Deals within its
  cap. A set once bit blocks another receipt. A leader cleanup which sweeps the living carrier
  gives no action drop. Battle once bits use their own bank separate from story flags. [Original drop table and consumer](../../../docs/research/battle/battle-global-data.md) ·
  [Remake drop rules](../domain/gameplay-rules.md#finite-physical-action-item-drops) ·
  [Connected encounter bindings](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs#L107-L117)
- **Save.** At admitted remake field and battle save boundaries, carried packs (including
  equipment), story receipts, drop bits, Deals and depot persist as separate data. An absent
  depot in compatible older payloads restores as empty. A save witness applies to the named
  journey and outcome. A receipt alone cannot answer who holds an item, whether it is still
  carried, or whether a use effect was ever applied. [Field recipes](../application/opening-session-lifecycle.md#eligibility-and-restoration-recipes) ·
  [Battle continuation](../application/battle-save-and-continue.md#implemented-domainapplication-boundary-a) ·
  [Depot persistence](../application/caravan-services-design.md#current-depot-implementation)

In the original column, **Confirmed** refers to the cited source, ROM or bounded owner evidence.
Hardware timing, natural traversal of static branches and original save outcomes remain
**Unknown** wherever the owner lacks that evidence. The remake column distinguishes observed
journeys from current bindings. An item can be selected for carry without a player Equip or Use
effect. [Original item definitions](../../../docs/design/contracts/party/item-definition-data.md) ·
[Remake carry and field effects](../../src/Sf2.Remake.Content/Scenarios/PrivateFieldPreparation.cs) ·
[Remake battle actions](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs)

## Story items and Mithril

For the Arm of Golem, Sky Orb, smith, Force Sword and sealing see [late story items](#late-story-items).

| Item | Original pickup, holder and use | Remake reach, effect and persistence |
| --- | --- | --- |
| **Wooden Panel** (112) | **Confirmed** static. After the eastern shrine fight, Search the Map50 Ancient Hall chest (14,2), F152, using the shared field grant. In Ribble stand at (15,19) or (16,19), Up, and Use a held Panel. The tree scene returns before F731 and the joined-inventory removal. With duplicates the scan can remove another holder's copy. Wrong position, facing or repeat use leaves the pack unchanged. [Ribble tree contract](../../../docs/design/synthesis/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) | Bowie received it and cold-continued from the Hall. Field Use opens the tree and consumes one Panel. The resulting cold Ribble slot kept F152/F731, with the Panel removed. This is a map action with no Equip or battle Use. [Hall pickup and save](../application/east-shrine-panel.md#battle15-escape-and-the-hall-save) · [Ribble use and save](../application/ribble-sword-rohde.md#observed-in-the-remake) |
| **Achilles Sword** (61) | **Confirmed** static. Ribble's opened tree leads to the separate Map50 chest (35,6), F147. A free joined slot receives the sword bare. Rohde's first proposal looks for a held Sword in Hassan, through Talk or showing a selected sword. This leaves the Sword carried. After the first proposal, a refusal can be reconsidered without that first custody check. Bowie's equipped Achilles Sword is required by the normal physical effectiveness check against Taros. [Ribble chest](../../../docs/design/synthesis/chapters/southern-travel-creed/ribble-tree-opening-and-achilles-sword.md) · [Rohde](../../../docs/design/synthesis/chapters/southern-travel-creed/hassan-ancestry-and-rohde-caravan-choice.md#talking-to-rohde) · [Taros rule](../../../docs/research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) | Bowie received it. Full-party refusal and retry after freeing a reserve slot have controlled coverage. The Sword saved unequipped in Ribble and Hassan, survived the proposal, worked when equipped in Battle18, and stayed equipped through the post-Taros Continue. Field and battle equipment also worked on the Battle19 route. F147 stays held after the chest is claimed. [Ribble and Hassan](../application/ribble-sword-rohde.md) · [Taros play](../application/taros-caravan.md#observed-in-the-running-remake) · [Battle19 equipment](../application/battle19-village.md#other-outcomes-and-equipment) |
| **Cotton Balloon** (125) | **Confirmed** static. Battle22 victory exposes Desktop Kingdom's Map22 chest (25,10), F212. The first eligible pack takes the grant. Full hands roll back the claim and the repeat after a successful grant is empty. The guard reads F212 and a visit latch, regardless of current custody. Use at the occupied (35,24) from any facing needs a held Balloon. A joined-force lookup removes one before the descent, with no refund on scene failure. [Original acquisition, guard and descent](../../../docs/research/chapters/southern-travel-creed/cotton-balloon-through-floor-world-entry.md) | Chester received it in both ordinary routes. Field Use consumed one and landed the party in Floor World. Wrong tile and stale selection have bounded checks. Cold Continue preserved F212, the absent consumed Balloon and F779 after landing. No Equip or battle Use. Caravan Item does not run the map action. [Use and cold save](../application/cotton-balloon-floor-world.md#confirmed-remake-observations) · [Caravan Item](../application/caravan-services-design.md#current-item-implementation) |
| **Cannon** (114) | **Confirmed** static. Map30 recovery calls the gift helper for combatant 0, Bowie. His four occupied slots refuse even if others have space. The zone can still finish F760/clear F69 without awarding Cannon or setting F761. Talk to the dwarf in the live scene after freeing Bowie's slot. F761 affects fresh population. The live helper can grant another if reachable and Bowie has space. The inventor checks for held Cannon and leaves it in the pack. North Cliff consumes one copy together with Dynamite. [Mine gift and repeat](../../../docs/research/chapters/southern-travel-creed/creed-departure-dwarf-recovery-and-cannon-gift.md#cannon-helper-and-complete-digging-scene) · [Inventor lookup](../../../docs/research/chapters/northern-travel-mitula/new-granseal-inventor-and-dynamite-gift.md#inventory-predicate-and-admitted-recipient) · [North Cliff](../../../docs/research/chapters/northern-travel-mitula/north-cliff-opening-and-rohde-recruitment.md) | Ordinary full-pack refusal and Give-to-free-space retry are observed. Cannon stayed in Bowie's pack through mine return, inventor and the Battle24 approach saves. Depositing it in the Caravan refused the cliff even with F761 held. After retrieval and a fresh entry cleared F256, the retry consumed it. The cliff save retained the open passage and consumed inventory. No Equip or menu Use. [Mine](../application/dwarven-mine-cannon.md#acceptance-and-resources) · [Cliff journey and cold save](../application/north-cliff-rohde.md#ordinary-remake-play) |
| **Dynamite** (116) | **Confirmed** static. Map6 inventor's gift branch requires F805, clear F804 and actual Cannon in joined packs, subject to the F802 branch priority. F804 follows successful delivery and acknowledgement. With all packs full it stays clear and the first free joined slot can receive Dynamite on retry. North Cliff on Map72 checks both items in joined packs (reserves and fallen members can count), then removes one of each. A missing item causes no consumption, even though either refusal names Dynamite. F256 suppresses repeat within the visit and F750 suppresses the finished blast. [Inventor retry and repeat](../../../docs/research/chapters/northern-travel-mitula/new-granseal-inventor-and-dynamite-gift.md#ordered-return-retries-and-changed-state) · [Cliff source](../../../docs/research/chapters/northern-travel-mitula/north-cliff-opening-and-rohde-recruitment.md) | Reserve Chester received Dynamite while Bowie kept Cannon. The full-party shop-and-retry variation and repeat dialogue were observed. Both items survived the Battle24 approach Continue. Ordinary movement triggers the blast and both removals. The cold missing-item save retained F256 and the unresolved custody, and the opened-cliff save retained F750 and the spent items' absence. No Equip or menu Use. [Inventor and saves](../application/new-granseal-return.md#ordinary-route-and-observed-branches) · [Cliff recovery](../application/north-cliff-rohde.md#ordinary-remake-play) |
| **Dry Stone** (115) | **Confirmed** static. Map30 loose pickup at (8,10), F156, uses the shared Search grant. Later on Map77, select it from a held slot and Use at the occupied (43,42) facing Left. The first matched use sets F900 and opens the crossing to Dwarven Village. The matched repeat takes the F900 branch. Both keep the Stone, as does a wrong tile or facing. [Map30 receipt](campaign-flags-north.md#mine-and-cannon) · [Map77 caller and retention](../../../docs/research/chapters/moun-nazca-grans/roft-to-galam-and-battle36-admission.md#dry-stone-caller-scene-and-changed-layout-lifetime) | Chester received the Stone when Bowie's pack was full. Mine play and save comparisons cover the inventory and receipt, with empty repeat Search after reentry. On Map77 a joined member can Use the Stone from a pack, including a reserve's. Depot stock alone fails. Walk West three steps into Map29 after the opening. The Stone stays in the pack and has no Equip or battle Use. [Mine pickup and saves](../application/dwarven-mine-cannon.md#acceptance-and-resources) · [Managed controls](../evidence/dwarven-village-access.md#managed-play) · [Native crossing](../evidence/dwarven-village-publication.md#debug-and-save-locations) |
| **Mithril** (123) | **Confirmed** static. Distinct placements have independent receipts and share one identity. See the placements below. It has no equip effect or Use spell. The later Dwarven Village smith requires a held piece, an eligible promoted customer, confirmation and gold. The ordinary menu limits outstanding orders. An accepted order spends an actual piece from the chosen holder and uses its own readiness and collection rules. [Item definition and smith catalog](../../../docs/design/contracts/party/item-definition-data.md#mithril-catalog) · [Smith order, refusals and collection](../../../docs/design/synthesis/themes/progression-and-economy.md#mithril-orders-placement-readiness-and-collection) | Selected pickups give a bare item to a joined pack. Hassan ordinary play dropped a Search-obtained piece, bought it back through Deals at list price and carried it across cold Continue. A separate cold load with that piece still in Deals restored the listing. Give and depot storage use the common rules. [Hassan Deals](../godot/field-and-shop.md#hassan-deals-and-cold-continue) Fairy Cave and Pacalon prove carried inventory/receipts across Continue. Mithril has no Equip or direct Use. The [Map29 smith](../application/dwarven-village-smithing.md#smith-service) takes one intact piece and 5,000 G per eligible order, up to four outstanding. Payment fixes the weapon and delays all unclaimed orders until a fresh visit. [Collection](../evidence/dwarven-village-smith.md#native-service-and-cold-continue) · [Tower carry checks](../application/opening-session-lifecycle.md#tower-exterior-search-admission) · [Fairy Cave](../application/fairy-cave.md#walk-search-and-return) · [Pacalon](../application/pacalon-first-visit.md#church-and-continue) |

Mithril placements through first Pacalon, following the pinned
[map entry pointers](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries.asm)
and [current Search selection](../../content/private/pre-voyage-opening.json):

| Remake pickup evidence | Placements |
| --- | --- |
| Observed | Galam Prison Map17 F206 (ordinary pickup to Bowie, empty repeat and carry through the cellar ladder), Tower exterior Map40 F132 (private engine pickup/repeat), Ribble Map8 F145 (ordinary pickup/repeat), Fairy Cave Map32 F163 (Sarah held it in both runs), Pacalon Castle Map36 F176 (ordinary pickup to the first free joined pack, with cold save). [Galam](../application/pre-voyage-optional-locations.md#galam-optional-exploration) · [Tower](../application/opening-session-lifecycle.md#tower-exterior-search-admission) · [Ribble](../application/campaign-field-search.md#new-granseal-and-ribble) · [Fairy Cave](../application/fairy-cave.md#walk-search-and-return) · [Pacalon](../application/pacalon-first-visit.md#castle) |
| Confirmed marker, approach and placement | Quake Granseal Map4 F217 and Grans overworld Map66 F213 use the shared loose-item grant. A full pack leaves the receipt clear. Individual ordinary pickup remains **Unknown**. [Search audit](../application/pre-voyage-optional-locations.md#granseal-and-outlying-interactions) |
| Selected, ordinary pickup **Unknown** here | Eastern Parmecia Map70 F188 and Harpy Pond approach Map67 F214. Map67 is now selected. The archived Harpy Pond approach package covered walking and save continuity. [Receipt index](campaign-flags.md#pickup-receipts-and-custody) |
| Ordinary pickup and retained receipts | Hassan Map9 F154 loose and F201 chest, and Elven Village Map23 F202 chest. The Hassan and overworld Save/Continue routes carry the items and receipts. [Search routes](../application/campaign-field-search.md#hassan-the-shrines-elven-village-and-harpy-pond) · [Hassan](campaign-flags-parmecia.md#hassan-the-shrines-and-taros) · [Elven Village items](../../../docs/research/chapters/southern-travel-creed/elven-village-conversations-and-local-exploration.md#four-item-rows-and-immediate-inventoryflag-consumers) |

## Late story items

| Segment | US acquisition and use | Remake evidence and limits |
| --- | --- | --- |
| [Northern road and Mitula](../../../docs/design/synthesis/chapters/northern-travel-mitula/mitula-and-rain-return.md#companions-and-finds) | Road Mithril and the shrine’s Mithril chest are separate from the Battle30 drop. Winning alone grants neither pickup. | [Search receipts](campaign-flags.md#pickup-receipts-and-custody) include road F169. The exterior Shining Ball has no known walking approach from the tested arrivals. |
| [Restored Moun](../../../docs/design/synthesis/chapters/moun-nazca-grans/chapter-overview.md#m5-what-is-worth-a-detour) · optional **Arm of Golem** (117) | Step on (5,2), then face (8,3) and use menu Search. Decline or free space after a full-pack refusal and try again. Reveal it again if you leave empty-handed. Once awarded, even losing it leaves F835 set. | [Same-visit Search](campaign-flags-late-campaign.md#jaro-and-moun) gave the Arm before F835. Bring it before flying if you want Claude. Walking back from the wreck is **Unknown**. |
| Nazca · **Sky Orb** (113) | First Battle34 victory awards the Orb. Board at (7,7) after victory. Use it at (8,11) facing Left. Without Zynk’s underground Talk you get advice. With F836 you launch. The crash leaves the Orb in the pack and F999 blocks relaunch. | [Award, cockpit and crash](campaign-flags-late-campaign.md#sky-orb-crash-and-dojo). The [Nazca Cannon](../../../docs/design/synthesis/chapters/moun-nazca-grans/chapter-overview.md#companions-and-finds) is a separate ship chest (F185). Ordinary collection remains **Unknown**. |
| [Dojo and Dwarven Village](campaign-locations.md#dwarven-village) · optional | Dojo Mithril is another source. On Map77, Use the Dry Stone facing Left at (43,42). The crossing persists and the Stone stays. A smith order spends a piece of Mithril and 5,000 G. | [Dojo pickups](campaign-flags-late-campaign.md#sky-orb-crash-and-dojo) · [order and collection](#story-items-and-mithril). Leave the village and return for delivery. |
| [Magic Tunnel](campaign-flags-late-campaign.md#magic-tunnel-and-claude) · optional **Arm** payment | With F29 clear, talk to Claude or Use the Arm at (21,26) facing Up. Payment precedes the join. The first joined holder can pay even if fallen, in reserve or different from the selected member. F835 records pickup only. | [Both commands](../application/magic-tunnel-access.md#interaction-candidate) worked with F835 clear. Depot-only Talk fails. Use requires a findable copy even though the original callback ignores a failed removal. |
| [Ancient Shrine and Devil’s Head](../../../docs/design/synthesis/chapters/final-confrontations-ending/chapter-overview.md#t2-why-is-the-sword-still-in-the-rock) · **Force Sword** (67) | Battle39 gives no sword. Face (39,2) on Map42 and use menu Search with F902 clear. Receipt precedes F902. Use the carried sword at Map41 (6,8) facing Up. It opens the passage without equipment or consumption. | [Controlled extraction and Use](campaign-flags-late-campaign.md#the-force-sword-and-devils-head) separate the attraction, one-time award and opening. Peter could open it without F902. |
| [Sealing](campaign-flags-late-campaign.md#ancient-tower) and [Battle00](../../../docs/design/synthesis/chapters/final-confrontations-ending/epilogue-and-bonus.md#t18-where-will-a-retreat-take-you) | The sealing clears F384/F385 without spending pack items. The ending’s jewel screen leads to the hidden fight. An Angel Wing pays for retreat there. | [Terminal outcomes](../application/battle00-terminal-design.md#connected-verification) leave existing numbered saves unchanged. |

[Full packs at the Orb or Sword](../../../docs/design/synthesis/chapters/story-items-and-vehicles.md#what-should-i-do-before-using-the-sky-orb)
trigger mandatory replacement in the original. Make room with an ordinary discard.
The Arm’s optional pickup has no forced discard.

## Promotion supplies

**Confirmed** original static service rule. These Search grants use the shared first-free joined
pack, full-party retry and separate receipt. At Church, an eligible base-class candidate needs
stored level 20 or higher. The special branch searches the service's target-list packs for
the mapped item. The holder can differ from the candidate. Accepting special promotion removes
that held slot before the class and Promote calls. Missing or declined special offers can reach
regular promotion, with an extra confirmation for SORC. There is no direct Equip or Use for these
supplies. Complete original promotion effects and persistence remain **Unknown** at the cited
boundary. Bowie’s ordinary HERO rite spends no item. The individual special rites and their required items are listed below. [Church promotion](../application/church-promotion-design.md#playable-hero-and-reproduction) [Original promotion flow](../../../docs/design/synthesis/themes/progression-and-economy.md#definitions-current-class-and-promotion) ·
[Pinned class/item mapping](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/allies/classes/promotions.asm) ·
[Remake service boundary](../application/caravan-services-design.md#acceptance-and-reproduction-boundary) ·
[Promotion design #1945](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1945)

| Item | Original placement and special class | Remake pickup, carry and save |
| --- | --- | --- |
| **Warrior Pride** (119) | Map7 New Granseal Castle loose item (43,4), F143. WARR → BRN. [Pinned table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map07/8-other-items.asm) | Selected, with shared carry and persistence if Search succeeds. Ordinary pickup remains **Unknown**. The controlled Pacalon run spends Kazin’s carried slot for Jaha’s BRN rite and preserves the item on the GLDT fallback. [Baron reproduction](../application/church-promotion-design.md#baron-promotion) · [Castle Search selection](../application/campaign-field-search.md#map-and-setup-inventory) |
| **Silver Tank** (120) | Map48 western cave chest (24,8), F146. ACHR → BRGN. [Cave source inventory](../application/battle25-north-cave.md#search-and-exits) | Selected in the western section. The Battle25 north-mouth visit exercised the Fairy Tear in a separate section. Silver Tank pickup, holder and item-specific cold save are **Unknown** here. Controlled native Elric/Janet BRGN rites consume Kazin's actual Tank once. Special No retains it through ordinary SNIP confirmation. [Special rite and saves](../application/church-promotion-design.md#brass-gunner-promotion) [Ordinary archer promotion](../application/ordinary-promotion-classes.md#sniper-and-bow-knight-ordinary-reproduction) [Cave observation](../application/battle25-north-cave.md#search-and-exits) |
| **Secret Book** (121) | Map23 Elven Village loose item (52,2), F158. MAGE → SORC. Read the source Search owner for the actual marker/description precedence. [Elven Village items](../../../docs/research/chapters/southern-travel-creed/elven-village-conversations-and-local-exploration.md#four-item-rows-and-immediate-inventoryflag-consumers) | Ordinary Search grants F158 when facing the upstairs searchable marker. The receipt survives the overworld Save/Continue route. Controlled ordinary SORC promotion consumes the actual holder's Book only after the second Yes; second No retains it. Natural pickup and controlled rite are separate histories. [SORC pilot](../application/church-promotion-design.md#sorcerer-promotion) · [Search routes](../application/campaign-field-search.md#hassan-the-shrines-elven-village-and-harpy-pond) · [Special promotion #1957](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1957) |
| **Vigor Ball** (122) | Map23 Elven Village chest (2,3), F221. PRST → MMNK. [Elven Village items](../../../docs/research/chapters/southern-travel-creed/elven-village-conversations-and-local-exploration.md#four-item-rows-and-immediate-inventoryflag-consumers) | Ordinary Search grants F221 and the overworld Save/Continue route retains its receipt. Sarah carried that Vigor Ball to Hassan, declined the special offer and became VICR. The slot and F221 survived the rite and cold Continue. Controlled MMNK rites now consume Sarah's own Ball or Kazin's held Ball for Karna exactly once. Weapon unequip, ring/book retention and independent saves are covered; natural pickup for those controlled parties remains Unknown. [MMNK boundary](../application/church-promotion-design.md#master-monk-promotion) [Vicar evidence](../application/ordinary-promotion-classes.md#vicar-ordinary-reproduction) [Search routes](../application/campaign-field-search.md#hassan-the-shrines-elven-village-and-harpy-pond) · [Special promotion #1957](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1957) |
| **Pegasus Wing** (118) | Map36 Pacalon Castle loose item (30,19), F175. KNTE → PGNT. [Original castle Search](../../../docs/research/chapters/northern-travel-mitula/pacalon-castle-entry-and-first-visit.md#nine-shared-descriptions-and-collection-records) | Ordinary Search places it in the first joined pack with space, repeat Search is empty, and cold Continue preserves the inventory and receipt. English Pacalon's priest offered Eric a special promotion using Kazin's Wing. After No to special and Yes to Paladin, Kazin kept the unchanged Wing slot and F175 remained set through cold Continue. Accepting the special offer consumed exactly one Wing from Kazin, kept F175 and made Eric PGNT 1. [PGNT and cold Continue](../application/church-promotion-design.md#reproduce-erics-special-promotion) [Ordinary fallback](../application/ordinary-promotion-classes.md#pldn-ordinary-reproduction) [Castle and cold saves](../application/pacalon-first-visit.md#castle) |

## Special equipment and attack items

The route audit traces ordinary approaches to Evil Knuckles, Evil Shot and Chirrup Sandals. [Special equipment reach through first Pacalon](special-equipment-reach.md)

For field equipment pickups the first free joined pack, full-party refusal and repeat Search rules
above apply. For battle drops use the acting ally and separate once-bit rules above. A held,
unequipped ring supplies no equipped stat bonus. For weapons and rings, ordinary original Battle
Use checks the same class mask as Equip. Eligible actors can select a held item from an unequipped
slot. Successful Use, breakage or destruction needs its own action consumer. The pinned
[item table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/items/itemdefs.asm)
and the chapter consumers supply the class and effect definitions below.
[Battle Use caller](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlefunctions/battlefunctions_2.asm#L371-L392) ·
[Use eligibility](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/itemstats.asm#L915-L924) ·
[Class mask check](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/stats/itemstats.asm#L667-L703) ·
[Remake ring slot #1946](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1946)

| Item | Original pickup and effect | Remake reach, carry, Equip, Use and save |
| --- | --- | --- |
| **Short Knife** (103) and **Middle Sword** (58) | Short Knife is THIF equipment. The ordinary NINJ rite clears the equipped weapon bit. Middle Sword can be worn as NINJ. [Pinned item records](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/items/itemdefs.asm) | Controlled Slade preserves the original knife slot and worn Power Ring through the rite. Middle Sword can then equip independently of the ring. Ordinary promoted use remains **Unknown**. [Ninja reproduction](../application/ordinary-promotion-classes.md#ninja-controlled-reproduction-and-ordinary-pilot) |
| **Steel Lance** (75) | Rick starts with it equipped at level 19. [Pinned starting records](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/allies/allystartdefs.asm#L112-L118) | Rick carries packed item word 203 when recruited. Ordinary Attack in Battle17 exercised his equipped lance, including the projected weapon layer. Field and battle Continue retain the packed equipment word. [Rick’s custody and attack](../application/hassan-rick-recruitment.md) |
| **Evil Knuckles** (32) | **Confirmed** static. Yeel Map5 chest (24,60), F197. Cursed MMNK weapon, ATT +63 when equipped, with no Use spell. [Pinned chest table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map05/7-chest-items.asm) | Early Yeel access is closed. The late Grans piano route opens the chest area. Pickup, holder and a saved copy remain **Unknown**. Bare carry uses shared inventory and saves if acquired. Player Equip and curse effects are unbound. [Map inventory](../application/campaign-field-search.md#map-and-setup-inventory) · [Weapon admission](../../src/Sf2.Remake.Content/Scenarios/PrivateFieldPreparation.cs) |
| **Evil Shot** (55) | **Confirmed** static. Galam Map16 loose item (43,2), F200. Cursed SNIP/BRGN/BWNT weapon, ATT +51 and DEF −5 when equipped, with no Use spell. [Pinned loose-item table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map16/8-other-items.asm) | Early Galam entrances cannot reach the item by ordinary walking. The late Grans north gate or northern overworld approach reaches the search area. Pickup and custody remain **Unknown**. Bare carry uses shared inventory and saves if acquired. Player Equip and curse effects are unbound. [Map inventory](../application/campaign-field-search.md#map-and-setup-inventory) · [Weapon admission](../../src/Sf2.Remake.Content/Scenarios/PrivateFieldPreparation.cs) |
| **Chirrup Sandals** (126) | **Confirmed** static. Galam Prison Map17 loose item (56,4), F205. Equip in the ring slot for the BLOAB footstep override. There is no Use spell. [Pinned loose-item table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map17/8-other-items.asm) · [Original step-sound selector](../../../docs/design/contracts/battle/battle-functions-control-flow.md) | **Confirmed** from the admitted first-control checkpoint. Ordinary Search gives Bowie the bare word and sets F205. Field Equip plays command 99. Cold v6 Continue preserves the worn word and F205. Removing the ring restores quiet walking and repeat Search stays empty. The inherited Battle05 party plays 79 for another mover and 99 for Bowie after battle Continue. A controlled post-Taros service visit confirms Deposit, bilingual Look and retrieval to Bowie. [Pickup, sound and save boundary](special-equipment-reach.md#remake-controls-and-reproduction) · [Depot controls](special-equipment-reach.md#controlled-depot-ui) |
| **Quick Ring** (21) | **Confirmed** static. Bedoe Map10 loose item (20,48), F149. Equip for AGI +5, with no Use spell. [Pinned loose-item table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map10/8-other-items.asm) | Selected placement. Ordinary pickup, holder and item-specific save are **Unknown** here. Controlled engine Equip exercises AGI and the next turn queue. [Map inventory](../application/campaign-field-search.md#map-and-setup-inventory) · [Equipment boundary](../application/caravan-services-design.md#current-item-implementation) |
| **Running Ring** (22) | **Confirmed** static. Creed Mansion Map33 loose item (7,12), F167. Equip for MOV +2, with no Use spell. [Pinned loose-item table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map33/8-other-items.asm) | Selected placement. Restoration reached the mansion but did not observe pickup. Ordinary holder and item-specific save are **Unknown** here. Controlled engine Equip exercises extended MOV and the confirmed-stop and movement-cancel boundaries. [Restoration boundary](../application/creed-restoration.md#reachable-interactions-and-remaining-boundary) |
| **Power Ring** (19) | **Confirmed** static. Battle10 Witch 129 carries the bare Ring after initialization. Ordinary action drop uses bit 4 and the rare fallback. Equip grants ATT +5. A legal Use casts ATTACK1 and invokes breakable equipment durability for an ally. [Original equip, Use and drop](../../../docs/research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md#power-ring-declaration-returned-item-and-use-predicates) | Jaha received it and carried it out of Battle10. Ordinary Pacalon input equipped it beside his Short Axe, transferred it bare to Kiwi, and used the equipped axe in Battle26 after Depot retrieval and Relief. Field and battle Continue retain the equipment word. Ordinary Battle26 Item Use applied ATTACK1 to Sarah. Damage, destruction and Repair share the supported ring loop. [Equipment Use and Repair](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction) [Battle10 receipt](../application/new-granseal-east-shrine.md) · [Equip, custody and Continue](../domain/ring-equipment-design.md#implemented-behavior-and-ordinary-input) |
| **Taros Sword** (110) | **Confirmed** static. Taros's actual held sword in Battle18 underlies his item BOLT2. His enemy use is exempt from breakage. Its action drop checks an RNG(32) zero before bit 24 and uses the rare fallback. The class mask is `NONE`, so original player Equip and ordinary Battle Use refuse the sword. [Original action drop](../../../docs/research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md#taros-sword-action-drop-custody) | Taros's BOLT2 ran in both languages. Drop and bare carry are bound, with the shared save path for a received sword or Deals entry. A natural player receipt and sword-bearing save are **Unknown**. Player Equip and Use are unavailable, consistent with the original class gate. [Taros play and drop boundary](../application/taros-caravan.md) |
| **Shining Ball** (16) | **Confirmed** static. Battle19 High Priest 129 can drop its actual held Ball under bit 6 and the rare fallback. Eligible Use casts FBALL without MP and consumes the item's slot. The Ball has no Equip effect. [Original Use and drop](../../../docs/research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md#shining-ball-declaration-retained-bits-and-use) | Peter received it in both Battle19 first-victory runs. The carried slot and once bit survived cold Continue. In Chinese Battle26, Peter canceled and then used it at zero MP, consuming slot 0 and dealing 18 HP damage. The consumed pack survived battle and field Continue. [Battle19 receipt](../application/battle19-village.md#victory-and-the-next-slot) · [Battle26 use](../domain/offensive-items-design.md#ordinary-remake-observations) |
| **Protect Ring** (20) | **Confirmed** static. Battle21 Dark Madam 129 can drop it under bit 8 and the rare fallback. Equip grants DEF +5. Successful Use casts BOOST1 without MP. An ally's intact Ring can break, and using a broken Ring removes it. [Original effects and action drop](../../../docs/research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md#item-selection-conditional-use-and-independent-drops) | Gerhalt received it in the separate English fight that ended in defeat. Chinese leader cleanup left bit 8 clear. In a later ordinary Battle21 run Peter received it, equipped it for DEF 35→40 and kept the worn ring across cold Continue. Ordinary BOOST1 Use damaged Peter's worn copy. The New Granseal merchant repaired it, and fresh Continue retained the intact worn word. [Equipment Use and Repair](../domain/equipment-use-repair-design.md#implemented-ring-loop-and-ordinary-reproduction) [Battle21 held items](../application/battle21-devils-tail.md#held-items-and-battle-outcomes) · [Equip and Continue](../domain/ring-equipment-design.md#implemented-behavior-and-ordinary-input) |
| **Blizzard** (17) | **Confirmed** static. Battle24 Dark Bishop 135 holds it after placement refresh. A qualifying drop uses bit 9 and the rare fallback. Admitted Use casts BREZAD1 and consumes the slot. The enemy placement bits alone do not enable AI use. [Original masked items and drops](../../../docs/research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md#equipment-masked-items-and-independent-drops) | Retained Battle24 receipts and cold saves establish Peter's English receipt and Kazin's Chinese receipt. Ordinary Battle26 use dealt 30 HP damage from Peter's slot 0 and 28 from Kazin's slot 2, consuming the selected slot. The Chinese post-use packs survived battle and field Continue. [Battle24 receipt](../application/battle24-north-parmecia.md#observed-remake-play) · [Battle26 use](../domain/offensive-items-design.md#ordinary-remake-observations) |
| **Holy Thunder** (18) | **Confirmed** static. Battle39 Minotaur 136 can drop its held item under bit 16. A full pack sends this rare consumable to Deals. [Original drop conditions](../../../docs/research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md#two-conditional-drops-and-actual-inventory) | [Controlled receipt and retreat](../application/battle39-ancient-shrine.md#holy-thunder-custody) exercised battle and field exchanges, discard to Deals, reload and a repeat kill with bit 16 held. Active `THUNDR` use remains unavailable. |
| **Indra Staff** (92) | **Confirmed** static. Pacalon and Ketto weapon merchants sell it for 3,200. Its WIZ/SORC/VICR mask admits bare and worn Use. Equip adds ATT +25 at physical range 1. SPOIT1 drains enemy MP at range 1–2. | Admitted for WIZ/VICR/SORC. Use, damage, destruction, 800-gold Repair and Continue share the equipment loop. The SORC successor supplies all current rod bindings; Kazin has an ordinary Equip → physical attack → cold Continue witness. [SORC equipment boundary](../application/church-promotion-design.md#current-rod-consumers) [Indra Staff rules and reproduction](../domain/equipment-use-repair-design.md#indra-staff-reproduction) |
| **Black Ring** (24) | **Confirmed** static. Battle26 enemy row 2 (combatant 130) must still hold the ring at the qualifying kill. The rare fallback and bit 10 govern delivery and repeats. Original Equip and ordinary BLAZE2 Use both require WIZ/SORC. An eligible holder can Use it from an unequipped slot. The cursed equipment record adds ATT +10 while equipped and defines breakability. [Original kill/drop and separate flag bank](../../../docs/research/chapters/northern-travel-mitula/battle26-outcomes-and-higins-recruitment.md#the-independent-black-ring-drop) | **Drop, carry, Give/Discard and saves are supported.** Rohde received the Ring in a separate Chinese fight. In both main victories the carrier survived the lethal action on the leader, and cleanup left bit 10 clear. Neither inherited force has WIZ/SORC. **Player Equip, curse and BLAZE2 Use are implemented** for eligible WIZ/SORC, with damage, Repair and Continue. These later accepted consumers are separate from the older Battle26 custody witness. [Current Black Ring mechanism](../domain/ring-equipment-design.md#black-ring-admission-and-physical-curse). [Battle26 custody](../application/battle26-higins.md#retreat-defeat-and-victory) · [Black Ring follow-up #1926](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1926) · [Promotion design #1945](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1945) |

## Shared supplies and nearby boundaries

- **Angel Wing** uses the shared Search or shop custody rules. In the original, the held item
  can pay for EGRESS under the applicable caller and map guards. The remake's admitted Battle
  Use consumes the actual selected slot on a legal retreat, and the admitted field NoEffect
  route keeps it. A save before payment retains the item. A saved retreat carries the paid
  inventory. Fairy Cave's F160 is a retained pickup witness. [Original and remake Retreat](../application/session-and-programs.md#paid-retreat-and-field-return) ·
  [Fairy Cave pickup](../application/fairy-cave.md#walk-search-and-return)
- **Healing Drop** (2) can be bought for 300 gold, as observed in Ribble and Pacalon. The original
  `HEALIN` level 3 row describes single-target recovery up to 30 HP within range 0–1 for 0 MP.
  Battle Use in the remake spends the chosen holder's slot and preserves other items and receipt
  flags. Ordinary Field Use yields NoEffect and Caravan refuses. An ordinary Pacalon purchase,
  Battle26 Use and bilingual cold Continue cover the selected slot and HP. Ordinary F520 Map51
  Search grants F159 and cold Continue preserves the receipt. Hawel's Map43 F136 uses the common
  chest grant on default and F612. Its marker and faced approach are confirmed statically.
  [Hawel Search](../application/pre-voyage-optional-locations.md#granseal-and-outlying-interactions) · [Use and reproduction](profiles-and-trust.md#healing-drop-use) ·
  [Map51 Search](../application/campaign-field-search.md#hassan-the-shrines-elven-village-and-harpy-pond)
- **Fairy Powder** (item 5) can be found through Elven Village Search (F157) and Pacalon Castle
  Search (F174), and bought from admitted shop stock. Field and Caravan Use clear poison and paralysis.
  Battle Use follows the retail rank-1 `POWDER` record and clears poison alone at range 0–1.
  Sarah’s learned DETOX 2/3 use their own spell costs and battle range and can clear paralysis
  through Battle Magic. [Rank and caller rules](../domain/detox-ranks-design.md).
  A confirmed valid target spends the selected holder's slot even when the effect finds no matching
  status. [Caller rules and ordinary Pacalon verification](../application/pacalon-first-visit.md#fairy-powder-use) ·
  [Caravan Item](../application/caravan-services-design.md#current-item-implementation)
- **Permanent growth supplies** (9–15) use the selected pack slot in Field, Caravan and battle. Ordinary
  evidence covers Running Pimento (Hassan F153), Cheerful Bread (Pacalon F172), Bright Honey
  (Ketto F170) and Brave Apple (Fairy Cave F161), including paid no-effect results and remembered
  MOV and learned ranks. Controlled engine cases cover Use of Power Water, Protect Milk and Quick
  Chicken. Battle15 F151 records trap activation separately from Golem 143's Power Water drop bit
  29. [Battle Use](../domain/permanent-growth-items-design.md#battle-self-use) targets only the
  holder and spends the turn even for zero-max-MP Honey or capped Apple. [Growth rules and ordinary observations](../domain/permanent-growth-items-design.md#ordinary-input-observations) ·
  [Battle15 trap](../application/east-shrine-panel.md#optional-battle-chest)
- **Advanced recovery supplies** include Healing Water (Taros F155 or Ketto F171), Fairy Tear
  (North Cave F168) and Healing Rain (Creed F164). In the connected witnesses Gerhalt received
  the Ketto Water and North Cave Tear by Give and used both in Battle26. Kazin received the
  Creed Rain by Give and used it in Battle22. Valid battle Use consumes the selected slot, even
  on zero recovery. Field Use gives no effect and Caravan refuses. The receipt flags outlive the
  consumed words. [Original item definitions](../../../docs/design/contracts/party/item-definition-data.md) ·
  [Ordinary Use and cold Continue](../domain/recovery-items-design.md#ordinary-input-observations)
- **Ordinary weapons** follow the class- and loadout-specific Equip rules. This covers
  the Battle21 Broad Sword receipt (bit 7, Luke observed, full recipient loses the common drop).
  After BDMN→BDBT, Luke equipped his carried Broad Sword, attacked in Battle26 and kept it
  equipped through cold Continue and EGRESS. [Ordinary melee promotion](../application/ordinary-promotion-classes.md#gladiator-and-bird-battler-ordinary-reproduction)
  Original Battle14 has a Power Stick row (bit 5), but the base Master Mage holds an Iron Rod
  and the current encounter has no matching drop binding. Map62 Search grants Steel Sword with F150.
  The equipped attack bonus remains subject to the existing class and Equip rules.
  SNIP and BWNT keep eligible arrows and can equip the mounted Robin Arrow, Assault Shell and
  Great Shot. Elric received Rohde's Assault Shell through Caravan Give, equipped it and fired
  from three cells as SNIP. English May received Rohde’s Great Shot and fired from the same range as BWNT. [Ranged promotion](../application/ordinary-promotion-classes.md#sniper-and-bow-knight-ordinary-reproduction)
  [Map62 Search](../application/campaign-field-search.md#hassan-the-shrines-elven-village-and-harpy-pond) ·
  [Original equipment and progress](../../../docs/design/synthesis/themes/progression-and-economy.md) ·
  [Remake equipment](../capability-status.md#connected-battle-equipment-agreement) ·
  [Battle21](../application/battle21-devils-tail.md#held-items-and-battle-outcomes) ·
  [Battle14 source](../../../docs/research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) ·
  [Steel Sword placement](campaign-flags-parmecia.md#hassan-the-shrines-and-taros)
- **Raft and Caravan** travel state lives in the vehicle and flag owners. The ship plank scene and
  the Jewels discussed in the prison and Creed scenes have their own chapter lifecycles. The
  cited prison scenes do not grant a pack item. See [late story items](#late-story-items)
  for the voyage and sealing. [Transport flags](campaign-flags.md#joined-active-and-following) ·
  [Ship plank](../application/map14-plank-deck.md) ·
  [Prison](../../../docs/research/chapters/grans-opening/battle05-to-battle06-content-route.md) ·
  [Creed consultation](../../../docs/design/synthesis/chapters/southern-travel-creed/evil-spirit-consultation-and-zone-return.md)

## Whole-game equipment reconciliation

The [High-rigor agreement and five implementation slices](../domain/equipment-use-repair-design.md#whole-game-equipment-agreement-2268)
own #2268. This table covers **all** weapon/ring definitions, independently of the current
campaign frontier. It records compact behavioral facts, not a distributable source-data export
or a second production catalog. Original definitions remain in the pinned source and private
static input. Current equipment consumers remain in `PrivateFieldPreparation`,
`PrivateBattleActionBindings` and `BattleEquipment`.

**Confirmed (static).** The 94 rows are source IDs19–110 plus124/126: 85 weapons and nine rings.
All 128 definitions were compared with pinned USA/SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6` for mask, range, price, type, Use and all three
ordered effects; no mismatch. The [item contract](../../../docs/design/contracts/party/item-definition-data.md)
provides ROM packing/parity and [level-up](../../../docs/design/contracts/party/level-up.md)
provides the equipment/prowess observations. The selected source is the SORC **v3** package's
`opening-inputs/SF2_PRIVATE_STATIC_DATA.json`; the [package owner](presentation-assets.md#sorcerer-promotion-successor)
locates it without a producer dependency. Reproduce from a pinned upstream checkout with
`git show c834c652b6862bc5679fd7f69a38a7093206efc6:disasm/data/stats/items/itemdefs.asm`,
then join its ordered rows to that input by ID. Exclude non-equipment by **category**, not by
currently carried items, current shops or the equip mask (NONE still has two weapon definitions).

Legend: `+`/`−` denotes the named stat effect; recovery and prowess are separate consumers.
Range is physical weapon range, not Use range. ALL includes32 source classes; NONE is intentional
player refusal. `all keys` means the production reader resolves every source-legal member/class/
weapon tuple in all26 scenes, with an explicit unarmed key. Rings retain the selected body/weapon.
Fists and arrows retain the source's no-layer selector. This is complete equipment consumer
coverage, not natural acquisition or original animation parity. [E evidence and corrected source
join](../domain/equipment-use-repair-design.md#complete-equipment-consumers-2274).

`shop`/`Search` denotes a selected content caller, not natural reach; Search includes future or
gated locations. `drop` is the connected battle rule. `other/future` makes no absence claim about
original ally starts, shops or grants: its acquisition owner is the [remaining campaign](../application/remaining-campaign-risk-baseline.md#optional-content-and-ownership).
Current caller reproduction is below. A/B/C/D/E refer to the five serial slices in the agreement;
The final production check covers every row below, including mask-NONE refusal, all25 nonempty
Use bindings and legal late holders. A–D retain their independently accepted rule witnesses;
E adds independently accepted class, appearance and persistence closure. The accepted complete
equipment consumer scope is recorded in [#2268](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2268).

| ID / equipment | Source classes | Passive effects; range | Use; flags | Allied equip / scene | Selected acquisition | Implementation / consumer status |
| --- | --- | --- | --- | --- | --- | --- |
| 19 Power Ring | ALL | +ATT5; 0–0 | ATTACK1; BREAKABLE | yes / unchanged body | drop | implemented; E checked |
| 20 Protect Ring | ALL | +DEF5; 0–0 | BOOST1; BREAKABLE | yes / unchanged body | drop | implemented; E checked |
| 21 Quick Ring | ALL | +AGI5; 0–0 | —; BREAKABLE | yes / unchanged body | Search | implemented; E checked |
| 22 Running Ring | ALL | +MOV2; 0–0 | —; — | yes / unchanged body | Search | implemented; E checked |
| 23 White Ring | HERO, VICR | +DEF10; 0–0 | AURA2; BREAKABLE | yes / unchanged body | other/future | implemented; E checked |
| 24 Black Ring | WIZ, SORC | +ATT10; 0–0 | BLAZE2; CURSED,BREAKABLE | yes / unchanged body | drop | implemented; E checked |
| 25 Evil Ring | WIZ, SORC, VICR | +ATT15; 0–0 | BOLT2; CURSED,BREAKABLE | yes / unchanged body | other/future | implemented; E checked |
| 26 Leather Glove | MMNK | +ATT26; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 27 Power Glove | MMNK | +ATT33; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 28 Brass Knuckles | MMNK | +ATT39; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 29 Iron Knuckles | MMNK | +ATT43; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 30 Misty Knuckles | MMNK | +ATT48; 1–1 | SPOIT1; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 31 Giant Knuckles | MMNK | +ATT55; 1–1 | MUDDLE1; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 32 Evil Knuckles | MMNK | +ATT63; 1–1 | —; CURSED | yes / all keys | Search | implemented; E checked |
| 33 Short Axe | WARR, GLDT, BRN, RDBN | +ATT5; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 34 Hand Axe | WARR, GLDT, BRN, RDBN | +ATT9; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 35 Middle Axe | WARR, GLDT, BRN, RDBN | +ATT13; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 36 Power Axe | WARR, GLDT, BRN, RDBN | +ATT17; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 37 Battle Axe | WARR, GLDT, BRN, RDBN | +ATT21; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 38 Large Axe | GLDT, BRN, RDBN | +ATT25; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 39 Great Axe | GLDT, BRN, RDBN | +ATT28; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 40 Heat Axe | GLDT, BRN, RDBN | +ATT32; 1–1 | BLAZE2; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 41 Atlas Axe | GLDT, BRN, RDBN | +ATT35; 1–1 | BLAZE3; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 42 Ground Axe | GLDT, BRN, RDBN | +ATT39, +MOV1; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 43 Rune Axe | GLDT, BRN, RDBN | +ATT42, +CRITICAL1; 1–1 | DETOX2; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 44 Evil Axe | GLDT, BRN, RDBN | +ATT50, −DEF5; 1–1 | —; CURSED | yes / all keys | Search | implemented; E checked |
| 45 Wooden Arrow | ACHR, RNGR, SNIP, BRGN, BWNT | +ATT7; 2–2 | —; — | yes / all keys | shop | implemented; E checked |
| 46 Iron Arrow | ACHR, RNGR, SNIP, BRGN, BWNT | +ATT12; 2–2 | —; — | yes / all keys | shop | implemented; E checked |
| 47 Steel Arrow | ACHR, RNGR, SNIP, BRGN, BWNT | +ATT17; 2–2 | —; — | yes / all keys | shop | implemented; E checked |
| 48 Robin Arrow | SNIP, BRGN, BWNT | +ATT21, +CRITICAL1; 2–3 | —; — | yes / all keys | shop | implemented; E checked |
| 49 Assault Shell | SNIP, BRGN, BWNT | +ATT25; 2–3 | —; — | yes / all keys | shop | implemented; E checked |
| 50 Great Shot | SNIP, BRGN, BWNT | +ATT29; 2–3 | —; — | yes / all keys | shop | implemented; E checked |
| 51 Nazca Cannon | SNIP, BRGN, BWNT | +ATT33, +CRITICAL1; 2–3 | —; — | yes / all keys | other/future | implemented; E checked |
| 52 Buster Shot | SNIP, BRGN, BWNT | +ATT37; 2–3 | —; — | yes / all keys | other/future | implemented; E checked |
| 53 Hyper Cannon | SNIP, BRGN, BWNT | +ATT40; 2–3 | —; — | yes / all keys | other/future | implemented; E checked |
| 54 Grand Cannon | SNIP, BRGN, BWNT | +ATT43; 2–3 | DISPEL1; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 55 Evil Shot | SNIP, BRGN, BWNT | +ATT51, −DEF5; 2–3 | —; CURSED | yes / all keys | Search | implemented; E checked |
| 56 Wooden Stick | KNTE, PLDN, PGNT | +ATT3; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 57 Short Sword | SDMN, BDMN, HERO, BRN, BDBT, NINJ, RDBN | +ATT5; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 58 Middle Sword | SDMN, BDMN, HERO, BRN, BDBT, NINJ, RDBN | +ATT8; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 59 Long Sword | SDMN, BDMN, HERO, BRN, BDBT, NINJ, RDBN | +ATT12; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 60 Steel Sword | SDMN, BDMN, HERO, BRN, BDBT, NINJ, RDBN | +ATT16; 1–1 | —; — | yes / all keys | shop, Search | implemented; E checked |
| 61 Achilles Sword | SDMN, HERO | +ATT19; 1–1 | —; — | yes / all keys | Search | implemented; E checked |
| 62 Broad Sword | HERO, BRN, BDBT, NINJ, RDBN | +ATT22; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 63 Buster Sword | HERO, BRN, BDBT, NINJ, RDBN | +ATT26; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 64 Great Sword | HERO, BRN, BDBT, NINJ, RDBN | +ATT29; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 65 Critical Sword | HERO, BRN, BDBT, NINJ, RDBN | +ATT32, +CRITICAL1; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 66 Battle Sword | HERO, BRN, BDBT, RDBN | +ATT35; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 67 Force Sword | HERO | +ATT46; 1–1 | —; UNSELLABLE | yes / all keys | other/future | implemented; E checked |
| 68 Counter Sword | HERO, BRN, BDBT, RDBN | +ATT39, +COUNTER1; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 69 Levanter | HERO | +ATT42; 1–1 | BLAZE3; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 70 Dark Sword | HERO, BRN, BDBT, NINJ, RDBN | +ATT50, −DEF5; 1–1 | DESOUL1; CURSED,BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 71 Wooden Sword | SDMN, BDMN, HERO, BRN, BDBT, NINJ, RDBN | +ATT3; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 72 Short Spear | KNTE, PLDN, PGNT | +ATT6; 1–2 | —; — | yes / all keys | shop | implemented; E checked |
| 73 Bronze Lance | KNTE, PLDN, PGNT | +ATT9; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 74 Spear | KNTE, PLDN, PGNT | +ATT12; 1–2 | —; — | yes / all keys | shop | implemented; E checked |
| 75 Steel Lance | KNTE, PLDN, PGNT | +ATT16; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 76 Power Spear | KNTE, PLDN, PGNT | +ATT20; 1–2 | —; — | yes / all keys | shop | implemented; E checked |
| 77 Heavy Lance | PLDN, PGNT | +ATT23; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 78 Javelin | PLDN, PGNT | +ATT26; 1–2 | —; — | yes / all keys | shop | implemented; E checked |
| 79 Chrome Lance | PLDN, PGNT | +ATT31; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 80 Valkyrie | PLDN, PGNT | +ATT33; 1–2 | ATTACK1; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 81 Holy Lance | PLDN, PGNT | +ATT39, +DEF5; 1–1 | HEALIN1; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 82 Mist Javelin | PLDN, PGNT | +ATT42; 1–2 | —; — | yes / all keys | other/future | implemented; E checked |
| 83 Halberd | PLDN, PGNT | +ATT37; 1–1 | BOLT1; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 84 Evil Lance | PLDN, PGNT | +ATT48, −MOV2; 1–1 | —; CURSED | yes / all keys | Search | implemented; E checked |
| 85 Wooden Rod | MAGE, PRST, WIZ, SORC, VICR | +ATT3; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 86 Short Rod | MAGE, PRST, WIZ, SORC, VICR | +ATT5; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 87 Bronze Rod | MAGE, PRST, WIZ, SORC, VICR | +ATT8; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 88 Iron Rod | MAGE, PRST, WIZ, SORC, VICR | +ATT12; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 89 Power Stick | MAGE, PRST, WIZ, SORC, VICR | +ATT15; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 90 Flail | WIZ, SORC, VICR | +ATT19; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 91 Guardian Staff | WIZ, SORC, VICR | +ATT22, +DEF5; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 92 Indra Staff | WIZ, SORC, VICR | +ATT25; 1–1 | SPOIT1; BREAKABLE | yes / all keys | shop | implemented; E checked |
| 93 Mage Staff | WIZ, SORC | +ATT27; 1–1 | BLAZE2; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 94 Wish Staff | VICR | +ATT26; 1–1 | ATTACK1; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 95 Great Rod | WIZ, SORC, VICR | +ATT28; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 96 Supply Staff | WIZ, SORC | +ATT32; 1–1 | SPOIT1; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 97 Holy Staff | VICR | +ATT29, HP_RECOVERY3; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 98 Freeze Staff | WIZ, SORC | +ATT37; 1–1 | FREEZE3; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 99 Goddess Staff | VICR | +ATT31; 1–1 | AURA2; BREAKABLE | yes / all keys | other/future | implemented; E checked |
| 100 Mystery Staff | WIZ, SORC, VICR | +ATT39, MP_RECOVERY2; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 101 Demon Rod | WIZ, SORC, VICR | +ATT50, −AGI10; 1–1 | SPOIT1; CURSED,BREAKABLE | yes / all keys | [Search on Map29 (44,19), F195](../application/dwarven-village-smithing.md#next-candidate-for-the-crossing-and-village) | implemented; E checked |
| 102 Iron Ball | NONE | +ATT44; 1–1 | BLAZE3; CURSED,BREAKABLE | NONE / enemy path | other/future | intentional player refusal; E checked |
| 103 Short Knife | THIF | +ATT5; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 104 Dagger | THIF | +ATT8; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 105 Knife | THIF | +ATT12; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 106 Thieve's Dagger | THIF | +ATT17, +AGI5; 1–1 | —; — | yes / all keys | shop | implemented; E checked |
| 107 Katana | NINJ | +ATT34; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 108 Ninja Katana | NINJ | +ATT39, +DOUBLE1; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 109 Gisarme | NINJ | +ATT42, SET_CRITICAL6; 1–1 | —; — | yes / all keys | other/future | implemented; E checked |
| 110 Taros Sword | NONE | +ATT32; 1–2 | BOLT2; BREAKABLE | NONE / enemy path | Taros/drop | intentional player refusal; E checked |
| 124 Life Ring | HERO, PLDN, PGNT, GLDT, BRN, WIZ, SORC, VICR, MMNK, SNIP, BRGN, BDBT, WFBR, BWNT, PHNX, NINJ, MNST, RBT, GLM, RDBN | HP_RECOVERY5; 0–0 | —; — | yes / unchanged body | other/future | implemented; E checked |
| 126 Chirrup Sandals | ALL | none; 0–0 | —; — | yes / unchanged body | Search | implemented; E checked |

### Reproduce the full definition join

Load the owning private configuration and verify the ROM. `$pinnedSource` is the existing
pinned SF2DISASM checkout root; `$package` is the registered complete SORC v3 selection.
The command below reads only, compares all128 rows and prints the equipment/count boundary.
Use source `itemdefs.asm` at the exact commit above, not a floating checkout. The audit used
that commit's raw file and also compared its CRLF-normalized bytes with the existing provenance
digest; line-ending differences do not alter the parsed comparison.

```powershell
. ./local/private-inputs.ps1
uv run sf2 rom verify
$source = Join-Path $pinnedSource 'disasm/data/stats/items/itemdefs.asm'
$static = Join-Path $package 'opening-inputs/SF2_PRIVATE_STATIC_DATA.json'
@'
import json, re, sys
from pathlib import Path
source = Path(sys.argv[1]).read_text(encoding="utf-8-sig")
data = json.loads(Path(sys.argv[2]).read_text(encoding="utf-8-sig"))
assert data["provenance"]["commit"] == "c834c652b6862bc5679fd7f69a38a7093206efc6"
blocks = re.split(r"^\s*equipFlags\s+", source, flags=re.M)[1:]
assert len(blocks) == len(data["items"]) == 128
for index, (item, block) in enumerate(zip(data["items"], blocks)):
    assert item["id"] == index
    assert block.splitlines()[0].strip() == item["equipFlagsExpression"]
    for directive, key in (("price", "price"), ("itemType", "itemTypeExpression"),
                           ("useSpell", "useSpellExpression")):
        value = re.search(r"^\s*" + directive + r"\s+([^\r\n;]+)", block, re.M)
        assert value.group(1).strip() == str(item[key]), (index, key)
    limits = re.search(r"^\s*range\s+(\d+),\s*(\d+)", block, re.M)
    assert tuple(map(int, limits.groups())) == (item["range"]["min"], item["range"]["max"])
    effect = re.search(r"equipEffects\s+(\w+),\s*(\d+),\s*&\s*"
                       r"(\w+),\s*(\d+),\s*&\s*(\w+),\s*(\d+)", block).groups()
    assert [{"type": effect[n], "parameter": int(effect[n+1])}
            for n in (0, 2, 4)] == item["equipEffects"], index
gear = [i for i in data["items"] if set(i["itemTypeTokens"]) & {"WEAPON", "RING"}]
assert [i["id"] for i in gear] == list(range(19, 111)) + [124, 126]
assert sum(32 if i["equipFlagsExpression"] == "ALL" else len(i["equipFlagTokens"])
           for i in gear) == 439
print("PASS: 128 source rows; 94 equipment definitions; 439 legal class/item pairs")
'@ | python -X utf8 - $source $static
if ($LASTEXITCODE -ne 0) { throw 'Equipment source reconciliation failed' }
```

### Caller and consumer checks

**Confirmed (selected content/code).** Guardian91 is stocked by `loc-54b1a` (Map06),
`loc-5d2c4` (Map25) and `map2-entityevent7` (Map02). Thieve's Dagger106 is stocked by
`map9-entityevent5` (Hassan Map09). Both current acquisition callers now admit Equip through the same ordered signed-stat mechanism.
The production catalog retains all94 equipment source definitions;85 weapons and nine rings
have passive admission, including the two mask-NONE weapon definitions that remain player-refused.
A/B/C now consume static stats/curses, prowess/cutoff and ordered HP/MP recovery.
[Recovery behavior and controlled native/Continue evidence](../domain/equipment-use-repair-design.md#equipped-turn-recovery-2272). [All25 nonempty equipment Use bindings, durability and controlled Repair/cold witnesses](../domain/equipment-use-repair-design.md#whole-table-equipment-use-2273) are implemented by D; E still owns exhaustive class/body closure. No initial holder or natural pickup was inferred
from a shop row. The prior Karna witness is Power Stick89, not Guardian91.

For the selected Search rows, compare itemWord identity and receipt against every map/setup's
`search.chests` and `search.otherItems`: 21/F149, 22/F167, 32/F197, 44/F198, 55/F200,
60/F150, 61/F147, 84/F199 and126/F205. Repeated setup rows are one receipt, not extra items.
[Special equipment reach](special-equipment-reach.md) distinguishes accessible versus late
Galam/Yeel conditions; [campaign flags](campaign-flags.md) owns the other receipt routes.
Connected drops19/20/24 and Taros110 retain their battle/drop conditions in the mechanism and
chapter owners above. Future source acquisition is not required to validate these definitions.

Reproduce consumer boundaries in the current code rather than trusting the table alone:

```powershell
rg -n 'HasSupportedWeaponEffects|IsIndraStaff|IsBlackRing|EnemyEquipment' remake/src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs
rg -n 'Weapons|Rings|WEAPON|INCREASE_' remake/src/Sf2.Remake.Content/Scenarios/PrivateFieldPreparation.cs
rg -n 'WornCurse|RingBonus|Physical|CanBeDamaged' remake/src/Sf2.Remake.Domain/Battles/Rules/BattleEquipment.cs
```

The raw final scene has 42 distinct allied weapon item IDs; Iron Knuckles29 and Great Axe39
are admitted but missing their explicit row. This detects a real content gap without asserting
that all remaining rows form complete appearance bindings. RBT/GLM/RDBN class mapping and
late legal consumers are part of E; their joins, future maps and full campaign growth journeys
are not. Final acceptance uses actual reader results and representative ordinary inputs, not
these static counts.
