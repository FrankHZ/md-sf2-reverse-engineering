# Campaign publication and rollback

The [four-role selection](../content/metadata/selection.json) pairs the late Yeel gameplay
with its Chinese catalog. It includes the late Galam routes, the ordinary post-Battle38
return to Yeel and the shrine and cockpit catalog corrections. Main-gate's independent
acceptance and merge make the selection the default for subsequent launches. Running
clients, pinned launchers and installed Windows deliveries continue using their own
inputs until separately refreshed.
[Publication issue #2818](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2818) ·
[Late Yeel](late-yeel-return.md) · [Catalog omissions](localization-design.md#campaign-catalog-omissions-2802-2806)

**High rigor.** Gameplay, display text, save compatibility and rollback share one
acceptance decision. The selected inputs must preserve the accepted Yeel gameplay and
every existing Yeel catalog row, add the two registered translations, close the Debug
and Windows bindings, and pass actual production readback. The approved change covers
immutable private media and its selection. Runtime, producers and installed deliveries
are outside this publication.

## Resolved content

Resolve the roles from the configured `SF2_SHARED_INPUT_ROOT`. The registered
`media` junction leads to the canonical media root. Both successor role folders and
their subdirectories are real directories.

| Role | Shared-relative directory | Debug reader inputs | Windows input files |
| --- | --- | ---: | ---: |
| gameplay | `media/gameplay/campaign-ending-yeel-v1` | 8 | 257 |
| display-catalog | `media/display-catalog/campaign-zh-cn-ending-yeel-v1` | 1 | 1 |
| opening | `media/opening/hd-v1` | 1 | 13 |
| entry | `media/entry/witch-v1` | 2 | 14 |

**Confirmed.** The two roles contain 259 regular files and 660,519,547 B. The recursive
relative names and contents match the independently relocated Yeel candidate, with
one catalog file differing by 174 B. Its envelope and original row order match Yeel,
and its only additions are `world.text/3376` and `name.item/65`. Both rows match the
registered authority and the earlier isolated correction. `world.zh-CN.json` is the
sole catalog member. The gameplay role keeps `fairy-woods-zh-CN.json` outside the
Windows input mapping.

The 256 inherited files match their immutable Galam members byte for byte and share
those file identities. `world.json` (105,530,188 B), `world.zh-CN.json` (361,505 B), and
the command 101 WAV (129,012 B) use independent storage. Together they account for
106,020,705 B within the 160 MiB canonical allocation. Every successor file has an
identity distinct from the retained candidate. The four predecessor roles retained their
file identities, lengths and modification times. The two predecessor JSON files
that differ from Yeel also matched their original bytes after publication.

All 12 Debug bindings and 285 Windows input keys resolve inside the four selected roles.
The Windows inputs total 698,455,152 B. The regenerated [media table](../content/metadata/current-media.tsv)
adds just the gameplay `SFX_LANDSTALKER_ITEM_TIMER_CB/101/cb` binding. Its private live
projection and offline public checks pass.

## Battle31 records across the pair

The two retained records originated in controlled Battle31 sessions. The historical
native record directory was unavailable when the records were acquired.
[Record provenance](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/047ec9160208eb7e42ae43cd69b374bf1d614a75/remake/docs/application/campaign-ending-publication.md#battle31-records-across-the-pair)

**Confirmed.** The current `OpeningNewGameReader` admitted 77 maps and 45 encounters
on each of the Galam and Yeel pairs. From the separate canonical catalog,
`DisplayCatalogReader` admitted 3,592 texts and 272 names on Galam and 3,693 texts
and 274 names on Yeel, with zero diagnostics on both. The retained compatibility
consumer, rebuilt against the current production assemblies, restored each primary
through `SaveRecordRestore` and recaptured it with the original envelope fields.
All four serialized recaptures matched their stored bytes. The stored primaries
remained byte-identical.

| Retained record | Next ordinary input on both Galam and Yeel |
| --- | --- |
| Slot 1, v2 battle, 49,754 B | Battle31 Movement, 15 living enemies, ally 7 at (20,3). Confirm → Stay → Confirm hands control to ally 1. |
| Slot 3, v6 field, 23,234 B | Pacalon Map2 at (21,4), F531 held and F431 clear. South reaches (21,5) and restores ordinary input. |

Both records retained joined and active members 0, 1, 2 and 7, their carried state,
the depot item, deal and once flag, all 19 flags and the Map15 refuge.
The [Galam publication](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/dded960545cf820514ce63f821af5ed7bd7fb70c/remake/docs/application/campaign-ending-publication.md#battle31-records-across-the-pair)
owns the previous ending-to-Galam comparison and the connected Galam-to-Geshp session.

**Confirmed, canonical Yeel behavior.** The publication run passed three existing
[LateYeelReturnTests](../../tests/Sf2.Remake.Engine.Tests/LateYeelReturnTests.cs) with
zero skips. They covered both Map66 entrances, No, Cancel and Yes at the piano followed
by the church stair to the underground scene, and a north-entrance round trip with the
cliff event flag F944 held.

Main-gate independently passed all four cases with zero skips, repeating those three
and adding `JoinedLemonRevisitSelectsTheLateBodyAndKeepsIndependentFollowing`. That case
enters with F28 held, verifies the late population and checks both F71 following states.
Both runs used views linked to the canonical role files while the original producer
path was absent and Windows denied shared reads of the retained candidate and
derived catalog. Main-gate also independently repeated the two-pair production readback
and retained-record checks above.
[Independent review](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2819#issuecomment-7606165190)

## Reproducing the readback

Use an isolated checkout at the publication revision. Set `$task` to a fresh absolute
directory directly under its `local/`, `$yeelCandidate` to main-gate's retained #2809
candidate, and `$compat` to its retained #2766 compatibility bundle. Load
`./local/private-inputs.ps1` in the launching shell. Keep TEMP, the locked uv environment,
NuGet packages and caches, build outputs and test results in `$task`. Use the configured
absolute SDK and shared CLI home, with `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false` at launch.
Run the SDK and readers serially inside 2 GiB Windows Jobs. The canonical allocation is
capped at 160 MiB and disposable scratch at 700 MiB, within a 1 GiB total ceiling.
[Locked SDK](../development-and-verification.md#locked-net-workflow)

Derive the two-row catalog in a fresh task output using the accepted
[omissions command](localization-design.md#campaign-catalog-omissions-2802-2806).
Point its `--world` and `--base-catalog` at `world.json` and `world.zh-CN.json` in
`$yeelCandidate`. Compare the candidate recursively to the union of the two canonical
roles by relative name and streaming bytes. For the catalog, compare the output bytes,
then remove the two appended rows and check the remaining envelope and rows against the
candidate. Check file identities separately against the candidate and Galam predecessor.

Run from the checkout root with PowerShell 7 and the configured task environment.
Resolve fresh bindings even when the retained bundle contains older binding receipts.

```powershell
$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $true
$base = 'dded960545cf820514ce63f821af5ed7bd7fb70c'
$selection = 'remake/docs/content/metadata/selection.json'
git show "${base}:$selection" > "$task/galam-selection.json"
uv run --locked --no-dev python -m sf2tool.remake_media_selection --selection "$task/galam-selection.json" > "$task/galam-bindings.json"
uv run --locked --no-dev python -m sf2tool.remake_media_selection > "$task/yeel-bindings.json"
uv run --locked --no-dev python -m sf2tool.remake_media_metadata
uv run --locked --no-dev python -m sf2tool.remake_media_metadata --public-check
$env:SF2_PRIVATE_YEEL_WORLD = "$task/canonical-readback"
```

Run the following with the same locked Python to construct the single-directory
behavior-test view. The compatibility consumer reads the separate canonical role paths
directly from the binding files.

```python
import os
from pathlib import Path
from sf2tool.remake_media_selection import package_arguments, read_selection, shared_root
from sf2tool.remake_windows_package import inputs

roles, root = read_selection(), shared_root()
game = (root / roles["gameplay"]).resolve(strict=True)
catalog = (root / roles["display-catalog"] / "world.zh-CN.json").resolve(strict=True)
view = Path(os.environ["SF2_PRIVATE_YEEL_WORLD"])
view.mkdir()
files = inputs(**package_arguments(roles, root))
assert len(files) == 285
members = 0
for name, source in files.items():
    source = source.resolve(strict=True)
    if source.is_relative_to(game) or source == catalog:
        target = view / name
        target.parent.mkdir(exist_ok=True, parents=True)
        os.link(source, target)
        assert target.samefile(source)
        members += 1
assert members == 258
```

Copy the retained reader source and lock at the depth shown so that its relative links
resolve to the current Release assemblies and tracked `LocalSaveStore.cs`. Run each
SDK invocation below through the serial 2 GiB Job. Restore uses the tracked project
locks, with the configured NuGet source or a task-local feed of lock-matching archives
and the SDK's 8.0.27 targeting packs. For the readback, verify the original producer
path is absent and hold read-only `FileShare.None` handles on the retained candidate
and derivation files. Release the handles in a finally block after both readers and the
test command return.

```powershell
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:MSBUILDDISABLENODEREUSE = '1'
Copy-Item -LiteralPath "$compat/reader" -Destination "$task/reader" -Recurse
Push-Location remake
try {
    $tests = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
    $build = "$task/artifacts"
    foreach ($project in @($tests, "$task/reader/Reader.csproj")) {
        $out = if ($project -eq $tests) { $build } else { "$task/reader-build" }
        & $env:DOTNET_BIN restore $project --locked-mode --artifacts-path $out -p:NuGetAudit=false --disable-parallel -m:1
        & $env:DOTNET_BIN build $project --no-restore -c Release --artifacts-path $out --disable-build-servers -m:1 -p:UseSharedCompilation=false
    }
    $reader = "$task/reader-build/bin/Reader/release/Sf2.Remake.Engine.Tests.dll"
    foreach ($pair in @('galam', 'yeel')) {
        & $env:DOTNET_BIN $reader restore "$task/$pair-bindings.json" "$compat/records"
    }
    $env:SF2_REQUIRE_PRIVATE_TESTS = '1'
    $cases = @(
        'BothOverworldEntrancesCompleteFirstCliffSceneAndAllowMovement'
        'PianoOpensTheChurchAndOrdinaryStairReachesTheUndergroundScene'
        'RepeatNorthEntryUsesTheHeldCliffRecordAndReturnsThroughTheNorthExit'
        'JoinedLemonRevisitSelectsTheLateBodyAndKeepsIndependentFollowing'
    )
    $filter = ($cases | ForEach-Object { "FullyQualifiedName~$_" }) -join '|'
    & $env:DOTNET_BIN test $tests --no-restore --no-build -c Release --artifacts-path $build --results-directory "$task/results" --filter $filter
} finally { Pop-Location }
```

Expect four passed cases and zero skips.

Run `uv run sf2 verify plan --base origin/main --head HEAD` from a clean committed
checkout and inspect the selected partitions under the current engine policy.

## Evidence limits

The catalog corrections reuse the scoped native shrine and cockpit observations from
the identical rows. The broad Yeel native04 route retains an **Unknown** module
identity. Native06 identifies the loaded adapter and covers the short command 101
observation with Dummy audio. The [Yeel owner](late-yeel-return.md#private-implementation-and-observed-acceptance)
gives these bounds and preserves the observed failures. This publication uses managed
canonical readback and adds no native route or hardware observation.

The castle finale has managed coverage. The #2751 final-binary credits observation remains
**Inferred**. The native Moun opening recorded an `EntrySkip` with trigger **Unknown**.
Battle30's limited cold identity and observer failures, Battle31's failed third observer
and #2577's Map36 Quit access violation retain their original bounds. The cause of #2577,
native Galam palette fidelity, natural continuous travel, the full native ending and
arbitrary inherited save histories remain **Unknown**.
[Castle](ending-castle-finale.md) · [Credits](ending-credits-design.md#verified-remake-boundary) ·
[Moun](battle33-moun-restoration.md#frayja-join-name-catalog-dependency) ·
[Map36 shutdown](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)

## Rollback

Restore `selection.json` and `current-media.tsv` together from accepted
`dded960545cf820514ce63f821af5ed7bd7fb70c`. This reselects `campaign-ending-galam-v1`
and `campaign-zh-cn-ending-galam-v1` with their matching media table. Repeat the Debug
and Windows input resolution, both metadata checks and the retained-record restore
on Galam. Use a save from Galam's supported area. Its late Yeel maps lack the new setup
bodies. Keep both immutable pairs available for future launches. Main-gate retains the
canonical pair and publication receipts and clears the disposable readback view and
build outputs after independent acceptance.
