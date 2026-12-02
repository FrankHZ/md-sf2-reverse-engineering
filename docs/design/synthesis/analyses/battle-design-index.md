# Per-Battle Tactical Design Index (All 45 Original Battle Slots)

[中文](../../zh-CN/synthesis/analyses/battle-design-index.md) ·
[Remake Design Map](../../design-map.md) ·
[Tactical Battle Loop](../themes/tactical-battle-loop.md) ·
[Battle Numbers & Growth](../themes/battle-numbers.md)

This durable coverage map indexes all **45 original battle slots** (`00`–`44`) in *Shining Force
II* (USA retail) across existing L2 battle analyses, bounded pilots, and English L3 research
owners. [#2467](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467) tracks scheduling,
batch priorities, and review. The [growth baseline](battle-growth-baseline.md) gives representative
ally stats for the two-level comparison used in the [Battle03–04 interest-point pilot](battle-interest-pilot.md).

## Denominator and Coverage Boundaries

- **45 original battle slots (`00`–`44`), distinct from 43 terrains and 48 cutscene entries:**
  **Confirmed** ([encounter definition contract](../../contracts/battle/battle-encounter-definition.md#forty-five-slot-encounter-backbone),
  [routing & terrain inventory](../../../research/battle/battle-routing-data.md))—the original game
  defines **45** battle slots (`00`–`44`) sharing **43** unique terrain payloads (`Battle04`
  reuses `Battle03`'s terrain; `Battle32` reuses `Battle27`'s terrain), while pre/post-battle
  cutscene tables separately span **48** entries.
- **Coverage layers.** English L3 research covers all 45 slots. Chapter overviews trace story order.
  The L2 entries below mark dedicated analyses, lightweight analyses, and bounded pilots. For current
  remake playability, see the [campaign feature trace](../../../../remake/docs/capability-status.md#campaign-feature-trace).
- **Language scope:** L2 battle-design analyses are maintained bilingually (EN + `zh-CN`); L3 rules,
  source tables, and research owners stay English-only and are linked directly.

## Coverage Summary

| Existing design material | Count | Slots | What is covered today |
| --- | ---: | --- | --- |
| **Dedicated L2 analysis** | 2 | `03`, `04` | Full bilingual L2 encounter analyses (player problem, pressure structure, bounded arithmetic, and conditional responses). |
| **Bounded pilot / case study** | 2 | `01`, `02` | Qualitative pilot reading (`01`) or bounded first-contact calculation (`02`), each with explicit scope limits. (`01`–`07` also share the [pre-voyage coverage audit](pre-voyage-battle-model-coverage.md).) |
| **Lightweight analysis** | 41 | `00`, `05`–`44` | Bilingual interest points for [Battle05–07](battle05-07-interest.md), [Battle08–11](battle08-11-interest.md), [Battle12–14](battle12-14-interest.md), [Battle15–17](battle15-17-interest.md), [Battle18–20](battle18-20-interest.md), [Battle21–23](battle21-23-interest.md), [Battle24–26](battle24-26-interest.md), [Battle27–29](battle27-29-interest.md), [Battle30–32](battle30-32-interest.md), [Battle33–35](battle33-35-interest.md), [Battle36–38](battle36-38-interest.md), [Battle39–41](battle39-41-interest.md), and [Battle42–44 and 00](battle42-44-00-interest.md) covering roster changes, special enemies, terrain, and two levels of physical or spell pressure. |
| **Research-only** | 0 | — | Every slot has L2 analysis or a bounded pilot. |
| **Total** | **45** | `00`–`44` | Complete 45-slot original battle backbone. |

## Grans Opening (`01`–`07`)

See the [pre-voyage coverage audit](pre-voyage-battle-model-coverage.md) for the original research boundary.

| Slot | Encounter / location | Available material | L2 analysis / coverage | Original research owner | Factual coverage boundary |
| --- | --- | --- | --- | --- | --- |
| `01` | Ancient Tower (`Map57`) | Bounded pilot | [Pilot analysis](battle-design-analysis-pilot.md#battle01-commit-the-small-force-together) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle01 placement](../../../research/chapters/grans-opening/battle01-placement.md) | Qualitative pilot; natural turn/route margin across arbitrary party states remains **Unknown**. |
| `02` | Road to Yeel (`Map66`) | Bounded case study | [First-contact analysis](battle02-first-contact.md) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle02 init/control](../../../research/chapters/grans-opening/battle02-initialization-and-first-control.md) | Bounded Rat/Jaha/Sarah first-contact calculation; full encounter tactics and natural AI paths remain **Unknown**. |
| `03` | Road to Hawel's house (`Map66`) | Dedicated L2 analysis | [Battle03: first flier](battle03-first-flier.md) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle03 init/control](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) | First-visit Normal analysis; natural growth, repeat enemy substitutions, and exact AI routes remain **Unknown**. |
| `04` | Galam ambush (`Map66`, reuses terrain `03`) | Dedicated L2 analysis | [Battle04: Galam ambush](battle04-galam-ambush.md) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle04 init/control](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md) | Reuses `03` terrain from inverted corner with Kazin joined, distance-2 archers, and dual capture paths; natural stats/AI paths remain **Unknown**. |
| `05` | Galam Castle (`Map16`) | Lightweight analysis | [Battle05 interest points](battle05-07-interest.md#battle05-compared-with-battle04) · [Coverage audit](pre-voyage-battle-model-coverage.md) | [Battle05 init/control](../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) | Spear Knight's conditional clear, two fire casters and a castle interior. |
| `06` | Road back to Granseal (`Map66`) | Lightweight analysis | [Battle06 interest points](battle05-07-interest.md#battle06-compared-with-battle05) · [Coverage audit](pre-voyage-battle-model-coverage.md) | [Battle06 opening/control](../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) | Cleric healing window and all-enemies clear on a new overworld sector. |
| `07` | Ancient Tower: Dark Smokes (`Map58`) | Lightweight analysis | [Battle07 interest points](battle05-07-interest.md#battle07-compared-with-battle06) · [Coverage audit](pre-voyage-battle-model-coverage.md) | [Battle07 opening/control](../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) | Two hovering Smokes with extra turns and Silence. The fight requires all ten enemies. |

## Parmecia, Creed & North through First Pacalon (`08`–`26`)

| Slot | Encounter / location | Available material | L2 analysis / coverage | Original research owner | Factual coverage boundary |
| --- | --- | --- | --- | --- | --- |
| `08` | North Cliff rescue (`Map72`) | Lightweight analysis | [Battle08 interest points](battle08-11-interest.md#battle08-compared-with-battle07) | [Battle08 init/control](../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) | Whole-roster replacement, two ice casters, and a neutral rescue subject. |
| `09` | Road to Ribble (`Map69`) | Lightweight analysis | [Battle09 interest points](battle08-11-interest.md#battle09-compared-with-battle08) | [Battle09 init/control](../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) | Flying area casters with a poison critical, and conditional ally AI for Peter. |
| `10` | East of Ribble (`Map70`) | Lightweight analysis | [Battle10 interest points](battle08-11-interest.md#battle10-compared-with-battle09) | [Battle10 init/control](../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) | Two Dark Dwarves, optional May and the conditional Power Ring drop. |
| `11` | Dark Caves (`Map48`) | Lightweight analysis | [Battle11 interest points](battle08-11-interest.md#battle11-compared-with-battle10) | [Battle11 init/control](../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) | One high-DEF Hobgoblin, unchanged enemy spell ranks and the cave presentation boundary. |
| `12` | Mount Volcano (`Map52`) | Lightweight analysis | [Battle12 interest points](battle12-14-interest.md#battle12-compared-with-battle11) | [Battle12 init/control](../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) | Death Archer leader clear, hovering Cloud and new enemy healing. |
| `13` | Polca Village defense (`Map13`) | Lightweight analysis | [Battle13 interest points](battle12-14-interest.md#battle13-compared-with-battle12) | [Battle13 init/control](../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) | Zombie pressure, Gerhalt joining and conditional manual control for Peter. |
| `14` | Southeast Desert (`Map70`) | Lightweight analysis | [Battle14 interest points](battle12-14-interest.md#battle14-compared-with-battle13) | [Battle14 desert account](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) | Golems and full clear on Map70, with conditional repeat substitutions. |
| `15` | Ancient Hall / South Shrine (`Map50`) | Lightweight analysis | [Battle15 interest points](battle15-17-interest.md#battle15-compared-with-battle14) | [Battle15 shrine account](../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md) | Arrow Launcher leader clear, the US menu boundary for the hidden Golem, and the separate Wooden Panel chest. |
| `16` | Kraken on South Parmecia river (`Map49`) | Lightweight analysis | [Battle16 interest points](battle15-17-interest.md#battle16-compared-with-battle15) | [Battle16 init/control](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md) | Aquatic limbs, the Head's SWARM gate and extra turn, and its separate victory rule. |
| `17` | Road from Hassan toward Taros (`Map69`) | Lightweight analysis | [Battle17 interest points](battle15-17-interest.md#battle17-compared-with-battle16) | [Battle17 init/control](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md) | Full clear, two high-DEF Soulsowers, and a separate Map69 crop with repeat substitutions. |
| `18` | Taros Shrine (`Map12`) | Lightweight analysis | [Battle18 interest points](battle18-20-interest.md#battle18-compared-with-battle17) · [Pilot analysis](battle-design-analysis-pilot.md) | [Battle18 init/control](../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) | Bowie’s equipped Achilles Sword gate, Taros’s item `BOLT 2`, and bounded damage examples. Exact terrain passability and contact timing remain **Unknown**. |
| `19` | Outside Elven Village (`Map68`) | Lightweight analysis | [Battle19 interest points](battle18-20-interest.md#battle19-compared-with-battle18) | [Battle19 init/control](../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) | Higher Orc DEF, stronger learned spells, and leader clear. Village entry is independent. |
| `20` | Harpy Pond (`Map51`) | Lightweight analysis | [Battle20 interest points](battle18-20-interest.md#battle20-compared-with-battle19) | [Battle20 init/control](../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) | Five flying Harpies, three waiting thresholds, neutral Elric, and a full clear. All twelve enemies are present at entry. |
| `21` | Devil's Tail (`Map67`) | Lightweight analysis | [Battle21 interest points](battle21-23-interest.md#battle21-compared-with-battle20) | [Battle21 init/control](../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) | Skeleton leader clear, four activation regions and separate equipment drops. |
| `22` | Desktop Kingdom: Chessboard (`Map22`) | Lightweight analysis | [Battle22 interest points](battle21-23-interest.md#battle22-compared-with-battle21) · [Pilot analysis](battle-design-analysis-pilot.md) | [Battle22 init/control](../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) | Sixteen pieces at entry, nine count-gated actors, enhanced spells and the King's extra turn and leader clear. Exact terrain and contact order remain **Unknown**. |
| `23` | Willard Burrow (`Map27`) | Lightweight analysis | [Battle23 interest points](battle21-23-interest.md#battle23-compared-with-battle22) | [Battle23 init/control](../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) | Rats and Oozes, adjacent `AQUA 2`, and Willard's extra turn and leader clear. |
| `24` | North Parmecia road (`Map72`) | Lightweight analysis | [Battle24 interest points](battle24-26-interest.md#battle24-compared-with-battle23) | [Battle24 init/control](../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) | Sixteen-enemy clear, area casters, and the separate held Blizzard. |
| `25` | North Cave (`Map48`) | Lightweight analysis | [Battle25 interest points](battle24-26-interest.md#battle25-compared-with-battle24) | [Battle25 init/control](../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) | Fifteen-enemy clear, the higher-DEF Dark Soldier, and the post-battle Fairy Tear chest. |
| `26` | Geshp ambush / Higins rescue (`Map72`) | Lightweight analysis | [Battle26 interest points](battle24-26-interest.md#battle26-compared-with-battle25) | [Battle26 roster](../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) · [Dispatch](../../../research/chapters/northern-travel-mitula/battle26-activation-and-first-turn-dispatch.md) | Lizardman leader clear, a different Map72 crop, neutral Higins and the conditional Black Ring drop. |

## Later Campaign beyond First Pacalon (`27`–`43`)

Each encounter below has English static research and bilingual L2 interest points.

| Slot | Encounter / location | Available material | Original research owner | Factual coverage boundary |
| --- | --- | --- | --- | --- |
| `27` | North of Pacalon (`Map74`) | [Lightweight analysis](battle27-29-interest.md#battle27-compared-with-battle26) | [Battle27 opening](../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) | Wyvern breath and the Lizardman leader clear in the Map74 crop. |
| `28` | Pangoat Valley Bridge (`Map47`) | [Lightweight analysis](battle27-29-interest.md#battle28-compared-with-battle27) | [Battle28 bridge account](../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md) | Separate bridge admission, rescue scenes and Wizard leader clear. |
| `29` | Mitula Shrine exterior (`Map0`) | [Lightweight analysis](battle27-29-interest.md#battle29-compared-with-battle28) | [Battle29 opening](../../../research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md) | The opening priest's reveal and the Dark Knight leader clear, with Master Monks as support. |
| `30` | Mitula Shrine interior: Zalbard (`Map1`) | [Lightweight analysis](battle30-32-interest.md#battle30-compared-with-battle29) | [Battle30 opening](../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) | Zalbard's two turn entries, BOLT 2 and the hidden Harpy Queen's spawn boundary. |
| `31` | Restored Pacalon town (`Map2`) | [Lightweight analysis](battle30-32-interest.md#battle31-compared-with-battle30) | [Battle31 opening](../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) | Devil Soldier leader cleanup, new ice magic and Frayja's temporary following. |
| `32` | Road to Moun: Jaro defection (`Map74`, reuses terrain `27`) | [Lightweight analysis](battle30-32-interest.md#battle32-compared-with-battle31) | [Battle32 opening](../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) | Bow Master leader cleanup, the region-gated Jaro defection and Battle27 terrain reuse. |
| `33` | Moun gate: Frayja (`Map31`) | [Lightweight analysis](battle33-35-interest.md#battle33-compared-with-battle32) | [Battle33 opening](../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) | Shaman's physical MP drain and healing, Frayja's forced deployment, and leader clear. |
| `34` | Nazca ship approach: Cameela (`Map55`) | [Lightweight analysis](battle33-35-interest.md#battle34-compared-with-battle33) | [Battle34 opening](../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) | Cameela's extra turn entry, four Dragonewts, and the mandatory Sky Orb award. |
| `35` | Road to Roft (`Map76`) | [Lightweight analysis](battle33-35-interest.md#battle35-compared-with-battle34) | [Battle35 opening](../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) | Bow Rider leader clear, BLAZE 4 and five region-gated Mud Men. |
| `36` | Prism Flowers (`Map53`) | [Lightweight analysis](battle36-38-interest.md#battle36-compared-with-battle35) | [Battle36 opening](../../../research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md) · [Laser](../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) | Fixed laser rays can hit both sides, and the Executioner can end the battle. A bounded authored Prism laser subset exists (excluding non-15 activation, edge inputs, and original A/V timing; [special mechanics](../../../../remake/docs/domain/special-mechanics-design.md#current-support-and-the-real-gaps)). |
| `37` | Red Baron (`Map77`) | [Lightweight analysis](battle36-38-interest.md#battle37-compared-with-battle36) | [Battle37 opening](../../../research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) | Red Baron's extra turn and leader clear, with separate Lemon aftermath and recruitment. |
| `38` | Grans overworld: Geshp & Burst Rocks (`Map66`) | [Lightweight analysis](battle36-38-interest.md#battle38-compared-with-battle37) | [Battle38 opening](../../../research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md) · [Burst Rocks](../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) | Region-gated Burst Rocks, conditional chains, and Geshp's FREEZE 4. |
| `39` | Ancient Shrine approach: Hydra (`Map66`) | [Lightweight analysis](battle39-41-interest.md#battle39-compared-with-battle38) | [Battle39 opening/control](../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) | Narrower Map66 crop, Hydra as the sole new type, and no Burst Rocks. |
| `40` | Odd Eye (`Map54`) | [Lightweight analysis](battle39-41-interest.md#battle40-compared-with-battle39) | [Battle40 opening](../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) | Two Odd Eye queue entries, an area beam, and region scenes that edit the map layout separately from battle terrain. |
| `41` | Ancient Tower ascent (`Map56`) | [Lightweight analysis](battle39-41-interest.md#battle41-compared-with-battle40) | [Battle41 opening/control](../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) | Reaper gets one queue entry. The ordinary roster adds more `FREEZE 4` casters, stronger breath and area healing. |
| `42` | King Galam (`Map59`) | [Lightweight analysis](battle42-44-00-interest.md#battle42-compared-with-battle41) | [Battle42 opening](../../../research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md) | Galam has two queue entries. Four one-time hidden placements sit outside the 15 living opening enemies. |
| `43` | Zeon (`Map59`) | [Lightweight analysis](battle42-44-00-interest.md#battle43-compared-with-battle42) | [Battle43 init](../../../research/chapters/final-confrontations-ending/battle43-initialization.md) · [Guard laser](../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) | Shared Map59 crop, 500-HP Zeon, and two Guards with rays that can hit both sides. |

## Optional & Post-Credits Slots (`44`, `00`)

| Slot | Encounter / location | Available material | Original research owner | Factual coverage boundary |
| --- | --- | --- | --- | --- |
| `44` | Fairy Woods optional timed trial (`Map24`) | [Lightweight analysis](battle42-44-00-interest.md#battle44-compared-with-battle19) | [Battle44 Fairy Woods trial](../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md) | Optional trial via the Map23 east exit, distinct from Fairy Cave (`Map32`). Only Ooze starts live, and a timer snapshot supplies the result. The remake separately supports an untimed optional slice (timers and records remain open). |
| `00` | Post-credits hidden bonus battle (`Map63`) | [Lightweight analysis](battle42-44-00-interest.md#bonus-battle00-compared-with-battle43) | [Battle00 bonus battle & reset](../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md) | Post-credits fight with a full clear, blocked battle Suspend, and soft reset after a normal return. Remake unsupported. |

## Basis and Authoring Reference

- **Source baseline:** Original 45-slot facts derive from the pinned USA retail ROM and `SF2DISASM`
  revision `c834c652b6862bc5679fd7f69a38a7093206efc6` via the linked research owners and
  [Story Content Coverage](../../../research/story-content-coverage.md#encounter-omission-check).
- **New L2 entries.** Describe changes from the previous encounter, standout enemies or bosses,
  and distinctive terrain. Use a small two-level strength comparison where it clarifies the threat.
  Record the supporting original facts, analysis assumptions, and open Unknowns. See the
  [documentation roadmap](../../documentation-roadmap.md#bounded-battle-design-analysis-pilot)
  for the earlier bounded pilots.
