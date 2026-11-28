# SF2 Remake — Player & Controls Guide

> - **Language / 语言：** English | [简体中文](player-guide.zh-CN.md)
> - **Setup & launch steps:** [Quickstart Guide](quickstart.md) ([中文上手指南](quickstart.zh-CN.md))

This guide documents **currently implemented** controls, menus, town services, save rules, and
modern conveniences in the remake. Planned features not yet implemented (such as New Game enemy
AI/difficulty choices or early pre-Caravan item storage) are intentionally excluded.

## Current Playable Scope & Starting a New Game

- **Connected campaign frontier:** The full private campaign has **no hard pre-voyage demo
  wall**; ordinary play currently runs from New Game through **Battle26, first drought-state
  Pacalon town and castle, and Map71 departure**. `Battle27`, Tristan, Mitula, restored rain, and
  later chapters are not yet playable (see
  [Capability Status](capability-status.md#campaign-feature-trace)).
- **New Game flow:** From Title → **Witch** → **New Game**, pick an empty (or confirmed
  overwrite) save slot, enter the protagonist's name (up to 7 valid ASCII characters; leaving it
  blank keeps the default name), and confirm **Start**. The initial save is written before
  gameplay begins. Currently, New Game configures only the protagonist's name—there are no
  difficulty or enemy-strategy toggles in the menu.

---

## Default Controls, Controller Labels & Mouse

On-screen prompts automatically switch between **Keyboard/Mouse** and your **last-used gamepad**
(Xbox `A/B/X/Y/LB/RB/Menu`, PlayStation `×/○/□/△/L1/R1/Options`, Nintendo `B/A/Y/X/L/R/+`, or
generic directional labels). If you remap controls or swap Confirm/Cancel in **Settings →
Controls**, the updated bindings, on-screen hints, and **Controls → Help** take effect after a
successful root **Apply** (not immediately while capturing a candidate or toggling the convention
row).

| Action | Default Keyboard | Default Gamepad | Main use |
| --- | --- | --- | --- |
| **Move / Navigate** | Arrow keys, `W/A/S/D` | D-Pad, Left Stick | Walk in towns/overworld, move in battle, browse menus |
| **Confirm** | `Enter`, `NumPad Enter`, `Z` | South (`A` / `×` / `B`) | Talk, confirm menu/target/battle stop, advance dialogue |
| **Cancel / Back** | `Escape`, `X` | East (`B` / `○` / `A`) | Close submenu/cancel choice; open field action menu (`X` / East); enter battle inspection from Movement |
| **System Menu** | `Escape` | `Start` (`Menu` / `Options` / `+`) | Open System Menu from settled field or base battle movement; acts as Back inside open menus/services |
| **Party / Equipment** | `E` | Right Stick → (`RightX+`) | Open Party Status directly from settled field *(uses `RightX+` automatically while Menu uses `Start`)* |
| **Target / Read Details** | `Tab` | `RB` / `R1` / `R` | Cycle battle targets; cycle Party Status focus; scroll overflowed Settings details |
| **Stay** | `Space` | `LB` / `L1` / `L` | Quick Stay in battle main menu |
| **Attack / Spell / Item** | `F` / `H` / `I` | West / North / Back (`View`/`Select`) | Battle action shortcuts |
| **Give / Drop / Wait** | `G` / `R` / `V` | Left Stick Click / Right Stick ↓ / Right Stick Click | Battle Give/Drop shortcuts; Wait hold |
| **Hold to Accelerate** | `Shift` (either side) | *(Unbound by default; optional in Settings)* | Hold for `1.5×`–`3×` speed during eligible opening, exploration, and battle playback; never confirms choices |

### Important input distinctions

- **Menu (`Escape`) vs. Field Action Menu (`X`):** On fresh default bindings, `Escape` is shared
  between **System Menu** and **Cancel**, while `X` (and Pad East) is Cancel-only. At settled
  field movement with no submenu open, pressing `Escape` (or `Start`) opens the **System Menu**,
  whereas pressing `X` (or Pad East) opens the **Field Action Menu** (Member / Magic / Item /
  Search). Inside any open submenu or shop/church/Caravan page, `Escape` returns one step back
  first.
- **Hold-to-move vs. single-step targeting:** Holding a direction walks continuously in the field,
  moves continuously across your cyan range in battle (repeating on tile arrival), and repeats
  across ordinary battle command menus and Free Inspection (at a short repeat interval). When
  selecting or committing a **battle target** (including battle Give/Discard target confirmation),
  each candidate switch requires a **fresh press** (direction or `Tab`/`RB`) so a held stick or
  key cannot overshoot onto the wrong target.
- **Mouse support:** Hovering highlights list rows or previews battle targets; **left-click**
  activates on button release (dragging off or resizing cancels the click); **right-click** acts
  as Back/Cancel; **mouse wheel** scrolls long lists and item/spell descriptions. Mouse buttons
  are not rebindable in the controls editor.

---

## Exploration, Party, Shops, Church & Caravan

### Exploration & Field Menu

- Hold a direction to walk; face an NPC and press **Confirm** to talk.
- Press **Cancel-only** (`X` / Pad East) on open ground for **Member / Magic / Item / Search**
  (or press `E` to jump straight to **Member / Party Status**).
- **Search** checks the tile you are facing for chests, ground pickups, bookshelves, signs, and
  statues.
- In field, shop, and service panels, **Up/Down** picks a row and **Left/Right** (or mouse wheel)
  scrolls long descriptions or item lists.

### Party Status & Prepare

- Displays every joined ally (including fallen members, who still keep inventory access), their
  portrait, stats, learned spells, 4-slot pack, kills/defeats, and party gold.
- Choose **Prepare** on a member for **Equip**, **Give** (supports exchanging with a full 4-slot
  pack), **Use**, **Magic**, and **Drop**.
- **Original SF2 field rules preserved:** `HEAL` and ordinary HP consumables (`Medical Herb`,
  `Healing Seed`, `Healing Drop`) have no HP effect on the field (the menu explains this without
  spending MP or the item). `Antidote`, `Fairy Powder`, and learned `DETOX` cure eligible field
  statuses; permanent growth items work in Field/Caravan; `EGRESS` returns to your active Church
  town from supported overworld maps.

### Shops, Church & Caravan

- **Shops:** **Buy**, **Sell**, **Repair** (fixes cracked rings/staves for gold), and **Deals**
  (buy back sold or missed rare items). Every transaction previews your gold before final
  confirmation.
- **Church:** **Raise** fallen allies, **Cure** poison/paralysis/curse, **Promote** eligible
  level-20+ base classes (regular or special-item promotion), and **Record** (saves the game and
  updates your `EGRESS`/defeat return town only if you confirm Save—cancelling keeps your old
  return town).
- **Caravan:** Unlocked after defeating Taros (`Battle18`). Step onto a dry riverbed on the
  overworld to drive across, or interact with the Caravan (and the Desktop/Floor World Caravan
  NPCs) for **Join/Purge** (swap active 12-member battle formation with reserves), 64-slot
  **Depot** storage, and supported **Item** actions. *(Story checks such as North Cliff inspect
  joined members' packs only—items left in the Depot do not count as carried.)*

---

## Battle Controls & Undo Rules

1. **Movement phase:** Move your acting unit inside the cyan range (hold directions to walk) and
   press **Confirm** to pick a stop tile and open the vertical **Main** command list (Attack,
   Magic, Item, Stay/Search).
2. **Main Back vs. Movement Cancel vs. Target Back:**
   - **Target Back** returns to the exact command, spell level, or item slot you selected without
     spending MP or items.
   - **Main Back** closes the action list and resumes **Movement** right at your preview stop so
     you can immediately adjust position (if an in-battle Equip/Drop reduced your MOV so the stop
     is out of range, Main Back cleanly walks you back to your turn origin while keeping your
     equipment change).
   - **Movement Cancel** undoes any provisional move back to your turn's starting tile and opens
     **Free Inspection** (browse any tile to read terrain and unit stats/movement ranges; press
     **Confirm** on a unit for full details, or on empty ground for **Options**—Map, Members, and
     Battle Speed; press **Cancel** to return to your unit's Movement).
3. **Executing actions:** Selecting **Stay** commits immediately in one gesture. For Attack,
   Magic, or Item, cycle eligible targets with fresh direction presses or `Tab`/`RB` (or hover
   with the mouse), then press **Confirm** (or click the target) to execute.

---

## System Menu, Settings & Modern Conveniences

Press **System Menu** (`Escape` / `Start`) from settled exploration or base battle movement to
open: **Save**, **Load**, **Settings**, **New Game**, and **Quit**. Unavailable entries stay
visible with an explanation.

All changes inside **Settings** stay in a shared draft until you choose **Apply** on the root
Settings screen. Returning (`Back`/Cancel) from a category page returns to the root Settings list
while **preserving** that category's draft edits so you can visit other pages or reach root
**Apply**; aborting a key/pad capture returns to the Controls list without backing out further.
Leaving the **root** Settings page without clicking **Apply** discards the entire draft. Installed
navigation, on-screen hints, and **Controls → Help** continue showing currently installed bindings
until **Apply** succeeds. The footer also offers **Reset this page** (stages defaults for one
category) and root **Reset all settings**.

| Settings Category | Currently implemented options |
| --- | --- |
| **Display & text** | **Language** (`English` / `简体中文`) · **Graphics** (`Original` / `HD`, where HD art is installed) · **Text mode** (`Instant` / `Gradual`) · **Text speed** (`1`–`240` chars/sec) · **Large text mode** (**On by default**; Off restores standard sizing) |
| **Gameplay aids** | **Reduced flash** (`On`/`Off`) · **Modern guidance** (**On by default** — displays non-spoiler current objective text in supported pre-voyage free-control areas and highlights unclaimed field pickups with subtle glints) · **Hold speed** (`1.5×` / `2×` / `2.5×` / `3×`, default `1.5×`, activated by holding `Shift`) · **Run in background** (`Off` by default — when Off, losing focus pauses time and audio) |
| **Controls** | **Confirm / Cancel** (`Standard` / `Swapped`) · **Change controls** (live key & gamepad capture for all 17 actions; Cancel must keep one key and one gamepad input separate from Menu) · **Controls Help** (displays currently installed bindings and Hold speed) |
| **Audio** | Independent volume sliders (`0%`–`100%` in 10% steps; pressing Confirm at `100%` jumps straight to `0%`): **Music**, **System & exploration effects**, and **Battle effects** |
| **Debug & diagnostics** | **Show debug diagnostics** (`Off` by default) · **Debug Auto Victory** (`Off` by default — never auto-enabled in normal play) |

*(During battle, Free Inspection → empty tile → **Options → Speed** also opens a quick two-row
Battle Speed dialog for text speed presets and hiding hit/coin messages.)*

---

## Saving, Direct In-Game Load & Known Limits

- **When you can Save:**
  - **Field:** Settled walking exploration via System Menu → **Save** or Church → **Record**
    (writes a unified v6 snapshot; older v1/v3 field anchor saves remain readable). Refused while
    riding raft/Caravan, mid-cutscene, inside services, or during unfinished movement.
  - **Battle:** Unfinished connected campaign battles at settled player **Movement** before
    committing a move/action. **Battle Continue is reusable** (unlike the original game's
    one-time suspend delete) and resumes at that exact actor's turn. Refused during animations,
    enemy turns, or mid-action resolution.
- **Direct In-Game Load:** System Menu → **Load** is available at the same settled field and
  battle boundaries. If you have unsaved progress, a Cancel-first warning appears before opening
  the slot list; the current session is replaced only after the selected save validates cleanly.
- **Backups & Quit safety:** Overwriting a slot rotates the prior primary save to an adjacent
  `.bak` file; corrupt slots show an explicit backup-recovery prompt instead of silently resetting.
  There is **no autosave, cloud sync, or original SRAM import**. **Quit** warns when you have
  unsaved progress and defaults to Cancel.
- **Known shutdown boundary:** Intermittent native exit warnings or crashes after confirming Quit
  are tracked in closed [`#1716`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716)
  (investigation stopped by user choice; not a confirmed fix). Always save before quitting.

---

## Technical Owners

- [Input Remapping & Defaults](godot/input-remapping.md) · [Host UI & Settings](godot/host-ui.md) ·
  [Battle UI Composition](godot/battle-ui-composition.md) · [Field & Shop UI](godot/field-and-shop.md) ·
  [Audio & Volume](godot/audio.md#volume-preferences) · [Objective Guidance](godot/objective-guidance.md) ·
  [Caravan Services](application/caravan-services-design.md) · [Battle Save & Continue](application/battle-save-and-continue.md)
