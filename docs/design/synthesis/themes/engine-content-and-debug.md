# Modern Engine, Content Collaboration, and Debug Support

Use this guide when you need to decide **whether a change belongs in content or engine code**,
**how saves stay compatible and protected**, and **which Debug starting point to use**—without
reading C# source or raw wire protocols first. Each section gives concrete rules and limits, then
links to the single English technical owner for exact schemas, flags, and commands.

## 1. Five Everyday Workflows

Start with the situation closest to what you are trying to do. Every command example below uses
placeholders (`<runs>`, `<seed-copy>`) or public tracked paths; never point automated runs at a
real player save profile.

### 1.1 Tuning a weapon's stats vs. changing private campaign gear or adding a new effect

- **Standalone authored design experiment:** A rule implemented for the private campaign does
  **not** automatically have a general switch in public authored JSON. In a standalone authored
  battle package such as `remake/content/authored/battle-equipment.json`, weapon definitions
  expose only **non-cursed** weapons with `attackBonus`, `minimumRange`/`maximumRange` (`1`–`3`),
  and `classMask` (and reject weapon tables on connected authored packages). When you raise or
  lower `attackBonus` on an initially equipped weapon in that file, you must also update the
  wielder's starting `attack` to match `baseAttack` plus that equipped bonus, or load-time
  validation rejects the package. Likewise, standalone authored `items` rows expose only healing,
  poison-cure, and retreat—not arbitrary equipment Use spells or cursed gear.
- **Private campaign content vs. new engine rules:** Full source equipment mechanics (such as
  curses, prowess, shop prices derived from pinned source records, or exact source-shaped Use
  bindings like `Indra Staff` and `Black Ring`) belong to the **private campaign pipeline**. Do
  **not** hand-edit canonical private inputs or try to override private shop prices in JSON;
  private campaign changes go through their owning producer and validation rules. Adding a
  brand-new mechanic that neither profile implements yet (such as Mithril smithing or an
  unimplemented spell family) requires engine code; unsupported capabilities reject explicitly at
  load time or when reached during execution rather than silently falling back.
- **Expected result & limits:** Valid standalone authored edits take effect on the next session
  start without touching C# or private data; private campaign gear still needs matching
  class/weapon art in the encounter's scene package for battle visuals.
- **Technical owners:** [Gameplay rules](../../../../remake/docs/domain/gameplay-rules.md) ·
  [Profiles and trust](../../../../remake/docs/content/profiles-and-trust.md) ·
  [Campaign items](../../../../remake/docs/content/campaign-items.md).

### 1.2 Adjusting a story scene or battle deployment

- **When to use a public authored package:** To test a self-contained exploration map, dialogue
  choice, terrain layout, or combat formation without touching private campaign data or saves,
  edit or copy a public authored package (such as `remake/content/authored/harbor-arrival.json` or
  `remake/content/authored/early-ranged.json`) and launch it with `debug_dev.py --scenario <path>`
  into a fresh `--run-dir` outside Git.
