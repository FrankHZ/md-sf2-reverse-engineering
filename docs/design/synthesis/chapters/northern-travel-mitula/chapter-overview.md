# Northern Travel through First Pacalon — Chapter Overview

- **Story span (first half of Northern Travel only):** Picking up directly from the Dwarven Mine's
  **Cannon** gift ([Southern Travel, Caravan, and Creed — Chapter Overview](../southern-travel-creed/chapter-overview.md)),
  this overview covers returning to **New Granseal** (**Astral**, the **Inventor's Dynamite**, and
  **Janet**), the **North Parmecia** road (`Battle24`), blasting **North Cliff** and formally
  recruiting **Rohde**, crossing **North Cave** (`Battle25`), visiting **Ketto** (merchant
  relocation and Church), **Geshp's** ambush (`Battle26`) and rescuing **Higins**, and exploring
  **drought-state Pacalon Town and Castle** (including resident **Frayja**), ending when you leave
  Pacalon south onto the drought overworld before `Battle27`.
- **Chapter arc & world changes:** Reporting Elis's survival at New Granseal Castle brings
  **Astral** along as a persistent adviser, lets the town inventor pair your **Cannon** with
  **Dynamite**, and recruits **Janet** → clearing the northern road (`Battle24`) and blasting
  **North Cliff** consumes both explosives, formally recruits **Rohde**, and opens **North Cave**
  (`Battle25`) → reaching **Ketto** relocates its shopkeepers behind their counters and offers a
  northern Church return town → defeating Geshp's ambush (`Battle26`) rescues **Higins** and opens
  the road into **drought-state Pacalon Town and Castle**, leaving the force ready to head north
  toward Tristan and Mitula.
- **Outside this B3 overview (not covered here):** **`Battle27`**, **Pangoat Valley Bridge**
  (`Battle28`), **Tristan**, **Mitula's Shrine** (`Battle29`–`Battle30`), **restoring rain**
  (and rainy Pacalon), **`Battle31`**, and **later Frayja following or recruitment** lie **beyond
  this overview** (and remain **outside the playable remake frontier**). Follow the onward
  research sections in
  [Story Progression · Northern travel, Pacalon, Tristan and Mitula](../../themes/story-progression.md#northern-travel-pacalon-tristan-and-mitula)
  and the three post-Pacalon `Battle27` segment guides linked at the bottom.

## Dependency-ordered story events & branches (player view)

*Three non-obvious rules govern this route:*
- **Three independent New Granseal triggers:** The castle audience with **Astral** does **not**
  require holding the Cannon; the **Inventor's Dynamite** requires both the completed audience and
  a carried Cannon; **Janet's** recruitment requires only the completed audience (not Dynamite,
  Elric, or active-party room).
- **Carried packs vs. Caravan Depot:** Both the Inventor and North Cliff check **joined members'
  packs** (reserves and fallen allies count), **never** the Caravan Depot.
- **No fixed retreat town:** Defeat or `EGRESS` in `Battle24`, `Battle25`, and `Battle26` always
  uses your **currently saved Church return town** (for example, Hassan until you confirm Save at
  Ketto or Pacalon)—none of these encounters hard-code North Cliff or Pacalon.

### Phase 1 · New Granseal Return: Astral, Dynamite, and Janet

