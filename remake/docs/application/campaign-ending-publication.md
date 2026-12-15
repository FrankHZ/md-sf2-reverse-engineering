# Campaign publication and rollback

The [four-role selection](../content/metadata/selection.json) pairs the Peter-staged gameplay
with the current Chinese display catalog. Subsequent launches that use this selection keep
Peter parked until his scripted fifth entrance in the Map20 castle finale. The gameplay
inherits ordinary late field Search and the campaign through the Witch farewell and Battle00
terminal. Running clients, pinned launchers and installed Windows deliveries refresh separately.
[Publication #2852](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2852) ·
[Castle staging and source evidence](ending-castle-finale.md#peter-staging-candidate) ·
[Late field Search](campaign-field-search.md#late-field-search) ·
[Selected opening](camera-composition-review.md#selected-opening-publication)

**High rigor.** Immutable gameplay, save compatibility and rollback share one acceptance
decision. The gameplay and display-catalog union must match the independently accepted #2849
candidate. Both the selected and rollback pairs must close the Debug and Windows bindings and
pass production readback with the producing path absent and the retained world and catalog
unreadable. This publication owns the private gameplay revision, selection and documentation.

## Resolved content

Resolve the roles from the configured `SF2_SHARED_INPUT_ROOT`. The registered `media` junction
leads to the canonical media root. The new gameplay revision and its subdirectories are real
directories.

| Role | Shared-relative directory | Debug reader inputs | Windows input files |
| --- | --- | ---: | ---: |
| gameplay | `media/gameplay/campaign-ending-peter-staged-v1` | 8 | 257 |
| display-catalog | `media/display-catalog/campaign-zh-cn-ending-late-search-v1` | 1 | 1 |
| opening | `media/opening/hd-staged-v1` | 1 | 13 |
| entry | `media/entry/witch-v1` | 2 | 14 |

**Confirmed.** Before publication, removing `endcutscene:4–5` in memory reproduced the full
rollback world. The other 258 relative members of the candidate matched the old gameplay
and catalog union byte for byte. The new gameplay was staged in task scratch and moved into
the fresh canonical directory. The published union then matched all 259 candidate members
by direct streaming byte comparison, totaling 660,524,548 B. The 105,535,071 B world has
its own file identity and grows by 173 B. The 257 inherited gameplay files use verified
immutable links to the rollback gameplay. The catalog is reused at its existing location.
The rollback gameplay, catalog, opening and entry retained their file and directory
identities, lengths and modification times through the verification.

Both pairs resolved 12 Debug bindings and 285 Windows inputs within their corresponding
role directories. The selected Windows inputs total 698,460,153 B. The gameplay also contains
`fairy-woods-zh-CN.json` outside that mapping. The live
[media table](../content/metadata/current-media.tsv) projection matched the tracked bytes.
Private live and offline public metadata checks passed.

The volume uses 4,096 B clusters. Before materialization, the task accounted for 309,407,744 B
by rounding each distinct identity up to a cluster and reserving 105,537,536 B for the new world.
At handoff the estimate was 426,201,088 B including the new world and scratch, plus a 16 MiB
filesystem metadata allowance. The allowance and estimate fit the 650 MiB cap.
The original acceptance used a linked test view. Current readback opens both roles in place.

## Battle31 records across the pair

The two retained records come from controlled Battle31 sessions.
[Record provenance](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/047ec9160208eb7e42ae43cd69b374bf1d614a75/remake/docs/application/campaign-ending-publication.md#battle31-records-across-the-pair)

**Confirmed.** On each canonical pair, the current `OpeningNewGameReader` admitted 77 maps
and 45 encounters. The separate `DisplayCatalogReader` admitted 3,693 messages and 276 names
with zero diagnostics. The retained compatibility reader, built against the current production
assemblies, restored disposable copies via `SaveRecordRestore`. All four recaptures matched the
stored bytes using the original envelope fields. Both disposable primaries on each pair
matched their retained input bytes after restore.

| Retained record | Next ordinary input on both pairs |
| --- | --- |
| Slot 1, v2 battle, 49,754 B | Battle31 Movement, 15 living enemies, ally 7 at (20,3). Confirm → Stay → Confirm hands control to ally 1. |
| Slot 3, v6 field, 23,234 B | Pacalon Map2 at (21,4), F531 held and F431 clear. South reaches (21,5) and returns ordinary input. |

Both records retained joined and active allies 0, 1, 2 and 7, their carried state, the depot item,
deal and once flag, all 19 flags and the Map15 refuge.

**Confirmed, canonical castle behavior.** The three `Staged` cases in
[EndingFinaleTests](../../tests/Sf2.Remake.Engine.Tests/Ending/EndingFinaleTests.cs) each passed with
zero skips from a view formed solely from the new canonical gameplay and existing catalog.
They cover F67 set, F67 clear and the HP0 entrance guard. The original producer's `candidate`
and `produced` directories were absent. Windows denied actual read attempts on both exclusively
held retained JSONs with sharing violations. The handles stayed open through the two production
reader runs and all three test processes. All five processes exited 0 with clean 2 GiB Job teardown.

## Reproducing the readback

Use a fresh PowerShell 7 process at the configured checkout root with this recipe and its
matching tests. The audit below requires the Peter-staged selection. Neither the production
reader nor the staged cases need a same-volume checkout. Both use the same audited Debug
bindings. Do not assemble a combined tree or copy media. For publication steps that actually
reuse immutable files see the [link preflight](../content/asset-pipeline-workflow.md#hard-link-preflight).

Set `task` to a fresh absolute directory immediately inside the checkout's ignored `local/`,
so the retained reader can link the checkout's `LocalSaveStore.cs`. Set `compat` to the retained
#2766 compatibility bundle and `priorProducer` to the original #2849 task directory, even after
that directory is cleared. Always check the absence of its `candidate` and `produced` subdirectories.
Set `run` to a fresh absolute attempt under the assigned external operator run namespace.
Use the [locked SDK](../development-and-verification.md#locked-net-workflow), shared CLI home
and checkout caches. Monitor combined new allocation against the 650 MiB cap.

For first acceptance, set `candidate` to the retained #2849 candidate directory and
`candidateReleased` to `$false`. After the custodian records release, set `candidateReleased`
to `$true` and use the former path or `$null` if the directory is no longer registered.
A present candidate must still pass full direct comparison and both lock probes. A missing
directory without recorded release or a missing member in a present directory stops the run.
A released candidate is reported explicitly. After release, audit the full reverse delta and
unchanged files between the two canonical pairs, then run the readers and cases from canonical
inputs. Reproduction uses the published inputs and the retained compatibility records.

For the previous Search publication's seven managed Search cases and their matching inputs, use
the [archived Search recipe](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cbe920af7824ffe195d938f3207ea1c2bf41a1b6/remake/docs/application/campaign-ending-publication.md#reproducing-the-readback).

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
$base = 'cbe920af7824ffe195d938f3207ea1c2bf41a1b6'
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
assert selected == dict(base, gameplay="media/gameplay/campaign-ending-peter-staged-v1")
root = shared_root()
old = {role: (root / path).resolve(strict=True) for role, path in base.items()}
game = old["gameplay"]
catalog = old["display-catalog"]
new = root / selected["gameplay"]
world = Path("world.json")

def members(directory):
    entries = list(directory.rglob("*"))
    assert not directory.lstat().st_file_attributes & stat.FILE_ATTRIBUTE_REPARSE_POINT
    assert not any(p.lstat().st_file_attributes & stat.FILE_ATTRIBUTE_REPARSE_POINT for p in entries)
    return {p.relative_to(directory): p for p in entries if p.is_file()}

def union(gameplay):
    files = members(gameplay)
    texts = members(catalog)
    assert files.keys().isdisjoint(texts)
    return files | texts

def snapshot():
    result = {}
    for role, directory in old.items():
        members(directory)
        for p in (directory, *directory.rglob("*")):
            s = p.stat()
            result[f"{role}/{p.relative_to(directory).as_posix()}"] = [
                s.st_dev, s.st_ino, s.st_size, s.st_mtime_ns,
            ]
    return result

def compare(before, after, excluding=()):
    assert before.keys() == after.keys(), "relative member set differs"
    filecmp.clear_cache()
    for relative in before.keys() - set(excluding):
        assert filecmp.cmp(before[relative], after[relative], shallow=False), relative

def reverse_delta(previous, staged):
    previous_world = json.loads(previous.read_bytes())
    staged_world = json.loads(staged.read_bytes())
    (scene,) = [p for p in staged_world["world"]["programs"] if p["id"] == "endcutscene"]
    program = scene["instructions"]
    assert program[4:6] == [
        {"op": "branch-flag", "flag": 67, "whenSet": False,
         "target": {"program": "endcutscene", "instruction": 6}},
        {"op": "motion", "entity": "entity-7", "wait": False, "actions": [{"op": "idle"}]},
    ]
    del program[4:6]
    assert staged_world == previous_world, "reversed full world differs"
    print("Exact two-instruction delta reverses to full rollback world")

def bindings(label, roles):
    directories = {role: (root / path).resolve(strict=True) for role, path in roles.items()}
    debug = debug_environment(roles, root)
    windows = inputs(**package_arguments(roles, root))
    for values, expected in ((debug, (8, 1, 2, 1)), (windows, (257, 13, 14, 1))):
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
rollback = union(game)
assert len(rollback) == 259
candidate = args.candidate
retained = candidate is not None and candidate.is_dir()
if candidate is not None:
    assert candidate.is_absolute()
    assert retained or not candidate.exists(), "candidate path is not a directory"
assert retained or args.candidate_released, "candidate missing without recorded release"
if retained:
    accepted = members(candidate)
    assert len(accepted) == 259 and sum(p.stat().st_size for p in accepted.values()) == 660524548
    assert accepted[world].stat().st_size == 105535071
    assert accepted[world].stat().st_size - rollback[world].stat().st_size == 173
    compare(rollback, accepted, excluding=(world,))
    reverse_delta(rollback[world], accepted[world])
    print("Retained candidate: 259 members, 258 inherited byte comparisons")
else:
    print("Candidate released by custodian; direct candidate comparison not repeated")

bindings("rollback", base)
published = union(new)
compare(rollback, published, excluding=(world,))
if retained:
    compare(accepted, published)
    assert all(not accepted[relative].samefile(p) for relative, p in published.items())
else:
    reverse_delta(rollback[world], published[world])
assert not published[world].samefile(rollback[world])
changed = [relative for relative, p in published.items() if not p.samefile(rollback[relative])]
assert changed == [world]
assert published[world].stat().st_size == 105535071
total = sum(p.stat().st_size for p in published.values())
assert len(published) == 259 and total == 660524548
print(f"Canonical union: {len(published)} files / {total} bytes; world is the sole new file identity")

bindings("selected", selected)
assert snapshot() == protected
stamp.write_text(json.dumps(protected), encoding="utf-8")
print("Protected directory and file identities, lengths and mtimes verified")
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
    & $python "$task/job.py" --version
    & $python "$task/job.py" --list-runtimes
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

For a **selected-pair compatibility check only**, use the same setup, Job and reader copy.
Write `& $python -m sf2tool.remake_media_selection > "$task/selected-bindings.json"` at
the checkout root. Check its paths against [resolved content](#resolved-content). In the
build loop substitute `src/Sf2.Remake.Content/Sf2.Remake.Content.csproj` for the tests
project. From `remake/` run just the reader assignment and records loop below for
`@('selected')`. Compare the log with [both next inputs](#battle31-records-across-the-pair).
This is the #2883 scope. SDK 10.0.405 and runtime 10.0.16 admitted the selected world
and catalog with the counts above. Both disposable v2/v6 recaptures and primaries matched
byte for byte and both next inputs passed. Rollback results and candidate isolation remain
the publication evidence above. This check alone cannot authorize publication or retirement.

For full acceptance, hold the candidate locks throughout canonical consumption.
Copy only the two controlled primaries into a disposable directory per pair. The staged cases take the gameplay directory
and the absolute catalog file from `selected-bindings.json`. A closed
[candidate](ending-castle-finale.md#peter-staging-candidate) instead supplies its own sibling
catalog. Combining the two modes fails. Neither mode reads an ambient `SF2_DISPLAY_CATALOG`.

~~~powershell
if (![IO.Path]::IsPathFullyQualified($priorProducer)) { throw 'Original producer root must be absolute' }
foreach ($name in @('candidate', 'produced')) {
    if (Test-Path -LiteralPath (Join-Path $priorProducer $name)) {
        throw 'Original producer input is available'
    }
}
"Original candidate and produced paths absent"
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
                "Candidate #2849 $file read denied with Windows sharing violation"
            }
        }
    } elseif ($candidateReleased) {
        'Candidate #2849 released by custodian; exclusive probes unavailable'
    } else {
        throw 'Candidate #2849 missing without a recorded release'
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
    $env:SF2_PRIVATE_ENDING_FINALE_STAGED_WORLD = Split-Path -LiteralPath $selected.SF2_PRIVATE_EXPLORATION_CONTENT
    $env:SF2_PRIVATE_ENDING_FINALE_STAGED_CATALOG = $selected.SF2_DISPLAY_CATALOG
    $tests = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
    $cases = @(
        'StagedPeterPausesTheLiveFollowerUntilTheFifthEntrance'
        'StagedFinaleLeavesResidentPeterOnHisInitialActionsWithFollowerFlagClear'
        'FallenStagedPeterSkipsPlacementButStillReceivesHisEntranceStream'
    )
    foreach ($case in $cases) {
        & $python "$task/job.py" test $tests --no-restore --no-build -c Release --artifacts-path "$task/artifacts" --results-directory "$task/results" --logger "trx;LogFileName=$case.trx" --filter "FullyQualifiedName=Sf2.Remake.Engine.Tests.EndingFinaleTests.$case" -nodeReuse:false -p:UseSharedCompilation=false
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

The [castle evidence owner](../evidence/ending-castle-camera-composition.md) retains both the
old overlap observation and the focused native visit on the corrected candidate. The new
publication establishes canonical managed readback. Original Peter staging timing and arbitrary
historical or native save compatibility remain **Unknown**. The
[castle audio discrepancy #2850](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2850)
has its own evidence boundary. The previous Search and field evidence retain their
[existing limits](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cbe920af7824ffe195d938f3207ea1c2bf41a1b6/remake/docs/application/campaign-ending-publication.md#evidence-limits).

## Rollback

Restore `selection.json` and `current-media.tsv` together from accepted
`cbe920af7824ffe195d938f3207ea1c2bf41a1b6`. This selects
`campaign-ending-late-search-v1` with the current catalog, opening and entry roles. Repeat
Debug and Windows resolution, both metadata checks and retained-record restore against the
rollback pair. Launchers and installations using pinned content have their own refresh
procedure. Keep both canonical gameplay revisions and the shared role inputs for launch and
rollback. Main-gate releases the #2849 candidate after independent canonical acceptance
and clears task scratch after review. The #2766 compatibility bundle stays with its custodian.
