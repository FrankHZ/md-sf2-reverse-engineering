# Per-Battle Design Analysis Index (45 Original Battle Slots)

[中文](../../zh-CN/synthesis/analyses/battle-design-index.md) ·
[Remake Design Map](../../design-map.md) ·
[Tactical Battle Loop](../themes/tactical-battle-loop.md) ·
[Battle Numbers & Growth](../themes/battle-numbers.md)

This index tracks L2 tactical battle-design analyses across all **45 original battle slots**
(`00`–`44`) under [`#2467`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467). Each
L2 analysis answers the player's tactical problem, how terrain, formation, enemy roles, and
activation create pressure, and one or two conditional responses with their costs—keeping original
facts, design inferences, remake support, and open **Unknown**s strictly separate.

## Denominator and Authority Boundaries

- **45 battle slots (`00`–`44`), not 43 terrains or 48 cutscene routes:** **Confirmed static**
  inventory in the [battle encounter definition contract](../../contracts/battle/battle-encounter-definition.md#forty-five-slot-encounter-backbone)
  and [routing/terrain owner](../../../research/battle/battle-routing-data.md) establishes **45**
  spriteset/battle-map/terrain slots (`BattleSpriteset00`–`BattleSpriteset44`), backed by **43**
  unique compressed terrain payloads (slot `04` aliases terrain `03`; slot `32` aliases terrain
  `27`) and separate **48**-slot cutscene-routing tables. Do not treat `43` or `48` as the battle
  count.
- **Static research ≠ L2 tactical analysis ≠ remake playability:** All 45 slots have tracked
  original static research owners under `docs/research/chapters/`, and chapter overviews under
  [Story Progression](../themes/story-progression.md) organize campaign flow. Neither replaces a
  per-battle tactical analysis, and analyzing an original encounter never claims remake playability
  (current local private playable frontier is **`Battle01`–`Battle26`** through first drought-state
  Pacalon; see [remake capability status](../../../../remake/docs/capability-status.md)).
- **Language scope:** L2 battle-design analyses are maintained bilingually (EN + `zh-CN`); L3 rules,
  source tables, and research owners stay English-only and are linked directly.

## Status Summary

| Analysis status | Count | Slots | Meaning |
| --- | ---: | --- | --- |
| **Existing pilot / bounded case** | 4 | `01`, `02`, `18`, `22` | Independently accepted qualitative pilot (`#1402`) or bounded first-contact calculation (`#1725`); reused as-is with explicit limits. (`01`–`07` also have the `#1718` [coverage audit](pre-voyage-battle-model-coverage.md).) |
| **Pending review** | 2 | `03`, `04` | Authored in `#2474` (`#2467` Batch 1) as full bilingual L2 analyses; awaiting independent main-gate acceptance. |
| **Accepted** | 0 | — | Reserved for `#2467` batches after independent main-gate acceptance. |
| **Pending analysis** | 20 | `05`–`07`, `08`–`17`, `19`–`21`, `23`–`26` | Active `#2467` backlog: Priority 1 pre-voyage (`05`–`07`), then Priority 2 current playable campaign (`08`–`26` minus `18`/`22`). |
| **Deferred (later scope)** | 19 | `27`–`43`, `44`, `00` | Beyond current playable Pacalon frontier (`27`–`43`) or special/optional late slots (`44`, `00`); not dispatched in current batches. |
| **Total** | **45** | `00`–`44` | Exact match to the 45 original battle slots. |

## Priority 1: Pre-Voyage Grans (`01`–`07`)

All seven encounters are playable in the current local private remake and covered by the
[pre-voyage coverage audit](pre-voyage-battle-model-coverage.md) (`#1718`).

| Slot | Encounter / location | Status | L2 analysis / coverage | Original research owner | Remaining boundary |
| --- | --- | --- | --- | --- | --- |
| `01` | Ancient Tower (`Map57`) | Existing pilot | [Pilot analysis](battle-design-analysis-pilot.md#battle01-commit-the-small-force-together) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle01 placement](../../../research/chapters/grans-opening/battle01-placement.md) | Qualitative pilot (`#1402`); natural turn/route margin across arbitrary party states remains **Unknown**. |
| `02` | Road to Yeel (`Map66`) | Existing bounded case | [First-contact analysis](battle02-first-contact.md) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle02 init/control](../../../research/chapters/grans-opening/battle02-initialization-and-first-control.md) | Bounded Rat131/Jaha/Sarah comparison (`#1725`); full encounter tactics and natural AI paths remain **Unknown**. |
| `03` | Road to Hawel's house (`Map66`) | Pending review (`#2474`) | [Battle03: first flier](battle03-first-flier.md) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle03 init/control](../../../research/chapters/grans-opening/battle03-initialization-and-first-control.md) | First-visit Normal analysis; natural growth, repeat airborne upgrade overread, and exact AI routes remain **Unknown**. |
| `04` | Galam ambush (`Map66`, aliases terrain `03`) | Pending review (`#2474`) | [Battle04: Galam ambush](battle04-galam-ambush.md) · [Coverage](pre-voyage-battle-model-coverage.md) | [Battle04 init/control](../../../research/chapters/grans-opening/battle04-initialization-and-first-control.md) | Same terrain as `03` with flipped start, Kazin joined, distance-2 archers, and dual capture paths; natural stats/AI paths remain **Unknown**. |
| `05` | Galam Castle (`Map16`) | Pending analysis | [Coverage audit](pre-voyage-battle-model-coverage.md) | [Battle05 init/control](../../../research/chapters/grans-opening/battle05-initialization-and-first-control.md) | Next Priority 1 batch (`05`–`07`); Knight leader-cleanup trigger vs Mage `BLAZE 1` pressure not yet analyzed at L2. |
| `06` | Road back to Granseal (`Map66`) | Pending analysis | [Coverage audit](pre-voyage-battle-model-coverage.md) | [Battle06 opening/control](../../../research/chapters/grans-opening/battle06-opening-and-first-control.md) | Next Priority 1 batch (`05`–`07`); Slade joined, Dark Cleric `HEAL 1` vs burst-focus tradeoffs pending L2 analysis. |
| `07` | Ancient Tower: Dark Smokes (`Map58`) | Pending analysis | [Coverage audit](pre-voyage-battle-model-coverage.md) | [Battle07 opening/control](../../../research/chapters/grans-opening/battle07-opening-and-first-control.md) | Next Priority 1 batch (`05`–`07`); optional Kiwi, dual double-turn Dark Smokes + `DISPEL 1` pending L2 analysis. |

## Priority 2: Playable Parmecia, Creed & North (`08`–`26`)

Playable in the current local private remake through `Battle26` and first drought-state Pacalon
([capability trace](../../../../remake/docs/capability-status.md#campaign-feature-trace)).

| Slot | Encounter / location | Status | L2 analysis / coverage | Original research owner | Remaining boundary |
| --- | --- | --- | --- | --- | --- |
| `08` | North Cliff rescue (`Map72`) | Pending analysis | — | [Battle08 init/control](../../../research/chapters/eastern-parmecia/battle08-initialization-and-first-control.md) | Static research accepted; L2 tactical analysis pending Priority 2 batch. |
| `09` | Road to Ribble (`Map69`) | Pending analysis | — | [Battle09 init/control](../../../research/chapters/eastern-parmecia/battle09-initialization-and-first-control.md) | Static research accepted (AI-controlled Peter); L2 tactical analysis pending. |
| `10` | East of Ribble (`Map70`) | Pending analysis | — | [Battle10 init/control](../../../research/chapters/eastern-parmecia/battle10-initialization-and-first-control.md) | Static research accepted (optional May, Power Ring drop); L2 tactical analysis pending. |
| `11` | Dark Caves (`Map48`) | Pending analysis | — | [Battle11 init/control](../../../research/chapters/eastern-parmecia/battle11-initialization-and-first-control.md) | Static research accepted; L2 tactical analysis pending. |
| `12` | Mount Volcano (`Map52`) | Pending analysis | — | [Battle12 init/control](../../../research/chapters/eastern-parmecia/battle12-initialization-and-first-control.md) | Static research accepted (dual regions, leader clear); L2 tactical analysis pending. |
| `13` | Polca Village defense (`Map13`) | Pending analysis | — | [Battle13 init/control](../../../research/chapters/eastern-parmecia/battle13-initialization-and-first-control.md) | Static research accepted (Gerhalt join, manual Peter, Bedoe defeat return); L2 tactical analysis pending. |
| `14` | Southeast Desert (`Map70`) | Pending analysis | — | [Battle14 desert account](../../../research/chapters/southern-travel-creed/battle14-desert-encounter-and-outcomes.md) | Static research accepted (random-upgrade rules); L2 tactical analysis pending. |
| `15` | Ancient Hall / South Shrine (`Map50`) | Pending analysis | — | [Battle15 shrine account](../../../research/chapters/southern-travel-creed/battle15-shrine-approach-and-outcomes.md) | Static research accepted (hidden Golem trap chest, Wooden Panel route); L2 tactical analysis pending. |
| `16` | Kraken on South Parmecia river (`Map49`) | Pending analysis | — | [Battle16 init/control](../../../research/chapters/southern-travel-creed/battle16-initialization-and-first-control.md) | Static research accepted (SWARM arms, Kraken Head double turns); L2 tactical analysis pending. |
| `17` | Road from Hassan toward Taros (`Map69`) | Pending analysis | — | [Battle17 init/control](../../../research/chapters/southern-travel-creed/battle17-initialization-and-first-control.md) | Static research accepted; L2 tactical analysis pending. |
| `18` | Taros Shrine (`Map12`) | Existing pilot | [Pilot analysis](battle-design-analysis-pilot.md) | [Battle18 init/control](../../../research/chapters/southern-travel-creed/battle18-initialization-and-first-control.md) | Qualitative pilot (`#1402`, Bowie equipped Achilles Sword gate + Taros `BOLT 2`); terrain passability and quantitative margins remain **Unknown**. |
| `19` | Outside Elven Village (`Map68`) | Pending analysis | — | [Battle19 init/control](../../../research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) | Static research accepted (independent of village entry); L2 tactical analysis pending. |
| `20` | Harpy Pond (`Map51`) | Pending analysis | — | [Battle20 init/control](../../../research/chapters/southern-travel-creed/battle20-initialization-and-first-control.md) | Static research accepted (SWARM thresholds, neutral Elric); L2 tactical analysis pending. |
| `21` | Devil's Tail (`Map67`) | Pending analysis | — | [Battle21 init/control](../../../research/chapters/southern-travel-creed/battle21-initialization-and-first-control.md) | Static research accepted; L2 tactical analysis pending. |
| `22` | Desktop Kingdom: Chessboard (`Map22`) | Existing pilot | [Pilot analysis](battle-design-analysis-pilot.md) | [Battle22 init/control](../../../research/chapters/southern-travel-creed/battle22-initialization-and-first-control.md) | Qualitative pilot (`#1402`, SWARM count on slots 128–138 + King leader clear); exact terrain/target order remain **Unknown**. |
| `23` | Willard Burrow (`Map27`) | Pending analysis | — | [Battle23 init/control](../../../research/chapters/southern-travel-creed/battle23-initialization-and-first-control.md) | Static research accepted (`AQUA 2`, Willard double turns); L2 tactical analysis pending. |
| `24` | North Parmecia road (`Map72`) | Pending analysis | — | [Battle24 init/control](../../../research/chapters/northern-travel-mitula/battle24-initialization-and-first-control.md) | Static research accepted (all-enemies clear, `AURA 1`/casters); L2 tactical analysis pending. |
| `25` | North Cave (`Map48`) | Pending analysis | — | [Battle25 init/control](../../../research/chapters/northern-travel-mitula/battle25-initialization-and-first-control.md) | Static research accepted (all-enemies clear, post-battle `Fairy Tear` chest); L2 tactical analysis pending. |
| `26` | Geshp ambush / Higins rescue (`Map72`) | Pending analysis | — | [Battle26 roster](../../../research/chapters/northern-travel-mitula/battle26-initialization-and-roster.md) · [Dispatch](../../../research/chapters/northern-travel-mitula/battle26-activation-and-first-turn-dispatch.md) | Static research accepted (neutral 0-HP Higins, Lizardman leader clear, `Black Ring` drop); L2 tactical analysis pending. |

## Deferred Scope: Later Campaign (`27`–`43`)

Original static research exists for every slot below, but **remake playability currently stops before
`Battle27`**. Future L2 analysis of these original encounters remains deferred under `#2467` and
will not imply remake implementation.

| Slot | Encounter / location | Status | Original research owner | Remaining boundary |
| --- | --- | --- | --- | --- |
| `27` | North of Pacalon (`Map74`) | Deferred | [Battle27 opening](../../../research/chapters/northern-travel-mitula/battle27-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `28` | Pangoat Valley Bridge (`Map47`) | Deferred | [Battle28 bridge account](../../../research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md) | Beyond playable frontier; L2 analysis deferred. |
| `29` | Mitula Shrine exterior (`Map0`) | Deferred | [Battle29 opening](../../../research/chapters/northern-travel-mitula/battle29-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `30` | Mitula Shrine interior: Zalbard (`Map1`) | Deferred | [Battle30 opening](../../../research/chapters/northern-travel-mitula/battle30-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `31` | Restored Pacalon town (`Map2`) | Deferred | [Battle31 opening](../../../research/chapters/northern-travel-mitula/battle31-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `32` | Road to Moun: Jaro defection (`Map74`, aliases terrain `27`) | Deferred | [Battle32 opening](../../../research/chapters/moun-nazca-grans/battle32-initialization-and-opening.md) | Beyond playable frontier; private Jaro region defection unsupported; L2 analysis deferred. |
| `33` | Moun gate: Frayja (`Map31`) | Deferred | [Battle33 opening](../../../research/chapters/moun-nazca-grans/battle33-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `34` | Nazca ship approach: Cameela (`Map55`) | Deferred | [Battle34 opening](../../../research/chapters/moun-nazca-grans/battle34-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `35` | Road to Roft (`Map76`) | Deferred | [Battle35 opening](../../../research/chapters/moun-nazca-grans/battle35-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `36` | Prism Flowers (`Map53`) | Deferred | [Battle36 opening](../../../research/chapters/moun-nazca-grans/battle36-initialization-and-opening.md) · [Laser](../../../research/chapters/moun-nazca-grans/battle36-prism-flower-laser.md) | Beyond playable frontier; private Prism laser unsupported; L2 analysis deferred. |
| `37` | Red Baron (`Map77`) | Deferred | [Battle37 opening](../../../research/chapters/moun-nazca-grans/battle37-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `38` | Grans overworld: Geshp & Burst Rocks (`Map66`) | Deferred | [Battle38 opening](../../../research/chapters/moun-nazca-grans/battle38-initialization-and-opening.md) · [Burst Rocks](../../../research/chapters/moun-nazca-grans/battle38-burst-rock-explosion.md) | Beyond playable frontier; L2 analysis deferred. |
| `39` | Ancient Shrine approach: Hydra (`Map66`) | Deferred | [Battle39 opening/control](../../../research/chapters/final-confrontations-ending/battle39-opening-and-first-control.md) | Beyond playable frontier; L2 analysis deferred. |
| `40` | Odd Eye (`Map54`) | Deferred | [Battle40 opening](../../../research/chapters/final-confrontations-ending/battle40-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `41` | Ancient Tower ascent (`Map56`) | Deferred | [Battle41 opening/control](../../../research/chapters/final-confrontations-ending/battle41-opening-activation-and-first-control.md) | Beyond playable frontier; L2 analysis deferred. |
| `42` | King Galam (`Map59`) | Deferred | [Battle42 opening](../../../research/chapters/final-confrontations-ending/battle42-initialization-and-opening.md) | Beyond playable frontier; L2 analysis deferred. |
| `43` | Zeon (`Map59`) | Deferred | [Battle43 init](../../../research/chapters/final-confrontations-ending/battle43-initialization.md) · [Guard laser](../../../research/chapters/final-confrontations-ending/battle43-zeon-guard-laser.md) | Beyond playable frontier; L2 analysis deferred. |

## Deferred Scope: Special & Bonus Slots (`44`, `00`)

| Slot | Encounter / location | Status | Original research owner | Remaining boundary |
| --- | --- | --- | --- | --- |
| `44` | Fairy Woods optional timed trial (`Map24`) | Deferred | [Battle44 Fairy Woods trial](../../../research/chapters/eastern-parmecia/battle44-fairy-woods-trial-and-records.md) | Optional timed trial (outside main `01`–`43` spine; distinct from Fairy Cave `Map32`); remake has a separate untimed private candidate (timers/records deferred to `#2471`); L2 analysis deferred. |
| `00` | Post-credits hidden bonus battle (`Map63`) | Deferred | [Battle00 bonus battle & reset](../../../research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md) | Post-credits EndGame caller with Suspend rejected and soft-reset return; private remake unsupported; L2 analysis deferred. |

## Basis and Maintenance Rules

- **Source baseline:** Original slot facts use pinned USA retail ROM and `SF2DISASM`
  `c834c652b6862bc5679fd7f69a38a7093206efc6` via the linked research owners and
  [Story Content Coverage](../../../research/story-content-coverage.md#encounter-omission-check).
- **Authoring standard:** See
  [Documentation Roadmap — Battle-design analyses](../../documentation-roadmap.md#bounded-battle-design-analysis-pilot)
  and [`#2467`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2467). Update a slot's
  row only when its owning batch lands; never invent difficulty scores, optimal routes, or
  unverified natural levels.
