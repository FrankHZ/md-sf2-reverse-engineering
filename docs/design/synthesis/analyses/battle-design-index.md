# Per-Battle Tactical Design Index (All 45 Original Battle Slots)

[中文](../../zh-CN/synthesis/analyses/battle-design-index.md) ·
[Remake Design Map](../../design-map.md) ·
[Tactical Battle Loop](../themes/tactical-battle-loop.md) ·
[Battle Numbers & Growth](../themes/battle-numbers.md)

This durable coverage map indexes all **45 original battle slots** (`00`–`44`) in *Shining Force
II* (USA retail) across existing L2 tactical analyses, bounded pilots, and English L3 research
owners. Scheduling, batch priorities, and review tracking live in
[`#2467`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467) rather than in this
page.

## Denominator and Coverage Boundaries

- **45 original battle slots (`00`–`44`), distinct from 43 terrains and 48 cutscene entries:**
  **Confirmed** ([encounter definition contract](../../contracts/battle/battle-encounter-definition.md#forty-five-slot-encounter-backbone),
  [routing & terrain inventory](../../../research/battle/battle-routing-data.md))—the original game
  defines **45** battle slots (`00`–`44`) sharing **43** unique terrain payloads (`Battle04`
  reuses `Battle03`'s terrain; `Battle32` reuses `Battle27`'s terrain), while pre/post-battle
  cutscene tables separately span **48** entries.
- **Static research ≠ L2 tactical analysis ≠ remake playability:** All 45 slots have accepted
  English static research documents, and the chapter overviews trace campaign story order, but
  neither replaces a per-battle tactical analysis. Likewise, analyzing an original encounter does
  not claim remake playability—mainline local private remake playability currently runs through
  **`Battle01`–`Battle26`** and first drought-state Pacalon, plus a separate untimed optional slice
  for `Battle44` (see [remake capability status](../../../../remake/docs/capability-status.md)).
- **Language scope:** L2 battle-design analyses are maintained bilingually (EN + `zh-CN`); L3 rules,
  source tables, and research owners stay English-only and are linked directly.

## Coverage Summary

| Existing design material | Count | Slots | What is covered today |
| --- | ---: | --- | --- |
| **Dedicated L2 analysis** | 2 | `03`, `04` | Full bilingual L2 encounter analyses (player problem, pressure structure, bounded arithmetic, and conditional responses). |
| **Bounded pilot / case study** | 4 | `01`, `02`, `18`, `22` | Qualitative pilot readings (`01`, `18`, `22`) or bounded first-contact calculation (`02`), each with explicit scope limits. (`01`–`07` also share the [pre-voyage coverage audit](pre-voyage-battle-model-coverage.md).) |
| **Research-only** | 39 | `00`, `05`–`17`, `19`–`21`, `23`–`44` | Original English static research exists; no dedicated L2 tactical analysis yet. |
| **Total** | **45** | `00`–`44` | Complete 45-slot original battle backbone. |

## Grans Opening (`01`–`07`)

Playable in the current local private remake and covered by the
[pre-voyage coverage audit](pre-voyage-battle-model-coverage.md).

| Slot | Encounter / location | Available material | L2 analysis / coverage | Original research owner | Factual coverage boundary |
| --- | --- | --- | --- | --- | --- |
| `01` | Ancient Tower (`Map57`) | Bounded pilot | [Pilot analysis](battle-design-analysis-pilot.md#battle01-commit-the-small-force-together) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle01 placement](../../../research/chapters/grans-opening/battle01-placement.md) | Qualitative pilot; natural turn/route margin across arbitrary party states remains **Unknown**. |
| `02` | Road to Yeel (`Map66`) | Bounded case study | [First-contact analysis](battle02-first-contact.md) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle02 init/control](../../../research/chapters/grans-opening/battle02-initialization-and-first-control.md) | Bounded Rat/Jaha/Sarah first-contact calculation; full encounter tactics and natural AI paths remain **Unknown**. |
| `03` | Road to Hawel's house (`Map66`) | Dedicated L2 analysis | [Battle03: first flier](battle03-first-flier.md) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle03 init/control](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) | First-visit Normal analysis; natural growth, repeat enemy substitutions, and exact AI routes remain **Unknown**. |
| `04` | Galam ambush (`Map66`, reuses terrain `03`) | Dedicated L2 analysis | [Battle04: Galam ambush](battle04-galam-ambush.md) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle04 init/control](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md) | Reuses `03` terrain from inverted corner with Kazin joined, distance-2 archers, and dual capture paths; natural stats/AI paths remain **Unknown**. |
| `05` | Galam Castle (`Map16`) | Research-only | [Coverage audit](pre-voyage-battle-model-coverage.md) | [Battle05 init/control](../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) | Original static setup & coverage audit only; no dedicated L2 tactical analysis yet. |
| `06` | Road back to Granseal (`Map66`) | Research-only | [Coverage audit](pre-voyage-battle-model-coverage.md) | [Battle06 opening/control](../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) | Original static setup & coverage audit only; no dedicated L2 tactical analysis yet. |
| `07` | Ancient Tower: Dark Smokes (`Map58`) | Research-only | [Coverage audit](pre-voyage-battle-model-coverage.md) | [Battle07 opening/control](../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) | Original static setup & coverage audit only; no dedicated L2 tactical analysis yet. |

