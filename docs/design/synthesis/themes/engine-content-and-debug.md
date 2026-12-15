# Modern Engine, Content Collaboration, and Debug Support

You raise the Practice blade's bonus by two points. The guardian still takes no damage.
**Did the edit work?** In the [practice arena](../../../../remake/content/authored/battle-equipment.json),
both the higher Attack and the unharmed guardian can be correct. Decide which change you
expect to see before you choose a test.

<a id="1-five-everyday-workflows"></a>
<a id="11-tuning-a-weapons-stats-vs-changing-private-campaign-gear-or-adding-a-new-effect"></a>
<a id="2-how-engine-content-state-and-presentation-divide-work"></a>

## Start with the wielder

In a copy of `remake/content/authored/battle-equipment.json`, find `champion`. The character
carries two Practice blades and an Achilles. Only the equipped blade contributes to Attack.

| In the standalone example | Original | Proposed edit |
| --- | --- | --- |
| Practice blade (item 50), `attackBonus` | 5 | 7 |
| `champion`'s `equipment.baseAttack` | 20 | 20 |
| `champion`'s starting `attack` | 25 | 27 |
| Achilles (item 61), `attackBonus` | 10 | 10 |

Change the blade's definition and the character's starting total together. The loader checks
the total against the equipped bonus plus base Attack, capped at 200. Leaving 25 in the edited
copy would fail that check. Raising the base instead would make the character stronger even
when unarmed. [Authored weapon admission](../../../../remake/docs/content/profiles-and-trust.md#authored-weapon-admission)

<a id="modern-remake-debug-defaults-safety-and-exact-launch-boundaries"></a>

### Check the change by taking the blade off

With the Debug adapter built, launch the original and edited copies separately using
`remake/tools/debug_dev.py`. Choose `--scenario <package> --foreground` for a hands-on check.
Each launch needs its own available `--port` and a fresh `--run-dir` outside Git. Paths resolve
from the caller's working directory. [Launch instructions](../../../../remake/docs/verification/debug-port.md#development-default)

Confirm the starting tile and use the Equipment shortcut on the main command list. Read the equipped slot,
Attack and range. Here is what the edit predicts, before any level gain.

1. The blade gives **27** Attack and range **1–2**. Highlight Achilles. Its preview should
   show **30** and range **1**. Cancel and the blade should still give **27**.
2. Confirm Unarmed. Both versions should give **20**. Equip Achilles and both should give
   **30**. Re-equip the blade. Only here should the difference return, **25 versus 27**.
   Equipment changes leave the same unit free to act.
3. For a separate check, attack the adjacent guardian with the blade. This arena binds
   `champion` to Bowie and `guardian` to Taros. That physical attack is ineffective even
   with Achilles in the pack. Equipping Achilles satisfies the special condition and lets
   the ordinary attack resolve. A hit still depends on combat rules.

This comparison isolates the bonus from the character's strength and the target's immunity.
It says nothing about the balance of a campaign fight.
[Equipment rules](../../../../remake/docs/domain/gameplay-rules.md#authored-battle-weapon-equipment) ·
[Taros condition](../../../../remake/docs/domain/gameplay-rules.md#finite-taros-physical-effectiveness) ·
[Equipment checks](../../../../remake/docs/verification/battle-ui.md#auxiliary-commands)

<a id="what-content-driven-doesand-does-notmean"></a>
<a id="5-layered-trace-design-goal-to-technical-owner"></a>

### Who should change what?

- **A different bonus or reach** fits the standalone format 7 weapon table. It accepts
  non-cursed weapons, a `classMask` and ranges within 1–3. Connected format 8 cannot
  use this table. Standalone item effects cover healing, poison cure and retreat.
- **A campaign price, curse or staff effect** belongs with the
  [campaign items](../../../../remake/docs/content/campaign-items.md) producer and its validation.
  Leave canonical private inputs untouched. If a weapon's numbers work but its art is
  missing, check the scene's class and weapon assets.
- **A new way of calculating the bonus** needs a rule change. The running session applies
  those rules to the current loadout. Godot shows the prospective values and sends the
  player's choice. If the preview changes but confirmation leaves the old value, report
  the selected slot and the state after confirmation alongside the edited definition.

[Gameplay rules](../../../../remake/docs/domain/gameplay-rules.md) · [Content profiles](../../../../remake/docs/content/profiles-and-trust.md) ·
[Architecture](../../../../remake/docs/architecture.md) · [ADR 0019](../../../decisions/0019-state-and-content-driven-remake-engine.md)

### What determinism actually requires

The two packages differ on purpose. Compare the predicted values above. For a repeat of
**one** case, keep the validated definitions, rule build, full starting state, both random
seeds and accepted game commands identical. Include simulation ticks, text polls and the
order in which animation and music finish. Polling field text can advance the main random
stream. Two players pressing the same keys in order can therefore get different results.
A reproducible game state gives no guarantee of identical video frames.
[Session and programs](../../../../remake/docs/application/session-and-programs.md)

<a id="12-adjusting-a-story-scene-or-battle-deployment"></a>
<a id="why-story-flags-alone-cannot-reconstruct-a-save"></a>

## Choose a starting point that preserves what matters

The arena has no campaign save history. To check whether a player keeps a weapon after
reloading, you need the actual holder and equipped slot. Story flags can select the right
town population while telling you nothing about that slot, earned levels, gold, current
HP, the turn queue or the random streams.

| Question | Choose one launch target | What you can learn |
| --- | --- | --- |
| Is a line of dialogue or a formation right? | `--scenario <path>` with [harbor-arrival](../../../../remake/content/authored/harbor-arrival.json) or [early-ranged](../../../../remake/content/authored/early-ranged.json) | Check a self-contained example. Private media stays out unless explicitly supplied. |
| Does a scene start correctly? | `--campaign-field <path>` with [slade-join](../../../../remake/tools/showcase_starts/slade-join.json) or [castle-quake](../../../../remake/tools/showcase_starts/castle-quake.json) | The setup rebuilds actors and followers with initial stats, fixed seeds and zero gold. Earlier growth and purchases are missing. |
| Is a particular map or fight set up correctly? | `--field <path>` or `--battle <path>` | Inspect the declared private starting position. Play through the preceding transition separately if that is what changed. |
| Can an old record still be read? | `--save <seed-copy>` | Restore an isolated read-only copy directly. Add `--save-output` for a separate `staged-save.json`. This bypasses Title and Witch. |

[Pre-voyage starts](../../../../remake/docs/application/pre-voyage-campaign.md#proposed-non-battle-debug-starts) ·
[Scene setup](../../../../remake/docs/application/pre-voyage-campaign.md#showcase-starts-and-continuity) ·
[Campaign flags](../../../../remake/docs/content/campaign-flags.md) · [Exploration setup](../../../../remake/docs/application/session-and-programs.md#exploration-start-setup)

<a id="3-saves-compatibility-and-why-story-flags-alone-are-not-a-save"></a>
<a id="14-checking-an-older-save-or-testing-cold-continue-safely"></a>

## Does the equipped item survive a restart?

For a campaign change, use an isolated journey. Start with `--entry --journey` and optionally
`--fixture-slot <slotN.json>` to copy in a numbered fixture. Record the member, slot,
equipped state and Attack. Save through play and quit normally. In a fresh sibling run
directory use `--entry --continue-journey <first-run>` and choose **Continue** at the Witch.
Compare those same values and try the next action. Leave the player's own saves outside
all automated runs.
[Profiles, fixtures and runs](../../../operations/local-private-inputs.md#player-profiles-fixtures-and-runs) ·
[Cold Continue procedure](../../../../remake/docs/verification/debug-port.md#development-default)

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

<a id="how-content-updates-interact-with-older-saves"></a>

### If Continue refuses the record

Check the checksum, format, content and rules identity, installed roster revision and
required definitions. The same map name or format number cannot establish compatibility.

- New Game writes v1 `new-game` before the first Map3 program. Field Save and Church Record
  write v6. Battle v7 preserves a live layout that reconstruction would lose. Otherwise
  battle records use v2, v4 or v5 according to unit data.
  [Snapshot formats](../../../../remake/docs/application/battle-save-and-continue.md#shared-snapshot-boundary)
- Retired regional field v1/v3 and earlier roster revisions are unsupported. An unsupported
  primary blocks overwrite and backup recovery. An unsupported backup also blocks writes.
  Use a fresh slot. [Format protection](../../../../remake/docs/application/battle-save-and-continue.md#future-shape-protection-and-binary-rollback)
- Overwriting a compatible record moves the old primary to `.bak`. For a readable primary
  with a recognized compatibility mismatch, the [overwrite prompt](../../../../remake/docs/application/battle-save-and-continue.md#overwriting-an-incompatible-primary)
  can offer to keep it separately and preserve the backup. Leave the snapshot intact.

<a id="4-modern-debug-toolbox-vs-original-mega-drive-debug"></a>
<a id="13-reviewing-storm-opening-act-2-without-playing-act-1-or-witch"></a>

## When the change is on screen or in the mix

To check the storm's second act, use `--opening-act 2` with the registered opening assets.
This plays one act (1–4) and goes to Title on completion or Skip. To check how Act 1 leads
into Act 2 and how Title leads to the Witch, start with `--entry` instead.
[Opening lifecycle](../../../../remake/docs/application/opening-session-lifecycle.md) ·
[Private media selection](../../../../remake/docs/content/metadata/selection.json)

<a id="15-recording-an-effects-only-video-sfx-audible-bgm-muted"></a>

### Record a video with only sound effects

Windows Debug launches normally use a hidden desktop and silent Dummy driver. Use
`--foreground` for hands-on review (required outside Windows). For recording, start with
`--entry --journey --audio --movie`. Apply Music 0% and leave both effects rows audible,
or supply a format-1 `--settings` file for the fresh journey. The launcher writes `movie.ogv`
at 60 fps for up to 54,000 frames. On `--entry --continue-journey <first-run>`, reuse
the saved mix, omit `--settings` and specify `--audio --movie` again to record.
[Effects-only recording](../../../../remake/docs/godot/audio.md#effects-only-recording) · [What remains audible](art-and-audio.md)

<a id="original-mega-drive-debug-is-not-the-remakes-debug-toolbox"></a>
<a id="basis-boundaries"></a>
<a id="basis--boundaries"></a>

## What to report with the change

Give the starting package or isolated save, the one intended difference, the action taken,
and the expected and observed values. For the blade, include the unarmed reading. For a
save, include the first usable action after Continue. Label any part you skipped.

The local Debug port is off by default. Before sending input, [verify the connection](../../../../remake/docs/verification/debug-port.md#verify-the-operating-connection)
against the launch receipt and build. A dispatched command alone cannot show that the change
took effect. Read the resulting state. The [local controls](../../../../remake/docs/verification/debug-port.md)
and [Windows candidate](../../../../remake/docs/windows-local-candidate.md) have their own setup. The
[original Mega Drive debug routines](../../contracts/system/debug-control-flow.md) are static evidence.
Their natural reach remains **Unknown**.

[Campaign coverage](../../../../remake/docs/capability-status.md#campaign-feature-trace) ·
[Design boundaries](../../documentation-roadmap.md#three-layer-boundary) ·
[Design map](../../design-map.md) · [简体中文](../../zh-CN/synthesis/themes/engine-content-and-debug.md)
