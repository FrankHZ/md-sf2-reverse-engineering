# Campaign publication and rollback

The [four-role selection](../content/metadata/selection.json) pairs the late field Search gameplay
with its Chinese display catalog. It includes the Prism Flowers and outside road Search and
extends ordinary Search to nine more setups, including the Nazca cabin chest on both visits.
Running clients, pinned launchers and installed Windows deliveries refresh separately.
[Current opening and its rollback](camera-composition-review.md#selected-opening-publication)
[Publication issue #2828](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2828) ·
[Late field Search](campaign-field-search.md#late-field-search) ·
[Previous Search publication](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c086ec1c8dae7bb00f46d5a74948951853f72fc2/remake/docs/application/campaign-ending-publication.md)

**High rigor.** Immutable gameplay and text selection, save compatibility and rollback share one
acceptance decision. Both roles must match the accepted candidate, close the Debug and Windows
bindings and pass production readback. This publication owns private role storage, selection and
its documentation. Runtime, producers and installed deliveries are outside its scope.

## Resolved content

Resolve the roles from the configured `SF2_SHARED_INPUT_ROOT`. The registered `media` junction
leads to the canonical media root. Each successor role and its subdirectories are real directories.

| Role | Shared-relative directory | Debug reader inputs | Windows input files |
| --- | --- | ---: | ---: |
| gameplay | `media/gameplay/campaign-ending-late-search-v1` | 8 | 257 |
| display-catalog | `media/display-catalog/campaign-zh-cn-ending-late-search-v1` | 1 | 1 |
| opening | `media/opening/hd-staged-v1` | 1 | 13 |
| entry | `media/entry/witch-v1` | 2 | 14 |

The campaign observations below refer to the late Search publication and its predecessor. Both
used the source-order `hd-v1` opening. [Accepted late Search selection](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/3bf5273cd991949601831cc5917bdb1681321b17/remake/docs/content/metadata/selection.json)

**Confirmed.** The published gameplay and display-catalog roles match all 259 relative members
and 660,524,375 B of the accepted #2820 candidate by direct byte comparison. Relative to the previous Search pair,
the only structural differences are nine Search objects, 20 source provenance records and
the authority's Chinese `name.item/51` row. Map59 F543 still has an input program and no Search
object. The other 257 files match the previous canonical gameplay bytes and share its
immutable file identities. The standalone `world.json` (105,534,898 B) and `world.zh-CN.json`
(361,623 B) have identities distinct from both the predecessor and the candidate. They
account for 105,896,521 B of new file data and add 3,822 logical bytes relative to the
predecessor. The previous Search, opening and entry files retained their identities, lengths
and modification times.

Both pairs resolve all 12 Debug bindings and 285 Windows inputs within their role directories.
The selected Windows inputs total 698,459,980 B. The gameplay role retains
`fairy-woods-zh-CN.json` outside the Windows input mapping. The regenerated
[media table](../content/metadata/current-media.tsv) matches the tracked bytes. Private live
projection and offline public checks pass.

## Battle31 records across the pair

The two records originated in controlled Battle31 sessions. The historical native record
directory was unavailable at acquisition.
[Record provenance](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/047ec9160208eb7e42ae43cd69b374bf1d614a75/remake/docs/application/campaign-ending-publication.md#battle31-records-across-the-pair)

**Confirmed.** The current `OpeningNewGameReader` admitted 77 maps and 45 encounters on each of
the predecessor and successor pairs. `DisplayCatalogReader` admitted 3,693 texts on both, with
275 names on the predecessor and 276 on the successor. Both catalogs had zero diagnostics.
The retained consumer built against the current production assemblies restored disposable
copies of each primary via `SaveRecordRestore`. All four recaptures matched the stored bytes
using the original envelope fields. Both primaries remained byte-identical to the retained records.

| Retained record | Next ordinary input on both pairs |
| --- | --- |
| Slot 1, v2 battle, 49,754 B | Battle31 Movement, 15 living enemies, ally 7 at (20,3). Confirm → Stay → Confirm hands control to ally 1. |
| Slot 3, v6 field, 23,234 B | Pacalon Map2 at (21,4), F531 held and F431 clear. South reaches (21,5) and restores ordinary input. |

Both records retained joined and active allies 0, 1, 2 and 7, their carried state, the depot item,
deal and once flag, all 19 flags and the Map15 refuge.

**Confirmed, canonical Search behavior.** All seven
[LateFieldSearchTests](../../tests/Sf2.Remake.Engine.Tests/LateFieldSearchTests.cs) passed with
zero skips. They include both Map37 chest visits, repeat and full-pack behavior, current field
restore, ordinary Search after the Galam repeat and the Map59 F543 exclusion. The original
producer path was absent. Windows denied attempted reads of the retained candidate and old Yeel
derived world and catalog files with sharing violations. The exclusive handles stayed open
through both canonical reader runs and the tests. Both readers and the filtered test command
exited 0 with clean 2 GiB Job teardown.

## Reproducing the readback

Use PowerShell 7 from the root of a configured, isolated checkout at the publication revision.
Choose a fresh absolute `task` immediately inside the checkout's ignored `local/`, so the retained
reader's relative link to tracked `LocalSaveStore.cs` resolves. Set `compat` to the retained
#2766 bundle. Set `priorProducer` to the original #2820 producer path. The readers and tests
use the two canonical pairs, the #2766 bundle and the current checkout. Use the
checkout's configured absolute SDK and shared CLI home. The SDK, readers and filtered tests
run serially in 2 GiB Windows Jobs. The combined canonical and scratch allocation is capped
at 1 GiB. Keep all bindings, build caches and logs private.
[Locked SDK](../development-and-verification.md#locked-net-workflow)

For first acceptance, set `lateCandidate` and `yeelCandidate` to the absolute paths of the
retained #2820 and #2809 derived candidate directories. Start with `$releasedCandidates = @()`.
Every present derived pair must pass both exclusive-read probes. After the custodian records a
release, include that issue number as a string in `releasedCandidates`, for example
`@('2820')`. Use the former directory path if available, or set its variable to `$null` when
the directory is no longer registered. The recipe reports a released input separately from
a successful probe. An unexplained missing directory or a missing JSON in a present directory
stops the run. A released candidate does not need to be rebuilt.

~~~powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
. ./local/private-inputs.ps1
foreach ($directory in @($task, "$task/temp")) {
    New-Item -ItemType Directory -Path $directory | Out-Null
}
$env:TEMP = $env:TMP = "$task/temp"
$env:UV_PROJECT_ENVIRONMENT = "$task/venv"
$env:UV_CACHE_DIR = "$task/uv-cache"
$env:NUGET_PACKAGES = "$task/nuget/packages"
$env:NUGET_HTTP_CACHE_PATH = "$task/nuget/http"
$env:NUGET_PLUGINS_CACHE_PATH = "$task/nuget/plugins"
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:MSBUILDDISABLENODEREUSE = '1'
uv sync --locked
$python = "$task/venv/Scripts/python.exe"
$base = 'c086ec1c8dae7bb00f46d5a74948951853f72fc2'
$publication = '3bf5273cd991949601831cc5917bdb1681321b17'
$selection = 'remake/docs/content/metadata/selection.json'
$table = 'remake/docs/content/metadata/current-media.tsv'
git show "${base}:$selection" > "$task/search-selection.json"
git show "${publication}:$selection" > "$task/late-search-selection.json"
git show "${publication}:$table" > "$task/late-search-media.tsv"
$published = @('--selection', "$task/late-search-selection.json")
& $python -m sf2tool.remake_media_selection --selection "$task/search-selection.json" > "$task/search-bindings.json"
& $python -m sf2tool.remake_media_selection @published > "$task/late-search-bindings.json"
& $python -m sf2tool.remake_media_metadata @published --table "$task/regenerated-media.tsv" --write
& $python -m sf2tool.remake_media_metadata @published --table "$task/late-search-media.tsv"
& $python -m sf2tool.remake_media_metadata @published --table "$task/late-search-media.tsv" --public-check
$env:SF2_PRIVATE_LATE_FIELD_SEARCH = "$task/canonical-readback"
~~~

To verify publication identity while the accepted candidate is retained, compare its full
relative member set and streaming bytes to the union of the two selected roles. Check file
identities independently for the inherited members and the two new JSON files. The
[candidate recipe](campaign-field-search.md#reproducing-the-late-field-search-candidate) describes the
structural comparison to the previous Search pair.

Run the following with the locked Python from the checkout. It checks the selected Debug and
Windows closure and gives the behavior tests a single-directory view of the canonical files.
The compatibility reader uses the separate role paths in the bindings.

~~~python
import os
from pathlib import Path
from sf2tool.remake_media_selection import debug_environment, package_arguments, read_selection, shared_root
from sf2tool.remake_windows_package import inputs

view = Path(os.environ["SF2_PRIVATE_LATE_FIELD_SEARCH"])
roles, root = read_selection(view.parent / "late-search-selection.json"), shared_root()
directories = {role: (root / directory).resolve(strict=True) for role, directory in roles.items()}
game, catalog = (directories[role] for role in ("gameplay", "display-catalog"))
debug = debug_environment(roles, root)
windows = inputs(**package_arguments(roles, root))
assert len(debug) == 12 and len(windows) == 285
for path in (*debug.values(), *windows.values()):
    resolved = Path(path).resolve(strict=True)
    assert resolved.is_file() and resolved.stat().st_size
    assert sum(resolved.is_relative_to(directory) for directory in directories.values()) == 1
view.mkdir()
members = 0
for directory in (game, catalog):
    for source in directory.rglob("*"):
        if source.is_file():
            target = view / source.relative_to(directory)
            target.parent.mkdir(exist_ok=True, parents=True)
            os.link(source, target)
            assert target.samefile(source)
            members += 1
assert members == 259
~~~

Save this launcher as `job.py` in the fresh task directory. It starts the configured executable
suspended, assigns it to the repository's bounded Windows Job, then resumes it. A nonzero exit,
timeout or cleanup failure fails the command. The isolation check holds exclusive handles on
retained derived JSON files outside both canonical pairs.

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

~~~powershell
Copy-Item -LiteralPath "$compat/reader" -Destination "$task/reader" -Recurse
Copy-Item -LiteralPath "$compat/records" -Destination "$task/records" -Recurse
$candidates = [ordered]@{ '2820' = $lateCandidate; '2809' = $yeelCandidate }
Push-Location remake
$held = @()
try {
    $tests = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
    $build = "$task/artifacts"
    foreach ($project in @($tests, "$task/reader/Reader.csproj")) {
        $out = if ($project -eq $tests) { $build } else { "$task/reader-build" }
        & $python "$task/job.py" restore $project --locked-mode --artifacts-path $out -p:NuGetAudit=false --disable-parallel -m:1 -nodeReuse:false -p:UseSharedCompilation=false
        & $python "$task/job.py" build $project --no-restore -c Release --artifacts-path $out --disable-build-servers -m:1 -nodeReuse:false -p:UseSharedCompilation=false
    }
    if (Test-Path -LiteralPath $priorProducer) { throw 'Original producer path is available' }
    foreach ($candidate in $candidates.GetEnumerator()) {
        $directory = $candidate.Value
        if ($directory -and -not [IO.Path]::IsPathFullyQualified($directory)) {
            throw "Candidate #$($candidate.Key) requires an absolute directory path"
        }
        if (!$directory -or !(Test-Path -LiteralPath $directory)) {
            if ($candidate.Key -notin $releasedCandidates) {
                throw "Candidate #$($candidate.Key) is missing without a recorded release"
            }
            if ($directory) {
                "Candidate #$($candidate.Key) released and directory absent"
            } else {
                "Candidate #$($candidate.Key) released and directory no longer registered"
            }
            continue
        }
        foreach ($file in @('world.json', 'world.zh-CN.json')) {
            $path = Join-Path $directory $file
            $held += [IO.File]::Open($path, 'Open', 'Read', 'None')
            try {
                $probe = [IO.File]::OpenRead($path)
                $probe.Dispose()
                throw 'Exclusive read isolation failed'
            } catch [IO.IOException] {
                if (($_.Exception.HResult -band 0xffff) -ne 32) { throw }
                "Candidate #$($candidate.Key) $file sharing violation verified"
            }
        }
    }
    $reader = "$task/reader-build/bin/Reader/release/Sf2.Remake.Engine.Tests.dll"
    foreach ($pair in @('search', 'late-search')) {
        & $python "$task/job.py" $reader restore "$task/$pair-bindings.json" "$task/records"
    }
    $env:SF2_REQUIRE_PRIVATE_TESTS = '1'
    & $python "$task/job.py" test $tests --no-restore --no-build -c Release --artifacts-path $build --results-directory "$task/results" --filter 'FullyQualifiedName~LateFieldSearchTests' -nodeReuse:false -p:UseSharedCompilation=false
} finally {
    foreach ($handle in $held) { $handle.Dispose() }
    Pop-Location
}
~~~

Expect seven passed cases and zero skips. Check the reader output for both next inputs,
recapture equality and the reported catalog totals. Compare both disposable primaries byte for
byte with the retained records after both runs. On a clean committed checkout run
`uv run sf2 verify plan --base origin/main --head HEAD` and inspect its selected partitions.

## Evidence limits

The [field Search owner](campaign-field-search.md#late-field-search) records the existing
native menu observations for the ordinary Map47 and Map37 visits. This publication adds
canonical managed readback. Map53 chest acquisition, the opened block, repeat opening and
natural retail reach remain **Unknown**. The prior shrine, cockpit and Yeel observations
retain their [existing limits](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/2c4f3c383d6cdcb83a09b63f038448f4e3402f31/remake/docs/application/campaign-ending-publication.md#evidence-limits).
The Battle31 records cover the named restore and next input. Arbitrary inherited save histories
and natural continuous travel remain **Unknown**.

## Rollback

The historical rollback restores `selection.json` and `current-media.tsv` together from accepted
`c086ec1c8dae7bb00f46d5a74948951853f72fc2`. This reselects `campaign-ending-search-v1` and
`campaign-zh-cn-ending-search-v1` with their matching media table. Repeat Debug and Windows
input resolution, both metadata checks and retained-record restore against that pair. Use a save
from the predecessor's supported area. Keep the two canonical pairs for launch and rollback.
Main-gate releases the #2820 candidate after independent canonical acceptance and clears the
disposable readback and build outputs after review. The #2766 compatibility bundle stays with
its existing custodian.
