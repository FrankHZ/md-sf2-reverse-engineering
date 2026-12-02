# Battle27–29 Interest Points

[中文](../../zh-CN/synthesis/analyses/battle27-29-interest.md) ·
[Per-battle index](battle-design-index.md) ·
[Growth baseline](battle-growth-baseline.md)

## Comparison setup

Compare numbered slots 26 through 29 at first fresh entry in US retail Normal.
The road out of Pacalon leads toward Tristan. The Pangoat Valley Bridge and the shrine
entrance have separate admissions. Battle28 completion is not a prerequisite of the
Battle29 admission path.
[Tristan route](../../../research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md) ·
[Bridge entrance selection](../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#both-entrances-unlock-and-ordered-admission)

**Confirmed.** Count living enemy placements at entry. “New” means a type absent from
the previous slot. HP / ATT / DEF uses final Normal ATT after difficulty and equipment.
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

## Battle27 compared with Battle26

**Confirmed.** The road north of Pacalon adds a flying breath attacker and keeps the
Lizardman leader clear.

| Change | First-visit facts |
| --- | --- |
| Roster | **15 → 16**. Two Wyverns are new (**2/16**, 12.5%). The other 14 placements are 4 Dark Snipers, 3 Lizardmen, 3 Dark Soldiers, 3 Dark Bishops and 1 Wizard. Lesser Demons leave. The Wyvern's **46 / 72 / 39** is **+6 / +11 / +2** over a Lesser Demon. Its critical can poison. It is weak to ice and strongly resists fire. |
| Breath and magic | A Wyvern has 0 MP and `FLAME 1` (0 MP, range 1, radius 0, fire power 16). The normal unconfused enemy attack selector can admit it at 0 MP. It still competes with a physical attack, and its definition bypasses the usual spell-silence check. Enhanced fire damage is **16–20** per fire-neutral target without a critical. The Wizard keeps `BLAZE 3` and three Bishops carry `AURA 1` and `BLAST 3`. |
| Clear and terrain | The first Lizardman's defeat with Bowie alive can clear the field. There is no fresh neutral. Map74 uses a 32×48 crop at (2,16), its own terrain and terrain-based combat backgrounds. The party templates cluster at the south end. Four regions gate selected groups on the way toward the leader's northern position. |

[Formation, terrain and enemy definitions](../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) ·
[Leader clear](../../../research/chapters/northern-travel-mitula/battle27-outcomes-through-tristan-admission.md#conditional-terminal-handling)

## Battle28 compared with Battle27

**Confirmed.** The bridge keeps Wyverns, adds high-ATT Worms and changes the leader
to a caster. Its rescue scenes and combat each have their own conditions.

| Change | First-visit facts |
| --- | --- |
| Roster | **16 → 16**. Nine placements use types absent from Battle27 (**9/16**, 56%): 4 Worms, 4 returning Lesser Demons and 1 Master Monk. Seven placements retain types: 3 Wyverns and 1 each of Wizard, Dark Soldier, Lizardman and Dark Sniper. Worms have **45 / 75 / 40** and poison criticals. |
| Magic | The 39-MP Master Monk replaces the Bishops' area healing with learned `HEAL 4` (20 MP, range 0–1, single-target full recovery) and `DISPEL 1` (5 MP, range 1–2, radius 1). With the initial learned rank, the healing rank selector can choose rank 4 for a candidate missing at least 29 HP. Its MP lookup uses a different key from the spell's cost, and a reachable cast still has to be found. `DISPEL 1` can pass the support filter. Lesser Demons restore `BLAZE 3`. Their learned `BOOST 2` remains excluded by that filter. |
| Bridge and scenes | Two Map74 warps, at (50,31) and (52,31), can enter the bridge under its own unlock. The 26×38 Map47 crop has dedicated terrain, a fixed bridge backdrop and three activation regions. The party templates are in the northwest, and three Worms, a Lizardman and a Dark Sniper use a sentry stream with no standalone move command. The rescue scene uses quake and hit-sound requests, and a post-battle scene moves a visual projectile. The scripts supply no bridge collapse, HP damage or countdown. |
| Victory | The opening woman is a 0-HP neutral in battle and is outside the living enemy count. The Wizard has **37 / 59 / 40**. His defeat with Bowie alive can clear the field. Cameela appears in the later scene. |

[Bridge entry, battle and scenes](../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md)

## Battle29 compared with Battle28

**Confirmed.** The shrine approach adds two heavy melee types to a roster that keeps the
bridge's breath and healing spells.

| Change | First-visit facts |
| --- | --- |
| Roster | **16 → 15**. The Dark Knight and two Orc Lords are new (**3/15**, 20%). The other twelve are 4 Worms, 3 Wyverns, 3 Master Monks and 2 Wizards. The Dark Knight has **50 / 76 / 48** with a Chrome Lance. Orc Lords have **46 / 73 / 44** with Heavy Lances. Both weapons are adjacent, even though the two weapon types differ. |
| Magic | Three Master Monks retain `HEAL 4` and `DISPEL 1`. The two Orc Lords have 13 MP and also learn `DISPEL 1`. Its ordinary support scoring needs at least two qualifying casters in the candidate area. The two Wizards retain `BLAZE 3`; three Wyverns keep `FLAME 1`. |
| Leader and terrain | The priest in the opening scene is revealed as a Dark Knight. The fresh roster places Dark Knight in the first enemy slot, and his defeat with Bowie alive can trigger leader cleanup. Master Monks are supporting enemies. Map0's 32×38 shrine-exterior crop has separate terrain, a fixed shrine backdrop and four activation regions. The party templates are south of the Dark Knight and his nearby support. |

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
| 27 Battle26 Lesser Demon → Bowie | 23–29 damage · 2–3 hits | 8–10 damage · 7–9 hits |
| 27 Wyvern → Bowie | 30–40 damage · 2 hits | 17–21 damage · 4 hits |
| 27 Wyvern `FLAME 1` → fire-neutral Bowie | 16–20 damage · 3 hits | 16–20 damage · 4–5 hits |
| 28 Worm → Bowie | 33–43 damage · 2 hits | 18–24 damage · 3–4 hits |
| 28 Bowie → Wizard | 16–20 damage · 2–3 hits | 22–28 damage · 2 hits |
| 29 Bowie (equipped ATT / MP) | `HERO` Lv6 · 62 / 16 | `HERO` Lv14 · 70 / 19 |
| 29 Bowie → Dark Knight | 12–14 damage · 4–5 hits | 18–22 damage · 3 hits |
| 29 Bowie's highest `BOLT` → lightning-neutral Dark Knight | `BOLT 1` (8 MP) · 13–17 damage | `BOLT 2` (15 MP) · 16–20 damage |

Bowie's higher DEF reduces the Wyvern's physical damage while the breath keeps its
damage range. The bridge's Wizard takes fewer landed hits than the Dark Knight at their
respective references. At the higher Battle29 reference, the earlier Buster Sword
would take 3–4 landed hits on the Dark Knight, compared with 3 for the Great Sword.

**Unknown.** Natural route, arrival levels, rolled growth, purchases, reachable paths,
land effect at contact, actual casts and turn order remain open. The crops, terrain
selectors and formations describe the starting fields.

## Source notes

Original source is pinned to SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The linked research owners retain the USA retail provenance.

| Check | Pinned source |
| --- | --- |
| Roster, terrain and victory | `spriteset27.asm` through `spriteset29.asm`, `enemydefs.asm`, `battlemapcoords.asm`, `terrainentries.asm`, `custombackgrounds.asm`, `enemyleaderpresence.asm` and `CountRemainingCombatants`. |
| Scenes and magic | `bbcs_28`, `abcs_battle28`, `bbcs_29`, `spelldefs.asm`, `spellelements.asm`, `GetNextUsableAttackSpell`, `DetermineHealingSpellLevel`, `command/support.asm` and `AdjustSpellPower`. |
| Equipment and growth | `Map2_EntityEvent7`, `shopinventories.asm` index 10, `itemdefs.asm` 63/64/77/79, `allystats00.asm` and `growthcurves.asm`. Hero Lv4/6/12/14 linear numerators are 26/44/97/114. |
