# L2 · UI, UX, and Modernization Experience

This page explains how the remake feels to operate from the player's and designer's point of view:
how screens organize information, how focus, Back/Cancel, and undo work in each context, which
modern conveniences are active today versus still proposed, and where known visual or campaign
limits remain. For visual art density and audio mixing, see
[Art, Audio, and Original/HD Experience](art-and-audio.md); for exact key tables and quick launch
instructions, see the [Player Guide](../../../../remake/docs/player-guide.md).

## 1. Design Direction and Current Playable Scope

The remake preserves the core structure and consequences of *Shining Force II*—tactical positioning,
4-slot character inventories, town services, and story-gated progression—while modernizing desktop
readability, input safety, and pacing
([Remake Vision](../../game-vision.md#fidelity-and-modernization)).

- **Current playable scope vs. modernization completeness:** The connected private campaign
  currently runs from New Game through **Battle26 and first drought-state Pacalon** (before
  `Battle27` and later chapters). Reaching that story frontier does **not** mean every modern
  convenience, late-chapter guidance note, or edge-case UI fix is finished.
- **Goals vs. implemented behavior vs. human approval:** Throughout this page, **implemented
  behavior** describes what accepted code runs today, **proposed features** are not yet in the
  game, and **human usability/visual comfort** remains **Unknown** unless explicitly reviewed.

## 2. Core Screens Along the Player's Journey

Every screen aims to give one clear active focus (gold highlight and marker alongside text/icon
cues), keep unavailable options visible with an explicit reason instead of silent refusal, and
guard irreversible commitments with context-appropriate confirmations (such as gold previews before
purchases, Cancel-first overwrite/unsaved-progress prompts, and target previews before
Attack/Magic/Item/Give/Drop, while battle **Stay** intentionally commits in one step).

### Opening, Title, and Witch Save Slots

- **Opening → Title → Witch:** The storm opening leads into Title and the Witch screen. Opening
  and Witch keep their own dedicated entry controls (distinct from global Cancel dialogue skip):
  skipping the opening hands off to Title, and skipping the Witch's greeting with the displayed
  shortcut enters **her action menu** (New Game, Continue, Copy, Delete), after which choosing an
  action opens save-slot selection.
- **New Game, Continue, Copy, Delete:** Starting a New Game picks an empty (or explicitly confirmed
  overwrite) slot and lets you name the protagonist (up to 7 ASCII characters, or default if left
  blank). New Game does **not** yet offer difficulty or enemy-strategy settings.

### Exploration HUD, Objective Text, and Pickups

- **Walking and field commands:** Move freely on towns and overworld maps, face NPCs to talk, press
  **Search** (or face a chest/sign/bookshelf) to inspect, press `X` (or gamepad East) on open
  ground to open the four-way **Adventure** menu (**Party**, **Magic**, **Item**, **Search**), or
  press `E` (Right Stick →) to open **Party** directly.
- **Objective text vs. field pickup glints:** Both aids share the **Modern guidance** toggle
  (default On), but their coverage rules are separate. The quiet two-line **objective text** box
  shows your current story-disclosed goal and next step during free exploration (hiding during
  dialogue, cutscenes, services, and battle) and covers **New Game through boarding the ship**
  (extending objective text to Parmecia and through Battle26 under `#2436` is still pending).
  **Field pickup glints** are queried independently from each map's unclaimed item placements
  subject to collection flags, current traversal area, and foreground/roof occlusion during open
  field control (this shared mechanism is not limited to pre-boarding maps, though not every later
  pickup across the campaign has been individually observed).

### Dialogue, Portraits, and Skipping

- **Framed reading and portraits:** Conversations display framed localized text (English or
  Simplified Chinese) with speaking portraits while keeping the speaker visible on the map.
- **Confirm vs. Skip segment:** Pressing **Confirm** advances one reading at a time. Pressing
  **Cancel** (`Esc` by default) finishes the current scripted dialogue segment across exploration,
  battle story scenes, and post-battle outcomes—while **always stopping cleanly** before explicit
  player choices (Yes/No, naming), shops/services, direct chest/search or live battle notices, and
  independent opening/Witch entry flows.

### Party, Prepare, Shops, Church, and Caravan

- **Party Status & Prepare:** Lists every joined ally (including fallen members, whose packs stay
  accessible), stats, learned spells, 4-slot pack, and party gold. **Prepare** handles **Equip**,
  **Give** (including full-pack swaps), **Use**, **Magic**, and **Drop**, while honoring original
  field rules (for example, `HEAL` and `Medical Herb` do not restore HP on the field and explain
  why without wasting MP or items).
- **Shops & Church:** Shops support **Buy**, **Sell**, **Repair**, and **Deals** with gold totals
  previewed before committing. Church supports **Raise**, **Cure**, **Promote** (level 20+ regular
  or special-item promotion), and **Record**—cancelling Save at Church leaves your previous return
  town untouched.
- **Caravan:** Unlocks after defeating Taros (`Battle18`), providing **Join/Purge** (active 12 vs.
  reserves), 64-slot **Depot** storage, and supported item actions. Early starting-game storage
  before Caravan (`#2403`) is still a proposal.

### Battle Actions, Targeting, Undo, and Free Inspection

In battle, Back/Cancel means **different things depending on where you are**—never one blanket
rule:

- **Target Back:** Canceling while choosing a target returns to the exact command, spell rank, or
  item slot you picked without spending MP or items. Switching between battle targets (or
  Give/Drop targets) always requires a **fresh press** so holding a direction or stick cannot
  overshoot onto the wrong unit.
- **Main Back (action list → Movement):** Backing out of the vertical battle action list returns
  immediately to **Movement** right at your provisional tile so you can reposition. *(If equipping
  or dropping gear during that turn shortened your movement range so the provisional tile is no
  longer legal, Main Back cleanly returns you to your turn's starting tile while keeping your gear
  change.)*
- **Movement Cancel → Free Inspection & Map:** Canceling during Movement undoes your provisional
  move back to your starting tile and enters **Free Inspection**, where you can move freely over
  any tile to inspect terrain bonuses, unit status cards, and movement ranges. Pressing **Confirm**
  on an empty tile opens **Map** (whole-board view) and **Options → Speed** (battle text speed and
  optional hit/coin message filtering). Pressing **Cancel** leaves inspection and returns to your
  unit's turn.
- **Committing actions:** Choosing **Stay** commits in one step; **Attack**, **Magic**, **Item**,
  **Give**, and **Drop** preview targets before final confirmation.

### System Menu, Settings, Save/Load, and Pause

- **System Menu (`Esc` / `Start`):** Opens **Save**, **Load**, **Settings**, **New Game**, and
  **Quit** from settled exploration or base battle movement (unavailable actions stay visible with
  reasons). Inside any open submenu, shop, church, or Caravan page, `Esc` backs out one step first
  instead of jumping straight to the System Menu.
- **Settings draft and root Apply:** **Settings** groups options into five pages—**Display &
  text**, **Gameplay aids**, **Controls**, **Audio**, and **Debug & diagnostics**. All edits stay
  in a draft until you return to the root Settings screen and choose **Apply** (leaving a category
  with Back preserves your draft; leaving root Settings with Cancel discards the whole draft;
  **Reset this page** and root **Reset all settings** also wait for **Apply**).
- **Save, Load, and Pause:** Field Save and Battle Save (at a settled player movement turn) support
  explicit slot selection with Cancel-first overwrite warnings; Battle Continue is reusable. Load
  checks for unsaved progress with a Cancel-first prompt and replaces the session only after the
  chosen slot validates. **Run in background** defaults **Off**, so losing window focus pauses time
  and audio until focus returns.

## 3. Input, Readability, and Pacing Controls

- **Keyboard, Gamepad, and Mouse:** Default keyboard controls (`WASD`/Arrows, `Enter`/`Z`,
  `Esc`/`X`, `E`, `Tab`, `Space`, `Shift`) work alongside auto-labeled Xbox, PlayStation, and
  Nintendo gamepad prompts. **Settings → Controls** supports **Confirm / Cancel** swap and live
  per-action key/pad remapping (taking effect after root **Apply**; Cancel must always retain one
  keyboard key and one gamepad input separate from System Menu so the field Adventure menu and
  battle inspection stay reachable). Mouse supports hover highlight, click-on-release activation,
  right-click Back/Cancel, and wheel scrolling (mouse buttons are not rebindable).
- **Large text mode (`Settings → Display & text`, On by default):** Increases readability by
  adapting layouts **per scene**—world dialogue, battle HUD/status cards, party/inventory sheets,
  and Settings each reflow using their own space—rather than blindly scaling every control by one
  fixed factor. Shop and Church service lists remain a planned follow-up for Large text sizing.
- **Three separate pacing controls:**
  1. **Hold speed (`Shift`, default `1.5×`, selectable up to `3×`):** Speeds eligible exploration,
     battle, and pre-title automatic opening playback while held and returns to `1×` on release
     without altering audio pitch or confirming choices (unbound on gamepad by default; optionally
     bindable in Settings). Ordinary dialogue, input-waiting or overflowing text pages, choices,
     and services keep your chosen `1×` text reveal speed, and ordinary field map transfers disarm
     the hold; the one deliberate exception is **eligible automatic opening playback** (non-input,
     non-overflowing opening lines), which scales reveal with the held multiplier and retains the
     hold across the opening's own internal scene-map loads.
  2. **Text / Battle Speed:** Controls dialogue reveal speed (Instant or Gradual chars/sec) and
     optional filtering of ordinary battle hit/coin lines.
  3. **Dialogue segment skip (`Esc` / Cancel):** Finishes the current scripted reading segment
     while stopping at player choices and services.
- **Audio & Visual modes:** Three-bus volume mixing (**Music**, **System & exploration effects**,
  **Battle effects**), Original/HD fallback, and **Reduced flash** are covered in
  [Art, Audio, and Original/HD Experience](art-and-audio.md).

## 4. Current Capabilities vs. Proposals vs. Open Issues

| Area | Implemented on accepted `main` | Proposed / open (not yet implemented or unresolved) |
| --- | --- | --- |
| **Guidance & pickups** | Shared **Modern guidance** toggle (default On): **objective text** covers New Game through boarding (clears at boarding); **field pickup glints** are queried separately per map from unclaimed items, traversal area, and roof/foreground occlusion (shared mechanism, not all later pickups individually observed). | Post-boarding **objective text** from Parmecia through Battle26 (`#2436`, open). |
| **Dialogue & pacing** | Global scripted dialogue skip (`Esc`/Cancel); Hold speed `1.5×`–`3×` (`Shift`); Text/Battle Speed presets; Reduced Flash. | Setting to disable battle close-up animations while keeping results (`#2439`, open). |
| **Battle orientation** | Movement Cancel → Free Inspection, unit status cards, terrain readout, and on-demand **Map**. | System Menu → read-only **Battle overview** schematic (`#1543`, unimplemented proposal). |
| **Town services & storage** | In-world Shops (Buy/Sell/Repair/Deals), Church (Raise/Cure/Promote/Record), and post-Taros Caravan (64-slot Depot). | Near-town remote services shortcut (`#1543`, awaiting product choice); starting-game item depot before Caravan (`#2403`, open). |
| **Difficulty & New Game** | Protagonist naming and slot management on Witch New Game. | Enemy strategy / difficulty settings in New Game and System Menu (`#2404`, open). |
| **Readability & Controls** | Default-on per-scene **Large text mode**; 5-page Settings with root **Apply**; live key/pad remapping & Confirm/Cancel swap; Run in background Off by default; bounded accepted fixes for Map6 NPC roof-tile occlusion (`#2437` via `#2447`), paused exploration menu resize redraw (`#2440` via `#2445`), and Ribble post-mayor NPC event switching (`#2442` via `#2444`). | Large text follow-up for Shop/Church service lists; open UI/rendering defect for near-4K maximized top-right Menu hit mismatch (`#2434`); ongoing sea-crossing pacing/camera visual review (`#2406`) and human usability acceptance. |

## 5. Basis, Boundaries, and Contributor Links

- **Modernization & UI technical owners:**
  [Modernization Design](../../../../remake/docs/godot/modernization-design.md) ·
  [Shared Visual Language](../../../../remake/docs/godot/ui-design-language.md) ·
  [UI Scene Review](../../../../remake/docs/godot/ui-scene-review.md) ·
  [Host Menu, Settings & Save](../../../../remake/docs/godot/host-ui.md) ·
  [Field & Shop UI](../../../../remake/docs/godot/field-and-shop.md) ·
  [Battle UI Composition](../../../../remake/docs/godot/battle-ui-composition.md) ·
  [Input Remapping](../../../../remake/docs/godot/input-remapping.md) ·
  [Objective Guidance](../../../../remake/docs/godot/objective-guidance.md) ·
  [Dialogue Skip Design](../../../../remake/docs/application/dialogue-skip-design.md) ·
  [Player & Controls Guide](../../../../remake/docs/player-guide.md).
- **Companion L2 themes:**
  [Art, Audio, and Original/HD Experience](art-and-audio.md) ·
  [Modern Engine, Content & Debug](engine-content-and-debug.md).
- **Original-game contracts (separate from remake choices):**
  [Input System](../../contracts/interface/input-system.md) ·
  [Dialogue System](../../contracts/interface/dialogue-system.md) ·
  [Service Interactions](../../contracts/party/service-interactions.md) ·
  [Save System](../../contracts/system/save-system.md).
- **Evidence & publication boundary:** Original-game behavior stays separate from accepted remake
  modernizations ([Three-Layer Boundary](../../documentation-roadmap.md#three-layer-boundary)).
  Bounded observations of a shared mechanism never certify every untested chapter or edge case;
  human usability comfort, visual judgment (including sea-crossing pacing/camera), original
  hardware timing, and physical controller drivers remain **Unknown**. The canonical source of this
  entry lives in the main repository (`#2386`); Wiki copies are synchronized through the reviewed
  publication workflow. Return to the [Remake Design Map](../../design-map.md).
