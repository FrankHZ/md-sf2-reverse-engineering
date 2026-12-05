# Campaign publication and rollback

The [four-role selection](../content/metadata/selection.json) in this revision includes the
late Galam town and castle, the drawbridge audience and the road to Geshp. Main-gate's
independent acceptance and merge make the pair the default for subsequent launches.
Running clients, pinned launchers and installed Windows deliveries keep their own inputs.
[Late Galam chapter](galam-late-return.md) · [Publication issue](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2774)

**High rigor.** Gameplay, translated text, save compatibility and rollback share one
acceptance decision. The runtime rules come from [#2773](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2773).
Publication requires a byte-exact copy of its accepted successor, a closed delivery,
the reviewed metadata projection and actual session readback on the selected inputs.

## Resolved content

Resolve each directory below from the configured `SF2_SHARED_INPUT_ROOT`. The registered
`media` junction leads to the canonical media root. Both new revision directories and their
subdirectories are real directories.

| Role | Shared-relative directory | Debug reader inputs | Windows input files |
| --- | --- | ---: | ---: |
| gameplay | `media/gameplay/campaign-ending-galam-v1` | 8 | 256 |
| display-catalog | `media/display-catalog/campaign-zh-cn-ending-galam-v1` | 1 | 1 |
| opening | `media/opening/hd-v1` | 1 | 13 |
| entry | `media/entry/witch-v1` | 2 | 14 |

**Confirmed.** All 258 relative names and file contents match the retained successor
(660,264,509 B). Only the root `world.zh-CN.json` belongs to the catalog role. Gameplay
retains its 257th member, `fairy-woods-zh-CN.json`, outside the package mapping.
The 256 inherited files share their verified immutable ending-predecessor identities.
The independent copies of `world.json` (105,412,975 B) and `world.zh-CN.json` (352,692 B)
account for 105,765,667 B of new payload within the 200 MiB canonical budget.
All new files have identities distinct from the candidate. The predecessor's bytes, file
identities and modification times matched the pre-publication check.

Removing the three late F530 setups, 34 programs and nine source records from the successor
reproduces the predecessor world structurally, including its encounter transports and
presentation. The catalog adds 43 world texts. All 12 Debug bindings and all 284 Windows
input keys resolve inside the four canonical roles. The Windows inputs total 698,200,114 B.
Regenerating the role-relative [media table](../content/metadata/current-media.tsv)
reproduces all 3,217 rows byte for byte.

## Battle31 records across the pair

The two retained records originated in controlled Battle31 sessions. The historical native
record directory was unavailable during their acquisition. The earlier issue owns the
[record provenance and previous rollback](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/047ec9160208eb7e42ae43cd69b374bf1d614a75/remake/docs/application/campaign-ending-publication.md#battle31-records-across-the-pair).

**Confirmed.** The current `OpeningNewGameReader` admitted 77 maps and 45 encounters on
each pair. With the separately selected catalog, `DisplayCatalogReader` admitted 3,549 texts
on ending and 3,592 on Galam, with 272 names and zero diagnostics on each. The direct
consumer opened both retained primaries, restored each through `SaveRecordRestore` and
recaptured it with its original envelope fields. All four serialized results matched their
original wire bytes. The stored primaries also remained byte-identical after use.

| Retained record | Next ordinary input on both ending and Galam |
| --- | --- |
| Slot 1, v2 battle, 49,754 B | Battle31 Movement, 15 living enemies, ally 7 at (20,3). Confirm → Stay → Confirm hands control to ally 1. |
| Slot 3, v6 field, 23,234 B | Pacalon Map2 at (21,4), F531 held and F431 clear. South reaches (21,5) and restores ordinary input. |

Both retained joined and active members 0, 1, 2 and 7, their carried state, the depot item,
deal and once flag, all 19 flags and the Map15 refuge. On the Galam pair, all six
[Galam sessions](../../tests/Sf2.Remake.Engine.Tests/GalamReturnTests.cs) and the
[Geshp southern-step case](../../tests/Sf2.Remake.Engine.Tests/Battle38EntryTests.cs) passed
with zero skips. The connected case walked from Map77 through the town and drawbridge to
Battle38 ActionChoice. Separate cases exercised first and repeat bridge entry, Zynk's
follower and membership flags, the castle return, residents, shops, Caravan and church Record.

## Reproducing the readback

Use an isolated checkout at the publication revision. Set `$task` to an absolute, fresh
task directory directly below its `local/`, and `$compat` to main-gate's retained #2766
compatibility bundle. The retained #2772 producer receipt and candidate are the independent
byte-comparison inputs. Allow 650 MiB for publication and verification together. Keep TEMP,
NuGet packages and caches, the locked uv environment, results and build outputs in the task
directory. Load `./local/private-inputs.ps1` in the launching shell before setting those
task-local paths. Use the configured absolute SDK and shared CLI home with
`DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`. Run SDK and reader commands serially inside
2 GiB Windows Jobs. [Locked SDK](../development-and-verification.md#locked-net-workflow)

From the checkout root, compare the candidate recursively against the union of the gameplay
and catalog directories, matching exact relative names and streaming each file to EOF.
Check file identities against the candidate and predecessor separately. Run the direct
selection and projection checks in the configured environment. Capture a fresh binding
map for each selection so that the reader uses the current checkout's configured root.

```powershell
$base = '869eb0f7c555d7445b785e338fd9440af0f5bc45'
git show "${base}:remake/docs/content/metadata/selection.json" > "$task/ending-selection.json"
uv run --locked --no-dev python -m sf2tool.remake_media_selection --selection "$task/ending-selection.json" > "$task/ending-bindings.json"
uv run --locked --no-dev python -m sf2tool.remake_media_selection > "$task/galam-bindings.json"
uv run --locked --no-dev python -m sf2tool.remake_media_metadata
uv run --locked --no-dev python -m sf2tool.remake_media_metadata --public-check
```

The two private test readers take a single directory. Set `SF2_GALAM_READBACK_VIEW` to
`$task/readback` and run the following with the same locked Python. It resolves the actual
selected package, then links only its required gameplay and catalog files into a temporary
read-only view. The direct compatibility consumer uses the separate canonical role paths.

```python
import os
from pathlib import Path
from sf2tool.remake_media_selection import package_arguments, read_selection, shared_root
from sf2tool.remake_windows_package import inputs

roles, root = read_selection(), shared_root()
game = (root / roles["gameplay"]).resolve(strict=True)
catalog = (root / roles["display-catalog"] / "world.zh-CN.json").resolve(strict=True)
view = Path(os.environ["SF2_GALAM_READBACK_VIEW"])
view.mkdir()
files = inputs(**package_arguments(roles, root))
assert len(files) == 284
members = 0
for name, source in files.items():
    source = source.resolve(strict=True)
    if source.is_relative_to(game) or source == catalog:
        target = view / name
        target.parent.mkdir(exist_ok=True, parents=True)
        os.link(source, target)
        assert target.samefile(source)
        members += 1
assert members == 257
```

Use PowerShell 7 from the checkout root. Set `$nugetConfig` to the task-local NuGet configuration pointing at a feed
of the original lock-matching engine test archives and the SDK's 8.0.27 targeting packs.
Copy the #2766 reader source and lock into the task at the depth shown. With the current
Release products in `$task/artifacts`, the retained project references those binaries and
this checkout's tracked `LocalSaveStore.cs`. Its own build uses a separate artifacts root.

```powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:MSBUILDDISABLENODEREUSE = '1'
Copy-Item -LiteralPath "$compat/reader" -Destination "$task/reader" -Recurse
Push-Location remake
try {
    $tests = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
    $build = "$task/artifacts"
    foreach ($project in @($tests, "$task/reader/Reader.csproj")) {
        $out = if ($project -eq $tests) { $build } else { "$task/reader-build" }
        & $env:DOTNET_BIN restore $project --locked-mode --configfile $nugetConfig --artifacts-path $out -p:NuGetAudit=false --disable-parallel -m:1
        & $env:DOTNET_BIN build $project --no-restore -c Release --artifacts-path $out --disable-build-servers -m:1 -p:UseSharedCompilation=false
    }
    $reader = "$task/reader-build/bin/Reader/release/Sf2.Remake.Engine.Tests.dll"
    foreach ($pair in @('ending', 'galam')) {
        & $env:DOTNET_BIN $reader restore "$task/$pair-bindings.json" "$compat/records"
    }
    $env:SF2_REQUIRE_PRIVATE_TESTS = '1'
    $env:SF2_PRIVATE_GALAM_WORLD = $env:SF2_GALAM_READBACK_VIEW
    $env:SF2_PRIVATE_BATTLE38_WORLD = $env:SF2_GALAM_READBACK_VIEW
    foreach ($case in @('GalamReturnTests', 'MarkedSouthernStepArmsGeshpAndPlaysTheOpeningBeforeFirstControl')) {
        & $env:DOTNET_BIN test $tests --no-restore --no-build -c Release --artifacts-path $build --results-directory "$task/results" --filter "FullyQualifiedName~$case"
    }
} finally { Pop-Location }
```

## Evidence limits

The existing objective still asks the player to explore the northern approach. Directions
through the town and drawbridge are a subsequent guidance task.
[Current objectives](../godot/objective-guidance.md#the-grans-road-from-roft)

The castle finale has managed coverage. The #2751 final-binary credits observation remains
**Inferred**. The native Moun opening recorded an `EntrySkip` with trigger **Unknown**.
Battle30's limited cold identity and observer failures, Battle31's failed third observer
and #2577's Map36 Quit access violation retain their original bounds. The cause of #2577,
native Galam palette fidelity, natural continuous travel, the full native ending and
inherited late-area save histories remain **Unknown**.
[Castle](ending-castle-finale.md) · [Credits](ending-credits-design.md#verified-remake-boundary) ·
[Moun](battle33-moun-restoration.md#frayja-join-name-catalog-dependency) ·
[Map36 shutdown](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)

## Rollback

Restore `selection.json` and `current-media.tsv` together from accepted
`869eb0f7c555d7445b785e338fd9440af0f5bc45`. This reselects `campaign-ending-v1` and
`campaign-zh-cn-ending-v1` with their matching role-relative table. Repeat the selection,
private projection and public checks above, then run the retained-record restore on ending.
Use a save within the predecessor's supported area. The earlier pair stops at the late
Galam north gate. Both pairs remain available for future launches and rollback. Main-gate
releases the task-local view, build, feed and diagnostics after independent acceptance.
