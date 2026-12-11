# Campaign publication and rollback

The [four-role selection](../content/metadata/selection.json) pairs the late field Search gameplay
with its Chinese display catalog. It carries forward the late Galam routes, post-Battle38 Yeel
return and shrine and cockpit localization corrections. It adds ordinary field Search at the Prism
Flowers and the outside road. Main-gate's independent acceptance and merge set the default for
subsequent ordinary launches. Running clients, pinned launchers and installed Windows deliveries
refresh separately.
[Publication issue #2822](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2822) ·
[Field Search](campaign-field-search.md#prism-flowers-and-the-outside-road) ·
[Yeel publication](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/2c4f3c383d6cdcb83a09b63f038448f4e3402f31/remake/docs/application/campaign-ending-publication.md)

**High rigor.** Immutable gameplay and text selection, save compatibility and rollback share one
acceptance decision. Both roles must match the accepted Search candidate, close the Debug and
Windows bindings and pass production readback. This publication owns private role storage,
selection and its documentation. Runtime, producers and installed deliveries are outside its scope.

## Resolved content

Resolve the roles from the configured `SF2_SHARED_INPUT_ROOT`. The registered `media` junction
leads to the canonical media root. Each successor role and its subdirectories are real directories.

| Role | Shared-relative directory | Debug reader inputs | Windows input files |
| --- | --- | ---: | ---: |
| gameplay | `media/gameplay/campaign-ending-search-v1` | 8 | 257 |
| display-catalog | `media/display-catalog/campaign-zh-cn-ending-search-v1` | 1 | 1 |
| opening | `media/opening/hd-v1` | 1 | 13 |
| entry | `media/entry/witch-v1` | 2 | 14 |

**Confirmed.** The two new roles match all 259 relative members and 660,520,553 B of the accepted
Search candidate. Compared with Yeel, the world adds Search objects to the Map53 and Map77 defaults
and five provenance entries. The Chinese catalog adds the accepted `name.item/80` row. The
other 257 files match Yeel byte for byte and share its immutable file identities. The standalone
`world.json` (105,531,135 B) and `world.zh-CN.json` (361,564 B) have identities distinct from both
the predecessor and the candidate. They account for 105,892,699 B of new file data. The predecessor,
opening and entry role files retained their file identities, lengths and modification times.

All 12 Debug bindings and 285 Windows inputs resolve within their selected role directories.
The Windows inputs total 698,456,158 B. The gameplay role retains `fairy-woods-zh-CN.json` outside
the Windows input mapping. The regenerated [media table](../content/metadata/current-media.tsv)
matches the tracked bytes. Private live projection and offline public checks pass.

## Battle31 records across the pair

The two records originated in controlled Battle31 sessions. The historical native record
directory was unavailable at acquisition.
[Record provenance](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/047ec9160208eb7e42ae43cd69b374bf1d614a75/remake/docs/application/campaign-ending-publication.md#battle31-records-across-the-pair)

**Confirmed.** The current `OpeningNewGameReader` admitted 77 maps and 45 encounters on each of
the Yeel and Search pairs. `DisplayCatalogReader` admitted 3,693 texts on both, with 274 names
on Yeel and 275 on Search. Both catalogs had zero diagnostics. The retained consumer built
against the current production assemblies restored each primary via `SaveRecordRestore`.
All four recaptures matched the stored bytes using the original envelope fields. The primaries
remained byte-identical.

| Retained record | Next ordinary input on both Yeel and Search |
| --- | --- |
| Slot 1, v2 battle, 49,754 B | Battle31 Movement, 15 living enemies, ally 7 at (20,3). Confirm → Stay → Confirm hands control to ally 1. |
| Slot 3, v6 field, 23,234 B | Pacalon Map2 at (21,4), F531 held and F431 clear. South reaches (21,5) and restores ordinary input. |

Both records retained joined and active allies 0, 1, 2 and 7, their carried state, the depot item,
deal and once flag, all 19 flags and the Map15 refuge.

**Confirmed, canonical Search behavior.** Both cases in
[LateFieldSearchTests](../../tests/Sf2.Remake.Engine.Tests/LateFieldSearchTests.cs) passed with
zero skips. They cover the controlled Battle36 return and crossing, ordinary menu feedback
on both maps, repeat Search, field restore and the existing Map66 response. The tests read a
view linked to the canonical roles. The original producer path was absent. An attempted
read of each retained Search world/catalog file and each older Yeel world/catalog alternative
failed with a Windows sharing violation while the handles were held through both production
reader runs and the behavior tests.

## Reproducing the readback

Use PowerShell 7 from the root of a configured, isolated checkout at the publication revision.
Choose a fresh absolute `task` immediately inside the checkout's ignored `local/`, so the retained
reader's relative link to tracked `LocalSaveStore.cs` resolves. Set `compat` to the retained
#2766 bundle. Use the checkout's configured absolute SDK and shared CLI home. The SDK and readers
run serially in 2 GiB Windows Jobs. The combined canonical and scratch allocation is capped at
1 GiB. Keep the new output, including all bindings, build caches and logs, private.
[Locked SDK](../development-and-verification.md#locked-net-workflow)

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
uv sync --locked --no-dev
$python = "$task/venv/Scripts/python.exe"
$base = '2c4f3c383d6cdcb83a09b63f038448f4e3402f31'
$selection = 'remake/docs/content/metadata/selection.json'
git show "${base}:$selection" > "$task/yeel-selection.json"
& $python -m sf2tool.remake_media_selection --selection "$task/yeel-selection.json" > "$task/yeel-bindings.json"
& $python -m sf2tool.remake_media_selection > "$task/search-bindings.json"
& $python -m sf2tool.remake_media_metadata
& $python -m sf2tool.remake_media_metadata --public-check
$env:SF2_PRIVATE_LATE_FIELD_SEARCH = "$task/canonical-readback"
~~~

To verify publication identity while the accepted candidate is retained, compare its full
relative member set and streaming bytes to the union of the two selected roles. Check file
identities independently for the inherited members and the two new JSON files. The
[candidate recipe](campaign-field-search.md#reproduce-the-prism-flowers-candidate) describes the
structural comparison to Yeel.

Run the following with the locked Python from the checkout. It checks the selected Debug and
Windows closure and gives the behavior tests a single-directory view of the canonical files.
The compatibility reader uses the separate role paths in the bindings.

~~~python
import os
from pathlib import Path
from sf2tool.remake_media_selection import debug_environment, package_arguments, read_selection, shared_root
from sf2tool.remake_windows_package import inputs

roles, root = read_selection(), shared_root()
directories = {role: (root / directory).resolve(strict=True) for role, directory in roles.items()}
game, catalog = (directories[role] for role in ("gameplay", "display-catalog"))
debug = debug_environment(roles, root)
windows = inputs(**package_arguments(roles, root))
assert len(debug) == 12 and len(windows) == 285
for path in (*debug.values(), *windows.values()):
    resolved = Path(path).resolve(strict=True)
    assert resolved.is_file() and resolved.stat().st_size
    assert sum(resolved.is_relative_to(directory) for directory in directories.values()) == 1
view = Path(os.environ["SF2_PRIVATE_LATE_FIELD_SEARCH"])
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
timeout or cleanup failure fails the command. Before the two reader calls and the test below,
verify the original producer path is absent. Set the PowerShell array `privateAlternatives`
to the retained Search world/catalog and earlier Yeel derivation files that still exist.
These files are outside the selected roles.

~~~python
import os
import subprocess
import sys
from pathlib import Path
from sf2tool.bounded_process import _WindowsJobObject

sdk = Path(os.environ["DOTNET_BIN"])
home = Path(os.environ["DOTNET_CLI_HOME"])
assert sdk.is_absolute() and sdk.is_file() and home.is_absolute() and home.is_dir()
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
print(f"Job cleanup: {cleanup}")
sys.exit(code or (cleanup != "clean"))
~~~

~~~powershell
Copy-Item -LiteralPath "$compat/reader" -Destination "$task/reader" -Recurse
Push-Location remake
$held = @()
try {
    $tests = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
    $build = "$task/artifacts"
    foreach ($project in @($tests, "$task/reader/Reader.csproj")) {
        $out = if ($project -eq $tests) { $build } else { "$task/reader-build" }
        & $python "$task/job.py" restore $project --locked-mode --artifacts-path $out -p:NuGetAudit=false --disable-parallel -m:1 -nodeReuse:false
        & $python "$task/job.py" build $project --no-restore -c Release --artifacts-path $out --disable-build-servers -m:1 -nodeReuse:false -p:UseSharedCompilation=false
    }
    foreach ($path in $privateAlternatives) {
        $held += [IO.File]::Open($path, 'Open', 'Read', 'None')
        try {
            $probe = [IO.File]::OpenRead($path)
            $probe.Dispose()
            throw 'Exclusive read isolation failed'
        } catch [IO.IOException] {
            if (($_.Exception.HResult -band 0xffff) -ne 32) { throw }
        }
    }
    $reader = "$task/reader-build/bin/Reader/release/Sf2.Remake.Engine.Tests.dll"
    foreach ($pair in @('yeel', 'search')) {
        & $python "$task/job.py" $reader restore "$task/$pair-bindings.json" "$compat/records"
    }
    $env:SF2_REQUIRE_PRIVATE_TESTS = '1'
    & $python "$task/job.py" test $tests --no-restore --no-build -c Release --artifacts-path $build --results-directory "$task/results" --filter 'FullyQualifiedName~LateFieldSearchTests' -nodeReuse:false -p:UseSharedCompilation=false
} finally {
    foreach ($handle in $held) { $handle.Dispose() }
    Pop-Location
}
~~~

Expect two passed cases and zero skips. Check the reader output for both next inputs,
recapture equality and the reported catalog totals. On a clean committed checkout run
`uv run sf2 verify plan --base origin/main --head HEAD` and inspect its selected partitions.

## Evidence limits

The [field Search owner](campaign-field-search.md#prism-flowers-and-the-outside-road) records the
accepted native menu observation from the controlled post-Battle36 start. Map53 chest collection,
the opened block, repeat opening and natural retail reach remain **Unknown**. This publication
adds managed canonical readback. The prior shrine, cockpit and Yeel observations retain their
[existing limits](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/2c4f3c383d6cdcb83a09b63f038448f4e3402f31/remake/docs/application/campaign-ending-publication.md#evidence-limits).
The controlled Battle31 compatibility records cover the named restore and next input.
Arbitrary inherited save histories and natural continuous travel remain **Unknown**.

## Rollback

Restore `selection.json` and `current-media.tsv` together from accepted
`2c4f3c383d6cdcb83a09b63f038448f4e3402f31`. This reselects `campaign-ending-yeel-v1` and
`campaign-zh-cn-ending-yeel-v1` with their matching media table. Repeat Debug and Windows
input resolution, both metadata checks and retained-record restore against Yeel. Use a save
from Yeel's supported area. Yeel lacks the two newly selected Search objects. Keep both
canonical pairs available for future launches. Main-gate retains the canonical roles for
launch and rollback, releases the candidate after independent canonical acceptance, and
clears disposable worktree readback and build outputs after review.