| ID | Place & player goal | Trigger / choice | What happens & where to go next | Requirement |
| --- | --- | --- | --- | --- |
| **N1** | **New Granseal Castle audience & Astral** · Report Elis's fate and gain Astral as adviser | Return north from the Dwarven Mine to New Granseal Castle after Creed's Evil Spirit consultation. | The King and Minister hear that Elis is alive, commission Zeon's defeat and Elis's rescue, and approve **Astral** accompanying the force as a **persistent non-combat adviser** (no refusal choice). **Independent condition:** this audience does **not** require carrying the Cannon. *(Note: the castle's Tactical Base warp is still closed on this visit.)* | Mandatory for Dynamite, Janet, and North Cliff |
| **N2** | **New Granseal Inventor & Dynamite** · Pair the Cannon with Dynamite | After the castle audience (`N1`), talk to the **Inventor** in New Granseal Town while carrying the **Cannon** in any joined pack (reserves and fallen allies count; Caravan Depot does not). | He inspects your Cannon (leaving it in place) and hands **Dynamite** to the **first joined member with a free pack slot** (unlike the Dwarven Mine's Bowie-only Cannon). **Full-party retry:** if every joined pack is full, he refuses without closing the gift—free a slot (for example, sell or drop an item) and talk again. Once received, repeat talks do not grant a second Dynamite. | Mandatory for North Cliff |
| **N3** | **Janet recruitment** · Meet Janet on the way out of town | After the castle audience (`N1`), walk through New Granseal's southern town exit. | **Janet** asks to travel with the force and **formally joins** as a level-24 Archer with an equipped `Steel Arrow` (no Yes/No choice; enters **reserve** if 12 allies are already active—deploy via Caravan Join/Relief; follows locally during that visit only). **Independent trigger:** does **not** require Dynamite, Elric's presence, or active-party space. | Automatic on walking out after `N1` |

### Phase 2 · North Road (`Battle24`), North Cliff & Rohde, and North Cave (`Battle25`)

| ID | Place & player goal | Trigger / choice | What happens & where to go next | Requirement |
| --- | --- | --- | --- | --- |
| **N4** | **North Parmecia road (`Battle24`)** · Clear the road toward North Cliff | Leave New Granseal south and cross east onto the northern Parmecia overworld. | Triggers `Battle24` on the northern road. **Victory requires defeating all 16 enemies**—defeating the first Dark Bishop does **not** end the fight. **Defeat or `EGRESS`** returns to your currently saved Church town and lets you retry. One Dark Bishop can drop a one-time `Blizzard` attack item; later crossings may roll repeat encounters. After victory, continue north toward the blocked cliff (`N5`). | Mandatory |
| **N5** | **North Cliff blast & Rohde recruitment** · Open the cliff passage and recruit Rohde | After the New Granseal audience (`N1`), approach the blocked North Cliff face while carrying both **Cannon** and **Dynamite** in joined packs. | Both items must be in **joined members' packs** (reserves and fallen allies count; items stored in the **Caravan Depot** do **not**). **If either item is missing:** the blast will not fire, neither item is consumed, and the dialogue still blames missing **Dynamite** even if Cannon is what you left behind. After taking Cannon out of the Caravan Depot, **enter a town (such as New Granseal) and walk back out** before returning to the cliff—merely crossing back and forth across the overworld border will not retry the blast. **With both carried:** consumes both explosives, permanently blasts open the cliff entrance, **formally recruits Rohde** (level-4 Brass Gunner with equipped `Assault Shell`, range 2–3; enters **reserve** if 12 active—deploy via Caravan Relief; separate from his earlier B2 escort), and opens the cave passage (`N6`). | Mandatory |
| **N6** | **North Cave (`Battle25`) & north mouth** · Fight through the cave toward Ketto | Enter the newly opened North Cliff entrance into the northern section of North Cave. | Triggers `Battle25` (distinct from Eastern Parmecia's earlier western cave route). **Victory requires defeating all 15 enemies**—defeating the Dark Soldier does **not** end the fight. **Defeat or `EGRESS`** returns to your currently saved Church town and lets you retry. Victory returns you inside the cave, where you can **search the northern `Fairy Tear` chest after battle** (it cannot be opened from the battle menu during combat) before exiting the north mouth toward Ketto (`N7`). *(A separate western cave section holds a `Silver Tank` promotion chest, whose ordinary pickup on this northern pass remains **Unknown**.)* | Mandatory (chests optional) |

### Phase 3 · Ketto, Geshp Ambush (`Battle26`) & Higins, and Drought-State Pacalon

| ID | Place & player goal | Trigger / choice | What happens & where to go next | Requirement |
| --- | --- | --- | --- | --- |
| **N7** | **Ketto: merchant relocation, Church & supplies** · Reopen town shops and optionally update your return town | Enter **Ketto** north of the cave mouth; speak to the wandering merchant, visit the Church, and search town. | Talking to the wandering **merchant** permanently moves both shopkeepers behind their counters, opening Ketto's weapon and item shops (including notable upgrades such as `Indra Staff`; before relocation, the woman offers a Yes/No chat with a shorter repeat). **Church:** the priest warns once per visit; **cancelling Save** keeps your previous return town (such as Hassan), while **confirming Save** updates your defeat/`EGRESS` return town to **Ketto**. Two optional pickups sit in town (`Bright Honey` and `Healing Water`), before heading east toward Pacalon (`N8`). | Optional stop (recommended for Church & gear) |
| **N8** | **Geshp confrontation (`Battle26`) & Higins rescue** · Break Geshp's ambush and rescue Higins | Walk east from Ketto on the northern overworld. | **Geshp** confronts the force and starts `Battle26`, with **Higins** on the field as an immobilized 0-HP **neutral** unit (untargetable, takes no turn, **not yet a force member**). **Victory condition: Leader defeat**—defeating the leader **Lizardman** while Bowie lives clears the remaining enemies *(another enemy carries a one-time cursed `Black Ring` drop; defeat that carrier before finishing the leader to claim it)*. **Defeat or `EGRESS`** returns to your currently saved return town (Ketto if saved at `N7`, plus raft berth reset) and lets you retry without replaying Geshp's confrontation. **First victory** rescues and **formally recruits Higins** (level-7 Paladin with equipped `Javelin`, reserve if 12 active—deploy via Caravan Relief; no persistent field follower), opening the road east to Pacalon (`N9`). Later crossings may roll repeats without neutral Higins or the rescue scene. | Mandatory |
| **N9** | **Drought-state Pacalon Town & Castle, resident Frayja & southern departure** *(B3 endpoint)* | Head east across the drought overworld into **Pacalon Town**, continue north into **Pacalon Castle**, then walk south out onto the drought overworld. | **Town (drought state):** residents describe the drought; weapon and item shops are open immediately (stocking upgrades such as `Great Shot` for ranged gunners/archers and supplies such as `Fairy Powder`; see the items table and technical trace below for full stock); two optional pickups sit in town (`Cheerful Bread`, `Medical Herb`), and the **Town Church** offers its own return town. **Castle (drought state):** features a one-time **centaur** scene (using the castle's upper-room stairs keeps the moved centaur and opened chests intact during that visit; leaving and re-entering the castle returns him to his starting spot without replaying the scene), optional pickups (`Pegasus Wing`, `Fairy Powder`, and `Mithril`), a **Castle Church** with a **separate return point** from Town Church (cancelling Save keeps your prior return town), and **Frayja** as a resident NPC only (**Frayja does NOT follow or join on this first visit**). Walking south out of Pacalon onto the drought overworld before the northern `Battle27` road ends this overview. | Mandatory arrival; **stops before `Battle27`** |

## Northern Travel (through First Pacalon) characters quick reference

*Only characters whose membership, control, or following changes through first drought-state
Pacalon are listed here. Earlier allies carry forward; full promotion and combat records live in
[campaign-characters.md](../../../../../remake/docs/content/campaign-characters.md#the-north-and-first-pacalon).*

| Character | Role in B3 | Temporary following (non-combat) | Formal combat membership | Optional / boundary notes |
| --- | --- | --- | --- | --- |
| **Astral** | Royal adviser | Becomes **persistent non-combat adviser follower** after the New Granseal Castle audience (`N1`) | Never joins combat force | Audience does **not** require carrying the Cannon; Astral travels as a field follower without occupying a combat formation spot. |
| **Janet** | New Granseal archer | Local follow during her New Granseal recruitment visit only (`N3`) | Formally joins on leaving New Granseal south (`N3`, level-24 Archer, equipped `Steel Arrow`; reserve if 12 active) | Triggered by completed audience (`N1`) alone—independent of Dynamite, Elric, or active-party space. |
| **Rohde** | North Cliff blaster & gunner | *(His earlier Hassan → Taros escort ended in B2)* | **First formal force join** at the North Cliff blast (`N5`, level-4 Brass Gunner, equipped `Assault Shell`, range 2–3; reserve if 12 active) | Separate from his B2 escort; joining consumes Cannon + Dynamite and equips his own weapon (`Assault Shell`). |
| **Higins** | Pacalon paladin | Local follow during the `Battle26` rescue scene only (`N8`; no persistent field follower) | **Neutral 0-HP unit during `Battle26`** (no turn/target); **formally joins on `Battle26` first victory** (`N8`, level-7 Paladin, equipped `Javelin`; reserve if 12 active) | Defeat or `EGRESS` before victory leaves recruitment pending; completed repeat encounters skip neutral Higins and the rescue scene. |
| **Frayja** | Pacalon Castle minister | **None in B3** (later following begins only after rain is restored, outside B3) | **Does NOT join in B3** (remains a resident NPC in drought-state Pacalon Castle `N9`; formal join belongs to Moun / `Battle33` outside B3) | Talking and continuing in drought-state Pacalon leave Frayja outside the force. |

## Key items, pickups & the Cannon / Dynamite chain

*Detailed custody, drop, and equipment rules live in
[campaign-items.md](../../../../../remake/docs/content/campaign-items.md).*

### B3 story-item chain (carrying & retry summary)

1. **Cannon (carried from B2 → `N2` → `N5`):** Received strictly in Bowie's 4-slot pack at the
   Dwarven Mine (Phase B2). Both the New Granseal Inventor (`N2`) and North Cliff (`N5`) check
   **any joined member's pack** (reserves and fallen allies count), **never** the Caravan Depot;
   the Inventor leaves Cannon in place, while North Cliff consumes it alongside Dynamite.
2. **Dynamite (`N2` → `N5`):** Granted by the New Granseal Inventor after the castle audience
   (`N1`) while Cannon is in joined packs, placed in the **first joined member with a free pack
   slot** (full party can make space and retry), and consumed at North Cliff (`N5`).
3. **Retrying North Cliff after a missing item (`N5`):** Arriving without either item never
   consumes your supplies, even though the dialogue always blames missing **Dynamite**; after
   retrieving Cannon from the Caravan Depot, **enter a town (such as New Granseal) and walk back
   out** before returning to the cliff (program detail in the trace table below).

### Notable B3 items & verified effects

| Item | Category & verified effect | Where obtained | Timing / availability boundary |
| --- | --- | --- | --- |
| **Blizzard** | Consumable battle attack item (Battle Use casts `BREZAD 1`, consumes item; no Equip effect) | `Battle24` Dark Bishop drop (`N4`) | One-time battle drop; full recipient pack routes missed rare drop to Deals. |
| **Fairy Tear** & **Silver Tank** | Recovery (`Fairy Tear`: Battle-only recovery) & special promotion (`Silver Tank`: `ACHR → BRGN`, no direct Equip/Use) | North Cave northern chest (`Fairy Tear`, `N6`) and separate western chest (`Silver Tank`) | Claim `Fairy Tear` by field Search after `Battle25` (cannot be opened during combat; see technical trace for the USA indexing reason). Ordinary pickup of the western `Silver Tank` on this northern pass remains **Unknown**. |
| **Bright Honey** & **Healing Water** | Permanent max MP growth (`Bright Honey`, Field/Caravan Use—still consumed on 0-max-MP targets); Battle-only recovery (`Healing Water`) | Ketto loose pickups (`N7`) | Ordinary field Search; `Healing Water` has no Field effect and Caravan refuses it. |
| **Indra Staff** & **Great Shot** | Shop weapons (`Indra Staff`: `WIZ`/`SORC`/`VICR`, ATT +25, Use casts `SPOIT 1`, breakable; `Great Shot`: `BRGN`/`SNIP`/`BWNT`, range 2–3) | Ketto & Pacalon weapon shops (`Indra Staff`, 3,200 G); Pacalon weapon shop (`Great Shot`, 5,000 G) | Ketto shops open after merchant relocation (`N7`); Pacalon weapon shop is open on arrival (`N9`; full shop stock in technical trace below). |
| **Black Ring** | Cursed ring (`WIZ`/`SORC` only; Equip ATT +10, cursed; Battle Use casts `BLAZE 2` even unequipped, breakable) | `Battle26` enemy drop (`N8`) | Requires defeating the carrier before finishing the Lizardman leader. Drop, carry, Equip, curse, `BLAZE 2` Use, Repair, and Continue are all supported for eligible `WIZ`/`SORC` holders. |
| **Cheerful Bread**, **Fairy Powder**, **Pegasus Wing** & **Mithril** | Permanent max HP growth (`Cheerful Bread`, Field/Caravan Use); status cure (`Fairy Powder`: poison+paralysis in Field/Caravan, poison only in Battle); special promotion (`Pegasus Wing`: `KNTE → PGNT`); smithing material (`Mithril`) | Pacalon Town (`Cheerful Bread`, `Medical Herb`, `N9`); Pacalon Castle (`Fairy Powder`, `Pegasus Wing`, `Mithril` chest, `N9`) | Ordinary field Search in drought-state Pacalon; `Pegasus Wing` is consumed only on confirmed special Church promotion; Mithril forging belongs to late Dwarven Village (outside B3). |

## Technical & scenario trace (lookup by Event ID)

*Developers and researchers can trace each player event above to exact maps, story flags (`Fnnn`),
authoritative owners, and registered remake checkpoints here without duplicating a second flag
registry.*

| Events | Maps & key flags / technical notes (lookup only) | Authoritative design / flag / location owners | Remake observation & acceptance boundary |
| --- | --- | --- | --- |
| **N1–N3** | `Map6`, `Map7` · `F802` (from B2 Evil Spirit consultation) takes priority over early Peter `F701`/`F702`; `F805` (castle audience; does not test `F761` or Cannon) + `F70` (persistent Astral follower B; local resident `139` stays in live visit, omitted on fresh `F805` load); Inventor entity `141` checks `F804` before `F805`, searches joined packs for Cannon (item 114; count-limited reverse scan has gap limits), awards Dynamite (item 116) to first free joined pack, sets `F804` on delivery; Janet town zones `(19,29)`/`(20,29)` check `F805` set + `F806` clear (independent of `F804`/Elric/capacity), joins ally `18` (`F18`, conditional `F50`), sets `F806`. | [Astral audience](new-granseal-return-and-astral-following.md) · [Inventor/Dynamite](new-granseal-inventor-and-dynamite-gift.md) · [Janet](new-granseal-janet-recruitment-and-departure.md) · [North flags](../../../../../remake/docs/content/campaign-flags-north.md#new-granseal-and-the-north-road) | Ordinary bilingual remake play covers castle audience, current vs. fresh Astral, Inventor grant (Bowie keeps Cannon, reserve Chester gets Dynamite), full-pack shop-and-retry, Janet reserve join + Caravan Relief + cold Continue ([`new-granseal-return.md`](../../../../../remake/docs/application/new-granseal-return.md)). Castle Tactical Base warp `(19,2)` remains unavailable (`#1898`). |
| **N4–N6** | `Map73`, `Map72`, `Map48` · `Map73`→`Map72` scroll; `Battle24` (`F424`/`F474`/`F524`, selected via `F523` default zone; armed `Battle08`/`F408` takes map-scan priority; **all-enemy clear**, Dark Bishop `128` has zero leader-presence byte; enemy `135` `Blizzard` item 17 drop bit 9; source repeat upgrade threshold lv 34 unmounted in remake); North Cliff zone `Map72` X25–30 Y37 checks `F750` clear, `F805` set, visit latch `F256` clear, scans joined packs for Cannon then Dynamite (Depot skipped; refusal names Dynamite + sets `F256`; border scroll retains `F256`, fresh town entry clears it), removes both, joins Rohde (`F11`, conditional `F43`), sets `F425` + `F750`; `Map48 (55,29)` Up `Battle25` (`F425`/`F475`/`F525`, distinct from western `Battle11`; **all-enemy clear**; no source upgrade table; `Fairy Tear` `F168` field Search—USA battle-menu stride-5 indexing prevents opening during combat, and `Battle15`'s remake fix does not extend here; western `Silver Tank` `F146` unobserved); north mouth exits to `Map72 (25,29)`. | [Battle24 entry](new-granseal-departure-through-battle24-admission.md) · [Battle24→Cliff prep](battle24-outcomes-through-north-cliff-preparation.md) · [Cliff & Rohde](north-cliff-opening-and-rohde-recruitment.md) · [Cave→Battle25](north-cliff-entry-through-battle25-admission.md) · [Battle25→Ketto](battle25-outcomes-through-ketto-entry.md) · [North flags](../../../../../remake/docs/content/campaign-flags-north.md#north-cliff-and-north-cave) | Ordinary bilingual remake play covers `Battle24` victory/defeat/EGRESS to live anchor + `Blizzard` receipts ([`battle24-north-parmecia.md`](../../../../../remake/docs/application/battle24-north-parmecia.md)), Depot-stored Cannon refusal, scroll-retained latch vs. fresh town retry, blast/consumption/Rohde join ([`north-cliff-rohde.md`](../../../../../remake/docs/application/north-cliff-rohde.md)), and `Battle25` victory/loss/EGRESS, north mouth, and `Fairy Tear` Search ([`battle25-north-cave.md`](../../../../../remake/docs/application/battle25-north-cave.md)). |
| **N7–N9** | `Map25`, `Map72`, `Map71`, `Map02`, `Map36` · Ketto `Map25`: 8 residents, `F800` merchant relocation (weapon shop 9: Broad/Buster Sword, Heavy Lance, Javelin, Large Axe, Robin Arrow, Assault Shell, Guardian/Indra Staff, Power Glove; item shop 27; pre-relocation woman Yes/No + visit latch `F257`), Church visit latch `F256` + `EGRESS_MAP=25` `(12,11)` Up on confirmed Save, pickups `F170` (`Bright Honey`) / `F171` (`Healing Water`); `Battle26` (`F426`/`F476`/`F526`, neutral 0-HP Higins `159`, **Lizardman `128` leader clear**, enemy `130` `Black Ring` item 24 drop bit 10, first victory joins Higins `F19`/conditional `F51`, source upgrade threshold lv 36 unmounted); `Map72`→`Map71` east scroll; drought Pacalon Town `Map02` (`F530`/`F431` clear; weapon shop 10 adds `Great Sword` [`HERO`/`BRN`/`BDBT`/`NINJ`/`RDBN`] and `Great Shot` [`BRGN`/`SNIP`/`BWNT`], item shop 25; pickups `F172`/`F173`; Town Church `EGRESS_MAP=2` `(41,10)` Up); Pacalon Castle `Map36` (resident Frayja ally 22 outside party; centaur scene `F810` retained across `CURRENT` stairs `(2,4)↔(52,3)` / `(5,12)↔(55,11)`, rebuilt at `(4,22)` on fresh entry; pickups `F174`/`F175`/`F176`; Castle Church `EGRESS_MAP=36` `(40,5)` Up); south exit lands at `Map71 (22,16)` Down (admitted B3 endpoint). | [Ketto](ketto-interactions-and-merchant-relocation.md) · [Battle26 entry](battle26-admission-and-geshp-confrontation.md) · [Battle26 roster](battle26-initialization-and-roster.md) · [Battle26 turn](battle26-activation-and-first-turn-dispatch.md) · [Battle26→Higins](battle26-outcomes-and-higins-recruitment.md) · [Return→Pacalon](battle26-return-through-pacalon-entry.md) · [Pacalon town](pacalon-interactions-and-castle-handoff.md) · [Pacalon castle](pacalon-castle-entry-and-first-visit.md) · [North flags](../../../../../remake/docs/content/campaign-flags-north.md#ketto-and-pacalon) | Ordinary bilingual remake play covers Ketto relocation, Church Save/Cancel, shops, pickups ([`ketto-town.md`](../../../../../remake/docs/application/ketto-town.md)), `Battle26` victory/defeat/EGRESS to Ketto, reserve Higins + Relief, `Black Ring` drop & separate `WIZ`/`SORC` Equip/curse/`BLAZE 2` consumers ([`battle26-higins.md`](../../../../../remake/docs/application/battle26-higins.md), [`campaign-items.md`](../../../../../remake/docs/content/campaign-items.md)), and drought-state Pacalon Town/Castle, centaur/stairs, separate Town vs. Castle Church `EGRESS`, `Fairy Powder` Use, promotions, and cold Continue to controlled `Map71` departure ([`pacalon-first-visit.md`](../../../../../remake/docs/application/pacalon-first-visit.md)). *`Battle27`, `Map74`, `Map78`, restored rain (`F530`), `Battle31` (`F431`), and later Frayja are outside B3 and unimplemented.* |

## Evidence & boundary rules

- **Original:** All Northern Travel through first Pacalon segments (`N1`–`N9`) are **Confirmed
  static** in pinned `SF2DISASM` (`c834c652b6862bc5679fd7f69a38a7093206efc6`) and the USA retail
  ROM ([Cannon & North Cliff coverage](../../../../research/story-content-coverage.md#returning-for-the-cannon-and-opening-north-cliff),
  [Ketto, Higins & drought Pacalon coverage](../../../../research/story-content-coverage.md#ketto-higins-and-drought-state-pacalon)).
  Original runtime observations stop earlier at `Map3`–`Battle01`; natural original traversal,
  hardware timing, rendered presentation, and original SRAM persistence remain **Unknown**.
- **Remake:** Ordinary continuous bilingual play and cold Save/Continue cover New Granseal return
  (Astral, Dynamite, Janet), `Battle24`, North Cliff blast & Rohde (including Depot refusal and
  fresh-entry retry), `Battle25` & North Cave (`Fairy Tear` field Search), Ketto (merchant
  relocation, Church Save/Cancel, shops, pickups), `Battle26` & Higins, and drought-state Pacalon
  Town & Castle (centaur/stairs, resident Frayja, independent Town & Castle Churches, pickups,
  promotions, and controlled `Map71` departure)
  ([capability status](../../../../../remake/docs/capability-status.md#campaign-feature-trace)).
  **`Battle27`, Tristan, Mitula, restored-rain Pacalon (`F530`), `Battle31`, and later Frayja
  recruitment are NOT yet playable in the remake** (see
  [remaining campaign baseline](../../../../../remake/docs/application/remaining-campaign-risk-baseline.md)).
- **Original Unknown ≠ remake missing:** An **Unknown** in an original segment guide marks the
  limit of original-game runtime evidence, not an unimplemented remake feature, and a passing remake
  observation does not prove original-console chronology or timing.
- **Publication note:** Maintained in the canonical repository first; live Wiki synchronization
  happens separately after acceptance.

## Onward reading & remaining scope

- **Previous chapter:** [Southern Travel, Caravan, and Creed — Chapter Overview](../southern-travel-creed/chapter-overview.md) (river Kraken through Creed and the Dwarven Mine Cannon).
- **Onward Northern Travel (outside this B3 overview):**
  - [Pacalon departure to Battle27 admission](pacalon-departure-to-battle27-admission.md) · [Battle27 initialization and opening](battle27-initialization-and-opening.md) · [Battle27 activation and first-turn dispatch](battle27-activation-and-first-turn-dispatch.md) *(static post-Pacalon segment guides)*
  - [Story Progression · Northern travel, Pacalon, Tristan and Mitula](../../themes/story-progression.md#northern-travel-pacalon-tristan-and-mitula) *(continues from `Battle27` outcomes through Pangoat Valley Bridge, Tristan, Mitula's Shrine, restored rain, and conditional `Battle32` admission)*
- **Developer indexes (English technical owners):** [North flags](../../../../../remake/docs/content/campaign-flags-north.md) · [Campaign characters](../../../../../remake/docs/content/campaign-characters.md#the-north-and-first-pacalon) · [Campaign items](../../../../../remake/docs/content/campaign-items.md) · [Campaign locations](../../../../../remake/docs/content/campaign-locations.md#northern-travel) · [Capability status](../../../../../remake/docs/capability-status.md#campaign-feature-trace).
