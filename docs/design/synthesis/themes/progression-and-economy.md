# Progression and Economy

Slade is close to a level, down to 7 HP and carrying four items. A teammate could finish
the enemy instead. **Who should take the last swing if you want Slade stronger for the next
battle?** He can earn his own EXP, but another fighter can bring home the gold to equip him.
If the enemy can drop an item, even one empty slot can change the answer.

Give Slade the chance if he can survive a counter or a miss and still has a level to gain. If you
want the drop more, choose a fighter who has room for it.

## Battle-driven growth and a concrete level-up example

A hit can earn its attacker EXP. A kill adds a bonus based on the level difference, so
a lower-level fighter may earn more from the same enemy. Both contributions share a
49-point limit for the action. A healer has a separate way to grow by restoring HP, up to
25 points per action. Battle modifiers and random rolls still affect the final award.
You can share the proceeds of a kill back in town. You can’t give the attacker’s EXP to
someone in reserve. [EXP brackets and thresholds](battle-numbers.md#5-action-exp-kill-brackets-thresholds-and-level-up)

### Worked example: level-up raises maxima without healing (**Confirmed** controlled observations)

Suppose the final award is 24 EXP. In separate Battle01 cases, starting at 75 leaves
the fighter at 99, while 76 buys a level and leaves 0. Bowie starts at 99, reaches level 2
with 23 left over and gains two points of maximum HP. He still has 12 HP and 8 MP.

In a separate case Slade goes from level 39 to 40 as a thief (THIF). His base ATT rises
from 45 to 47. His equipped Short Knife adds 5 for **52 ATT**. His maximum HP rises from
42 to 44. **He still has 7 HP.** If he has to survive another hit, count those seven.
If he can make it to a fresh battle alive, he’ll start with the full 44. That recovery
also reaches Peter and Lemon even if fallen, and skips other fallen allies.
[Stat refresh](../../contracts/party/level-up.md#confirmed-current-and-derived-stat-refresh) · [New battle](../../contracts/battle/battle-control-lifecycle.md#new-battle)

At 40, Slade has reached his class cap. Crossing 100 EXP still spends the points and
gives him no level. If another fighter can still grow, let them take the opportunity.
To put Slade’s next level within reach, visit the priest.

## Party development

### Definitions, current class, and promotion

Slade could have promoted as early as level 20. Waiting let him keep growing as a thief.
Promoting opens the ninja’s growth table, equipment choices and level cap of 99. He starts
at level 1 with 0 EXP, keeps his earned stats and current HP and MP, and takes his new class’s
movement, resistance and special attack chances. For combat EXP he already counts as
level 21. Against much weaker enemies he may get little out of the next finishing blow.

Any joined member with a valid class change and a stored level of at least 20 can promote, even
in reserve or fallen. Regular promotion is free. A special promotion can use an item carried
by **any joined member**, including a reserve. Fetch it first if it’s in the Depot. Declining
the special offer leaves the regular choice open. Only final acceptance spends the item.
The complete original transaction and reload after power loss remain **Unknown**.
[Class and inventory changes](../../../../remake/docs/application/church-promotion-design.md#original-rules-that-the-implementation-must-preserve)

### Carried gear becomes an equipped contribution

**Check Slade’s weapon before sending him back.** Promotion to NINJ or MMNK unequips the
weapon and leaves it in the pack. The knife still costs a slot, and the old 52 ATT included
a bonus he’s just lost. Choose a weapon the new class can equip. A ring can be worn alongside
it. In Battle18, even a pack with the right sword won’t do. Bowie must equip the Achilles
Sword himself to hurt Taros with an ordinary physical attack.
[Taros](tactical-battle-loop.md#equipment-can-gate-an-effect-taros)

### Learning spells adds or upgrades an option

For a caster, check the spellbook before agreeing. A Sorcerer (SORC) trades the whole book
for DAO 1. Refuse that extra confirmation to keep both the book and the promotion item.
Other promotions retain the book.

A level-up checks the exact learning threshold for the ally and class. The usual promoted
bonus is 20 levels. TORT (class 11) gets it here even though the higher level cap starts
at class 12. A higher rank replaces the old one even in a full four-slot book. An equal
or lower rank changes nothing. A new spell needs an empty slot. To cast it you still need
MP and a target in range. [Spellbook](../../contracts/party/spellbook-state.md)

### Joining, fighting, following, and being alive

Training a new recruit costs somebody a place once the usual 12 are active. At Creed’s,
a recruit can join and follow a full party yet remain in reserve. Joining leaves their HP
untouched. Use Caravan Join or Purge to change the lineup. You keep the members and their
items, can’t remove the leader and won’t revive anyone by swapping.

Battle32 makes an exception. Jaro can switch sides mid-battle as a thirteenth active member
with his own ally stats and HP, under AI control. First victory releases that control and
puts him in reserve. To direct him in a later battle you still need to field him alive
and able to act.

## Gold, item capacity, and services

### Custody, storage, and active membership

If you want Slade to land the finishing blow, **make room in his pack before the fight**.
Each member has four slots including worn gear. Give a spare item to a reserve or deposit
it in the Caravan’s 64-slot Depot. A full recipient can exchange items during Give or
withdrawal. An equipped cursed item blocks transfer, replacement, removal, dropping and
deposit. An empty space in storage won’t help catch a drop.

### Sources, receipts, and the capacity decision

| What you’re collecting | Whose pack matters? | What if there’s no room? |
| --- | --- | --- |
| Enemy drop | The acting fighter must be alive and have room. | Once the drop succeeds, the game marks it taken and removes it from the enemy before delivery. The rare Taros Sword goes to Deals. An ordinary Short Rod is lost. Neither can be retried. |
| Ordinary field Search | The leader first, then other joined members. | The chest closes or the pickup stays available. Come back later. |
| Sky Orb or Force Sword | All joined packs. | You must discard a suitable item. Cancel, unsellable items and equipped cursed gear won’t work. A discarded rare item goes to Deals and you’re asked again until you discard a non-rare item. |
| [Arm of Golem](../../../research/chapters/moun-nazca-grans/moun-town-painter-and-golem-arm.md#arm-of-golem-appearance-and-search-admission) | You can decline. If you accept, the game checks joined members. | It remains available. You can leave without discarding anything. |

Of the 30 enemy drop records, only the Taros Sword, Iron Ball and Counter Sword also
require a zero roll out of 32. A failed roll leaves the item and the one-time chance
intact. A successful drop to a dead fighter follows the same route as a full pack.
[Drop and delivery rules](../../../research/party/enemy-promotions.md#confirmed-enemy-item-drop-table-and-consumer-policy)

### Shops, Church, and Caravan services

Gold goes to the party whichever fighter made the kill, up to a balance of 9,999,999.
[Gold limit](../../../research/battle/runtime-rng-and-battle-math.md#confirmed-gold-addition-and-cap-boundaries)
If your new level 1 ninja fell and you’ve saved exactly 5,000 G for a Mithril weapon,
which will help him fight next time?

#### Church: recovery, promotion, and saving

**Raise Slade first if you want him to fight.** Raise costs ten times the stored level
plus 200 G for a promoted member. That’s 210 G here, leaving **4,790 G**, short of the
smith’s fee. The priest offers fallen members in order and restores up to 200 HP, capped
at maximum HP. MP stays as it was. Promotion alone leaves a fallen member down.

Cure handles poison (10 G), stun (20 G), then curse (a quarter of the item price rounded
down), each confirmed and paid separately. A Dark Sword curse alone costs 4,250 G. If you
can cast [DETOX 3 or 4](../../contracts/battle/spell-resolution.md#confirmed-detox-status-clearing-subset),
clearing the curse also unequips cursed gear. Saving is free, records the Egress return
point and restores neither HP nor MP.

#### Source-static service exchanges

To cover a shortfall, sell spare gear for `floor(price × 3 / 4)`. Unsellable items and
equipped cursed gear are refused. Sold rare gear enters Deals, capped at 15 of each item.
Look in a shop that has stock in Deals and doesn’t normally sell that item. Repairing
broken gear costs `floor(price / 4)` and leaves any curse to be treated separately.

Buy only after checking the intended wearer. The shop needs enough gold and a free slot.
You pay and get the item before the equip prompt. Decline or find a cursed weapon blocking
the switch and the purchase still stands. The original’s complete shop interaction and
behavior if interrupted remain **Unknown**.

### Mithril orders: placement, readiness, and collection

Once you have **1 Mithril and 5,000 G** to spare, the Dwarven Village smith lets one person
supply the metal, another specify the weapon by their eligible promoted class and a third
collect it. Up to four orders can normally be outstanding.

1. **Order for the intended wearer.** The smith rolls the weapon for that class when you
   pay. Choosing another recipient later won’t reroll it.
2. **Leave and come back.** A fresh exploration entry makes orders ready. Waiting, walking
   around or taking stairs on the same map won’t. Collect ready weapons before placing
   another order or the ones left behind will have to wait again.
3. **Check the recipient.** Orders come up in slot order. Cancel or choose a full pack
   and the weapon waits. Accept it with room and the order clears before you decide
   whether to equip it.

**Inferred** from those rules, a compatible recipient still wearing a cursed Dark Sword
can take delivery but can’t switch weapons. The new weapon is in the pack and the payment
is final. The complete original return trip and persistence after power loss remain
**Unknown**. [Smithing rules](../../../research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md)

<a id="persistence-fidelity-and-modernization-boundaries"></a>

## Before you leave town

On the way out of town, check Slade’s place in the lineup, his HP, his equipped weapon
and the space in his pack. A teammate can earn the money for him. He needs his own
chance to act to earn the next level. Returning from battle or closing a service menu
doesn’t save these changes. The original save includes allies, items, gold, flags and
orders. Full recovery after a restart remains **Unknown**.
[Remake field saves](../../../../remake/docs/application/opening-session-lifecycle.md) · [Battle saves](../../../../remake/docs/application/battle-save-and-continue.md)

<a id="basis-evidence-map-and-compatibility-links"></a>

## Rules and evidence

| Topic | Canonical contract & original evidence owners |
| --- | --- |
| Membership, active cap 12, Creed & Jaro | [Membership](../../contracts/party/party-membership-state.md), [roster](../../contracts/party/party-roster-state.md), [Creed](../../../research/chapters/southern-travel-creed/creed-return-fairy-and-recruitment-choices.md), [Battle32 Jaro](../../../research/chapters/moun-nazca-grans/battle32-activation-jaro-and-first-turn-dispatch.md) |
| Ally/item/spell definitions & spellbook | [Ally data](../../contracts/party/ally-definition-data.md), [item data](../../contracts/party/item-definition-data.md), [spell data](../../contracts/party/spell-definition-data.md), [spellbook](../../contracts/party/spellbook-state.md) |
| Growth, EXP thresholds, caps & refresh | [Battle Numbers & Growth](battle-numbers.md), [Level-up contract](../../contracts/party/level-up.md), [ally growth](../../../research/party/ally-growth.md), [runtime battle math](../../../research/battle/runtime-rng-and-battle-math.md) |
| Gold, drops & field/story capacity | [Enemy rewards](../../../research/party/enemy-promotions.md), [field Search](../../../research/world/field-search-control.md), [Sky Orb](../../../research/chapters/moun-nazca-grans/battle34-outcomes-and-sky-orb-handoff.md#sky-orb-mandatory-inventory-award), [Force Sword](../../../research/chapters/final-confrontations-ending/battle39-outcomes-and-force-sword-route.md#map42-attraction-extraction-and-mandatory-inventory) |
| Shop, Church, Caravan, Deals & Mithril smith | [Services](../../contracts/party/service-interactions.md), [Caravan & Deals](../../contracts/party/caravan-and-deals-state.md), [common menus](../../../research/presentation/common-menus.md), [Mithril smithing](../../../research/chapters/moun-nazca-grans/dwarven-village-and-mithril-smithing.md) |
| Save domain & remake support | [Save contract](../../contracts/system/save-system.md), [capability status](../../../../remake/docs/capability-status.md#campaign-feature-trace) |
