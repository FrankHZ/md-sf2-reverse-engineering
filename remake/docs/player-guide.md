# SF2 Remake — Player & Controls Guide

> - **Language / 语言：** English | [简体中文](player-guide.zh-CN.md)
> - **Setup & launch steps:** [Quickstart Guide](quickstart.md) ([中文上手指南](quickstart.zh-CN.md))

This guide covers the controls and menus you need to start, play, and save your journey.

## Current Playable Scope & Starting a New Game

- **Main story.** The private campaign includes all 43 main battles. Beyond Tristan, follow
  the story through the Mitula Shrine and Nazca, back to Grans and up the Ancient Tower.
  After the last battle, keep exploring Granseal to reach the ending.
- **Optional stops.** Talk to residents and revisit towns for chances to recruit allies.
  From the Elven Village you can try the [Fairy Woods challenge](application/fairy-woods.md).
  The clock runs while you choose moves. Open the system menu to pause it. Only a faster
  win improves your best time for this journey. Save to keep it. Decline to return to the
  village, or try again after a win.
- **After the credits**, continue through the Witch's farewell. When the music fades on
  the jewel picture, keep the game unpaused for about three minutes. You can't skip this
  wait. Confirm the next message to enter the [bonus battle](#saving-direct-in-game-load--known-limits).

The chapters and their connections have been tested in sections, sometimes with prepared
saves or forced victories. A full unassisted run from New Game back to the title and a
single journey with every optional recruit remain unverified.
[Campaign coverage](capability-status.md#campaign-feature-trace)

**To start**, press Confirm at the title and choose **New Game** at the Witch's menu.
Select **Create a new save** or a slot you can overwrite. Use the keyboard to enter up to
seven supported ASCII characters or leave the name blank for the default. Choose **Use name**, then **Difficulty**.
Each new journey starts with **Normal** selected. Check the name, difficulty and slot
before choosing **Start and save to Slot …**. Play begins after the first save succeeds.
[New Game screens](godot/presentation.md#new-game-setup)

---

## Default Controls, Controller Labels & Mouse

On-screen prompts automatically switch between **Keyboard/Mouse** and your **last-used gamepad**
(Xbox `A/B/X/Y/LB/RB/Menu`, PlayStation `×/○/□/△/L1/R1/Options`, Nintendo `B/A/Y/X/L/R/+`, or
generic directional labels). If you remap controls or swap Confirm/Cancel in **Settings →
Controls**, choose **Apply** on the main Settings page to update bindings, hints and control help.

| Action | Default Keyboard | Default Gamepad | Main use |
| --- | --- | --- | --- |
| **Move / Navigate** | Arrow keys, `W/A/S/D` | D-Pad, Left Stick | Walk in towns/overworld, move in battle, browse menus |
| **Confirm** | `Enter`, `NumPad Enter`, `Z` | South (`A` / `×` / `B`) | Talk, confirm menu/target/battle stop, advance dialogue |
| **Cancel / Back** | `Escape`, `X` | East (`B` / `○` / `A`) | Close submenu/cancel choice; open field action menu (`X` / East); enter battle inspection from Movement |
| **System Menu** | `Escape` | `Start` (`Menu` / `Options` / `+`) | Open System Menu from settled field or base battle movement; acts as Back inside open menus/services |
| **Party / Equipment** | `E` | Right Stick → (`RightX+`) | Open Party Status directly from settled field *(uses `RightX+` automatically while Menu uses `Start`)* |
| **Target / Read Details** | `Tab` | `RB` / `R1` / `R` | Cycle battle targets; cycle Party Status focus; scroll overflowed Settings details |
| **Stay** | `Space` | `LB` / `L1` / `L` | Quick Stay in battle main menu |
| **Attack / Magic / Item** | `F` / `H` / `I` | West / North / Back (`View`/`Select`) | Battle action shortcuts |
| **Give / Drop / Wait** | `G` / `R` / `V` | Left Stick Click / Right Stick ↓ / Right Stick Click | Battle Give/Drop shortcuts; Wait hold |
| **Hold to Accelerate** | `Shift` (either side) | *(Unbound by default; optional in Settings)* | Hold for `1.5×`–`3×` speed during eligible opening, exploration, and battle playback; never confirms choices |

### Important input distinctions

- **System Menu (`Escape`) and Adventure (`X`).** On fresh default bindings, `Escape` is shared
  between **System Menu** and **Cancel**, while `X` (and Pad East) is Cancel-only. At settled
  field movement with no submenu open, pressing `Escape` (or `Start`) opens the **Game Menu**,
  whereas `X` (or Pad East) opens **Adventure**. Inside a submenu or service, `Escape`
  first performs that page's Back action.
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

- Face someone and press **Confirm** to talk. Confirm also advances dialogue. In eligible
  scripted dialogue, **Cancel** finishes the segment and stops when a choice or service needs
  your input. [Dialogue and skip](godot/presentation.md#shared-story-dialogue-agreement)
- Once the party stops, press `X` / Pad East or click **Adventure** for **Party**, **Magic**,
  **Item**, **Search** and **Depot**. **Search** checks the tile you face. Use `E` or
  Right Stick → for **Party** directly.
  [Exploration and Search](godot/field-and-shop.md#exploration-controls)

### Party Status & Prepare

In **Party**, browse joined allies. Choose **Prepare** on a member to manage equipment and
items or use eligible field magic. Read the reason shown if an action is unavailable.
[Party and Prepare](godot/field-and-shop.md#field-member-entry)

### Adventure → Depot

Open the **Depot** as soon as you can walk around the hero's house at the start of the game.
Get off any vehicle and let the party stop. Back out of both menus to walk or save.

- **Look** shows what's stored. The counter tracks **64 stack slots**. Identical items
  stack even at 64/64. Damaged copies stack separately and stay damaged.
- **Deposit** one item by choosing a member and a pack slot. **Retrieve** one by choosing
  a stack and a recipient. If all four pack slots are full, choose an item to send back.
  At 64/64 the return must stack unless you took the last copy and freed a slot.
  Storing worn gear unequips it. Cursed gear can't be stored while worn.
- **Retrieve before use.** You can't withdraw in battle. Story checks such as the Wooden
  Panel in Ribble require a party member to carry the item. Until you defeat Taros,
  you can't deposit the Achilles Sword or send it back in an exchange.

[Depot controls](godot/field-and-shop.md#adventure-depot) ·
[Key items](application/caravan-services-design.md#transfers-and-progression)

### Shops, Church & Caravan

- **Shop:** Check the quote before confirming a purchase, sale, or repair. Look in **Deals**
  for eligible rare stock. [Shop services](godot/field-and-shop.md#shop-services)
- **Church:** Choose **Raise**, **Cure**, or **Promote** for the services your party needs.
  Choose **Record adventure… (Save)** and let the priest finish. When Save opens, pick a slot and confirm.
  Back returns to the field. Only a successful Record can set this church as your Egress destination.
  [Church services](godot/field-and-shop.md#church-services) ·
  [Record and return](godot/field-and-shop.md#church-record-and-field-return)
- After Taros, interact with the **Caravan** on foot. Its **Depot** shares your Adventure
  stock and adds **Drop**. Use **Join** and **Purge** to change your battle party, or
  **Item** to manage members' packs.
  [Caravan entry and services](application/caravan-services-design.md#caravan-entry-and-exit)

---

## Battle Controls & Undo Rules

1. Move inside the cyan range. **Confirm** a legal stop to open **Main**. **Stay** commits
   immediately. For Attack, Magic, or Item, preview an eligible target and Confirm to act.
2. **Target Back** returns to your command, spell level, or item slot without spending MP or an item.
   **Main Back** returns to Movement at your preview stop if it is still legal. A loadout
   change that puts the stop out of range returns you to your turn's origin and keeps the equipment change.
3. **Cancel during Movement** undoes the preview and opens **Free Inspection**. Confirm on a
   unit for details or on empty ground for **Battlefield options**. Choose **Party**, **Map**,
   **Speed** or **Quit**. In a regular battle, **Quit** opens the save menu.
   Back from the inspection cursor resumes the same unit's Movement at its origin.

[Movement and Undo](godot/battle-ui-composition.md#movement-preview-and-undo) ·
[Targets](godot/battle-ui-composition.md#target-selection-and-commitment) ·
[Inspection and Options](godot/battle-ui-composition.md#read-only-inspection-and-the-member-view)

---

## System Menu, Settings & Modern Conveniences

Press **System Menu** (`Escape` / `Start`) from settled exploration or base battle Movement.
The **Game Menu** shows Save, Load, Settings, Difficulty, New Game and Quit.
You can start a new journey here while the party is standing still between events.
[System Menu](godot/host-ui.md#system-menu)

**Difficulty** belongs to your journey. Move the highlight to read about each choice.

| Difficulty | What changes |
| --- | --- |
| Normal | Enemies use varied tactics. Some prefer nearby targets. |
| Hard | More enemies try to finish off a target or attack the same one again. Attack stays at Normal. |
| Super | Enemies favor finishing blows, heavy hits and repeat targets. Their base Attack gets an extra boost before equipment. |
| Ouch | Enemies choose targets as on Super, with Normal's base Attack. |

In combat, leave inspection and return to your unit's starting tile first. Choose a level
in **Game Menu → Difficulty**, check **Next battle**, then select **Apply**. **This battle**
keeps its difficulty even after a reload. Back lets you choose again. Back from the list
discards your choice. **Save** to keep the change for Continue.

Older saves can show **Normal (legacy)** or **Focused (test)**. These are read-only.
Continue keeps those rules. The list opens on Normal with nothing marked. Applying any
of the four choices replaces the old setting for future battles. Save in a different slot
to keep the old rules available.

In **Settings**, Back from a category keeps your draft. Cancel during control capture ends
that capture and returns to the control list. Choose **Apply** on the root Settings page to
install changes, including resets. Cancel from the root discards the draft.
[Settings and category controls](godot/host-ui.md#settings)

- **Display & text** sets the language, graphics, and text reveal. The game uses fixed reading
  sizes and the Large Text switch has been retired.
  [Display & text](godot/host-ui.md#display--text) ·
  [Fixed reading sizes](godot/ui-design-language.md#fixed-reading-sizes)
- In **Gameplay aids**, **Modern guidance** is on by default. It shows your goal and next
  step during supported exploration through the last choice in Granseal. The panel disappears
  during the ending sequence and bonus battle. Pickup glints share this setting.
  The same category offers Reduced flash, Battle animations, Hold speed, and Run in background.
  Background playback defaults to Off, so leaving the window pauses play and audio.
  [Gameplay aids](godot/host-ui.md#gameplay-aids) ·
  [Guidance coverage](godot/objective-guidance.md#actual-coverage-and-precision)
- Open **Controls → Control help (English)** to see your active bindings. Use **Audio** for separate music,
  system and exploration, and battle effect volumes. For quick battle text and message
  adjustments, choose **Speed** in inspection Options.
  [Controls Help](godot/host-ui.md#controls-help) · [Audio](godot/host-ui.md#audio) ·
  [Battle Speed](godot/host-ui.md#battle-speed)

---

## Saving, Direct In-Game Load & Known Limits

Save manually. There is no autosave. Choose **Continue** at the Witch's menu or **Load**
in the **Game Menu**. Check the hero, level and time, then look for **Exploring** or
**In battle** and the saved location. Unnamed areas may show **Location unknown**.
Keep separate slots for the original and continuous crossings and launch with the same
[voyage option](quickstart.md) you used when saving.

- **On foot**, finish any dialogue or service and let the party stop. **Game Menu → Save** and
  church **Record adventure** both let you resume where you stood.
- **In a regular campaign battle**, wait for your unit's turn. Back out of commands, cancel
  any move preview and return to Movement at the unit's starting tile. Save there to resume
  that unit's turn. You can reuse the same save. [Save access](godot/host-ui.md#access-by-caller)
- **In the bonus battle**, you can't change difficulty, save, load or use **Battlefield options → Quit**.
  After victory, defeat or escape, choose **Return to title** or **Quit**.
  Completion is recorded separately. **Continue** still reads your earlier save.
  [Bonus battle](application/battle00-terminal-design.md#connected-verification)
- In-game **Load** is available when you can save. The unsaved-progress warning
  starts on **Cancel**. Your current journey stays open until the chosen save passes
  validation. [Load warning](godot/host-ui.md#in-game-load-warning)
- **Save safely.** The overwrite prompt starts on **Cancel**. Replacing a compatible slot
  retains its previous save as a backup. If a slot is damaged and has a usable backup,
  select **Recover backup** explicitly to restore it. Wait for the save acknowledgement
  before leaving, or use **Save and Quit**. Quit prompts before discarding unsaved progress.
  [Overwrite](godot/host-ui.md#save-confirmation-and-overwrite) ·
  [Backup recovery](godot/host-ui.md#recover-backup) · [Quit](godot/host-ui.md#quit)
- One earlier build crashed on Quit after a restart and Continue at Pacalon Castle after
  the rain. Two later attempts exited normally. A fix remains unconfirmed.
  [#2577](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)

---

## Technical Owners

[Functional UI index](godot/ui-scene-review.md#ui-function-index) ·
[Default bindings and remapping](godot/input-remapping.md) ·
[Battle Save & Continue](application/battle-save-and-continue.md)
