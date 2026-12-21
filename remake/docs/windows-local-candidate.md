# Private local Windows candidate

> **Looking to play or get started?** See [Quickstart Guide](quickstart.md)
> ([中文上手指南](quickstart.zh-CN.md)) and [Player Guide](player-guide.md)
> ([中文操作手册](player-guide.zh-CN.md)).

## Identify your build

1. Open `candidate.json` beside `Sf2Remake.exe`. Record `sourceCommit` and `sourceDirty`.
   The `files` list gives paths and sizes. It does not record role versions or overrides.
   The [reviewed build](#reviewed-campaign-build) lists `mods/continuous-voyage-4.json`.
   Editing the report cannot authorize a script.
2. For a clean default export, check `remake/docs/content/metadata/selection.json` at that
   commit. Confirm the actual inputs with the builder if the report is missing, the tree
   was dirty or overrides are possible. Until then the exact selection is **Unknown**.
3. Compare with the [published roles](application/campaign-ending-publication.md#resolved-content)
   and [chapter evidence](capability-status.md#campaign-feature-trace). The executable reads
   its adjacent `content/`. Changing Git revisions or staging new roles leaves existing
   installations unchanged. Unpack a fresh export separately to switch.

## Build and run

### 1. Build a repeatable local Windows Release candidate

Load the checkout's ignored machine configuration to locate `GODOT_BIN`, `DOTNET_BIN`,
`DOTNET_CLI_HOME`, and `SF2_SHARED_INPUT_ROOT`. The packager reads the
[tracked four-role selection](content/metadata/selection.json) (`gameplay`, `opening`, `entry`,
`display-catalog`) against `SF2_SHARED_INPUT_ROOT` and builds from a clean disposable copy of
tracked `remake/` sources so Godot export metadata never dirties your checkout.

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
uv sync --locked
uv run --locked python -m sf2tool.remake_windows_package `
  --templates "$env:SF2_SHARED_INPUT_ROOT/toolchains/godot-4.7.2/Godot_v4.7.2-stable_mono_export_templates.tpz" `
  --output "$PWD/local/windows-candidate-<label>"
```

- **Fresh output name every build:** Choose a new `<label>` each time (both the output directory /
  `.zip` and `local/windows-package/<name>-logs` must not already exist). For repeatable update
  builds, build from a clean committed source tree; `candidate.json` records the exact source
  commit, dirty status, template/editor versions, file inventory, and build time.
- **Selection:** The registered campaign is the default. For the unmarked build pass
  `--selection` with the [complete predecessor](application/campaign-ending-publication.md#rollback).
  For older marked builds use their own tools and roles with the prior epilogue @3, village @2 or tunnel @1 script.
  Role arguments must resolve to one of those complete sets under the configured root.
  Mixed roles, arbitrary copies and alternate trust roots fail before export.
- **Prerequisites & disk budget:** Requires the [pinned .NET SDK](development-and-verification.md#locked-net-workflow),
  matching Godot `4.7.2.stable.mono` editor and export
  templates and serial execution. Reserve the builder's reported disk budget for staging, ZIP
  and validation (5.62 GB for the reviewed example). No template download, system `PATH`
  change or shared input mutation occurs.
  Debug symbols (`*.pdb`) and probe classes are excluded from the output.

### Reviewed campaign build

The command above builds both launch choices. It requires the
[registered publication](application/campaign-ending-publication.md#resolved-content)
and the accepted predecessor Git object. The builder checks the resolved roles, verifies both
files against the independent pins, copies the Mod beside `content/` and verifies the staged bytes.
Only the disposable adapter build embeds the pins. Keep its source, logs and ZIP private.
The relocated executable needs no registration, Git checkout, candidate inputs or former gameplay
directory. This assumes trusted local binaries and immutable installed roles. There is no signing.

For offline epilogue comparison, use the [pre-HD builder and tracked roles](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/ffd4a06eedbfd0f5341e2d8b83f1ae16f81ea8ac/remake).
Pass the absolute epilogue review directory to `--reviewed-campaign` with those roles. The review supplies `reviewed-inputs.json` and
`mods/continuous-voyage-4.json`. Its identities must match the registered pins and the
accepted predecessor revision (`4392e02584445502ab78719e36c27164b70a55af`; compare the prior `@3`
[epilogue readback](evidence/epilogue-publication.md#independent-readback)). The selected
world and catalog stay together. For the earlier #2979 pair use the
[matching builder](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/37be10d84c8438038b01035553841c2229f74a0e/remake/docs/windows-local-candidate.md#reviewed-campaign-build).

### 2. Unpack and run `Sf2Remake.exe`

Unzip the candidate into a real local folder (outside Git checkouts) and keep these four adjacent
entries together:

- `Sf2Remake.exe`
- `Sf2Remake.pck` (production resources and bundled fonts)
- `data_Sf2.Remake.Godot_windows_x86_64/` (self-contained .NET 10 runtime and four production assemblies)
- `content/` (closed runtime gameplay, opening, entry, and catalog payload)

For the reviewed build also keep `mods/` beside the executable. Use a fresh isolated profile
as described below. From the unpacked folder, start one process at a time.

```powershell
& .\Sf2Remake.exe                                  # Original route
& .\Sf2Remake.exe -- --mod continuous-voyage@4     # Continuous route
```

Restart without `--mod` to clear the choice. The empty list ignores the Mod file and has its own
save identity. Keep each record with its matching build and selection. For a rejected launch,
check the startup code and log. Restore the reviewed files or remove the option and relaunch.
The reviewed host accepts one exact release. It supports ordinary entry, `--load-save` and
`--private-campaign-start`. Keep explicit starts, settings and save files outside the install.
Standalone authored, battle and exploration starts use Debug or the retained legacy build.
The legacy build rejects `--mod`.

See the [relocated epilogue checks](evidence/epilogue-publication.md#relocated-windows-build).
To resume earlier saves, return to the retained matching ordinary build and profile.
Clearing a Mod does not convert an unmarked record.

Packaged startup resolves content relative to `Sf2Remake.exe`, independent of working directory
and developer content variables.

- **Default player saves & settings:** Stored under
  `%LOCALAPPDATA%/Sf2Remake/saves/local-candidate/` (`sf2-preferences/` and `sf2-opening/`).
  Copying an install folder does **not** copy saves or settings.
- **Shared manual profile across builds:** Run
  [the profile selector](../../docs/operations/local-private-inputs.md#player-profiles-fixtures-and-runs)
  (`remake/tools/select_save_profile.ps1`) in the launching shell—or pass `SF2_SAVE_ROOT` and
  `SF2_SAVE_NAMESPACE` explicitly—so a fresh build continues the same compatible slot. Storage
  checks reject paths inside the install directory, inside any Git checkout, or across symlinks.
- **Isolate validation from real saves:** Never point automated or operator validation runs at a
  real player namespace. Always test against a disposable copy in a fresh namespace outside Git.
- **Optional Debug port on an export:** Disabled by default for ordinary players; enable only for
  explicit local diagnostics by setting `SF2_DEBUG_PORT` alongside isolated save variables (see
  [Local Game Debug Port](verification/debug-port.md#direct-endpoint-and-export-setup)).

## Scope and agreement

Standard rigor: packaging crosses content selection, Godot/.NET export and persistence, but does
not change gameplay. [#2329](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2329)
under [#1825](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1825) owns this bounded
Windows x86_64 candidate. Acceptance requires a repeatable Release export, closed runtime inputs,
relocated clean-environment execution, ordinary New Game and cold Continue, and one battle.

- **Campaign scope.** A default export takes its inputs from the build revision. The
  [current selection](application/campaign-ending-publication.md) includes Battle27, the
  Witch farewell and Battle00. [Recovery checks](content/asset-pipeline-workflow.md#from-the-selected-roles-back-to-custody)
  covered rebuilding the staged opening from retained HD input and reading selected campaign
  data. They establish neither a full rebuild from source nor a new Windows playthrough.
  [Continuous late play and restart](application/remaining-campaign-risk-baseline.md#risks-in-blocking-order)
  remain unverified.
- **Local-only distribution boundary:** Original content, private records, binaries, ZIPs, and
  logs remain local. A successful local export grants **no public distribution, CI publication,
  signing, or installer rights**.

## Historical acceptance and pilot observations

*The measurements and runs below are retained historical observations from specific commits and
media closures—not fixed size assertions or claims about the latest build.*

### Retained candidate acceptance (`90884924` & `#2329`)

- **Confirmed (historical `#2329` acceptance):** The relocated exported Release executable reached
  opening, title, Witch, and New Game Map3; produced Witch/town music receipts; applied
  English/Chinese and Original/HD settings; persisted Chinese/HD across restart; completed field
  Save/Quit/cold Continue; and admitted a controlled later battle with an ordinary attack
  advancing to the next actor. Loaded native modules resolved only inside the candidate or
  Windows.
- **Confirmed (historical `90884924` closure build):** On clean commit `90884924`, the maintained
  exporter verified 196 delivery members (408,278,969 input bytes; 109,702,656 extracted Windows
  x86_64 Release template bytes from the 1.20 GB archive) and built a 621,611,446-byte candidate
  and 381,710,119-byte ZIP in 79.03 seconds. Unpacked to a fresh directory with only Windows
  system paths and isolated profile/settings/save/TEMP selections, the executable read adjacent
  content, played opening/title/HD Witch music on the silent driver, restored a disposable dock
  slot to settled Map44 with `MUSIC_BOSS_ATTACK`, and exited with code 0 (with two leaked
  ObjectDB instances reported at shutdown).
  [Runtime comparison and rollback](content/asset-pipeline-workflow.md#2-runtime-migration-and-validation).
- **Historical corrected pilot measurements:** 43.05 seconds build, 61.44 seconds including ZIP,
  621,569,018 candidate bytes, and 381,695,265 ZIP bytes (initially 25.5 GB free against the
  ~4.74 GB budget).
- **Historical `#2330` dock portrait check:** The
  [exported dock portrait check](application/pre-voyage-campaign.md#exported-dock-portrait-report-2330)
  reproduced `#2330` from a preserved `#2053`-derived dock save whose three royal speaker
  references pointed to Bowie; the same executable displays distinct portraits after the next
  population loads. Natural dock portraits in that export remain **Unknown**.

### Validation method, retained pilot failures and remaining Unknowns

- **Clean-environment validation rule:** Launch the exported executable from a fresh path
  containing spaces with a different working directory, developer content/tool variables removed,
  and an OS-only `PATH`, while keeping producer staging unavailable without renaming shared
  immutable inputs. Use ordinary input and read-only state/projection (no screenshots). Stock
  templates ignore external `--script` path overrides; use the v2 debug port or Windows PSS/ClrMD
  inspection to verify loaded module paths alongside content admission and saves.
- **Retained pilot failures (preserved as evidence):** Earlier pilot runs observed a stranded
  console-wrapper child after export, RID-mutated NuGet lock rejection on the next locked restore,
  an ignored external GDScript timeout under stock templates, and an expected refusal when New
  Game targeted a save root inside a Git checkout. Their local logs and PSS snapshots are
  retained.
- **Remaining Unknowns:** Untouched second-machine execution, other OS/driver/device combinations,
  subjective visual/audio quality, and the broader native shutdown boundary tracked in closed
  [`#1716`](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716) (investigation
  stopped by user choice, not a confirmed fix). A clean environment on the development host is not
  a clean-machine claim.