## Parmecia, Creed & North through First Pacalon (`08`–`26`)

Mainline local private remake playability currently runs through `Battle26` and first drought-state
Pacalon ([capability trace](../../../../remake/docs/capability-status.md#campaign-feature-trace)).

| Slot | Encounter / location | Available material | L2 analysis / coverage | Original research owner | Factual coverage boundary |
| --- | --- | --- | --- | --- | --- |
| `08` | North Cliff rescue (`Map72`) | Research-only | — | [Battle08 init/control](../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) | Original static research only; no dedicated L2 tactical analysis yet. |
| `09` | Road to Ribble (`Map69`) | Research-only | — | [Battle09 init/control](../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) | Original static research only (AI-controlled Peter); no dedicated L2 analysis yet. |
| `10` | East of Ribble (`Map70`) | Research-only | — | [Battle10 init/control](../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) | Original static research only (optional May, Power Ring drop); no dedicated L2 analysis yet. |
| `11` | Dark Caves (`Map48`) | Research-only | — | [Battle11 init/control](../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) | Original static research only; no dedicated L2 tactical analysis yet. |
| `12` | Mount Volcano (`Map52`) | Research-only | — | [Battle12 init/control](../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) | Original static research only (dual regions, leader clear); no dedicated L2 analysis yet. |
| `13` | Polca Village defense (`Map13`) | Research-only | — | [Battle13 init/control](../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) | Original static research only (Gerhalt join, manual Peter, Bedoe defeat return); no dedicated L2 analysis yet. |
| `14` | Southeast Desert (`Map70`) | Research-only | — | [Battle14 desert account](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) | Original static research only (random-upgrade rules); no dedicated L2 analysis yet. |
| `15` | Ancient Hall / South Shrine (`Map50`) | Research-only | — | [Battle15 shrine account](../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md) | Original static research only (hidden Golem trap chest, Wooden Panel route); no dedicated L2 analysis yet. |
| `16` | Kraken on South Parmecia river (`Map49`) | Research-only | — | [Battle16 init/control](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md) | Original static research only (tentacle waves, Kraken Head double turns); no dedicated L2 analysis yet. |
| `17` | Road from Hassan toward Taros (`Map69`) | Research-only | — | [Battle17 init/control](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md) | Original static research only; no dedicated L2 tactical analysis yet. |
| `18` | Taros Shrine (`Map12`) | Bounded pilot | [Pilot analysis](battle-design-analysis-pilot.md) | [Battle18 init/control](../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) | Qualitative pilot (Bowie equipped Achilles Sword gate + Taros `BOLT 2`); terrain passability and quantitative margins remain **Unknown**. |
| `19` | Outside Elven Village (`Map68`) | Research-only | — | [Battle19 init/control](../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) | Original static research only (independent of village entry); no dedicated L2 analysis yet. |
| `20` | Harpy Pond (`Map51`) | Research-only | — | [Battle20 init/control](../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) | Original static research only (reinforcement thresholds, neutral Elric); no dedicated L2 analysis yet. |
| `21` | Devil's Tail (`Map67`) | Research-only | — | [Battle21 init/control](../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) | Original static research only; no dedicated L2 tactical analysis yet. |
| `22` | Desktop Kingdom: Chessboard (`Map22`) | Bounded pilot | [Pilot analysis](battle-design-analysis-pilot.md) | [Battle22 init/control](../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) | Qualitative pilot (piece-count activation thresholds + King leader clear); exact terrain/target order remain **Unknown**. |
| `23` | Willard Burrow (`Map27`) | Research-only | — | [Battle23 init/control](../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) | Original static research only (`AQUA 2`, Willard double turns); no dedicated L2 analysis yet. |
| `24` | North Parmecia road (`Map72`) | Research-only | — | [Battle24 init/control](../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) | Original static research only (all-enemies clear, `AURA 1`/casters); no dedicated L2 analysis yet. |
| `25` | North Cave (`Map48`) | Research-only | — | [Battle25 init/control](../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) | Original static research only (all-enemies clear, post-battle `Fairy Tear` chest); no dedicated L2 analysis yet. |
| `26` | Geshp ambush / Higins rescue (`Map72`) | Research-only | — | [Battle26 roster](../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) · [Dispatch](../../../research/chapters/northern-travel-mitula/battle26-activation-and-first-turn-dispatch.md) | Original static research only (neutral 0-HP Higins, Lizardman leader clear, `Black Ring` drop); no dedicated L2 analysis yet. |

## Later Campaign beyond First Pacalon (`27`–`43`)

Original English static research exists for every encounter below; **mainline remake playability
currently stops before `Battle27`**, and none of these slots has a dedicated L2 analysis yet.

| Slot | Encounter / location | Available material | Original research owner | Factual coverage boundary |
| --- | --- | --- | --- | --- |
| `27` | North of Pacalon (`Map74`) | Research-only | [Battle27 opening](../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `28` | Pangoat Valley Bridge (`Map47`) | Research-only | [Battle28 bridge account](../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `29` | Mitula Shrine exterior (`Map0`) | Research-only | [Battle29 opening](../../../research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `30` | Mitula Shrine interior: Zalbard (`Map1`) | Research-only | [Battle30 opening](../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `31` | Restored Pacalon town (`Map2`) | Research-only | [Battle31 opening](../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `32` | Road to Moun: Jaro defection (`Map74`, reuses terrain `27`) | Research-only | [Battle32 opening](../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) | Private/campaign Battle32 is not connected (beyond current mainline remake frontier); an authored finite Jaro conversion/recruitment mechanism subset exists ([special mechanics](../../../../remake/docs/domain/special-mechanics-design.md#current-support-and-the-real-gaps)); no L2 analysis yet. |
| `33` | Moun gate: Frayja (`Map31`) | Research-only | [Battle33 opening](../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `34` | Nazca ship approach: Cameela (`Map55`) | Research-only | [Battle34 opening](../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `35` | Road to Roft (`Map76`) | Research-only | [Battle35 opening](../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `36` | Prism Flowers (`Map53`) | Research-only | [Battle36 opening](../../../research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md) · [Laser](../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) | Private/campaign Battle36 is not connected (beyond current mainline remake frontier); a bounded authored Prism laser subset exists (excluding non-15 activation, edge inputs, and original A/V timing; [special mechanics](../../../../remake/docs/domain/special-mechanics-design.md#current-support-and-the-real-gaps)); no L2 analysis yet. |
| `37` | Red Baron (`Map77`) | Research-only | [Battle37 opening](../../../research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `38` | Grans overworld: Geshp & Burst Rocks (`Map66`) | Research-only | [Battle38 opening](../../../research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md) · [Burst Rocks](../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `39` | Ancient Shrine approach: Hydra (`Map66`) | Research-only | [Battle39 opening/control](../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `40` | Odd Eye (`Map54`) | Research-only | [Battle40 opening](../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `41` | Ancient Tower ascent (`Map56`) | Research-only | [Battle41 opening/control](../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `42` | King Galam (`Map59`) | Research-only | [Battle42 opening](../../../research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md) | Beyond current mainline remake frontier; no L2 analysis yet. |
| `43` | Zeon (`Map59`) | Research-only | [Battle43 init](../../../research/chapters/final-confrontations-ending/battle43-initialization.md) · [Guard laser](../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) | Beyond current mainline remake frontier; no L2 analysis yet. |

## Optional & Post-Credits Slots (`44`, `00`)

| Slot | Encounter / location | Available material | Original research owner | Factual coverage boundary |
| --- | --- | --- | --- | --- |
| `44` | Fairy Woods optional timed trial (`Map24`) | Research-only | [Battle44 Fairy Woods trial](../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md) | Optional timed trial outside the main `01`–`43` spine (distinct from Fairy Cave `Map32`); remake supports an untimed optional slice separately (timers/records remain open); no L2 analysis yet. |
| `00` | Post-credits hidden bonus battle (`Map63`) | Research-only | [Battle00 bonus battle & reset](../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md) | Post-credits hidden fight rejecting battle Suspend with soft-reset return; remake unsupported; no L2 analysis yet. |

## Basis and Authoring Reference

- **Source baseline:** Original 45-slot facts derive from the pinned USA retail ROM and `SF2DISASM`
  revision `c834c652b6862bc5679fd7f69a38a7093206efc6` via the linked research owners and
  [Story Content Coverage](../../../research/story-content-coverage.md#encounter-omission-check).
- **Authoring standard:** See
  [Documentation Roadmap — Battle-design analyses](../../documentation-roadmap.md#bounded-battle-design-analysis-pilot).
  Analyses separate confirmed original facts, inferred player tradeoffs, remake status, and open
  Unknowns, without claiming author intent, optimal routes, or difficulty scores.
