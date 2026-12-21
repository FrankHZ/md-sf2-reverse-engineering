# Campaign publication and rollback

The [selected campaign](../content/metadata/selection.json) includes the
[epilogue castle routes](ending-granseal-return.md#walking-to-the-castle),
[Dwarven Village and smith](dwarven-village-smithing.md), the [Magic Tunnel](magic-tunnel-access.md),
[Peter's fifth entrance](ending-castle-finale.md#peter-staging-candidate),
[late Search](campaign-field-search.md#late-field-search), Witch farewell and Battle00.
Running clients, pinned launchers and installed Windows deliveries refresh separately.

**High rigor.** The two epilogue exits change the save identity for both crossings.
Keep the original crossing as default and preserve the previous build for rollback.
Main-gate accepts the [complete release](../evidence/epilogue-publication.md)
after independent review of the registered inputs, isolated readback, launch choices,
relocated export and rollback. Reuse the [managed compatibility evidence](../evidence/dwarven-village-voyage.md)
and [native transactions](../evidence/dwarven-village-smith.md#native-service-and-cold-continue).
A full journey, save migration and replacement of existing installations are outside this decision.

## Resolved content

Resolve all four directories below `SF2_SHARED_INPUT_ROOT/media` together.
Keep the registered junction and immutable directories below it.

| Role | Relative directory | Debug paths | Windows files |
| --- | --- | ---: | ---: |
| gameplay | `gameplay/campaign-ending-hd-v1` | 8 | 336 |
| display-catalog | `display-catalog/campaign-zh-cn-ending-village-v1` | 1 | 1 |
| opening | `opening/hd-staged-v1` | 1 | 13 |
| entry | `entry/witch-v1` | 2 | 14 |

The original crossing is the default. Only `--mod continuous-voyage@4` enables the script at
`mods/continuous-voyage-4/continuous-voyage-4.json`. Both choices require the independent
`reviews/campaign-ending-hd-v1/pins.json`. The physical gameplay role adds HD bindings
and retains the logical save identity `campaign-ending-epilogue-caravan-icons-v1` with
the same Mod bytes and the same world rules. The [Windows builder](../windows-local-candidate.md#reviewed-campaign-build)
embeds the independent pins and stages the Mod beside the four roles. The Debug reader
checks all twelve paths. Restore the complete matching set after a mismatch.

For the Original/HD predecessor use the [matching role set at `ffd4a06e`](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/ffd4a06eedbfd0f5341e2d8b83f1ae16f81ea8ac/remake/docs/content/metadata/selection.json)
and `reviews/campaign-ending-epilogue-caravan-icons-v1/pins.json`. This retained role introduced
the USA ROM Caravan and Depot icons. Both releases accept their own reviewed world pin and
the same official `@4` script. The [image intake](../content/hd-rollout.md#full-campaign-image-intake-and-hd-binding-3125-and-3126)
describes the content compatibility checks and remaining presentation limits.

### Marked epilogue build

Keep [the prior epilogue selection](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/4392e02584445502ab78719e36c27164b70a55af/remake/docs/content/metadata/selection.json)
with `gameplay/campaign-ending-epilogue-original-v1`, the same catalog, opening and entry,
`reviews/campaign-ending-epilogue-original-v1/pins.json` and
`mods/continuous-voyage-3/continuous-voyage-3.json` for rollback.

### Marked village build

Keep [the village selection](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/1cfdc458a7e529f008b41fad074fea24b9e55b16/remake/docs/content/metadata/selection.json)
with `gameplay/campaign-ending-village-original-v1`, the same catalog, opening and entry,
`reviews/campaign-ending-village-original-v1/pins.json` and
`mods/continuous-voyage-2/continuous-voyage-2.json`. This is the input to the
[epilogue producer](ending-granseal-return.md#reproduce-the-unselected-castle-route).

### Marked tunnel build

Keep the [previous selection](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/37be10d84c8438038b01035553841c2229f74a0e/remake/docs/content/metadata/selection.json)
with `gameplay/campaign-ending-tunnel-original-v1`, `display-catalog/campaign-zh-cn-ending-tunnel-v1`,
unchanged opening and entry, `reviews/campaign-ending-tunnel-original-v1/pins.json` and
`mods/continuous-voyage-1/continuous-voyage-1.json`. Its [offline pair](../content/modding-design.md#prepare-the-private-pair-offline)
comes from the unmarked tunnel release. Keep both versions for recovery and as separate producer inputs.
The following tunnel evidence applies to its named historical pairs.

### Tunnel predecessor

Resolve the roles from the configured `SF2_SHARED_INPUT_ROOT`. The registered `media` junction
leads to the canonical media root. Both new roles and their subdirectories are real directories.

| Role | Shared-relative directory | Debug reader inputs | Windows input files |
| --- | --- | ---: | ---: |
| gameplay | `media/gameplay/campaign-ending-tunnel-v1` | 8 | 258 |
| display-catalog | `media/display-catalog/campaign-zh-cn-ending-tunnel-v1` | 1 | 1 |
| opening | `media/opening/hd-staged-v1` | 1 | 13 |
| entry | `media/entry/witch-v1` | 2 | 14 |

**Confirmed.** Direct comparison against the retained #2929 pipe candidate found only two
changes in #2937. The world grew by 5,785 B and the catalog by 823 B. Against the rollback
pair the changed files are `world.json` (105,617,314 B) and `world.zh-CN.json` (362,446 B).
The only addition is the prepared command 78 WAV (33,668 B). All three have independent
identities. The other 257 files reuse byte-equal immutable rollback gameplay files.

After [same-volume staging](../content/asset-pipeline-workflow.md#hard-link-preflight) and
rename into fresh role directories, all 260 files matched #2937 directly (660,641,282 B).
None shares an identity with that candidate. The new files require 106,020,864 B rounded
to 4,096 B clusters. With scratch and a 16 MiB allowance the staging estimate was
161,718,272 B within 650 MiB. The prior roles and retained inputs kept their identities,
lengths and modification times.

Both pairs resolved 12 Debug bindings. Windows resolves 286 inputs (698,576,887 B)
against 285 (698,460,153 B) on rollback. Gameplay also retains `fairy-woods-zh-CN.json`
outside the Windows mapping. The [public projection](../content/metadata/current-media.tsv)
adds only Map64 terrain and command 78. Live regeneration matched the committed table
byte for byte. Private and offline public metadata checks passed.

## Battle31 records across the pair

The two retained records come from controlled Battle31 sessions.
[Record provenance](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/047ec9160208eb7e42ae43cd69b374bf1d614a75/remake/docs/application/campaign-ending-publication.md#battle31-records-across-the-pair)

**Confirmed.** On the selected pair, `OpeningNewGameReader` admitted 78 maps and 45
encounters. `DisplayCatalogReader` admitted 3,700 messages and 278 names. On rollback
the counts were 77, 45, 3,693 and 276 respectively. Neither catalog had diagnostics.
The retained compatibility reader, built against the current production
assemblies, restored disposable copies via `SaveRecordRestore`. All four recaptures matched the
stored bytes using the original envelope fields. Both disposable primaries on each pair
matched their retained input bytes after restore.

| Retained record | Next ordinary input on both pairs |
| --- | --- |
| Slot 1, v2 battle, 49,754 B | Battle31 Movement, 15 living enemies, ally 7 at (20,3). Confirm → Stay → Confirm hands control to ally 1. |
| Slot 3, v6 field, 23,234 B | Pacalon Map2 at (21,4), F531 held and F431 clear. South reaches (21,5) and returns ordinary input. |

Both records retained joined and active allies 0, 1, 2 and 7, their carried state, the depot item,
deal and once flag, all 19 flags and the Map15 refuge.

**Confirmed on canonical inputs.** Seven isolated cases passed without skips. They cover
the northern entrance and CURRENT round trip, the southern approach and both bridge
switches, both pipe directions, Talk and menu Use, the ending-only bonus battle and
the rollback board's rejection of a detached tunnel visit. The original producer outputs
were absent. Both attempts to read the retained candidate JSON failed with Windows sharing violations.
The locks covered both reader runs and all cases in serial 2 GiB Jobs.

## Reproducing the readback

Run the following historical tunnel checks at `39a246d2d6f70c2b3797c92a3f5693fbcce6d146`.

Use PowerShell 7 at the configured checkout root with the matching selection and tests.
Set `task` to a fresh absolute child of checkout `local/` so the reader's relative link
reaches `LocalSaveStore.cs`. Set `run` to a new external operator attempt and `compat` to
the retained #2766 compatibility bundle. Use [controlled setup](../development-and-verification.md#locked-net-workflow).
Read both canonical pairs in place. No combined view or same-volume checkout is needed.

Set `priorProducer` to the absolute original #2937 task directory, even after cleanup.
Set `candidate` to its relocated candidate and `candidateReleased` to `$false`. Only after
recorded release may the latter be `$true` with the former path or `$null`. A present
candidate must still pass full comparison and both lock probes. After release the audit
checks the canonical identities, changed sizes and inherited bytes. Direct candidate
equality and lock evidence then rest on original acceptance. For historical staged castle
or Search checks use the [predecessor recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/06cbee21c90059eb801e762ec64fa389f8bef69f/remake/docs/application/campaign-ending-publication.md#reproducing-the-readback) and its inputs.

~~~powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
& ./src/sf2tool/worktree.ps1 -RunDirectory $run
New-Item -ItemType Directory -Path $task | Out-Null
$env:PYTHONDONTWRITEBYTECODE = '1'
$env:DOTNET_CLI_USE_MSBUILD_SERVER = '0'
$env:MSBUILDDISABLENODEREUSE = '1'
$env:UseSharedCompilation = 'false'
& uv sync --locked
$python = Join-Path $env:UV_PROJECT_ENVIRONMENT 'Scripts/python.exe'
$base = '06cbee21c90059eb801e762ec64fa389f8bef69f'
$selection = 'remake/docs/content/metadata/selection.json'
& git show "${base}:$selection" > "$task/rollback-selection.json"
~~~

Save the audit as `publication.py` under `task`. It opens canonical and retained inputs
read-only and writes only binding reports and a protected identity snapshot to task scratch.

~~~python
import argparse
import filecmp
import json
import stat
from collections import Counter
from pathlib import Path

from sf2tool.remake_media_selection import debug_environment, package_arguments, read_selection, shared_root
from sf2tool.remake_windows_package import inputs

parser = argparse.ArgumentParser()
parser.add_argument("mode", choices=("audit", "recheck"))
parser.add_argument("task", type=Path)
parser.add_argument("--candidate", type=Path)
parser.add_argument("--candidate-released", action="store_true")
args = parser.parse_args()
task = args.task
base = read_selection(task / "rollback-selection.json")
selected = read_selection()
assert selected == {**base, "gameplay": "media/gameplay/campaign-ending-tunnel-v1",
                    "display-catalog": "media/display-catalog/campaign-zh-cn-ending-tunnel-v1"}
root = shared_root()
old = {role: (root / path).resolve(strict=True) for role, path in base.items()}
game = old["gameplay"]
catalog = old["display-catalog"]
new = root / selected["gameplay"]
texts = root / selected["display-catalog"]
world = Path("world.json")

def members(directory):
    entries = list(directory.rglob("*"))
    assert not directory.lstat().st_file_attributes & stat.FILE_ATTRIBUTE_REPARSE_POINT
    assert not any(p.lstat().st_file_attributes & stat.FILE_ATTRIBUTE_REPARSE_POINT for p in entries)
    return {p.relative_to(directory): p for p in entries if p.is_file()}

def union(gameplay, catalog):
    files = members(gameplay)
    texts = members(catalog)
    assert texts.keys() == {Path("world.zh-CN.json")} and files.keys().isdisjoint(texts)
    return files | texts

def identities(files):
    return {(p.stat().st_dev, p.stat().st_ino) for p in files.values()}

def snapshot():
    result = {}
    for role, directory in dict(old, new=new, texts=texts).items():
        members(directory)
        for p in (directory, *directory.rglob("*")):
            s = p.stat()
            result[f"{role}/{p.relative_to(directory).as_posix()}"] = [
                s.st_dev, s.st_ino, s.st_size, s.st_mtime_ns,
            ]
    return result

def bindings(label, roles):
    directories = {role: (root / path).resolve(strict=True) for role, path in roles.items()}
    debug = debug_environment(roles, root)
    windows = inputs(**package_arguments(roles, root))
    for values, expected in ((debug, (8, 1, 2, 1)), (windows, (257 if roles == base else 258, 13, 14, 1))):
        counts = Counter()
        for raw in values.values():
            p = Path(raw).resolve(strict=True)
            (role,) = [role for role, directory in directories.items() if p.is_relative_to(directory)]
            assert p.is_file() and p.stat().st_size
            counts[role] += 1
        assert counts == dict(zip(("gameplay", "opening", "entry", "display-catalog"), expected))
    (task / f"{label}-bindings.json").write_text(json.dumps(debug), encoding="utf-8")
    print(label, "Debug", len(debug), "Windows", len(windows),
          "Windows bytes", sum(p.stat().st_size for p in windows.values()))

stamp = task / "protected-files.json"
if args.mode == "recheck":
    assert snapshot() == json.loads(stamp.read_bytes()), "protected identity/size/time changed"
    print("Protected directory and file identities, lengths and mtimes verified")
    raise SystemExit

protected = snapshot()
rollback = union(game, catalog)
published = union(new, texts)
wav = Path("audio-4e-cb/command-4e-timer-cb.wav")
localized = Path("world.zh-CN.json")
delta = {world, localized, wav}
assert len(rollback) == 259 and published.keys() == rollback.keys() | {wav}
assert len(published) == 260 and sum(p.stat().st_size for p in published.values()) == 660641282
assert [published[k].stat().st_size for k in (world, localized, wav)] == [105617314, 362446, 33668]
assert [rollback[k].stat().st_size for k in (world, localized)] == [105535071, 361623]
for k in published.keys() - delta:
    assert published[k].samefile(rollback[k]) and filecmp.cmp(published[k], rollback[k], shallow=False)

assert len(identities(published)) == 260
assert identities({k: published[k] for k in delta}).isdisjoint(identities(rollback))
print("Canonical pair matches 257 rollback identities and has three independent members")
candidate = args.candidate
if candidate is not None and candidate.exists():
    assert candidate.is_absolute() and candidate.is_dir()
    accepted = members(candidate)
    assert accepted.keys() == published.keys() and identities(accepted).isdisjoint(identities(published))
    for k, p in published.items():
        assert filecmp.cmp(accepted[k], p, shallow=False), k
    print("260 candidate members byte-equal, no shared identities")
else:
    assert args.candidate_released
    print("Candidate released by custodian. Direct comparison unavailable.")

bindings("rollback", base)
bindings("selected", selected)
assert snapshot() == protected
stamp.write_text(json.dumps(protected), encoding="utf-8")
~~~

~~~powershell
$candidateArgs = @()
if ($candidate) { $candidateArgs += @('--candidate', $candidate) }
if ($candidateReleased) { $candidateArgs += '--candidate-released' }
& $python "$task/publication.py" audit $task @candidateArgs
& $python -m sf2tool.remake_media_metadata --table "$task/regenerated-media.tsv" --write
& $python -c 'import filecmp,sys; assert filecmp.cmp(*sys.argv[1:], shallow=False)' "$task/regenerated-media.tsv" 'remake/docs/content/metadata/current-media.tsv'
& $python -m sf2tool.remake_media_metadata
& $python -m sf2tool.remake_media_metadata --public-check
~~~

Save this bounded Job launcher as `job.py` under `task`. A nonzero exit, timeout or
cleanup failure fails the command.

~~~python
import os
import subprocess
import sys
from pathlib import Path
from sf2tool.bounded_process import _WindowsJobObject

sdk = Path(os.environ["DOTNET_BIN"])
home = Path(os.environ["DOTNET_CLI_HOME"])
assert sdk.is_absolute() and sdk.is_file() and home.is_absolute() and home.is_dir()
assert os.environ["DOTNET_ADD_GLOBAL_TOOLS_TO_PATH"].lower() == "false"
process = subprocess.Popen([sdk, *sys.argv[1:]], creationflags=0x00000004)
handle = int(process._handle)
try:
    job = _WindowsJobObject.from_created_process(handle, process.pid, memory_limit_bytes=2 * 1024**3)
except BaseException:
    process.kill()
    process.wait(timeout=10)
    raise
try:
    try:
        job.resume(process)
        code = process.wait(timeout=480)
    finally:
        cleanup = job.cleanup_created_process(handle, 10, 10)
        process.wait(timeout=10)
finally:
    job.close()
print(f"Job exit: {code}, cleanup: {cleanup}")
sys.exit(code or (cleanup != "clean"))
~~~

### Retained compatibility reader

**Confirmed at `fcb58f27` (#2883).** The original #2766 reader copy restored in locked
mode but failed to build with CS1705. Its .NET 8 references cannot consume the current
.NET 10 Domain, Application and Content assemblies. Keep the retained reader, binary,
bindings and records unchanged. For current builds retarget only the copy and its empty
dependency group. Stop on a different project or lock shape. Keep the original assembly
name, linked save store, source and warnings-as-errors setting. For historical .NET 8
readback use the unmodified bundle with the [matching product revision and recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/711ff05bc8810030f1232c6d38cbf679a1bd57c6/remake/docs/application/campaign-ending-publication.md#reproducing-the-readback)
and its pinned SDK. Framework fallback and media rollback are separate decisions.

Compile serially. Check the SDK against `remake/global.json` and the installed runtime
before restore. Use fresh artifact directories even when repeating a failed build.

~~~powershell
Copy-Item -LiteralPath "$compat/reader" -Destination "$task/reader" -Recurse
foreach ($name in 'Reader.csproj', 'packages.lock.json') {
    $path = Join-Path "$task/reader" $name
    $text = [IO.File]::ReadAllText($path)
    $old = if ($name -eq 'Reader.csproj') { '<TargetFramework>net8.0</TargetFramework>' } else { '"net8.0": {}' }
    if ($text.Split($old, [StringSplitOptions]::None).Count -ne 2) { throw "Check retained $name" }
    [IO.File]::WriteAllText($path, $text.Replace($old, $old.Replace('net8.0','net10.0')))
}
Push-Location remake
try {
    $sdk = & $python "$task/job.py" --version
    $runtimes = & $python "$task/job.py" --list-runtimes
    if ($sdk[0] -ne (Get-Content -Raw global.json | ConvertFrom-Json).sdk.version -or
        !($runtimes -match '^Microsoft\.NETCore\.App 10\.0\.')) { throw 'Check SDK and runtime' }
    $tests = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
    foreach ($project in @($tests, "$task/reader/Reader.csproj")) {
        $out = if ($project -eq $tests) { "$task/artifacts" } else { "$task/reader-build" }
        & $python "$task/job.py" restore $project --locked-mode --artifacts-path $out -p:NuGetAudit=false --disable-parallel -m:1 -nodeReuse:false -p:UseSharedCompilation=false
        & $python "$task/job.py" build $project --no-restore -c Release --artifacts-path $out --disable-build-servers -m:1 -nodeReuse:false -p:UseSharedCompilation=false
    }
} finally {
    Pop-Location
}
~~~

Keep the locks throughout canonical consumption. Use disposable records for each pair.
The four test variables each accept a gameplay directory with an explicit absolute
`_CATALOG` file. For a closed candidate leave its corresponding `_CATALOG` unset.
Only the predecessor board uses `SF2_DISPLAY_CATALOG` in these cases. The
[historical selected-only check](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/06cbee21c90059eb801e762ec64fa389f8bef69f/remake/docs/application/campaign-ending-publication.md#retained-compatibility-reader) covers #2883.

~~~powershell
if (![IO.Path]::IsPathFullyQualified($priorProducer)) { throw 'Original producer root must be absolute' }
foreach ($name in @('candidate', 'produced', 'producer.json')) {
    if (Test-Path -LiteralPath (Join-Path $priorProducer $name)) {
        throw 'Original producer input is available'
    }
}
"Original outputs absent"
$held = @()
if ($candidate -and ![IO.Path]::IsPathFullyQualified($candidate)) {
    throw 'Candidate path must be absolute'
}
Push-Location remake
try {
    if ($candidate -and (Test-Path -LiteralPath $candidate)) {
        foreach ($file in @('world.json', 'world.zh-CN.json')) {
            $path = Join-Path $candidate $file
            $held += [IO.File]::Open($path, 'Open', 'Read', 'None')
            try {
                $probe = [IO.File]::OpenRead($path)
                $probe.Dispose()
                throw 'Exclusive read isolation failed'
            } catch [IO.IOException] {
                if (($_.Exception.GetBaseException().HResult -band 0xffff) -ne 32) { throw }
                "Candidate #2937 $file read denied with Windows sharing violation"
            }
        }
    } elseif ($candidateReleased) {
        'Candidate #2937 released by custodian; exclusive probes unavailable'
    } else {
        throw 'Candidate #2937 missing without a recorded release'
    }

    $reader = "$task/reader-build/bin/Reader/release/Sf2.Remake.Engine.Tests.dll"
    foreach ($pair in @('rollback', 'selected')) {
        $records = "$run/records-$pair"
        New-Item -ItemType Directory -Path $records | Out-Null
        foreach ($slot in 'slot1.json', 'slot3.json') {
            Copy-Item -LiteralPath "$compat/records/$slot" -Destination $records
        }
        & $python "$task/job.py" $reader restore "$task/$pair-bindings.json" $records |
            Tee-Object -FilePath "$run/$pair-reader.log"
        foreach ($slot in 'slot1.json', 'slot3.json') {
            & $python -c 'import filecmp,sys; assert filecmp.cmp(*sys.argv[1:], shallow=False)' "$compat/records/$slot" "$records/$slot"
        }
    }

    $env:SF2_REQUIRE_PRIVATE_TESTS = '1'
    $selected = Get-Content -Raw -LiteralPath "$task/selected-bindings.json" | ConvertFrom-Json
    $rollback = Get-Content -Raw -LiteralPath "$task/rollback-bindings.json" | ConvertFrom-Json
    $env:SF2_PRIVATE_MAGIC_TUNNEL_BOARD = Split-Path -LiteralPath $rollback.SF2_PRIVATE_EXPLORATION_CONTENT
    $env:SF2_DISPLAY_CATALOG = $rollback.SF2_DISPLAY_CATALOG
    foreach ($suffix in '', '_BRIDGE', '_SCENE', '_INTERACTION') {
        $key = "SF2_PRIVATE_MAGIC_TUNNEL$suffix"
        [Environment]::SetEnvironmentVariable($key, (Split-Path -LiteralPath $selected.SF2_PRIVATE_EXPLORATION_CONTENT))
        [Environment]::SetEnvironmentVariable("${key}_CATALOG", $selected.SF2_DISPLAY_CATALOG)
    }
    $tests = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
    $cases = @(
        'MagicTunnelAccessTests.NorthernVisitKeepsItsWorkingStateAcrossBothCurrentWarpsAndRestoresBeforeExit'
        'MagicTunnelBridgeTests.WalkingAcrossTheBridgeTriggersTheOtherEndAndClosingBlocksTheReturn'
        'MagicTunnelSceneTests.BothDirectionsReturnToWalkingWithDifferentResidentPoses'
        'MagicTunnelInteractionTests.TalkRemovesOneArmFromADeadReserveAndRebuildsOnReturnThroughThePipe'
        'MagicTunnelInteractionTests.OrdinaryUseFromTheNorthernApproachCanPayWithTheSelectedReserveSlot'
        'MagicTunnelAccessTests.EndingAloneInstallsTheUneditedBonusCropWithEitherSetup'
        'MagicTunnelAccessTests.OldBoardStillRejectsStartsTransfersVisitsAndPopulationReferences'
    )
    foreach ($case in $cases) {
        & $python "$task/job.py" test $tests --no-restore --no-build -c Release --artifacts-path "$task/artifacts" --results-directory "$task/results" --logger "trx;LogFileName=$case.trx" --filter "FullyQualifiedName=Sf2.Remake.Engine.Tests.$case" -nodeReuse:false -p:UseSharedCompilation=false
        [xml]$trx = Get-Content -Raw -LiteralPath "$task/results/$case.trx"
        $counts = $trx.TestRun.ResultSummary.Counters
        if ($counts.total -ne '1' -or $counts.passed -ne '1' -or $counts.notExecuted -ne '0') {
            throw "Expected 1 passed and 0 skipped for $case"
        }
    }
} finally {
    foreach ($handle in $held) { $handle.Dispose() }
    Pop-Location
}
& $python "$task/publication.py" recheck $task
~~~

Check the printed reader totals, wire equality and next inputs against the table above.
On the committed checkout, run `uv run --locked sf2 verify plan --base origin/main --head HEAD` and
check the selected public gates.

## Evidence limits

The [native interaction visits](../evidence/magic-tunnel-interaction.md) used the
accepted candidate. This publication exercised managed readers and sessions. Continuous
travel from Moun, native Continue and arbitrary historical save compatibility remain
**Unknown**. The [castle, music and Search limits](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/06cbee21c90059eb801e762ec64fa389f8bef69f/remake/docs/application/campaign-ending-publication.md#evidence-limits) still apply.

## Rollback

For a prior epilogue save, use its installation or rebuild at
`4392e02584445502ab78719e36c27164b70a55af` with its selection, inventory and
[complete registered set](#marked-epilogue-build) in fresh output. Use a disposable
copy of its profile first, with no option or `--mod continuous-voyage@3` as saved.
The Caravan-icon epilogue build rejects prior `@3` / `campaign-ending-epilogue-original-v1`
saves even on the default route. Preserve each build and profile for switching back.

For a village save, use its installation or rebuild at
`1cfdc458a7e529f008b41fad074fea24b9e55b16` with its selection, inventory and
[complete registered set](#marked-village-build) in fresh output. Use a disposable
copy of its profile first, with no option or `--mod continuous-voyage@2` as saved.
The epilogue build rejects village saves even on the default route. Preserve each
build and profile for switching back. [Compatibility checks](../evidence/epilogue-publication.md#saves-and-rollback)

For a marked tunnel save, restart the matching installation or rebuild from
`37be10d84c8438038b01035553841c2229f74a0e` with its selection, inventory and
[registered inputs](#marked-tunnel-build) in fresh output. Use the original profile and
the saved choice (omit the option or pass `--mod continuous-voyage@1`). Verify a disposable
copy first. The village build rejects this marked selection, including with an empty list.
Keep its village profiles separate for switching back.

For unmarked records keep the working installation and profile together. To rebuild that
predecessor use accepted `39a246d2d6f70c2b3797c92a3f5693fbcce6d146` with its selection and inventory,
the four roles below the [tunnel heading](#tunnel-predecessor) and the [Windows build command](../windows-local-candidate.md#build-and-run)
in a fresh output. For a local compatibility check with the current tools, export that selection
to ignored scratch and pass it to `debug_dev.py` or the packager with `--selection`. Omit `--mod`.
Use separate profiles. Neither clearing the Mod nor enabling it can convert old saves.
Keep the composed records and matching install available for switching back.

### Earlier tunnel rollback

Restore `selection.json` and `current-media.tsv` together from accepted
`06cbee21c90059eb801e762ec64fa389f8bef69f`. Pair `campaign-ending-peter-staged-v1` with
`campaign-zh-cn-ending-late-search-v1` and keep opening and entry unchanged. Repeat binding
resolution, metadata checks and controlled record restore before restarting the affected
reader. Leave pinned installations and running clients alone.

The old world stops at the entrances. Map63 is a battle board there. Restoring the
new field visit fails with `board-only-map`. Keep new records with the new pair and use
a known compatible pre-switch record for rollback. Never copy a tunnel visit into the
old profile or overwrite a player's slots. On the new pair Map64 remains scene-only,
and ordinary tunnel visits cannot start Battle00.

Keep both canonical pairs for launch and recovery. Main-gate controls release of the
#2937 and #2929 candidates after independent acceptance and review of remaining consumers.
The #2766 compatibility bundle stays with its custodian.
