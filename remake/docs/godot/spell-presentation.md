# Battle Spell Presentation

> - **Host, battle scenes & audio:** [Godot Host and Presentation](presentation.md) · [Battle Presentation](battle-scenes.md) · [Audio](audio.md)
> - **Canonical media & inventory:** [Private Media Pipeline](../content/asset-pipeline-workflow.md) · [Asset Inventory](../content/asset-inventory.md) · [Presentation Assets](../content/presentation-assets.md)
> - **Live debug & historical logs:** [Local Game Debug Port](../verification/debug-port.md#launch-and-operate) · [Historical Spell Presentation Records](../evidence/spell-presentation-records.md)

**Standard scope.** [#2104] tracks every USA spell-table family and rank through gameplay admission,
scene delivery, and verification. Use this entry for **current** spell presentation ownership, the
complete 89-rank / 44-family coverage table, per-family playback mechanics, and current verification
routes. Per-slice publication logs, completed failures, and legacy `derived/issue2xxx/review-v1`
launchers live in [Historical Spell Presentation Records](../evidence/spell-presentation-records.md).

## Current Spell Presentation Responsibility Chain

| Stage / concern | Current production owner | Authoritative documentation |
| --- | --- | --- |
| **Action legality, MP/wear payment, silence & ordered targets** | Domain/Application rules + Content bindings (`PrivateAttackSpellBindings.cs`, `PrivateSupportSpellBindings.cs`, `PrivateBattleActionBindings.cs`, `PrivateBattleScenarioReader.cs`) | [Gameplay Rules](../domain/gameplay-rules.md) · [Hostile Spells](../domain/hostile-spells-design.md) · [Support Spells](../domain/support-spell-status-design.md) · [Equipment Use](../domain/equipment-use-repair-design.md) |
| **Scene continuation, recipient switches & completion tokens** | `BattleSceneContinuation.cs` · `HealingSceneCursor.cs` (retains per-recipient metadata for allied and enemy recovery) | [Battle Presentation](battle-scenes.md) · [Enemy AURA Handoff](#enemy-aura-recipient-handoff-2317) |
| **Godot effect presenters & fallback policy** | `BattleSceneView` (`.Summon`, `.Healing`, `.Rasters`), `AttackSpellView`, and the 15 per-family `*Effect*` views (`BlazeMeteorEffect`, `FreezeEffect`, `BoltEffect`, `BlastEffect`, `DetoxEffectView`, `DebuffEffectView`, `BuffEffectView`, `DesoulEffectView`, `AbsorbEffectView`, `DaoEffectView`, `ApolloEffectView`, `NeptunEffectView`, `AtlasEffectView`, `AquaEffect`, `KiwiBreathEffect`) | [Family Playback Mechanics](#family-playback-mechanics-current-rules) |
| **Canonical four-role media selection & Original/HD variants** | [`selection.json`](../content/metadata/selection.json) (canonical four-role `gameplay` / `opening` / `entry` / `display-catalog` selection) · `sf2tool.remake_media_metadata` | [Private Media Pipeline](../content/asset-pipeline-workflow.md) · [Graphics Variants](#graphics-variants) · [Asset Inventory](../content/asset-inventory.md#battle-raster-variant-binding-2177) |
| **Real audio cues & whole-clip replacement slots** | `SessionAudio.cs` (cast `77`, recovery `113`, warp `89`, breath `92`/`104`, rumble `93`, PSH `97`, strike `106`, summon `108`/`110`/`115`/`116`/`118`/`83`/`84`, wind `114`, bolt `119`, freeze `120`) | [Audio](audio.md) |
| **Input gating, held speed (`1.5×`–`3×`), Reduced Flash & coin skip** | `BattleClock`, `BattleSessionView`, `GameInput`; early Confirm never discharges active cast tokens; reading stays at 1× | [Host Hold Speed](../verification/host.md#hold-speed-preference-2168) · [Input Remapping](input-remapping.md) |

- **Evidence-level boundary (do not conflate):** (1) **Prepared retail tiles** in the asset library,
  (2) **production-reader scene bindings**, (3) **controlled native casts**, and (4) **natural
  full-campaign play** are four separate claims. For example: `#2409` natively verified multi-target
  learned `BLAZE 2` (selector `33`) while `KATON` and equipment flame callers share the selector
  without fresh `#2409` runs; `#2317` verified controlled Battle19 enemy `AURA 1` recipient handoff
  rather than natural enemy opportunity; and equipment Use (`getspellanimation.asm`) reads the
  spell's animation selector with an Item gesture while non-equipment consumables (`Shining Ball`,
  `Blizzard`, `Fairy Powder`, `Fairy Tear`, `Medical Herb`) keep selector `NONE`.
- **Closed dispositions:** `#1716` (`not_planned`) and `#1456` (`completed` with explicit gap
  dispositions) were closed by user decision—intermittent ObjectDB exit warnings/crashes and
  foreground human visual/hardware acceptance remain **Unknown**, not confirmed fixes.

---

## Source and status

**Confirmed** for table membership and selector assignments. The [USA ROM manifest](../../../manifests/roms/sf2-us.json)
(SHA256 `9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`) and the
[byte-identical vanilla rebuild](../../../docs/research/reproducible-original.md) bind the source to
SF2DISASM revision `c834c652b6862bc5679fd7f69a38a7093206efc6` with `VANILLA_BUILD=1`. Read
`table_SpellDefinitions` at `0x176A6–0x1796E`: **89 records in 44 families**, including item,
innate, and special effect records. The coverage table below accounts for all 89 rank records
exactly once. `POWDER 1` and `G_TEAR 2` use `NONE` on both the table and non-equipment action path;
`G_TEAR 1` has no matching retail `useSpell` row. `SPELL_NOTHING` is a sentinel. Standalone
projectiles (arrows, spears) belong to their own consumers.
[Spell definitions](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/spells/spelldefs.asm) ·
[Selector equates](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/sf2enums.asm)

For a static comparison against pinned `$upstream` at `$pin = 'c834c652b6862bc5679fd7f69a38a7093206efc6'`:

```powershell
git -C $upstream show "$($pin):disasm/data/stats/spells/spelldefs.asm" |
    Select-String '^\s+(entry|animation)\s+'
git -C $upstream show "$($pin):disasm/code/gameflow/battle/battleactions/getspellanimation.asm"
git -C $upstream show "$($pin):disasm/data/stats/items/itemdefs.asm" |
    Select-String '^\s*(;\s*\d+:|useSpell\s+)'
```

In the selector column, `v1–v4` means logical variation numbers (`00/20/40/60` hex in `sf2enums.asm`;
enemy origin bit is `80` hex). The
[original scene dispatcher](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battleactions/getspellanimation.asm)
reads the rank selector for an unsilenced learned cast or equipment Use; non-equipment Use keeps
selector `NONE`; battle actions can override the table (e.g., `PRISM_LASER`).

- **Original assets bound:** private playback with prepared original rasters within the named package.
- **Original mechanism bound:** effect (`BUFF`, `ABSORB`) needing no spell tiles.
- **Original item gesture bound:** deliberate `NONE`-selector consumable Item route.
- **Partial:** identifies what the player sees and which effect remains open.
- **Modern presentation / Placeholder:** deliberate modern delivery choice vs. retained primitive placeholder.
- **Unavailable / Unknown:** missing production gameplay/content path vs. unverified evidence (including natural reach when only a controlled cast was observed).

## Graphics variants

Prepared `BLAZE 1–4`, `FREEZE 1–4`, `BOLT 1–4`, `BLAST 1–4`, `DESOUL 1–2`, `DETOX 1–4`, `DEBUFF`,
`DAO`, `APOLLO`, `NEPTUN`, `ATLAS`, `AQUA 1–2`, `FLAME 1–3`, `KIWI 1–4`, and allied/enemy `HEALING_FAIRY` raster
groups select a **complete** optional 4× HD frame group atomically at the Original draw extents.
Any missing HD member falls back wholly to that group's Original art; partial Original groups fail
explicitly at admission/presentation; an absent optional group retains the explicit modern/legacy
fallback without substituting another spell family. Effects without spell rasters (`BUFF`, `ABSORB`)
use the existing atomic Original/HD actor and weapon groups.
[Binding contract](../content/asset-inventory.md#battle-raster-variant-binding-2177)

---

## Coverage by family and rank

All **89 retail rank records across 44 families** (static table completeness ≠ natural reach or full visual acceptance):

### Recovery, support and retreat

| Retail rows | Original selector | Gameplay, package and scene | Remaining owner |
| --- | --- | --- | --- |
| HEAL 1–4 | HEALING_FAIRY v1–v4 | **Original assets bound** for private allied self/teammate casts (light fairy, 77/113 cues; native HEAL1–3 settings + Sarah Battle26 HEAL4) and controlled pre-voyage enemy HEAL1 (evil fairy) plus controlled Battle19 Master Monk HEAL3. | [HEAL scenes](#heal-spell-scenes) · [Enemy healing](#enemy-healing-family-2227) · [Battle19](../application/battle19-repeat.md#controlled-comparisons). Higher-rank enemy playback & hardware timing remain **Unknown**. |
| AURA 1 | HEALING_FAIRY v1 | **Original assets bound** for admitted private allied content (engine ordered recovery; ordinary native allied cast **Unknown**) and controlled Battle19 Dark Bishop three-recipient witness (evil fairy, per-recipient metadata). Authored AURA uses its own pulse. | [Enemy AURA handoff](#enemy-aura-recipient-handoff-2317) · [Current spells](../application/church-promotion-design.md#current-battle-spells) · [Authored AURA](battle-scenes.md#authored-aura-recovery). Natural opportunity & timing **Unknown**. |
| AURA 2–4 | HEALING_FAIRY v2–v4 | **Original assets bound** for learned private allied Magic (controlled Battle26 ranks 2/3 & VICR rank 4) and White Ring AURA2 Item Use. | [Private learned AURA](../domain/gameplay-rules.md#private-learned-aura-ranks) · [Equipment recovery](#equipment-recovery-playback-2291) · [#2268](../domain/equipment-use-repair-design.md#whole-game-equipment-agreement-2268). |
| DETOX 1–3 | DETOX v1–v3 | **Original assets bound** for admitted private Magic (effective & paid no-effect casts; suppressed by silence) and Rune Axe DETOX2 Item Use. Field Magic & Antidote/Fairy Powder remain distinct. | [Prepared DETOX](#prepared-detox-presentation) · [Equipment recovery](#equipment-recovery-playback-2291) · [#1965]. Natural acquisition/casts **Unknown**. |
| DETOX 4 | DETOX v4 | **Original assets bound** for private learned Magic with one cast and one end wait around ordered area results. | [DETOX 4 area & field admission](../domain/detox-ranks-design.md#detox-4-area-and-field-admission). |
| BOOST 1 | BUFF1 v1 | **Original mechanism bound** (no-tile flash + 14× PSH 97) for learned Karna and Protect Ring Item Use with actual Magic/Item gesture and ordered AGI/DEF. | [BUFF playback](#buff-family-playback-2282) · [Support rules](../domain/support-spell-status-design.md). |
| BOOST 2 | BUFF1 v2 | **Original mechanism bound** (selector 40 uses same setup/update as 8); learned Karna delivers mixed effective/ineffective area results with one 5 MP debit. Enemy SUPPORT unadmitted. | [BUFF playback](#buff-family-playback-2282). |
| SLOW 1–2 | DEBUFF1 v1–v2 | **Original assets bound** (shared gray cloud group; v2 keeps selector 41 without switching to DEBUFF2 palette). Both Sarah ranks covered in Battle26. | [DEBUFF playback](#debuff-family-playback-2280) · [Support evidence](../domain/support-spell-status-design.md#battle26-ordinary-input-and-reproduction). |
| ATTACK 1 | BUFF1 v1 | **Original mechanism bound** for [Frayja’s learned spell](../domain/support-spell-status-design.md#frayja-learns-attack-1) and equipment Use (Power Ring, Valkyrie, Wish Staff). Enemy SUPPORT excludes ATTACK. | [BUFF playback](#buff-family-playback-2282) · [Equipment authority](../domain/equipment-use-repair-design.md). |
| DISPEL 1 | DEBUFF1 v1 | **Original assets bound** for learned Kazin, existing Battle07 Dark Smoke AI, and Grand Cannon Item Use. | [DISPEL playback](#dispel-playback-implementation-2238) · [DEBUFF playback](#debuff-family-playback-2280). Natural reach & timing **Unknown**. |
| MUDDLE 1–2 | DEBUFF1 v1 for both | **Original assets bound** for both learned Kazin ranks (controlled Battle26 mixed results + Battle25 rank-2 auto/cold Continue) and Giant Knuckles Item Use. | [DEBUFF playback](#debuff-family-playback-2280) · [MUDDLE 2 evidence](../domain/hostile-spells-design.md#controlled-muddle-2-and-cold-continue-in-battle25). |
| DESOUL 1–2 | DESOUL v1–v2 | **Original assets bound** for learned Magic and Dark Sword (v1 Item) across all 26 scenes; v2 adds two souls; strike plays only on `InstantDeath`. | [DESOUL playback](#desoul-family-playback-2307) · [DESOUL rules](../domain/hostile-spells-design.md#desoul-12-implementation-and-evidence). |
| SLEEP 1 | DEBUFF1 v1 | **Original assets bound** (controlled Tyrin 25 Battle26 cast + cold Continue, shared DEBUFF clouds). Natural Tyrin progression remains **Unknown**. | [DEBUFF playback](#debuff-family-playback-2280) · [SLEEP boundary](../domain/hostile-spells-design.md#sleep-1-implementation-and-evidence). |
| EGRESS 1 | NONE | **Modern presentation** (shared text, pulse, tone, fade for spell and Angel Wing with distinct payment; Battle02 cancellation/return/retry). | [Authored EGRESS delivery](battle-scenes.md#authored-egress-delivery) · [#1818]. Original audiovisual parity **Unknown**. |

### Attack Magic

| Retail rows | Original selector | Gameplay, package and scene | Remaining owner |
| --- | --- | --- | --- |
| BLAZE 1 | BLAZE v1 | **Original assets bound** in all 26 scenes (controlled Kazin Battle04 & Galam Mage Battle05). | [Prepared BLAZE1](#prepared-blaze1-presentation) · [Flame family](#flame-family-playback-2293). Natural reach encounter-owned. |
| BLAZE 2 | BLAZE v2 | **Original assets bound** across all 26 scenes, including Black Ring/Heat Axe/Mage Staff. `#2409` natively verified multi-target learned Kazin BLAZE 2 continuing flame/meteors through all recipient reactions. | [Area-cast flame lifetime #2409](#area-cast-flame-lifetime-2409) · [Flame family](#flame-family-playback-2293). |
| BLAZE 3 | BLAZE v3 | **Original assets bound** across all 26 scenes (large flame + 14 large meteors; controlled Battle26 WIZ Kazin, Wizard enemy, Atlas Axe Item). Shares `#2409` multi-recipient continuation. | [Flame family](#flame-family-playback-2293) · [Area-cast flame lifetime #2409](#area-cast-flame-lifetime-2409). |
| BLAZE 4 | BLAZE v4 | **Original assets bound** (large flame, 4 large meteors, 8-part dragon; controlled Battle26 single-target WIZ casts). | [Flame family](#flame-family-playback-2293); modern clock/trajectory distinct from hardware timing. |
| FREEZE 1–2 | FREEZE v1–v2 | **Original assets bound** across all 26 scenes (controlled WIZ Tyrin ranks 1–2; Battle19 Dark Madam enemy FREEZE 2 with mirrored origin/rotation). | [FREEZE family](#freeze-family-playback-2298). Natural reach & hardware timing **Unknown**. |
| FREEZE 3–4 | FREEZE v3–v4 | **Original assets bound** for learned casts (Tyrin area v3, single-target v4 glint) and Freeze Staff Item (v3). Consumable Blizzard remains `NONE`. | [FREEZE family](#freeze-family-playback-2298). |
| BOLT 1–2 | BOLT v1–v2 | **Original assets bound** across all 26 scenes, including Halberd (v1), Evil Ring (v2), and enemy Taros Sword (v2, zero MP/no wear). | [Lightning family](#lightning-family-playback-2301). |
| BOLT 3–4 | BOLT v3–v4 | **Original assets bound** for learned casts (v3: 3 strikes/2 orbs; v4: 4 strikes/4 orbs). THUNDR table row does not admit Holy Thunder. | [Lightning family](#lightning-family-playback-2301). |
| BLAST 1 | BLAST v1 | **Original assets bound** in all 26 scenes (15 fragment/slash rasters; controlled Sarah). | [Prepared BLAST1](#prepared-blast1-presentation) · [Wind family](#wind-family-playback-2306). |
| BLAST 2–4 | BLAST v2–v4 | **Original assets bound** across all 26 scenes (even ranks larger fragments; v3/v4 add cyclone/dust; controlled Sarah 2–4 & Battle26 Dark Bishop BLAST 3). | [Wind family](#wind-family-playback-2306). |
| KATON 1–3 | BLAZE v2–v4 | **Original assets bound** via actual selector with Neutral rules intact. Controlled NINJ casts cover ranks 1 & 3; rank 2 has production-reader binding coverage only (no native cast). | [Flame family](#flame-family-playback-2293). Natural learning/reach & native KATON 2 **Unknown**. |
| RAIJIN 1–3 | BOLT v2–v4 | **Original assets bound** with Neutral rules intact. Controlled NINJ casts cover ranks 1 & 3; rank 2 has production-reader binding coverage only. | [Lightning family](#lightning-family-playback-2301). Natural learning/reach & native RAIJIN 2 **Unknown**. |
| DAO 1–2 | DAO v1–v2 | **Original assets bound** for admitted SORC casts (invocation 0, rising rocks, target deformation, actual-recipient division). | [DAO playback](#dao-family-playback-2310). Natural training, hardware timing & human visual acceptance **Unknown**. |
| APOLLO 1–2 | APOLLO v1–v2 | **Original assets bound** for admitted SORC casts (invocation 3, mouth & two flame sizes, selectors 18/50). | [APOLLO playback](#apollo-family-playback-2312). Natural training, hardware & visual acceptance **Unknown**. |
| NEPTUN 1–2 | NEPTUN v1–v2 | **Original assets bound** for admitted SORC casts (invocation 2, rising water, rain & sizzle, selectors 19/51). | [NEPTUN playback](#neptun-family-playback-2313). Natural training, hardware & visual acceptance **Unknown**. |
| ATLAS 1–2 | ATLAS v1–v2 | **Original assets bound** for admitted SORC casts (invocation 1, opposing two-pose streams, selectors 20/52). Enemy HEAL rank probing does not admit enemy summons. | [ATLAS playback](#atlas-family-playback-2314). Natural training, hardware & visual acceptance **Unknown**. |

### Item, innate and special rows

| Retail rows | Original selector | Gameplay, package and scene | Remaining owner |
| --- | --- | --- | --- |
| SPOIT 1 | ABSORB v1 | **Original mechanism bound** for Misty Knuckles 30, Indra Staff 92, Supply Staff 96, Demon Rod 101 Item Use (warp 89 + 4 red pulses, Item gesture, MP drain/capped gain). | [ABSORB playback](#absorb-family-playback-2309) · [#2268](../domain/equipment-use-repair-design.md#whole-game-equipment-agreement-2268). No learned/enemy admission; natural custody **Unknown**. |
| HEALIN 1–3 | HEALING_FAIRY v1–v3 in table, NONE for consumable Use | **Original assets bound** for private Herb/Seed/Drop item gesture (no fairy) and Holy Lance equipment Use (selector 4, Item gesture + light fairy). | [Medical Herb scenes](battle-scenes.md#medical-herb-scenes) · [Equipment recovery](#equipment-recovery-playback-2291). |
| FLAME 1 | FLAME_BREATH v1 (12) | **Original assets bound** for the learned enemy cast. Controlled native Battle27 verified the Wyvern breath message, animation, reaction and return to Movement. | [Battle27 acceptance](../application/battle27-tristan-approach.md) |
| FLAME 2 | FLAME_BREATH v2 (44) | The managed enemy turn carries selector 44. The compiled adapter binds the six breath frames and cue 92. | [Learned enemy breath](#learned-enemy-flame-breath). Native Hell Hound playback **Unknown**. |
| FLAME 3 | FLAME_BREATH v3 (76) | The managed enemy cast carries selector 76. The compiled adapter uses the enemy mouth, six breath frames and cue 92. | [Learned enemy breath](#learned-enemy-flame-breath). Native Devil Griffin playback **Unknown**. |
| SNOW 1–3 | SNOW_BREATH v2–v4 | **Unavailable** for enemy spell rows (FREEZE is a separate Magic path). | [#1818] & [#1369]. |
| DEMON 1–2 | DEMON_BREATH v1–v2 (11/43) | The managed enemy casts carry the source selectors through the generic attack-spell scene, ordered damage acknowledgements and next input. The Release adapter compiles. | Source message 276 and original breath graphics/audio await implementation. Private Battle42/43 playback is **Unknown**. [Demon Breath rules](../domain/gameplay-rules.md#galam-and-zeons-demon-breath) |
| POWER 1, GUARD 1, SPEED 1, IDATEN 1, HEALTH 1, HANNY 1, BRAVE 1 | NONE for each | **Modern delivery** in Field/Caravan (outside battle close-up). Ordinary Water/Milk/Chicken Use remain **Unknown** with rule tests. | [Permanent growth items](../domain/permanent-growth-items-design.md) · [#1818]. |
| B_ROCK 1 | BURST_ROCK_EXPLOSION v1 (also action override) | **Unavailable** in connected campaign. | [#1369], [#1818], [Special mechanics](../domain/special-mechanics-design.md). |
| LASER 1 | NONE in table, PRISM_LASER by action override | **Modern presentation** in authored scenarios and [Battles 36, 43 and 00](../verification/battle-ui.md#campaign-prism-lasers). Project-drawn ray in a full-screen close-up. Original effects remain unverified. | [#1370], [#1818], [Authored laser](battle-scenes.md#authored-prism-laser). |
| POWDER 1 | NONE | **Original item gesture bound** for private battle cure (`NONE` deliberate; no DETOX overlay). | [Detox & Fairy Powder](../domain/detox-ranks-design.md). |
| G_TEAR 1–2 | NONE | Rank 2 **original item gesture bound** (Fairy Tear MP notice; no fairy overlay). Rank 1 has no known retail `itemdefs.asm` binding. | Rank 1 caller **Unknown**. [Fairy Tear evidence](../domain/recovery-items-design.md#ordinary-input-observations). |
| FBALL 1 | BLAZE v3 in table, NONE for consumable Use | **Original item gesture bound** for Shining Ball (`NONE` deliberate; no flame overlay). | [Offensive items](../domain/offensive-items-design.md#ordinary-remake-observations). |
| BREZAD 1 | FREEZE v3 in table, NONE for consumable Use | **Original item gesture bound** for Blizzard (`NONE` deliberate; no FREEZE overlay). | [Offensive items](../domain/offensive-items-design.md#ordinary-remake-observations). |
| THUNDR 1 | BOLT v3 in table, NONE for consumable Use | **Unavailable** as Holy Thunder private Item Use. | [#1818] item admission (reuse ordinary item scene when admitted). |
| AQUA 1–2 | BUBBLE_BREATH v1–v2 | **Original assets bound** (7 frames/rank, Kraken Head Battle16 & Bubbling Ooze Battle23; Willard has no spell). | [AQUA playback](#aqua-family-playback-2315). Natural reach/hardware/visual **Unknown**. |
| KIWI 1–4 | FLAME_BREATH v3 for all | **Original assets bound** (6-state growth group, MNST sequence 84, controlled Attack conversion). | [Kiwi playback](#kiwi-converted-attack-playback-2316). Natural training/hardware/visual **Unknown**. |
| SHINE 1 | NONE | **Unavailable** (Right of Hope / Fairy Woods trial outside current campaign). | [#1818] · [Campaign flags](../content/campaign-flags.md). |
| ODDEYE 1 | ODD_EYE_BEAM v1 | **Unavailable** in connected campaign. | [#1818] & [#1369]. |

<a id="pre-voyage-dispatch"></a>

## Pre-voyage coverage

Initial `#2105` BLAZE2 and `#2106` BLAST1 consumers are accepted and extended by the full flame and
wind family mounts. The active `gameplay` role in canonical [`selection.json`](../content/metadata/selection.json) includes every admitted
elemental, support, recovery, equipment, summon, and breath group above, and `#2317` closes the
shared enemy AURA recovery-cursor seam.

<a id="follow-up-order"></a>

## Remaining boundaries

- **Accepted modern choices:** EGRESS/Angel Wing, authored AURA, and Prism Laser keep their
  modern presentation; original art/mechanism bindings never claim hardware timing or human approval.
- **Future admission:** Enemy `SNOW`, `B_ROCK`, `THUNDR` (Holy Thunder), `SHINE`,
  and `ODDEYE` remain unavailable under [#1818], [#1369], or [#1370]; each
  campaign/rule owner must include a bounded presentation slice at first caller admission.
- **Evidence limits:** `G_TEAR 1` has no known retail caller; natural learning/acquisition/reach and
  hardware timing remain **Unknown** wherever only controlled or static checks exist. Closed
  tickets `#2016`, `#1967`, `#1926`, `#1716`, and `#1456` are not active dispatch queues.

---

## Family Playback Mechanics (Current Rules)

### Recovery & Cure (`HEAL`, `AURA`, `DETOX`, Equipment Recovery)

#### HEAL spell scenes

`HealingSceneCursor` drives `HEAL 1–4` and `AURA 1–4` through MP cost, casting, optional recipient
switches, recovery, recovery text, ordinary idle, fairy retirement, cleanup, actor restoration,
EXP/growth, and input release (full-HP casts still run and award minimum EXP; growth consumes the
carried seed). `HealingFairy` runs source integer arithmetic with `1/1/2/3` fairies for ranks
`1/2/3/4` on tileset 6 (cues `77` cast, `113` recovery). `CompletePresentation` reports text
readiness independently of `Acknowledge`, and speed-2 neutral timeout completes without extra
Confirm once text is ready (reward/growth retain explicit acknowledgement). Historical `#523`
kernel vs. continuous-cursor **FAIL** comparison records live in
[Historical Records](../evidence/spell-presentation-records.md#separate-comparison-boundaries).

#### Enemy healing family #2227

Allied casts mount `healing` light fairies at VDP X 384 / phase 7 unmirrored (body `0/16`, wings
`32/40`, dust `52..48`); enemy casts mount `healing.enemy` evil fairies at VDP X 96 / phase 3
mirrored (body `53/69`, wings `85/93`, dust `105..101`). Each 9-frame group selects HD atomically
and falls back wholly to Original; older packages without `healing.enemy` retain light artwork.

#### Enemy AURA recipient handoff #2317

`HealingSceneCursor` retains scene content for **both** allied and enemy multi-recipient `AURA`,
keeping each subsequent recipient's display name, source text operands (`274`/`298`), and
per-recipient idle ticks intact across target switches (`EnemyAuraSceneTests`).

#### Prepared DETOX presentation

`DetoxEffectView` binds learned `DETOX 1–4` (selectors `6/38/70/102`; enemy bit 7 ignored by
setup/update) on tileset 7 (11 atomic frames: 6 motes + 5 trails over two VDP arcs `(304,192)` /
`(208,192)`). The live effect persists across caster/recipient switches and result notices, retiring
on `SpellStop` after shrink/trail drain; effective cures play `113`, paid no-effect casts still play
the mote effect, and silence pays MP while skipping animation. Reduced Flash omits caster tint;
absent Original group keeps the prior pose/notice fallback.

#### Equipment recovery playback #2291

`BattleSceneState.RecoveryEffect` binds equipment Use (`Holy Lance 81 -> HEALIN1 / 4`, `White Ring
23 -> AURA2 / 36`, `Rune Axe 43 -> DETOX2 / 38`) while keeping `BATTLEANIMATION_USE_ITEM`, zero MP,
silence immunity, one wear draw, and both poison/stun cure notices—never converting Item into Magic.
Non-equipment consumables (`Medical Herb`, `Healing Seed`, `Healing Drop`, `Fairy Powder`) retain
selector `NONE` with no fairy/DETOX overlay. Historical `#2295` AURA partition defect evidence is
archived in [Historical Records](../evidence/spell-presentation-records.md#supported-historical-aura-partition-defect).

### Support, Status & Instant Death (`DISPEL`, `DEBUFF`, `BUFF`, `DESOUL`, `ABSORB`)

#### DISPEL playback implementation #2238
#### DEBUFF family playback #2280

`DebuffEffectView` binds `DISPEL 1`, `SLOW 1–2`, `MUDDLE 1–2`, `SLEEP 1` (selectors `9` and `41`;
both dispatch `DEBUFF1` gray palette, tileset 9, 3 atomic 32×32 cloud frames), plus `Giant Knuckles
31` and `Grand Cannon 54` Item Use. Four staggered clouds spawn on the recipient side (`(64,32)`
enemy / `(168,48)` ally) with a 28-tick flash + min 30 cloud-update ticks, persist through ordered
result reading, and retire before rewards/end while keeping both opposing actors in place (no
recovery slide). Cast cue `77` plays once; Reduced Flash suppresses cast tint; hit/coin skip never
suppresses status results; absent Original group keeps legacy card/message delivery.

#### BUFF family playback #2282
#### BUFF optional-group compatibility

`BuffEffectView` binds `BOOST 1–2` (`8`/`40`, including learned Karna and `Protect Ring 20` `BOOST 1`
Item Use) and `ATTACK 1` (`8`). Frayja’s Magic command uses the cast gesture and costs 7 MP.
`Power Ring 19`, `Valkyrie 80` and `Wish Staff 94` retain the Item gesture, zero MP, silence
immunity and one wear check. The effect loads no spell tiles. It
projects source green (`$2C2`) onto the black backdrop for four
4-tick flashes, plays `77` + 14× PSH `97` (YM5 slot) at intervals `28,26,…,2`, and waits for
completion before releasing the action token. Reduced Flash omits flashes while keeping pose, PSH
cadence, and results. **Optional-group compatibility:** `SessionAudio.CanSelectSceneEffects` checks
read-only that both `77` and `97` are selectable in the battle-music context; missing/ambiguous
audio falls back to prior message/Item delivery (declared corrupt WAV/digest still fails admission).

#### DESOUL family playback #2307

`DesoulEffectView` binds `DESOUL 1–2` (`3`/`35`) and `Dark Sword 70` (v1 Item, zero MP/silence
immune/one wear) on tileset 13 (4 atomic Original/HD frames: 64×48 reaper + two 16×16 souls at v2).
After a 28/60 s flash + 1 s cast window, the reaper hovers (`110` on turn) with upper-96-row
backdrop ripple; each `InstantDeath` reaction holds >= 52/60 s with strike + cue `106` (YM5) at
20/60 s, while ineffective reactions keep hovering without `106`. Resets at reward/end/field-death.
Reduced Flash removes flash/ripple/bob and holds the soul frame. Absent Original group falls back to
messages on black.

#### ABSORB family playback #2309

`AbsorbEffectView` binds `SPOIT 1` (selector `10`) for `Misty Knuckles 30`, `Indra Staff 92`,
`Supply Staff 96`, and `Demon Rod 101` Item Use. Loads no spell tiles: pauses the Item pose for
28/60 s with four red backdrop flashes (`$000F`) and `SFX_WARP 89`, resetting when `ActionAnimation`
ends. Reduced Flash suppresses red; absent selectable `89` keeps prior Item/result presentation;
target MP drain and capped caster gain remain ordered even at zero MP.

### Elemental Attack Magic (`BLAZE`/`KATON`, `FREEZE`, `BOLT`/`RAIJIN`, `BLAST`)

#### Prepared BLAZE1 presentation
#### Prepared BLAZE2 presentation
#### Flame family playback #2293

`AttackSpellView` + `BlazeMeteorEffect` bind `BLAZE 1–4` (`1/33/65/97`), `KATON 1–3` (`33/65/97`,
Neutral gameplay), and equipment `BLAZE 2/3` (`Black Ring`, `Heat Axe`, `Mage Staff`, `Atlas Axe`
with Item gesture/zero MP/silence immunity/one wear) on tileset 2 (cast cue `77`; `Shining Ball`
consumable keeps `NONE`):
- **v1 (`1`):** 2 frames (16×32 flame at `(72,112)` enemy / `(176,128)` ally), 48/60 s.
- **v2 (`33`):** 6 frames (24×48 medium flame + 10 small meteors/impacts), 1.35 s cast pass.
- **v3 (`65`):** 32×64 large flame + 14 large meteors/impacts, 1.67 s cast pass.
- **v4 (`97`):** 10 atomic frames (large flame + 4 large meteors + 8-part dragon), 1.8 s cast pass.
- Reduced Flash holds the first flame/meteor/impact raster with smooth fade; absent Original group
  retains the primitive placeholder; incomplete HD falls back wholly to Original.

#### Area-cast flame lifetime #2409

**Current multi-recipient rule (accepted `#2409` / `#2413`):** When a committed prepared flame cast
(`AttackAnimationSelector` `33`, `65`, or `97`, excluding `IsCurseRecoil`) has **multiple
recipients** (`AttackTargets.Count > 1`), `AttackSpellView.ContinueBlaze` retains the same
`BlazeMeteorEffect` clock and raster binding across `TargetExit`, `TargetEnter`, `Reaction`,
`ResultMessage`, `DeathMessage`, `ItemDroppedMessage`, and `ItemReceivedMessage`, retiring before
wear, rewards, or scene exit. Timed phases use the battle playback clock and acknowledgement waits
use the reading clock; **single-recipient** casts use only the finite cast interval. Native `#2409`
readback verified learned Kazin `BLAZE 2` (selector `33`); `KATON` and equipment flame callers share
the selector binding without separate `#2409` native runs.

#### FREEZE family playback #2298

`FreezeEffect` binds `FREEZE 1–4` (`2/34/66/98`) and `Freeze Staff 98` Item Use (`66`; consumable
`Blizzard` keeps `NONE`) on tileset 11 (14 atomic frames: 6 crystal sizes × 2 brightness banks + 2
v4 glints; 16 deterministic crystals over 96/60 s, source side origins/opposite turn directions,
cast `77` + `120` PSG tone3 at 0.3 s replacement cadence). Reduced Flash uses one brightness bank
and lowers glint intensity.

#### Lightning family playback #2301

`BoltEffect` binds `BOLT 1–4` (`7/39/71/103`), `RAIJIN 1–3` (`39/71/103`, Neutral gameplay), and
equipment `Halberd 83` (`7`), `Evil Ring 25` (`39`), and enemy `Taros Sword 110` (`39`, body 45
sequence, zero MP, no allied wear) on tileset 4 (30 atomic frames: 22 64×96 strike composites + 8
orb orientations; `1/2/3/4` strikes and `0/1/2/4` orbs across three 36-tick cycles = 120/60 s;
cues `77` + 6× `119` on YM5). Reduced Flash freezes orb phase and lowers opacity.

#### Prepared BLAST1 presentation
#### Wind family playback #2306

`BlastEffect` binds `BLAST 1–4` (`5/37/69/101`) on tileset 15 over 1.4 s (15 atomic frames at v1,
17 at v2 with larger even-rank fragments, 23 at v3/v4 adding stacked 32×64 cyclone + 16×16 dust;
origin `(80,96)` enemy / `(184,112)` ally; cast `77` + one whole `114` PSG tone3+noise clip at
+0.1 s). Reduced Flash holds middle frames; old rank-1-only packages remain compatible.

### Summons (`DAO`, `APOLLO`, `NEPTUN`, `ATLAS`) & Breaths (`AQUA`, `KIWI`)

#### DAO family playback #2310
#### APOLLO family playback #2312
#### NEPTUN family playback #2313
#### ATLAS family playback #2314

`BattleSceneView.Summon` owns the shared SORC summon lifecycle: cast trigger replaces caster, weapon,
and ground with the 128×128 invocation body (no gameplay RNG), continues effects across ordered
recipients (preserving single MP debit and fixed-recipient power division), and restores the ordinary
scene immediately at Reward/End. Each group selects HD atomically, falls back wholly to Original on
incomplete HD, throws `*-original-group-incomplete` on partial Original, and retains modern fallback
if absent:

| Family | Selectors | Invocation / tileset & frames | Cast minimum | Audio cues (slots) | Reduced Flash |
| --- | --- | --- | --- | --- | --- |
| **DAO 1–2** | `17 / 49` | Inv 0 + tileset 3 (11 frames; rocks + target shear) | `152/60 s` | `77`, `93` (Timer 189), `118` (Timer 194) | Omits flashes, shake & shear |
| **APOLLO 1–2** | `18 / 50` | Inv 3 + tileset 19 (13 frames; lowering body, mouth, 20 flames) | `148/60 s` | `77`, `116`, `118` | Omits flashes & backdrop shake |
| **NEPTUN 1–2** | `19 / 51` | Inv 2 + tileset 14 (10 frames; blinking body hidden before rain/sizzles) | `187/60 s` | `77`, `108` (YM4/5), `110`, `115` (PSG tone3+noise) | Omits flashes, shake & blink |
| **ATLAS 1–2** | `20 / 52` | Inv 1 (2 poses; opposing 16-sprite streams, base frame 1 -> impact frame 0) | `116/60 s` | `77` (YM4), `83`/`84` (YM6) | Omits flashes & shake |

#### AQUA family playback #2315

`AquaEffect` binds enemy `AQUA 1–2` (`22`/`54`, `BUBBLE_BREATH`, tileset 0, 7 atomic frames/rank,
distinct rank-2 VDP `$EEE`-masked palette) for `Kraken Head 87` (Battle16) and `Bubbling Ooze 16`
(Battle23; `Willard 90` has no spell). Plays deterministic 9-tick emissions over a 228-tick hold
draining within `307/60 s` with cue `104` (PSG tone3, no generic cast `77`); Reduced Flash suppresses
rapid flipping.

#### Learned enemy FLAME breath

The learned cast uses the localized breath message. Selectors 12, 44 and 76 bind the same six
`kiwi-flame` frames. In the pinned `graphic_FlameBreathParticle` table, the mirrored bit selects
the enemy entries and the displayed enemy sprite selects the mouth. Relative to VDP origin
(128,128), Cerberus body 14 starts at (82,108), Hydra 19 at (95,86) and Wyvern 26 at (80,88).
Devil Griffin's body 28 uses the default (84,76). The ally origin is (156,94).
[Source particle table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/battle/battlescenes/animation/update/flamebreath.asm) ·
[Enemy sprite assignments](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/stats/enemies/enemybattlesprites.asm)

The compiled adapter uses the learned-cast identity and displayed side to select the enemy
mouth. Variations 2 and 3 emit every four ticks with cue 92 and use modern playback windows
of 327/60 s and 329/60 s respectively. An incomplete Original group raises the existing binding
error. An absent group uses the ordinary attack-spell placeholder. Kiwi's converted Attack
shares selector 76 and retains its displayed-side projection and two-tile fallback. Managed
rank-2 and rank-3 actions reach the result acknowledgement. Native pixels, sound and hardware
timing for those ranks remain **Unknown**.
[Battle37 scope](../application/battle37-red-baron.md) · [FLAME 3 rules and cases](../domain/gameplay-rules.md#devil-griffins-learned-flame-3)

#### Kiwi converted Attack playback #2316

`KiwiBreathEffect` binds all four admitted MNST `KIWI` Attack-conversion ranks (`76`,
`FLAME_BREATH|VARIATION3`, tileset 1, 6 atomic growth states, body 27 / cast sequence 84). Plays
4-tick emissions through tick 280 over `329/60 s` with cue `92` (YM4/YM5, no generic cast `77`).
Direction binds the **displayed caster side** while preserving actual target faction so `MUDDLE`
own-side conversions project accurately. Reduced Flash suppresses horizontal flipping; whole group
absence retains the legacy two-tile fallback.

---

## Current Verification and Media Workflow

Select only the layer(s) affected by the change ([Proportional Gate Guide](../development-and-verification.md#proportional-gate-guide);
do not run Godot/.NET/H3 for documentation-only edits):

- **Offline metadata & table integrity:**
  - `uv run --locked python -m sf2tool.remake_media_metadata --public-check` (offline shape/key/path check against [`current-media.tsv`](../content/metadata/current-media.tsv); omit `--public-check` with private config to compare against live [`selection.json`](../content/metadata/selection.json)).
  - Static source table check via the `git -C $upstream show` commands in [Source and status](#source-and-status).
- **Focused engine behavior tests (from `remake/`, locked restore, `$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'`):**
  Run affected filters on `tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj` (e.g.,
  `EnemyAuraSceneTests`, `MonsterBreathTests`, `MuddleConfusedTurnTests`, `SummonSpellTests`,
  `AttackItemSessionTests`, `EquipmentItemTests`).
- **Adapter compilation:** `uv run sf2 verify adapter` (and locked Debug build from `remake/` before
  any native Godot inspection).
- **Current live host inspection (canonical four-role selection):**
  - General interactive/semantic spell inspection: launch via
    [`remake/tools/debug_dev.py`](../verification/debug-port.md#launch-and-operate) (`--save`,
    `--battle`, `--campaign-field`, or `--entry --journey`) at `1920×1080` and read `observe state`,
    `observe scene`, and `observe audio` with `debug_client.py`.
  - Targeted `#2409` area-cast flame observation: `res://probes/engine_prepared_blaze_observation.gd`
    with the canonical four-role media selection (`SF2_PRIVATE_OPENING_CONTENT` unset so the opening
    overlay does not own input), fresh ignored `SF2_BLAZE_START`, `SF2_OBSERVATION_OUTPUT`,
    `SF2_BLAZE_RANK=2` (optional `SF2_BLAZE_SINGLE_TARGET=1` / `SF2_BLAZE_REDUCED_FLASH` /
    `SF2_BLAZE_HELD_RATE`), `--resolution 1920x1080`, and `-- --input-settings <settings.json>`.
- **Media edits & publication:** Follow [Private Media Pipeline](../content/asset-pipeline-workflow.md)
  (incremental role revision + [`selection.json`](../content/metadata/selection.json)). Historical
  `derived/issue2xxx/review-v1/Boot.ps1` kits and old `remake_retail_assets` commands are preserved
  strictly as historical provenance below.

---

## Historical Spell Presentation Records (Moved)

Per-slice publication receipts, controlled seed setups, completed failures, `#523` HEAL cursor
comparison failures, `#2295` historical AURA partition defect evidence, and legacy
`derived/issue2xxx/review-v1` launchers moved to
[`../evidence/spell-presentation-records.md`](../evidence/spell-presentation-records.md) during
`#2383` Phase C1 (pre-split verbatim archive pinned at
[`1839bd57`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1839bd5742665d464a14058b9b1abf09abb50fa2/remake/docs/godot/spell-presentation.md)).
Remaining inbound sub-anchors forward cleanly below:

| Preserved anchor | Moved historical record |
| --- | --- |
| <a id="separate-comparison-boundaries"></a>`#separate-comparison-boundaries` | [HEAL Kernel vs. Continuous-Cursor Comparison (#523)](../evidence/spell-presentation-records.md#separate-comparison-boundaries) |
| <a id="supported-historical-aura-partition-defect"></a>`#supported-historical-aura-partition-defect` | [Supported Historical AURA Partition Defect (#2291 / #2295)](../evidence/spell-presentation-records.md#supported-historical-aura-partition-defect) · [Battle Save & Continue](../application/battle-save-and-continue.md#historical-battle-source-slot-partition) |
| <a id="source-composition-and-delivery"></a>`#source-composition-and-delivery` | [Flame Family (#2068 / #2105 / #2293 / #2409)](../evidence/spell-presentation-records.md#flame-family-2068--2105--2293--2409) · [Current Flame Rules](#flame-family-playback-2293) |
| <a id="freeze-source-composition"></a><a id="freeze-reproduction-and-limits"></a>`#freeze-source-composition` · `#freeze-reproduction-and-limits` | [FREEZE Family (#2298)](../evidence/spell-presentation-records.md#freeze-family-2298) · [Current FREEZE Rules](#freeze-family-playback-2298) |
| <a id="lightning-source-and-modern-delivery"></a>`#lightning-source-and-modern-delivery` | [Lightning Family (#2301)](../evidence/spell-presentation-records.md#lightning-family-2301) · [Current Lightning Rules](#lightning-family-playback-2301) |
| <a id="wind-reproduction-and-acceptance"></a>`#wind-reproduction-and-acceptance` | [Wind Family (#2106 / #2306)](../evidence/spell-presentation-records.md#wind-family-2106--2306) · [Current Wind Rules](#wind-family-playback-2306) |
| <a id="desoul-source-and-delivery"></a><a id="desoul-reproduction-and-verification"></a>`#desoul-source-and-delivery` · `#desoul-reproduction-and-verification` | [DESOUL Family (#2307)](../evidence/spell-presentation-records.md#desoul-family-2307) · [Current DESOUL Rules](#desoul-family-playback-2307) |
| <a id="absorb-reproduction-and-verification"></a>`#absorb-reproduction-and-verification` | [ABSORB Family (#2309)](../evidence/spell-presentation-records.md#absorb-family-2309) · [Current ABSORB Rules](#absorb-family-playback-2309) |
| <a id="dao-reproduction-and-verification"></a>`#dao-reproduction-and-verification` | [Summon Families — DAO (#2310), APOLLO (#2312), NEPTUN (#2313), ATLAS (#2314)](../evidence/spell-presentation-records.md#summon-families--dao-2310-apollo-2312-neptun-2313-atlas-2314) · [Current Summon Rules](#dao-family-playback-2310) |

[#2232]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2232
[#1716]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716
[#1456]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1456
[#1616]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1616
[#1369]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1369
[#1370]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1370
[#1818]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1818
[#1926]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1926
[#1965]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1965
[#1967]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1967
[#2016]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2016
[#2104]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2104
[#2105]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2105
[#2106]: https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2106
