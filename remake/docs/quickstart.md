# SF2 Remake — Quickstart Guide

> - **Language / 语言：** English | [简体中文](quickstart.zh-CN.md)
> - **Controls & gameplay handbook:** [Player Guide](player-guide.md) ([中文操作手册](player-guide.zh-CN.md))
> - **Content vs. code & Debug concepts:** [Modern Engine, Content Collaboration, and Debug Support](../../docs/design/synthesis/themes/engine-content-and-debug.md)

Pick the path that matches what you have and what you want to do. You do **not** need private
campaign assets to build the engine or play the public authored scenarios.

| Your goal | What you need | Jump to |
| --- | --- | --- |
| **Play an exported local Windows build** | An unpacked local candidate folder (`Sf2Remake.exe` + adjacent files) | [Path A · Packaged Player](#path-a--play-an-exported-windows-build) |
| **Develop or test public authored scenarios** | Git checkout + `uv` + .NET SDK `10.0.204` + Godot `4.7.2` Mono (no private inputs) | [Path B · Public Authored Developer](#path-b--develop-or-run-public-authored-scenarios) |
| **Play/develop the full private campaign or build a Windows candidate** | Track B tools + local ignored `local/private-inputs.ps1` + configured shared media root | [Path C · Private Campaign Collaborator](#path-c--work-with-the-full-private-campaign) |

---

## Path A · Play an Exported Windows Build

No Git, Python, .NET SDK, or Godot editor is required.

1. **Unpack into a real local folder** (outside any Git checkout) and keep these four items
   together:
   - `Sf2Remake.exe`
   - `Sf2Remake.pck`
   - `data_Sf2.Remake.Godot_windows_x86_64/`
   - `content/`
2. **Launch `Sf2Remake.exe`** (double-click or run from PowerShell).
3. **Where your saves and settings live:** By default, the exported build stores preferences and
   numbered saves under `%LOCALAPPDATA%/Sf2Remake/saves/local-candidate/` (`sf2-preferences/` and
   `sf2-opening/`). Copying the install folder does **not** copy your saves.
4. **Optional — share one manual profile across builds:** To reuse an existing player profile
   folder (`<operator-root>/local/player-data/saves/<profile>`), set `SF2_SAVE_ROOT` to its parent
   `saves` folder and `SF2_SAVE_NAMESPACE` to `<profile>` in the launching shell before running
   `Sf2Remake.exe` (or run `remake/tools/select_save_profile.ps1` from a checkout). Never store
   saves inside the install folder or inside a Git checkout.
5. **Read the controls:** Open [Player Guide](player-guide.md) (or in-game **Settings → Controls
   → Help**) for default keys, controller labels, remapping, and Save/Load rules.

> **Current playable boundary:** The private Windows candidate has **no hard pre-voyage demo
> wall**; the connected main story currently reaches **Battle26, first drought-state Pacalon town
> and castle, and Map71 departure** (`Battle27` and later chapters are not yet playable; see
> [Capability Status](capability-status.md#campaign-feature-trace)). Private local candidates
> grant no public redistribution rights.

---

## Path B · Develop or Run Public Authored Scenarios

Missing private inputs will **not** block this path.

### 1. Required pinned tool versions

- **Python environment:** `uv` (manages the locked project environment; do not install packages
  into system Python).
- **.NET SDK:** `10.0.204` (pinned in [`remake/global.json`](../global.json)).
- **Godot Editor:** `4.7.2-stable` Mono (`4.7.2.stable.mono.official.ed1daf0bf`, pinned in
  [`remake/toolchain.json`](../toolchain.json)).

### 2. Configure the shell and sync dependencies

Run from the repository root in PowerShell. Never commit machine paths or modify user/machine
registry `PATH`.

**Option 1 — Public-only checkout (no `local/private-inputs.ps1`):** set your absolute tool paths
directly in the current shell:

```powershell
$env:DOTNET_BIN = '<absolute-path-to-dotnet.exe>'
$env:DOTNET_CLI_HOME = '<absolute-path-to-shared-dotnet-cli-home>'
$env:GODOT_BIN = '<absolute-path-to-Godot_v4.7.2-stable_mono_win64.exe>'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'

uv sync --locked
```

**Option 2 — Existing configured checkout:** if your host already provides the ignored
`local/private-inputs.ps1`, dot-source it instead:

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
uv sync --locked
```

### 3. Verify engine tests and build the adapter

First, you can run the locked engine unit tests and **Release** adapter compilation check with
**zero private inputs**:

```powershell
uv run sf2 verify engine
uv run sf2 verify adapter
```

Because `uv run sf2 verify adapter` builds **Release** (and neither `$env:GODOT_BIN` nor
`debug_dev.py` compiles C# on launch), build the **Debug** host from `remake/` before launching
Godot. On a fresh checkout (when `remake/game/.godot/` has not been imported yet, or after tracked
project resources change), also run the one-time headless Godot resource import
([host setup owner](verification/host.md)):

```powershell
Push-Location remake
try {
    & $env:DOTNET_BIN restore game/Sf2.Remake.Godot.csproj --locked-mode
    & $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore
} finally { Pop-Location }

# First use on a fresh checkout (or after tracked resource/PO changes):
& $env:GODOT_BIN --headless --path remake/game --editor --import --quit
```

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

Follow [Local Private Inputs](../../docs/operations/local-private-inputs.md#fresh-worktree-setup)
to copy the machine's registered template into the ignored `./local/private-inputs.ps1` (do not
hand-edit canonical private media under `private-media/` or `SF2_SHARED_INPUT_ROOT`):

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
uv sync --locked
```

The tracked four-role runtime selection in
[`remake/docs/content/metadata/selection.json`](content/metadata/selection.json) (`gameplay`,
`opening`, `entry`, `display-catalog`) resolves all private campaign packages relative to
`$env:SF2_SHARED_INPUT_ROOT`.

### 2. Build the Debug adapter (and first-use Godot import)

```powershell
Push-Location remake
try {
    & $env:DOTNET_BIN restore game/Sf2.Remake.Godot.csproj --locked-mode
    & $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore
} finally { Pop-Location }

# First use on a fresh checkout (or after tracked resource/PO changes):
& $env:GODOT_BIN --headless --path remake/game --editor --import --quit
```

*(For Release compilation checks without launching Godot, use `uv run sf2 verify adapter`.)*

### 3. Launch for ordinary human play (separate from Debug)

Development launches have **no default save folder**—select an existing manual save profile
outside Git first, populate the four-role media environment, and launch Godot normally:

```powershell
& ./remake/tools/select_save_profile.ps1 -ProfileDirectory '<operator-root>/local/player-data/saves/<profile>'

# Resolve the tracked 4-role media selection into this shell
$media = uv run --locked python -m sf2tool.remake_media_selection | ConvertFrom-Json -AsHashtable
foreach ($k in $media.Keys) { [Environment]::SetEnvironmentVariable($k, $media[$k], 'Process') }

& $env:GODOT_BIN --path remake/game
```

Ordinary play leaves the Debug port disabled (`SF2_DEBUG_PORT` unset) and **Debug Auto Victory**
Off.

### 4. Launch an explicit Debug target (isolated from real saves)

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
uv run python -m sf2tool.remake_windows_package `
  --templates "$env:SF2_SHARED_INPUT_ROOT/toolchains/godot-4.7.2/Godot_v4.7.2-stable_mono_export_templates.tpz" `
  --output "$PWD/local/windows-candidate-<label>"
```

Choose a fresh `<label>` every run (both output folder/ZIP and build logs must not already exist)
and ensure ~4.74 GB+ free disk space for staging, ZIP, and validation headroom.

---

## Troubleshooting

| Symptom | Likely cause | Fix |
| --- | --- | --- |
| `DOTNET_BIN` / `GODOT_BIN` missing or wrong version | Ignored host config not loaded in the current shell | Run `. ./local/private-inputs.ps1` (or set absolute paths matching `remake/global.json` `10.0.204` and `remake/toolchain.json` `4.7.2`) and set `$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'`. |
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