- **When to use a controlled campaign scene start:** To inspect a specific mid-campaign story
  transition on the private world (such as Galam's guard scene or the Granseal castle quake), use
  a named scene definition with `debug_dev.py --campaign-field <path>` (for example,
  `remake/tools/showcase_starts/slade-join.json` or `castle-quake.json`).
- **Expected result & limits:** Controlled campaign starts reconstruct map population and field
  followers from the declared flags and map setup, using source-initialized baseline stats, zero
  gold, and fixed RNG seeds. They verify the target scene and setup—**not** carried party growth,
  custom equipment, or natural earlier progression.
- **Technical owners:** [Showcase starts and continuity](../../../../remake/docs/application/pre-voyage-campaign.md#showcase-starts-and-continuity) ·
  [Session and programs](../../../../remake/docs/application/session-and-programs.md#exploration-start-setup).

### 1.3 Reviewing Storm Opening Act 2 without playing Act 1 or Witch

- **Why this choice:** Stepping through Act 1, Title, and Witch wastes time when you only need to
  check Act 2's staging or fade behavior. Launch `debug_dev.py --opening-act 2` with a fresh
  `--run-dir` and `--port`, using the registered private opening package resolved via the tracked
  four-role `remake/docs/content/metadata/selection.json` and your configured shared input root.
- **Expected result & limits:** Acts `1`–`4` follow their normal sequence order, start with
  ordinary opening music and a black initial frame, and hand off to Title on completion or Skip.
  By default the launcher runs on a hidden Windows desktop with Godot's silent `Dummy` audio
  driver; add `--foreground` for hands-on visual or Skip checks, and add `--audio` only when
  listening is part of the review. To verify the full Act 1 → Act 2 → Title → Witch flow, switch
  to `--entry` in a fresh run directory—skipping Act 1 never certifies the skipped flow.
- **Technical owners:** [Local game debug port](../../../../remake/docs/verification/debug-port.md#development-default) ·
  [Opening session lifecycle](../../../../remake/docs/application/opening-session-lifecycle.md).

### 1.4 Checking an older save or testing cold Continue safely

- **Quick check on a read-only seed:** Copy a currently supported save into a disposable location outside
  the run directory and launch `debug_dev.py --save <seed-copy>`. The game restores that snapshot
  directly without mounting Title or Witch, leaving `<seed-copy>` untouched. Add `--save-output`
  if you also want in-game Save to publish a separate `staged-save.json` beside the run logs.
- **Full Witch Continue and cold restart:** To test ordinary Witch slot selection, Save, Quit,
  and cold restart in a second process, start with
  `debug_dev.py --entry --journey --fixture-slot <slotN.json>` (which copies a numbered slot into
  the fresh run's isolated save namespace), quit cleanly, then launch a sibling `--run-dir` with
  `debug_dev.py --entry --continue-journey <first-run>`.
- **Expected result & limits:** Direct `--save` starts reject broken or incompatible seeds rather
  than silently repairing story flags, and closing the error panel exits that instance. Real
  player profiles (`local/player-data/saves/<profile>/`) stay completely separate from automated
  runs (`local/runs/`).
- **Technical owners:** [Player profiles, fixtures and runs](../../../operations/local-private-inputs.md#player-profiles-fixtures-and-runs) ·
  [Battle Save and Continue](../../../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary).

### 1.5 Recording an effects-only video (SFX audible, BGM muted)

- **Why this choice:** Default Debug launches are silent (`Dummy` audio driver). Enabling Movie
  Maker (`--movie`) **requires** explicit `--audio`, which switches to the real audio driver
  without changing saved volume sliders.
- **How to mute BGM while keeping SFX:** Either open **Settings → Audio** in-game and set
  **Music** to **0%** while leaving **System & exploration effects** and **Battle effects** at
  **100%**, or pass `--settings` with a format-1 preference JSON
  (`{"formatVersion":1,"musicVolume":0,"systemEffectsVolume":100,"battleEffectsVolume":100}`) to
  a fresh `debug_dev.py --entry --journey --audio --movie` launch.
- **Expected result & limits:** Movie Maker writes `movie.ogv` at 60 fps (capped at 54,000
  frames) inside `--run-dir` and can run on the hidden Windows desktop. Muting the Music bus still
  lets finite musical cues finish logically so story waits never stall. On a follow-up
  `--entry --continue-journey` launch, pass `--audio` (and `--movie` if recording that segment)
  and omit `--settings`, because continuation reuses the journey's editable preferences.
- **Technical owners:** [Effects-only recording](../../../../remake/docs/godot/audio.md#effects-only-recording) ·
  [Local game debug port](../../../../remake/docs/verification/debug-port.md#development-default).

## 2. How Engine, Content, State, and Presentation Divide Work

The remake runs as a deterministic modular monolith hosted by Godot (see
[Remake Architecture](../../../../remake/docs/architecture.md) and
[ADR 0019](../../../decisions/0019-state-and-content-driven-remake-engine.md)). For design and
collaboration decisions, think of four distinct jobs:

1. **Game rules:** Pure, deterministic calculations for movement cost, terrain protection, combat
   strikes, spells, EXP/level-up, items, and AI priorities. Rules never inspect comparison IDs or
   hardcoded walkthrough steps.
2. **Single live session:** One central session owns all active gameplay state—whether the party
   is exploring a map, running a story script, shopping, or taking a battle turn—validates every
   player command against the current revision, and rejects invalid or stale inputs without
   corrupting HP, gold, or RNG.
3. **Content loading and validation:** Reads authored JSON packages or prepared private campaign
   content once before a session starts, checks every reference, rule capability, and private
   provenance upfront, and keeps **reusable definitions** (maps, actors, gear, spells, scripts)
   strictly separate from **per-session starting state** (current HP/MP, flags, positions, seeds).
   For private development runs and local Windows exports, four runtime media roles—`gameplay`,
   `opening`, `entry`, and `display-catalog`—are selected together through the tracked
   `remake/docs/content/metadata/selection.json` relative to the machine's configured shared input
   root (`SF2_SHARED_INPUT_ROOT`).
4. **Godot presentation and input:** Translates keyboard, gamepad, or mouse actions into semantic
   game commands, renders maps, portraits, and UI, plays audio, and reports when animations or
   cues finish. Presentation never holds a second copy of gameplay rules or mutable story state.

### What "content-driven" does—and does not—mean

- **Content-driven means:** Within the fields that a given content profile actually exposes (for
  example, standalone authored weapon `attackBonus`/range, terrain legends, placements, or
  supported dialogue and pickups), you can iterate in data files without adding scenario-specific
  engine branches.
- **Content-driven does NOT mean "everything is editable in JSON" or "private rules are general
  authored switches":** An effect implemented for the private campaign (such as cursed weapons,
  source-derived shop prices, or specific ring/staff Use bindings) is only available through that
  private producer and validation path—not as an arbitrary authored toggle. New mechanics,
  unimplemented script operations, or missing services (such as Mithril smithing) require engine
  code; unsupported data rejects explicitly either at load time or when reached during play rather
  than falling back silently.

### What determinism actually requires

Two runs reach the exact same gameplay state **only** when they share all five prerequisites:

1. the exact same validated content definitions and rule build;
2. the exact same starting state (party, vitals, equipment, story flags, positions, battle queue);
3. the exact same RNG seeds (both gameplay streams);
4. the exact same accepted **semantic command stream—including logical simulation ticks, text
   polls, and presentation/music completion ordering**, not merely the same player button or
   choice order (for example, field service ticks advance entity actions and polling field text
   advances the main RNG seed);
5. no unhandled content or capability failure along the way.

Because logical ticks and completion timing are semantic inputs, two runs with the same starting
seeds and the same button order can still diverge if service timing or completion order differs.
Likewise, physical key timing, window focus, frame pacing, and wall-clock video output are **not**
automatically identical—and you should never assume identical replay across different engine
versions, edited content definitions, or hand-edited snapshot fields.

## 3. Saves, Compatibility, and Why Story Flags Alone Are Not a Save

### Supported ordinary save points

**Can you leave now and pick up where you stopped?** Save manually before leaving. If the
command is unavailable, check which of these situations applies.

- **On foot.** Finish the conversation, service or transition, dismount if riding and let the
  party stop. Choose **System → Save**. This keeps your existing Egress destination.
  Continue puts you back where you stood.
- **At church.** Choose **Record** and let the priest finish. The game then checks the same
  walking conditions and opens Save if eligible. Choose a slot and confirm. Where the church
  offers an Egress destination, only a successful Record sets it. Back returns to the field.
  [Field and church returns](../../../../remake/docs/application/opening-session-lifecycle.md#eligibility-and-return-semantics)
- **During an ordinary campaign battle.** Wait for enemy turns, animations and actions to finish.
  When you control a unit, back out of commands and undo any move preview. Save at **Movement**
  on that unit's starting tile for this turn. **Save and Quit** lets you leave. You can use **Continue**
  repeatedly to return to that unit's movement choice, with earlier actions in the round intact.
- **In the bonus battle (Battle00).** Even at the starting tile, System Save and the battlefield
  **Options → Quit** shortcut cannot suspend this fight. If you leave before finishing,
  Continue can only reopen an earlier save. [Battle00 menu and return](../../../../remake/docs/application/battle00-terminal-design.md#connected-verification)

In-game **Load** is available when you can save. From the title, choose **Continue** in the
Witch menu. The remake has no autosave, cloud sync, mid-script suspension or Mega Drive SRAM import.
[Save and Load access](../../../../remake/docs/godot/host-ui.md#access-by-caller)

### How content updates interact with older saves

The [record type](../../../../remake/docs/application/battle-save-and-continue.md#future-shape-protection-and-binary-rollback)
determines the format. New Game writes a v1 `new-game` record before Map3's entry program runs
once. Field Save and Church Record write v6. In battle, if rebuilding the map from the saved
state would lose a live layout change, v7 preserves the layout. Otherwise v2, v4 or v5 applies
according to the unit data. The reader rejects v7 layouts of the wrong size and layout data
in v2, v4 or v5.
[Battle format selection and restoration](../../../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary)

Continue checks the checksum, format, content and rules identity, and installed roster revision
before replacing the active session.

- **Retired formats.** Regional field v1/v3 and older roster revisions are unsupported. The Creed
  examples describe earlier readers. An unsupported primary blocks both ordinary overwrite and
  backup recovery. An unsupported backup also blocks saving to that slot. Choose a fresh slot.
- **Development starts:** Select a pre-session predecessor from the
  [campaign flags and chapter tables](../../../../remake/docs/content/campaign-flags.md).
  For Save/Continue checks, publish a current record during play and reopen it in a fresh process.
- **Content changes.** Continue refuses incompatible content or missing definitions. Overwriting a
  compatible save rotates it to `.bak`. If a readable save has a recognized compatibility mismatch,
  the [overwrite prompt](../../../../remake/docs/application/battle-save-and-continue.md#overwriting-an-incompatible-primary)
  can offer to preserve it separately and keep the existing backup.
- **Keep real player data isolated:** Keep manual play profiles under
  `local/player-data/saves/<profile>/` (with pre-migration backups in
  `local/player-data/backups/`), read-only regression seeds in
  `local/player-data/fixtures/<scenario>/slotN.json`, and every automated Debug run in a fresh
  `local/runs/<owner>/<run>/` directory outside Git.

### Why story flags alone cannot reconstruct a save

Story flags tell a map *which town population, door state, or event branch applies*, but they
**cannot** uniquely determine:

- who carries or equips an item (or what sits in the Caravan Depot or Deals);
- party levels, earned stat growth, current HP/MP, learned spells, or gold;
- live RNG seeds or one-time battle drop bits;
- mid-script cursors, live moved NPCs, or active battle turn queues.

When you need a mid-campaign starting point, choose an existing entry from the
[Pre-voyage Debug starts and showcase table](../../../../remake/docs/application/pre-voyage-campaign.md#proposed-non-battle-debug-starts)
and check the [campaign flag indexes](../../../../remake/docs/content/campaign-flags.md) instead
of hand-editing flags inside a captured snapshot (hand-editing a settled snapshot breaks the link
between the map setup and the captured live actors).

## 4. Modern Debug Toolbox vs. Original Mega Drive Debug

### Modern remake Debug: defaults, safety, and exact launch boundaries

- **Off by default for ordinary players:** The local Debug listener is disabled unless
  `SF2_DEBUG_PORT` is explicitly set (`1`–`65535`) and binds strictly to `127.0.0.1`. A local
  Windows Release export candidate can also enable the same listener when launched with
  `SF2_DEBUG_PORT` and isolated `SF2_SAVE_ROOT`/`SF2_SAVE_NAMESPACE` settings; this does **not**
  imply that arbitrary public or commercial distributions ship with Debug enabled.
- **Safe defaults in `remake/tools/debug_dev.py`:** Every launch requires **one explicit starting
  target**, a **fresh, non-existing `--run-dir` outside Git** (with no symlinks or junctions), and
  a valid `--port`. On Windows, it launches on a **separate unshown desktop** with background
  clock enabled and Godot's **silent `Dummy` audio driver**. Non-Windows platforms currently
  require `--foreground`.
- **Semantic control, not a cheat setter:** Over the v2 TCP port, clients read live state,
  projections, layout, and audio (`observe ...`) and submit the **same gameplay actions** a player
  can take (`field`, `story`, `battle`, `menu`, `opening skip`, `witch skip`). There is no
  mid-session flag/HP injection command. When focus pauses playback (Run in Background Off),
  `clock run N` advances 1–120 ordinary process frames cleanly.

| Starting target (choose exactly one) | What it mounts | Allowed / required modifiers in `debug_dev.py` |
| --- | --- | --- |
| `--save <path>` | Restores a read-only save seed directly (no Title/Witch) | Optional `--save-output` writes in-game Save to `staged-save.json` beside logs; `--settings`, `--foreground`, `--audio`, `--movie` (with `--audio`). |
| `--scenario <path>` | Launches a self-contained public authored package | Does **not** auto-load private shared media unless `--selection` or `--shared-root` is explicitly supplied; supports `--settings`, `--foreground`, `--audio`, `--movie` (with `--audio`). |
| `--field <path>` / `--battle <path>` | Controlled private exploration or battle start file | Auto-loads tracked four-role media selection when `SF2_SHARED_INPUT_ROOT` is set; supports `--settings`, `--foreground`, `--audio`, `--movie` (with `--audio`). |
| `--campaign-field <path>` | Controlled full-campaign scene start (e.g., `slade-join.json`, `castle-quake.json`) | Same media selection as New Game; builds initial party from declared flags with baseline stats and zero gold. |
| `--entry` | Explicit Opening → Title → Witch flow | Only target that allows `--journey` (editable preferences) or `--continue-journey <sibling-run>` (reuses prior journey saves/preferences; incompatible with `--journey` and `--settings`). `--fixture-slot <slotN.json>` requires `--entry --journey`. |
| `--opening-act <1..4>` | Plays one opening act, then hands off to Title | Requires registered `SF2_PRIVATE_OPENING_CONTENT` (resolved via `selection.json` + `SF2_SHARED_INPUT_ROOT`); supports `--foreground`, `--audio`, `--movie` (with `--audio`). |

### Original Mega Drive Debug is NOT the remake's Debug toolbox

The original USA Mega Drive ROM contains static developer routines—`DebugModeBattleTest`,
`CheatModeConfiguration`, and `DebugModeActionSelect` (for example, joining all 29 allies,
setting Bowie's stats to 99, or jumping straight into battle tests). Those routines are
**historical original-game evidence** documented in the
[Debug Control Flow Contract](../../contracts/system/debug-control-flow.md), where natural player
reach, UI appearance, and runtime side effects remain **Unknown**. They are **not** implemented
as the remake's modern Debug port and do not require shipping a player-facing cheat menu.

## 5. Layered Trace: Design Goal to Technical Owner

| Design question | Mechanism slice | Authoritative English owner | Current support & explicit limits |
| --- | --- | --- | --- |
| Content edit vs. engine code? | Content admission, profiles, and deterministic rules | [Gameplay rules](../../../../remake/docs/domain/gameplay-rules.md) · [Profiles and trust](../../../../remake/docs/content/profiles-and-trust.md) · [Campaign items](../../../../remake/docs/content/campaign-items.md) | Iterate only within the fields exposed by that profile (e.g., standalone authored non-cursed weapon `attackBonus`/range + consistent initial `attack`); private campaign items/prices stay with their owning producer rather than free JSON edits; unsupported rules reject at load or execution. |
| Who owns live state & determinism? | Single `GameSession`, modular monolith, disposable Godot view | [Architecture](../../../../remake/docs/architecture.md) · [ADR 0019](../../../decisions/0019-state-and-content-driven-remake-engine.md) · [Session and programs](../../../../remake/docs/application/session-and-programs.md) | Deterministic for identical content, rule build, start state, RNG seeds, and accepted semantic command stream (including logical ticks and presentation/music completions); physical key timing, focus, frame pacing, wall-clock video, cross-version runs, and arbitrary state edits are not guaranteed identical. |
| Will old saves keep working? | Field and battle snapshots, profile isolation | [Field eligibility](../../../../remake/docs/application/opening-session-lifecycle.md#eligibility-and-return-semantics) · [Supported formats](../../../../remake/docs/application/battle-save-and-continue.md#future-shape-protection-and-binary-rollback) · [Local private inputs](../../../operations/local-private-inputs.md#player-profiles-fixtures-and-runs) | Check the record type and installed roster. Use a fresh slot if the existing save or backup is unsupported. |
| How to launch & drive Debug? | Local v2 TCP port, `debug_dev.py`, effects-only recording, Windows export | [Local game debug port](../../../../remake/docs/verification/debug-port.md) · [Pre-voyage Debug starts](../../../../remake/docs/application/pre-voyage-campaign.md#proposed-non-battle-debug-starts) · [Audio recording](../../../../remake/docs/godot/audio.md#effects-only-recording) · [Windows candidate](../../../../remake/docs/windows-local-candidate.md) | Off by default for players; hidden Windows desktop + silent Dummy audio defaults; explicit targets & modifiers only; no mid-session cheat setters; non-Windows needs `--foreground`; Movie Maker caps at 54,000 frames @ 60 fps and needs `--audio`. |
| What about original ROM debug menus? | Historical static control-flow contract | [Debug Control Flow Contract](../../contracts/system/debug-control-flow.md) | **Confirmed static** ROM structure only; natural reach, UI, and runtime behavior remain **Unknown**; completely separate from remake Debug tooling. |

## Basis & Boundaries

- **Evidence labels:** **Confirmed** claims trace to linked static owners, code, or recorded
  observations; **Unknown** marks unresolved original or unobserved runtime behavior (such as
  original ROM debug reach, human listening acceptance, or passive startup of a never-activated
  hidden window). See [Three-Layer Boundary](../../documentation-roadmap.md#three-layer-boundary).
- **Playable remake scope:** Current campaign playability lives in
  [Remake Capability Status](../../../../remake/docs/capability-status.md#campaign-feature-trace).
  This page is a designer-facing L2 map, not a full contributor quickstart (`#2385`), a bulk
  engineering-doc cleanup (`#2383`), or a UI/UX overview (`#2386`).
- **Publication boundary:** The canonical source of this entry lives in the main repository
  (`#2358`); Wiki copies are synchronized through the reviewed publication workflow. Return to the
  [Remake Design Map](../../design-map.md).
