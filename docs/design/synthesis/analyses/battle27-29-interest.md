# Battle27–29 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle27-29-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

**If someone rushes the leader now, can help arrive in time?** North of Pacalon, check how much HP a
flying Wyvern can take before help arrives. On the bridge it may pay to pass defenders if the party
can finish the Wizard in one push. At the shrine, count the opportunities for enemies to heal the
damage back.

Entering the fight outside the shrine does not require clearing the bridge. All three leaders can
trigger cleanup on defeat with Bowie alive. These **Inferred** first-visit comparisons on US Normal
assume ordinary promotion at Swordsman Lv20 and a Great Sword bought and equipped in Pacalon. The
[two Hero projections](#comparison-setup) start the [damage examples](#two-level-strength-comparison)
at full HP and MP. Physical singles use effective 0% defender land effect. Exclude healing and
special effects. Actual reach and turn order remain open.

## Battle27 compared with Battle26

The ambush had one Lizardman. The northern road has three among sixteen enemies. Only the one
starting at `(15,19)` is the leader. Before passing the other two to head north, keep healing within
reach of the vanguard. Four activation regions and two flying Wyverns complicate the approach.

At 48 HP Bowie could survive two physical hits from the previous fight's Lesser Demon for a minimum
of 46 damage. Two from a Wyvern deal at least 60 damage. A first hit of 40 leaves just 8 HP, low
enough for even a breath attack to finish him. Look for a position from which the healer can help on
their next turn before advancing.

At 65 HP and 51 DEF Bowie loses at most 63 HP to three physical hits from a Wyvern. But `FLAME 1`
still deals 16–20 against a fire-neutral target. It hits one adjacent target at power 16, costs no MP
and bypasses the usual Silence check. The Wyvern can choose a physical attack instead. If healing
will be late and adjacency is unavoidable, consider turning back to focus on it. Its ice weakness and
strong fire resistance also matter when choosing a spell.

[Formation, terrain and enemy definitions](../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) ·
[Leader clear](../../../research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md#conditional-terminal-handling)

## Battle28 compared with Battle27

Three Wyverns remain on the bridge. The rescue adds shaking and sounds of impact. Before splitting
up, check the objective. The woman is a neutral with 0 combatant HP. Cameela appears later and a
projectile crosses the scene after battle. These scenes cause no bridge collapse, HP loss or
countdown. Among sixteen enemies, the **Wizard** starting at `(11,24)` can end the fight early.

A nearby Worm gives a more immediate reason to hurry. Three of four Worms use sentry orders with no
standalone move command. If exposed, Bowie falls in two hits at Lv4 and three or four at Lv12.
Against the Wizard's 37 HP and 40 DEF, a Great Sword at Lv4 deals 16–20. Two hits could leave 5 HP,
so have help ready. The higher sample deals 22–28 for a two-hit finish. Keeping the Buster Sword
gives 13–17 at 57 ATT for three hits or 19–25 at 65 ATT for two. Upgrading saves no hits in the
higher sample.

Before spreading attacks, check whether the Master Monk can get close. With 39 MP it knows `HEAL 4`,
a full single-target recovery at range 0–1 for 20 MP. From its initial learned rank it can select
that rank for a candidate missing at least 29 HP. The
[MP check for rank selection](../../../research/battle/battle-ai.md#healing-spell-level-decision)
differs from the actual cost and a casting position must still be found. If the Wizard survives two
Great Sword hits at Lv4 it has already lost at least 32 HP. Finishing those last few points could
save the party from starting over.

[Bridge entry, battle and scenes](../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md)

## Battle29 compared with Battle28

Among fifteen enemies outside the shrine, the priest revealed as a Dark Knight is the leader. He has
50 HP and 48 DEF. Three Master Monks can heal, one starting beside him. Two Great Sword hits in the
higher sample deal 36–44, enough to open the possibility of full healing while leaving the Knight
alive. If nobody can cover the remaining 6–14 HP in time, consider disrupting the healer first.

**Upgrade the sword or cast lightning?** Against this lightning-neutral target check how many hits an
upgrade saves.

- At the lower level a Buster Sword (59 ATT) deals 9–11 for five or six hits. A Great Sword (62 ATT) deals 12–14 for four or five. `BOLT 1` deals 13–17 per cast, but spending all 16 MP buys only 26–34 damage. Someone still has to finish the job.
- At the higher level the Buster Sword (67 ATT) deals 15–19 for three or four hits. The Great Sword (70 ATT) deals 18–22 for three. `BOLT 2` deals 16–20 and costs 15 of 19 MP, leaving 4. In melee against the leader alone the sword saves MP. Lightning's range of 1–3 and radius of 2 become attractive if melee is out of reach or the cast can catch supporting enemies too.

The Dark Knight and both Orc Lords need adjacency to use their lances. If several casters advance
together, remember all three Master Monks and both Orc Lords know `DISPEL 1`. At least two eligible
casters in the area can invite a Silence attempt. Keep enough distance to limit that risk while
concentrating fire.

[Opening, source roster and terrain](../../../research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md) ·
[Leader clear](../../../research/chapters/northern-travel-mitula/battle29-outcomes-and-shrine-exterior-route.md#conditional-terminal-and-escape-returns)

## Two-level strength comparison

**Inferred.** Physical rows show ordinary landed singles at effective 0% defender land
effect. Spell rows specify elemental resistance. Start at full HP and omit criticals,
follow-ups, status and healing. Hold the Battle27 Bowie profile fixed for the Demon/Wyvern
comparison. The bridge uses the same anchors and equipment.
[Physical resolution](../../contracts/battle/combat-resolution.md#confirmed-resolution-pipeline) ·
[Spell resolution](../../contracts/battle/spell-resolution.md#confirmed-damage-pipeline)

| Battle and matchup | `L_ref` | `L_grind` |
| --- | --- | --- |
| 27–28 Bowie (HP / ATT / DEF) | `HERO` Lv4 · 48 / 60 / 32 | `HERO` Lv12 · 65 / 68 / 51 |
| 27 Battle26 Lesser Demon (61 ATT) → Bowie | 23–29 damage · 2–3 hits | 8–10 damage · 7–9 hits |
| 27 Wyvern (72 ATT) → Bowie | 30–40 damage · 2 hits | 17–21 damage · 4 hits |
| 27 Wyvern `FLAME 1` → fire-neutral Bowie | 16–20 damage · 3 hits | 16–20 damage · 4–5 hits |
| 28 Worm (75 ATT) → Bowie | 33–43 damage · 2 hits | 18–24 damage · 3–4 hits |
| 28 Bowie → Wizard | 16–20 damage · 2–3 hits | 22–28 damage · 2 hits |
| 29 Bowie (equipped ATT / MP) | `HERO` Lv6 · 62 / 16 | `HERO` Lv14 · 70 / 19 |
| 29 Bowie → Dark Knight | 12–14 damage · 4–5 hits | 18–22 damage · 3 hits |
| 29 Bowie's highest `BOLT` → lightning-neutral Dark Knight | `BOLT 1` (8 MP) · 13–17 damage | `BOLT 2` (15 MP) · 16–20 damage |

**Unknown.** Natural route, arrival levels, rolled growth, purchases, reachable paths,
land effect at contact, actual casts and turn order remain open. The crops, terrain
selectors and formations describe the starting fields.

## Comparison setup

Compare numbered slots 26 through 29 at first fresh entry in US retail Normal.
The road out of Pacalon leads toward Tristan. The Pangoat Valley Bridge and the shrine
entrance have separate admissions. Battle28 completion is not a prerequisite of the
Battle29 admission path.
[Tristan route](../../../research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md) ·
[Bridge entrance selection](../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#both-entrances-unlock-and-ordered-admission)

**Confirmed.** Count living enemy placements at entry. HP / ATT / DEF uses final Normal ATT after difficulty and equipment.
The random-battle upgrade table omits Battles27–29. Each roster keeps its definition gear, with no placement-added items or battle-specific action drops.
[Normal ATT and roster convention](battle24-26-interest.md#comparison-setup)

**Inferred comparison levels.** Use the [lower weighted median and EXP taper](battle-growth-baseline.md#use-the-two-comparison-levels).
List each leader separately. In Battle27, the two Wyverns set the ordinary Lv26 ceiling
and the lone Wizard is listed separately at the same level. The bridge has one Lv28
Master Monk, two levels above the ordinary ceiling. Outside Mitula's Shrine there are
three Master Monks, so they count in the ordinary group. At the bridge's higher sample,
the lone Monk still gives 30 base kill EXP and reaches the 10 bracket at effective Lv34.
The ordinary ceilings in the table give 10 base kill EXP at each higher sample.

| Battle | Ordinary enemy levels by count | Separate enemies | Effective `L_ref` / `L_grind` |
| --- | --- | --- | --- |
| 27 | Lv23 ×6, Lv24 ×6, Lv26 ×2 | Lv24 Lizardman (leader), Lv26 Wizard | 24 / 32 |
| 28 | Lv22 ×4, Lv23 ×1, Lv24 ×2, Lv25 ×4, Lv26 ×3 | Lv26 Wizard (leader), Lv28 Master Monk | 24 / 32 |
| 29 | Lv25 ×4, Lv26 ×5, Lv27 ×2, Lv28 ×3 | Lv27 Dark Knight (leader) | 26 / 34 |

Use active, living Hero Bowie. Assume ordinary Church promotion at Swordsman
displayed Lv20 and the baseline's projected Lv20 inheritance. Add cumulative Hero
growth at displayed Lv4/12 for effective Lv24/32, or Lv6/14 for effective Lv26/34.
The lower rows learn `BOLT 1` at effective Lv22. The higher rows have `BOLT 2` from
effective Lv31. Bowie retains `EGRESS` in all rows.
[Promotion and spell learning](battle-growth-baseline.md#two-ordinary-promotion-samples)

Hold Great Sword (+29 ATT, Hero eligible) across both brackets. Pacalon's weapon
counter sells it at zero-based index 10 on the first drought-state visit, before
Battle27. The sample assumes a purchase and equip at that counter. Earlier Buster
Sword (+26 ATT, Hero eligible) remains a legal alternative.
[Pacalon stock](../../../research/chapters/northern-travel-mitula/pacalon-interactions-and-castle-handoff.md#shop-catalogs-and-priest-boundary) ·
[Earlier Buster Sword](battle24-26-interest.md#comparison-setup)

## Source notes

Original source is pinned to SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The linked research owners retain the USA retail provenance.

| Check | Pinned source |
| --- | --- |
| Roster, terrain and victory | `spriteset27.asm` through `spriteset29.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm` and `CountRemainingCombatants`. |
| Scenes and magic | `bbcs_28`, `abcs_battle28`, `bbcs_29`, `spelldefs.asm`, `spellelements.asm`, `GetNextUsableAttackSpell`, `DetermineHealingSpellLevel`, `command/support.asm` and `AdjustSpellPower`. |
| Equipment and growth | `Map2_EntityEvent7`, `shopinventories.asm` index 10, `itemdefs.asm` 63/64/77/79, `allystats00.asm` and `growthcurves.asm`. Hero Lv4/6/12/14 linear numerators are 26/44/97/114. |
