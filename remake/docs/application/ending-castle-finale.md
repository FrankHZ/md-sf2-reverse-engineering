# The castle finale and the WitchEnd entry

**Confirmed:** In the relocated #2753 castle candidate, a north step from the bedside and the default
Yes play the kiss picture and all 222 staff records. Removing the black credits view returns
to the zone. Bowie and Elis greet the court, their companions enter, and two rounds of
farewell jumps lead into the final black fade. The map script and its wrapper both return.
The zone tail-jumps to `witchend:0`, where the session reports the named unsupported
`WitchEnd` operation with an empty caller stack and walking unavailable.
[Reader and session cases](../../tests/Sf2.Remake.Engine.Tests/Ending/EndingFinaleTests.cs)

## Selected native boundary

**Confirmed.** The earlier late-search ending was observed from the ordinary Map20 bedside
start at (19,53), through North, the default Yes, the kiss picture and credits. The separate
castle load and population complete under black. The first visible field submission at
1920×1080 and 3456×1944 frames Astral, the King and the Minister with the camera detached
at (19,33). The royal entrances, procession and both farewell jumps stay within the
legal clip in the sampled draws. The final field black passes to `witchend:0` in the
same session with an empty stack and a fresh old-Witch submission.
[Selected-input reproduction and native receipts](../evidence/ending-castle-camera-composition.md#reproduce-the-selected-visit)

**Confirmed, music delivery (#2850).** After the credits, the wrapper starts Piano
17/C9. The castle view load carries that cue and its previous stack from Map20
area 2 to area 1. The same stream plays through the first old-Witch draw.
[Native music receipts](../evidence/ending-castle-music.md#corrected-visit)

With F67 held, scene allocation installs Peter as Bowie's follower and reuses Peter's
slot for his cast row. In the late-search baseline he walks into view before his entrance
and his draw rectangle coincides with Elis's at two sampled waits. The camera and legal
clip fit the scene at both sizes.
[Selected baseline disposition](../evidence/ending-castle-camera-composition.md#disposition)

## Peter staging candidate

**Peter staging (#2852), retained in both the selected and rollback pairs.** The parked Peter waits for the fifth companion entrance.
After the black population load, the program runs a flag branch and an asynchronous
idle installation at indices 4–5. When F67 is clear the branch skips the install and
Peter runs his initial resident actions. When F67 is set, installing idle replaces
the live follow link on the same physical slot. Peter retains his alias, membership,
position and speed. The existing HP-guarded placement and the entrance and jump streams
still own his later motion. This is remake choreography. Original runtime timing
remains **Unknown**.
[Peter publication and readback](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/06cbee21c90059eb801e762ec64fa389f8bef69f/remake/docs/application/campaign-ending-publication.md#battle31-records-across-the-pair) ·
[Current pair](campaign-ending-publication.md) ·
[Corrected candidate evidence](../evidence/ending-castle-camera-composition.md#corrected-candidate-2849)

For a new derivation using the program-only producer, resolve the
[unstaged late-search predecessor](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/cbe920af7824ffe195d938f3207ea1c2bf41a1b6/remake/docs/content/metadata/selection.json).
Use its gameplay directory as `$base` and its separate display catalog file as `$catalog`.
Follow the [controlled launch](../development-and-verification.md#locked-net-workflow) from
the checkout root. In a 2 GiB Job, write the closed pair to a fresh task-owned `$scratch`
under `local/`. The source-order producer in the reproduction below keeps its existing
predecessor requirement.

```powershell
$produced = Join-Path $scratch 'produced'
uv run --locked python -m sf2tool.remake_ending_finale --stage-peter `
    --base $base --catalog $catalog --output $produced > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Castle staging failed' }
Rename-Item -LiteralPath $produced -NewName candidate
$env:SF2_PRIVATE_ENDING_FINALE_STAGED_CATALOG = $null
$env:SF2_PRIVATE_ENDING_FINALE_STAGED_WORLD = (Resolve-Path "$scratch/candidate").Path
```

From the locked `remake/` build root, run the three `Staged` cases in
`EndingFinaleTests` against the relocated pair. For the ordinary native visit use
that pair for the gameplay and display-catalog bindings and the selected opening
and entry bindings. Follow the [bedside reproduction](../evidence/ending-castle-camera-composition.md#reproduce-the-selected-visit)
with the [candidate's shifted indices](../evidence/ending-castle-camera-composition.md#corrected-candidate-2849).
For readback from the published revision, use the
[canonical recipe](campaign-ending-publication.md#reproducing-the-readback).

## Source and managed behavior

The pinned chamber zone supplies −1 to `PlayIntroOrEndCutscene`. The nonzero branch
reinitializes window and field services, selects `MUSIC_PIANO_THEME`, runs `EndCutscene`
and returns. The managed entry receives closed windows and black from credits, enables
field entity updates and delivers music 17/C9. The 119 map commands lower to 121 typed
instructions, including the explicit camera detachment and one-service wait for the scene
map load. All actions run on the existing scene interpreter. The nine-row entity list
follows the map script in the source. The finale contains no dialogue.
[Original setup and choreography](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#finale-setup-and-entity-identities) · [Ending producer](../../../src/sf2tool/remake_ending_finale.py)

| Observed boundary | Private reader and GameSession |
| --- | --- |
| Scene load | Map20, camera origin (19,33), both foreground axes at the requested origin and no target. The previous player position and population survive until the separate `ce_492CC` load. |
| Population | Bowie at (63,63) Down. The five companion declarations use (63,63) Down. Astral (21,40), King (21,39) and Minister (22,38) face Right. Elis begins at (63,63) Down. Their four sprites are 209/203/205/204. F67 reuses Peter’s follower entity. The carried Paladin Chester uses sprite 6. Rohde retains ally identity 11 when his sprite becomes 170. |
| Initialization | Bowie waits for the initial stream. Bowie, Astral, King, Minister and Elis run successive speed-20 streams. The five companions have speed 32 at fade-in. |
| Greeting and procession | Bowie reaches (27,36) before turning to the court. Astral, King and Bowie nod in order. Bowie’s descent overlaps Elis’s waited walk. Astral and King have jump streams when the script waits for Minister. Bowie and Elis later walk left together. The Minister jumps, walks up and turns toward the arriving group. |
| Companion entrances | Rohde, Chester, Luke, Jaha and Peter start from (23,37) at 20-service intervals. Their paths put them at (21,40), (21,39), (21,38), (22,38) and (23,38). |
| Farewell and return | The first five jumps install in companion order before Elis turns and Astral nods. After Bowie’s farewell nod the second five install in the same order. Fade-out starts with all five new streams installed. At its delivery the callers point to wrapper instruction 3 and zone instruction 9. The final `csc_end`, wrapper RTS and zone JMP leave the field black with Piano selected. |

The compiled csc19 placement carries an optional ally HP guard. An HP0 ally skips both
position and facing before entity alias resolution. csc17 flashes at the old position before
falling through to this rule. NPC and unguarded authored placements still write both fields.
In a bounded nonzero-wrapper visit, fallen Rohde keeps his spawn and sprite 170, receives
the ordinary entrance stream and moves past the placement grid. The later guarded Right
turn is skipped. Both private visits preserve joined and active lists, flags, actor resources
and accounting, carried items, gold, depot, deals and Map56 refuge.
[Field runner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs) · [Authored placement](../../content/authored/ending-finale.json)

**Unknown:** The castle candidate alone does not establish WitchEnd’s body or completion storage. Reset, bonus combat,
formal selection beyond Battle31 and continuous save/cold delivery remain open. The Moun EntrySkip qualification
still applies. Native credits observations and the inference across its final Debug rebuild
retain their original scope. This castle observation is managed. Original VInt register
state, frame timing and native castle presentation remain open.
[Credits evidence](ending-credits-design.md#verified-remake-boundary) · [Campaign agreement](remaining-campaign-risk-baseline.md)

The [successor visit](ending-witch-design.md#verified-remake-boundary) follows this tail jump through the farewell,
the independent completion record and the terminal Battle 00 request.

## Reproduction

Use the retained credits candidate from #2750/#2751 as `$base`. Set `$upstream` to the
registered SF2DISASM checkout at `c834c652b6862bc5679fd7f69a38a7093206efc6`.
Use the registered canonical map import, retail-v1 library and full-text source directory.
Preparation and readback use separate, serial 2 GiB Jobs. Select a fresh task-owned
`$scratch` and keep the locked uv environment, temporary files, NuGet and SDK artifacts
there. Load the checkout configuration in the invoking process before selecting these paths.

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:UV_PROJECT_ENVIRONMENT = "$scratch/venv"
$env:UV_CACHE_DIR = "$scratch/uv-cache"
$env:TEMP = "$scratch/tmp"
$env:TMP = $env:TEMP
[void][IO.Directory]::CreateDirectory($env:TEMP)
uv sync --locked
uv run --locked sf2 rom verify
if ($LASTEXITCODE) { throw 'ROM identity' }
$produced = Join-Path $scratch 'produced'
uv run --locked python -m sf2tool.remake_ending_content --finale --base $base `
    --upstream $upstream --canonical $canonical --library $library `
    --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output $produced > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Finale preparation failed' }
Rename-Item -LiteralPath $produced -NewName candidate
$candidate = (Resolve-Path -LiteralPath "$scratch/candidate").Path
if (Test-Path -LiteralPath $produced) { throw 'Original producer output still available' }
```

The source metadata for music/17 matched product-assets commit
`bae351a75fe36d1675877ef6af36e4b0ba6cc317`. The existing 28,373,196-byte recording
has loop bounds [4,256,210, 7,093,288). The WAV matched the registered file byte for
byte. From the 253-member, 624,044,670-byte predecessor the candidate grew by
28,400,182 bytes, within the 32 MiB allowance. The 254-member result occupies
652,444,852 bytes. Its world is 105,264,063 bytes. All 252 other inherited files,
including the 347,923-byte catalog, matched byte for byte. Structural comparison of
the world found only the two caller/wrapper edits, two new programs, two source
entries and the Piano binding. It covered all 76 maps and 43 encounters.

From the locked `remake/` build root, run the affected package consumers. The local
build used a task-owned mirror of the project sources and inputs, a scratch offline
feed of matching locked packages and the registered SDK. The private
reader opens each world's own six opening inputs, main scenes and paired catalog.

```powershell
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:NUGET_PACKAGES = "$scratch/pkg"
$env:NUGET_HTTP_CACHE_PATH = "$scratch/http"
$env:NUGET_PLUGINS_CACHE_PATH = "$scratch/plugins"
$env:NUGET_SCRATCH = "$scratch/nuget-scratch"
$artifacts = "$scratch/artifacts"
$engine = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
$adapter = 'game/Sf2.Remake.Godot.csproj'
foreach ($project in $engine, $adapter) {
    & $env:DOTNET_BIN restore $project --locked-mode --artifacts-path $artifacts `
        --disable-parallel -p:NuGetAudit=false
    if ($LASTEXITCODE) { throw "Restore failed for $project" }
    & $env:DOTNET_BIN build $project -c Release --no-restore --artifacts-path $artifacts `
        --disable-build-servers -m:1 -p:UseSharedCompilation=false
    if ($LASTEXITCODE) { throw "Build failed for $project" }
}
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_ENDING_FINALE_WORLD = $candidate
$env:SF2_PRIVATE_ENDING_CREDITS_WORLD = $base
foreach ($filter in 'FullyQualifiedName~EndingFinaleTests',
                    'FullyQualifiedName~BedsideYesReturnsFromTheCompletePrivateRollToTheFinale',
                    'FullyQualifiedName~FlashAtTheOldPositionFinishesBeforeTheActorIsRelocated',
                    'FullyQualifiedName~ApproachReadsPartyHpBeforeResolvingTheFieldSlot') {
    & $env:DOTNET_BIN test $engine -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Session failure in $filter" }
}
```

Both locked Release builds succeeded with zero warnings and errors. All five finale cases, the two neighboring
package/flash cases and four bedside HP-guard variations passed without skips. The old credits package still stops at
the nonzero wrapper entry. The first offline restore lacked the Windows Desktop reference
pack. Adding the matching package to the scratch feed completed locked restore. The first
session run passed the ordinary finale and three authored cases. Its fallen case tried
to construct a map tile from an out-of-grid motion coordinate. The corrected observation
reads the live fixed-point Y and confirms the guarded facing and HP0 state.
