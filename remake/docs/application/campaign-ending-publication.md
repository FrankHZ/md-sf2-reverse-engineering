# Campaign ending and Battle00 publication

The [four-role selection](../content/metadata/selection.json) in this revision pairs the
accepted connected campaign through the Battle00 terminal with its Chinese display catalog.
The accepted parent `c256d92d` selects Battle31. Main-gate's independent acceptance and merge
make this revision the formal selection for subsequent launches that resolve those roles.
Existing processes, pinned launchers and installed Windows deliveries keep their own inputs.
[Issue #2766](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2766)

**High rigor.** The version decision couples gameplay, translated text, save compatibility and
rollback. Acceptance requires exact member equality to the retained #2762 candidate accepted
in [#2763](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2763), a closed four-role
delivery, the exact public metadata projection, two Battle31 saves resumed on both pairs and
one ordinary battle turn on the late canonical world. This uses the
[Battle31 publication mechanism](battle31-pacalon-return.md#formal-selected-pair).

## Resolved content

Resolve these directories relative to the configured `SF2_SHARED_INPUT_ROOT`. The registered
`media` junction points to the canonical media directory. Both new revision directories and
every directory beneath them are real. The readers and package input enumeration resolved all
files inside these four canonical roles.

| Role | Shared-relative directory | Reader inputs | Windows input files |
| --- | --- | --- | ---: |
| gameplay | `media/gameplay/campaign-ending-v1` | `world.json`, `main-scenes.json` and the six `opening-inputs/SF2_PRIVATE_*.json` Battle01 placement, scene, terrain, static, enemy and gold inputs | 256 |
| opening | `media/opening/hd-v1` | `opening/opening.json` and its selected opening dependencies | 13 |
| entry | `media/entry/witch-v1` | `entry.json` and `entry.zh-CN.json` | 14 |
| display-catalog | `media/display-catalog/campaign-zh-cn-ending-v1` | `world.zh-CN.json`, passed separately to the catalog reader | 1 |

**Confirmed.** All 257 gameplay members and the one catalog match the retained candidate byte
for byte (660,191,491 B). Of these, 164 regular files share their immutable Battle31
predecessor's file identity after direct equality checks (220,053,607 B). The 34 changed
members use 209,947,439 B and the 60 additions use 230,190,445 B. Their independent payload
totals 440,137,884 B (419.75 MiB). The initial 400 MiB estimate was low because complete
world, audio and battle scene files require independent storage. The total still fits the
1 GiB additional allocation budget. All 258 destinations differ from the corresponding
candidate file identities. Candidate and Battle31 member identities, sizes and modification
times matched the pre-publication inventory.

All 12 Debug bindings and 284 Windows delivery keys resolve. The latter total 698,127,096 B
including opening and entry. All 224 Battle31 delivery keys survive, with 60 additions.
The historical `fairy-woods-zh-CN.json` is the one gameplay file outside the delivery mapping.
The campaign binds the Battle31/41/43 scene sets, the embedded `endingKiss`, `endingCredits`
and `endingWitch` presentations, and the placement, scene, terrain and battle artwork under
`inputs/battle00/`. Map63 and `abcs-battle00` belong to that same world. Opening and entry
retain the predecessor's bindings. The public, role-relative [media table](../content/metadata/current-media.tsv)
has 3,217 rows. All existing bound context/variant/resource/recipe bindings survive.
Six formerly unbound music commands gain gameplay consumers.

**Confirmed.** On the engine accepted in [#2765](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2765),
`OpeningNewGameReader` admits 77 maps and 45 encounters, including Battle01.
`DisplayCatalogReader` admits 3,549 texts and 272 names with zero diagnostics.
All 2,686 previous texts and 216 names retain their keyed values. The Battle31 baseline
reader admits 61 maps and 32 encounters with zero catalog diagnostics.

## Battle31 records across the pair

**Confirmed by managed readback.** The historical #2583 native record directory was unavailable.
The two disposable records here were issued with the current engine on the accepted Battle31
pair. The earlier [native record provenance and readback](battle31-pacalon-return.md#formal-selected-pair)
belong to #2595. This check used a separate explicit save destination.

Start at the Map36 castle exit (20,30) Down, with Frayja following, F431 and the seen intro
F481 held, and Map15 as refuge. Use the admitted party with allies 0, 1, 2 and 7 joined and
active, 60 gold, depot item 0, deal 25 × 1 and once flag 14. Move South to enter Battle31.
Observe the map's actual battle music and capture the Movement record. Restore that record
on Battle31, apply one controlled victory and complete the normal return to rain-state Map2.
The first field capture reported `field-visit-action-pending`. Deliver the pending sprite
readiness and two ordinary simulation ticks before recording the settled visit.

| Unchanged Battle31 store record | Readback on Battle31 and on the ending pair |
| --- | --- |
| Slot 1, v2 battle, 49,754 B | 15 living enemies, ally 7 at (20,3), Movement. Confirm → Stay → Confirm passes control to ally 1. |
| Slot 3, v6 field, 23,234 B | Pacalon Map2 at (21,4), F531 held and F431 clear. South moves to (21,5) and returns ordinary input. |

Both restores retained party membership, custody, all 19 flags in each record, the church and
the respective battle position or field visit. F82 remained held and F22/F54 clear. Recapturing
each session before its next input with the original envelope fields reproduced every wire byte.
Both stored primaries remained byte-identical after the two readbacks.

**Confirmed by a separate canonical session.** From Map56 (43,40) with F441/F491 and the Roft
refuge, the south stair admitted Battle41. Bowie moved north from (16,26) to (16,25), chose
Stay and handed control to Peter, whose Confirm opened ActionChoice.
[Battle41 move and return](battle41-ancient-tower.md)

## Reproducing the readback

Load the checkout's private configuration in the same PowerShell process. Use its locked
Python environment. From the isolated worktree, the read-only selection and inventory commands are

```powershell
. ./local/private-inputs.ps1
uv run --locked --offline python -m sf2tool.remake_media_selection
uv run --locked --offline python -m sf2tool.remake_media_metadata
uv run --locked --offline python -m sf2tool.remake_media_metadata --public-check
```

For the file check, enumerate the retained candidate recursively. Compare each relative name
and streamed contents against the gameplay role, directing only the root `world.zh-CN.json`
to the catalog role. Enumerate `remake_windows_package.inputs(**package_arguments(roles, root))`
on each pair. Resolve each source to a real file under its role. The public projection is
`remake_media_metadata.project(root, roles, role_relative=True)`, compared directly with
the tracked TSV bytes. The retained producer receipt identifies Map63 and the 258-member input.

For managed reproduction, use `debug_environment` on each selection. Pass its world, six
Battle01 bindings, seeds 123/456 and main scene to `OpeningNewGameReader`. Pass the separate
catalog bytes and the admitted definition to `DisplayCatalogReader.Read`. The controlled castle
state uses the [Battle31 entry flags](../../tests/Sf2.Remake.Engine.Tests/Battle31ContentTests.cs)
plus F481. The [Battle41 outcome consumer](../../tests/Sf2.Remake.Engine.Tests/Battle41OutcomeTests.cs)
owns the tower start and turn. Capture with `GameSession.CaptureBattleSave` or
`CaptureFieldSnapshot` and publish through the explicit-output `LocalSaveStore.Write`.
Decode with `OpeningSaveJson.ReadRecord`, restore with `SaveRecordRestore.Restore` and
`RuleCompositions.Sf2()`, and recapture using the same slot, sequence and timestamp.

Main-gate retains the issued records, role bindings and matching reader binary and source
as a compatibility bundle for future releases. The remaining worker scratch is released
after independent acceptance. Set `$reviewBundle` to the absolute directory supplied by
main-gate. From the current checkout root, run the following block inside the operator's
existing 2 GiB Windows Job so its child processes inherit the limit. The three reader
processes run in sequence. Both restore runs open the same retained records.

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
if (-not [IO.Path]::IsPathFullyQualified($env:DOTNET_BIN) -or
    -not [IO.Path]::IsPathFullyQualified($env:DOTNET_CLI_HOME)) {
    throw 'Select the absolute SDK executable and shared CLI home in the checkout configuration.'
}
$reader = Join-Path $reviewBundle 'binary/Sf2.Remake.Engine.Tests.dll'
$records = Join-Path $reviewBundle 'records'
$battle31 = Join-Path $reviewBundle 'battle31-bindings.json'
$ending = Join-Path $reviewBundle 'ending-bindings.json'

& $env:DOTNET_BIN $reader restore $battle31 $records
if ($LASTEXITCODE) { throw 'Battle31 baseline restore failed.' }
& $env:DOTNET_BIN $reader restore $ending $records
if ($LASTEXITCODE) { throw 'Ending-pair restore failed.' }
& $env:DOTNET_BIN $reader late $ending $records
if ($LASTEXITCODE) { throw 'Battle41 next input failed.' }
```

The console consumer references Release Domain, Application and Content and compiles the tracked
store source. Its friend assembly name gives it the existing controlled party constructors.
It executes those product APIs directly.

## Evidence limits

The exact payload comparison carries forward the accepted chapter evidence. Managed castle
finale coverage and the **Inferred** #2751 final-binary credits observation retain their
original limits. The connected Battle00 tests cover the three managed outcomes. The prior
native paid exit reached title and Continue on the unchanged save. The native Moun opening
recorded an `EntrySkip` whose trigger is **Unknown**. Battle30's limited cold identity and
observer failures, Battle31's failed third observer, and #2577's Map36 Quit access violation
remain recorded. The cause of #2577, natural continuous completion, the full native ending
sequence and inherited late-area save histories remain **Unknown**.
[Credits](ending-credits-design.md#verified-remake-boundary) · [Castle](ending-castle-finale.md) ·
[Bonus return](battle00-terminal-design.md#connected-verification) ·
[Moun](battle33-moun-restoration.md#frayja-join-name-catalog-dependency) ·
[Map36 shutdown](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2577)

## Rollback

Restore both role selections and `current-media.tsv` together from the accepted parent
`c256d92d8e48c815752c5b9f5c9879b9d858224a`. This selects gameplay `battle31-v1` and catalog
`campaign-zh-cn-battle31-v1` with their matching metadata. Repeat both metadata checks before
launch, using a save within the Battle31 boundary. Later-area saves require the ending pair.
Both new canonical revisions are retained publication inputs. Main-gate owns the acceptance
decision and release of the separate worker scratch.
