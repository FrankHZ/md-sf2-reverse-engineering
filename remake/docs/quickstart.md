# SF2 Remake — Quickstart Guide

> - **Language / 语言：** English | [简体中文](quickstart.zh-CN.md)
> - **Controls & gameplay handbook:** [Player Guide](player-guide.md) ([中文操作手册](player-guide.zh-CN.md))
> - **Content vs. code & Debug concepts:** [Modern Engine, Content Collaboration, and Debug Support](../../docs/design/synthesis/themes/engine-content-and-debug.md)

Pick the path that matches what you have and what you want to do. You do **not** need private
campaign assets to build the engine or play the public authored scenarios.

| Your goal | What you need | Jump to |
| --- | --- | --- |
| **Play an exported local Windows build** | An unpacked local candidate folder (`Sf2Remake.exe` + adjacent files) | [Path A · Packaged Player](#path-a--play-an-exported-windows-build) |
| **Find the smith and collect a weapon** | Either crossing in the current campaign | [Dwarven Village](#dwarven-village) |
| **Develop or test public authored scenarios** | Git checkout + `uv` + .NET SDK `10.0.405` + Godot `4.7.2` Mono (no private inputs) | [Path B · Public Authored Developer](#path-b--develop-or-run-public-authored-scenarios) |
| **Play/develop the selected private campaign or build a Windows candidate** | Track B tools + local ignored `local/private-inputs.ps1` + configured shared media root | [Path C · Private Campaign Collaborator](#path-c--work-with-the-full-private-campaign) |

---

## Path A · Play an Exported Windows Build

No Git, Python, .NET SDK, or Godot editor is required.

1. **Unpack into a real local folder** (outside any Git checkout) and keep these items
   together:
   - `Sf2Remake.exe`
   - `Sf2Remake.pck`
   - `data_Sf2.Remake.Godot_windows_x86_64/`
   - `content/`
   - `mods/` for the current campaign
2. **Launch `Sf2Remake.exe`** for the original crossing. For the continuous crossing, run
   `& .\Sf2Remake.exe -- --mod continuous-voyage@4` in PowerShell. Restart without the option
   to return to the original. **Both include the village and the [epilogue castle routes](application/ending-granseal-return.md#walking-to-the-castle).** Keep separate profiles.
   Even before the docks, saves require the same campaign and crossing. For [older saves](application/campaign-ending-publication.md#rollback)
   use the matching build, content and profile. The prior epilogue build uses
   `continuous-voyage@3`, the earlier village build uses
   `continuous-voyage@2` and the marked tunnel build uses
   `continuous-voyage@1` for its optional crossing. Unmarked saves need their original installation.
   Saves do not migrate.
3. **Where your saves and settings live:** By default, the exported build stores preferences and
   numbered saves under `%LOCALAPPDATA%/Sf2Remake/saves/local-candidate/` (`sf2-preferences/` and
   `sf2-opening/`). Copying the install folder does **not** copy your saves.
4. **Optional — reuse a matching manual profile:** To reuse an existing player profile
   folder (`<operator-root>/local/player-data/saves/<profile>`), set `SF2_SAVE_ROOT` to its parent
   `saves` folder and `SF2_SAVE_NAMESPACE` to `<profile>` in the launching shell before running
   `Sf2Remake.exe` (or run `remake/tools/select_save_profile.ps1` from a checkout). Never store
   saves inside the install folder or inside a Git checkout.
5. **Read the controls:** Open [Player Guide](player-guide.md) (or in-game **Settings → Controls
   → Help**) for default keys, controller labels, remapping, and Save/Load rules.

### Which chapters can I play?

**Your Windows build** uses the `content/` beside the executable. Check `sourceCommit` and
`sourceDirty` in [`candidate.json`](windows-local-candidate.md#identify-your-build) and confirm
any content overrides with the builder. A change to the repository never updates this folder.
Use a fresh private export to change versions. Redistribution is prohibited.

**The repository** [selects four roles](content/metadata/selection.json). The
[current publication](application/campaign-ending-publication.md) includes Battle27,
the Witch farewell and the Battle00 bonus terminal.

**What was played?** Separate [Battle27 runs](application/battle27-tristan-approach.md#bounded-reproduction-and-actual-results)
in Godot reached Movement and returned to Map74 after a controlled victory. Some later segments
were tested only in managed sessions. A [short Godot visit](application/battle00-terminal-design.md#connected-verification)
reached Battle00, used EGRESS and returned to title. The [chapter trace](capability-status.md#campaign-feature-trace)
and [remaining risks](application/remaining-campaign-risk-baseline.md#risks-in-blocking-order)
leave natural wins across the campaign, one continuous late-game save and the full ending in
Godot unverified.

---

### Dwarven Village

1. **Pick up the Dry Stone in the mine (Map30).** After Creed's mansion, go to Southwest
   Parmecia (Map68). From (57,25) step north into the Dwarven Mine. When you get the Cannon,
   face the tile at (8,10) and choose **Adventure → Search**. The mine has no passage to the village.
2. **Open the crossing on Grans.** Bring the Stone and a piece of Mithril from Pacalon Castle
   or elsewhere. Even reserves can carry them. For stored items use **Adventure → Depot → Retrieve**.
   After the Red Baron fight, find the river in Grans countryside (Map77). **Stand at (43,42)
   facing left.** Open **Item**, pick the carrier, choose **Use item** and confirm the Dry Stone.
   When you can move again, walk left three steps. The road stays open and you keep the Stone.
3. **Find the smith (Map29).** From the south gate (15,20), head north, then northwest to the
   stairs at (8,10). On the other side go left past the villager, down and right onto the next stairs,
   then go left and north to the stairs at (3,3). Wait if a villager blocks your path. In the workshop,
   stand at (38,5) and face right to talk.
4. **Place up to four outstanding orders.** Choose the carrier, one intact piece of Mithril
   and a customer in an eligible promoted class such as HERO. The carrier and customer can differ.
   Confirm **5,000 G** per order. The smith picks a weapon for that class at payment.
   Reloading a save made afterward keeps that result.
5. **Leave and return.** From (38,5) go left twice, up, left through the stairs, then up three
   times to Grans. Step left to reenter and talk to the smith again. Waiting, changing floors,
   talking again or loading a save won't finish the work. **Collect first.** Paying for another order delays *every*
   unclaimed weapon until your next return.
6. **Pick a recipient for each weapon.** Anyone with room can take it. The smith offers weapons
   in slot order, skipping gaps. Back leaves that weapon for later. If a pack is full, pick
   someone else or exit and make room. A compatible recipient can equip now. Others can carry it. If a curse prevents
   you from removing your old weapon, the new one stays in the pack.

[Mine pickup](application/dwarven-mine-cannon.md#acceptance-and-resources) ·
[Route and saves](evidence/dwarven-village-publication.md#debug-and-save-locations) ·
[Smith rules](application/dwarven-village-smithing.md#smith-service)

---

## Path B · Develop or Run Public Authored Scenarios

Missing private inputs will **not** block this path.

### 1. Required pinned tool versions

- **Python environment:** `uv` (manages the locked project environment; do not install packages
  into system Python).
- **.NET SDK:** `10.0.405` (pinned in [`remake/global.json`](../global.json)).
- **.NET runtime:** The SDK includes the .NET 10 runtime for the game, tests and tools.
- **Godot Editor:** `4.7.2-stable` Mono (`4.7.2.stable.mono.official.ed1daf0bf`, pinned in
  [`remake/toolchain.json`](../toolchain.json)).

### 2. Configure the shell and sync dependencies

Run from the repository root in PowerShell. Never commit machine paths or modify user/machine
registry `PATH`.

For public-only work set absolute tool paths in a fresh PowerShell 7 process.

```powershell
$env:DOTNET_BIN = '<absolute-path-to-dotnet.exe>'
$env:DOTNET_CLI_HOME = '<absolute-path-to-shared-dotnet-cli-home>'
$env:GODOT_BIN = '<absolute-path-to-Godot_v4.7.2-stable_mono_win64.exe>'
& ./src/sf2tool/worktree.ps1 -Public
```

On a configured machine use `& ./src/sf2tool/worktree.ps1` to load the checkout configuration.

### 3. Verify engine tests and build the adapter

Follow the [controlled build steps](development-and-verification.md#locked-net-workflow) in a separate PowerShell 7 process before the first SDK command. Build Debug for play. Import once on first use or a resource change. Close that shell before manual play.
For public scenarios pass `-Public` with the tool paths above. Engine tests and Release checks are optional for a Debug launch.

### 4. Launch a public authored scenario

With the Debug adapter built, run an interactive visual window directly with Godot (no private
media or save profile required):

```powershell
& $env:GODOT_BIN --path remake/game -- --authored-package (Resolve-Path -LiteralPath 'remake/content/authored/harbor-arrival.json').Path
```

Other public authored packages under `remake/content/authored/` include `garden-watch.json`,
`early-ranged.json`, `stone-court.json`, and `battle-equipment.json`.

**Optional — launch with the local Debug port enabled:**

```powershell
python remake/tools/debug_dev.py --port 42332 --run-dir '<fresh-dir-outside-git>' `
  --scenario remake/content/authored/harbor-arrival.json --foreground
```

> **Human visual/audio note:** `debug_dev.py` defaults to a hidden Windows desktop and Godot's
> silent `Dummy` audio driver so automated checks do not steal focus. Add `--foreground` whenever
> you want to see and interact with the window, and add `--audio` when you want audible sound.
> `--scenario` does not auto-load private shared media unless `--selection` or `--shared-root` is
> explicitly passed.

---

## Path C · Work with the Full Private Campaign

### 1. Restore checkout configuration (read-only private media)

Register the [local template](../../docs/operations/local-private-inputs.md#fresh-worktree-setup). For manual play start a fresh shell and run `& ./src/sf2tool/worktree.ps1`.

The tracked four-role runtime selection in
[`remake/docs/content/metadata/selection.json`](content/metadata/selection.json) (`gameplay`,
`opening`, `entry`, `display-catalog`) resolves all private campaign packages relative to
`$env:SF2_SHARED_INPUT_ROOT`. See [recovery limits](content/asset-pipeline-workflow.md#from-the-selected-roles-back-to-custody)
before rebuilding missing packages.

### 2. Build the Debug adapter (and first-use Godot import)

Follow the [controlled build steps](development-and-verification.md#locked-net-workflow) in a separate PowerShell 7 process before the first SDK command. Build Debug for play. Import once on first use or a resource change. Close that shell before manual play.

### 3. Launch for ordinary human play (separate from Debug)

Development launches have **no default save folder**—select an existing manual save profile
outside Git first, populate the four-role media environment, and launch Godot normally:

```powershell
& ./remake/tools/select_save_profile.ps1 -ProfileDirectory '<operator-root>/local/player-data/saves/<profile>'

# Resolve the tracked 4-role media selection into this shell
$media = uv run --locked python -m sf2tool.remake_media_selection | ConvertFrom-Json -AsHashtable
foreach ($k in $media.Keys) { [Environment]::SetEnvironmentVariable($k, $media[$k], 'Process') }

& $env:GODOT_BIN --path remake/game
# Alternatively append -- --mod continuous-voyage@4 to the command above.
```

Ordinary play leaves the Debug port disabled (`SF2_DEBUG_PORT` unset) and **Debug Auto Victory**
Off.

### 4. Launch an explicit Debug target (isolated from real saves)

For the continuous voyage add `--mod continuous-voyage@4` directly to `--entry`, `--save` or
`--campaign-field` launches. The [registered publication](application/campaign-ending-publication.md#resolved-content)
supplies the trusted configuration for both routes.

Never point `debug_dev.py` at a real player profile. Use a fresh, non-existing `--run-dir`
outside Git and add `--foreground` (and `--audio` if listening) for human review:

```powershell
# Inspect Storm Opening Act 2 visually
python remake/tools/debug_dev.py --port 42332 --run-dir '<runs>/storm-act2' --opening-act 2 --foreground --audio

# Inspect a read-only save copy without touching the original file
python remake/tools/debug_dev.py --port 42332 --run-dir '<runs>/save-check' --save '<seed-copy>' --save-output --foreground

# Inspect a named controlled campaign scene (baseline stats, zero gold)
python remake/tools/debug_dev.py --port 42332 --run-dir '<runs>/slade-check' --campaign-field remake/tools/showcase_starts/slade-join.json --foreground

# Full Opening → Title → Witch E2E check
python remake/tools/debug_dev.py --port 42332 --run-dir '<runs>/entry-check' --entry --foreground --audio
```

See [Local Game Debug Port](verification/debug-port.md) for all wire v2 commands, `--journey` /
`--continue-journey` / `--fixture-slot`, and `--movie --audio` recording rules.

### 5. Build a local Windows candidate package

Use the exact repeatable packager documented in
[Private Local Windows Candidate](windows-local-candidate.md#build-and-run):

```powershell
uv run --locked python -m sf2tool.remake_windows_package `
  --templates "$env:SF2_SHARED_INPUT_ROOT/toolchains/godot-4.7.2/Godot_v4.7.2-stable_mono_export_templates.tpz" `
  --output "$PWD/local/windows-candidate-<label>"
```

Choose a fresh `<label>` every run (both output folder/ZIP and build logs must not already exist)
and ensure ~4.74 GB+ free disk space for staging, ZIP, and validation headroom.

---

## Troubleshooting

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| `DOTNET_BIN` / `GODOT_BIN` missing or wrong version | Shell selected the wrong installation | Check the absolute paths against `remake/global.json` and `remake/toolchain.json` using the [controlled build steps](development-and-verification.md#locked-net-workflow). |
| New Game shows `new-game-content-required` | Private media variables not set in this shell | Resolve `sf2tool.remake_media_selection` with `SF2_SHARED_INPUT_ROOT` set (Path C), or run a public authored package with `--authored-package` (Path B). |
| Save/New Game refuses save location | Save root missing, inside a Git checkout, inside the install folder, or crossing a symlink/junction | Set `SF2_SAVE_ROOT` and `SF2_SAVE_NAMESPACE` to a real directory outside Git and outside the install folder (use `select_save_profile.ps1` for manual play). |
| `debug_dev.py` launches with no visible window or no sound | Intended default on Windows (hidden desktop + silent `Dummy` audio driver) | Add `--foreground` to view/control the window and `--audio` for audible sound. On non-Windows OS, `--foreground` is mandatory. |
| `debug_dev.py` exits immediately with argument error | Conflicting flags or existing `--run-dir` | `--run-dir` must not exist yet and must sit outside Git; pick exactly one target (`--save`, `--scenario`, `--field`, `--battle`, `--campaign-field`, `--entry`, `--opening-act`); `--save-output` needs `--save`; `--journey`/`--continue-journey` need `--entry`; `--fixture-slot` needs `--entry --journey` and a `slotN.json` file; `--movie` needs `--audio`. |
| `remake_windows_package` fails on existing folder/logs or disk space | Reused candidate name or insufficient free disk space | Pick a fresh `--output` name and confirm ~4.74 GB+ free space; inspect retained logs under `local/windows-package/<name>-logs/`. |
| ObjectDB leak warning or intermittent native exit crash on Quit | Known Godot/native shutdown boundary ([`#1716`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716), closed when the user chose to stop further investigation—not a confirmed fix) | Always finish saving before quitting; an exit warning after a completed Save does not mean the save failed, and you can verify by continuing in a fresh process. |

---

## Further Reading

- [Player Guide](player-guide.md) ([中文操作手册](player-guide.zh-CN.md)) — Controls, menus, services, settings, and Save/Load limits
- [Private Local Windows Candidate](windows-local-candidate.md) — Packaging, relocation, profile isolation, and historical acceptance records
- [Modern Engine, Content Collaboration, and Debug Support](../../docs/design/synthesis/themes/engine-content-and-debug.md) — Content-vs-code boundary, determinism, and Debug concepts
- [Development and Verification](development-and-verification.md#locked-net-workflow) — Locked `.NET` workflow and repository verification planner
- [Capability Status](capability-status.md#campaign-feature-trace) — Exact current playable campaign frontier
