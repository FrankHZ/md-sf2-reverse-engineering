# Late Galam town and drawbridge

A party returning from the Red Baron can cross from Map77 to Map66, enter Galam through the
north gate, leave town by the drawbridge and reach Geshp’s first battle menu on the
[selected Galam gameplay and Chinese catalog](campaign-ending-publication.md). On the retained
ending predecessor, South from Map66 (32,4) with F530 and F663 held stops at
`UnsupportedCapability / map-setup / ms-map16-flag530`. Modern guidance leads the late party through town and
across the drawbridge. The predecessor keeps its northern-approach objective.
[Disclosure and local directions](../godot/objective-guidance.md#through-galam-to-the-drawbridge) ·
[Encounter and aftermath](battle38-geshp.md) · [Late Yeel return preflight](late-yeel-return.md)

## Scope and source

This chapter uses **High** rigor because three shared map setups, a temporary scene on Map59,
the return palette and two separate Zynk roles affect the same journey. Acceptance ends at
the first ordinary Battle38 action menu, with separate local service, castle and revisit cases.
The [Battle36 research](../../../docs/research/chapters/moun-nazca-grans/battle36-outcomes-and-galam-return.md)
describes the earlier return. The following source owners supply the late Galam visit.

**Confirmed:** The registered USA retail input is 2,097,152 bytes, SHA-256
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`. The checked canonical map
import and the sources below use SF2DISASM commit `c834c652b6862bc5679fd7f69a38a7093206efc6`.
Each map’s `pointertable_530` selects its entity, interaction, zone, description, item and init
sections. The compiler consumes the inherited layout and item tables, including Galam’s F999 gate
copies and the two F611 drawbridge copies.

| Map | Pinned behavior |
| --- | --- |
| [16, Galam Castle and town](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map16) | Eighteen actors have eighteen interaction rows. The item and weapon merchants select stocks 29 and 14. The priest and Caravan use their usual menus. The hole’s entity callback silences speech and clears the name operand to Bowie before texts 423 and 4082. The nine descriptions cover shelves, well, signs and hole. The default zone, default item callback and initializer return. The north exit leads to Map66 and the south exit to Map18. |
| [17, Galam interiors](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map17) | Four actors include a soldier already outside the playable area. Three named conversations provide texts 3503–3504, 3506 and 3509. The description, zone, item default and init are empty returns. Doors and stairs retain the source destinations, including same-map transfers. |
| [18, drawbridge](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map18) | The F530 setup declares Geshp, Odd Eye, Zeon and OBJECT1 in order. It retains the paper description, empty default interaction and item return, both gates and the paired stairs. With F920 clear, the initializer calls `cs_612BE`, sets F920 on return, then moves 128 and 130 out. Held F920 jumps directly to those move-outs. At Y22, F76 gates `cs_6143C`, followed by clear F76 and set F921. Neither operation changes joined F26 or active F58. |

**Confirmed:** The Map59 load in `cs_612BE` replaces the displayed field while retaining the
drawbridge actors. The scene hides the party, uses the half fade, presents 3681–3698, moves and
animates the speakers, and waits before calling `csub_61426`. The helper copies 16 longwords
(64 bytes, 32 color words) starting at PALETTE_1_CURRENT to PALETTE_1_BASE. It then returns to
the caller, which posts the warp to Map18 (9,10) Down. The exploration loop compares base and
current colors 2 and 3 after map init. Special map actors use a dedicated physical slot and
advance the logical NPC index without consuming the next ordinary physical slot.
[Initializer and helper](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map18/mapsetups/s6_initfunction_530.asm) ·
[Zynk’s script](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map18/mapsetups/scripts.asm) ·
[Entity allocation](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/map/mapfunctions.asm) ·
[Exploration loop](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/gameflow/exploration/explorationfunctions_2.asm)

## Managed readback

**Confirmed:** `OpeningNewGameReader` and `DisplayCatalogReader` admitted the candidate and the
byte-identical canonical pair using the world’s own opening inputs, main scenes and paired zh-CN catalog. The [session cases](../../tests/Sf2.Remake.Engine.Tests/GalamReturnTests.cs)
use controlled field starts. Each crossing on the connected route uses ordinary movement. F530,
F663, F611, F999 and the Red Baron completion F537 remain held.

| Observed session | Result |
| --- | --- |
| Connected, following Zynk | From Map77 (31,62), South scrolls to Map66 (31,1). The north gate at (32,5) leads to town (45,1). The party walks through the open gate and town to the south exit at (26,31). On Map59 logical 130 resolves to Zeon, sprite 251, physical slot 47. Logical 131 takes the ordinary slot immediately after Odd Eye. The scene uses the prepared rumble cue. The session reads all 18 Chinese lines with their speakers, including Odd Eye at (13,10) after Geshp moves out. |
| Same session, return fade | At the script warp, current and base control colors match the actual half-dark terrain entries 2 and 3. The immutable resource retains its original palette. The seven darkening services use the copied terrain words and the represented actor offset of −2 as their baseline. The final service reaches black. The rebuild restores the ordinary bridge palette and both init-tail move-outs. |
| Same session, bridge and Geshp | At Y22, following Zynk speaks line 879 before F76 clears. His movement, nod and hide finish, F921 is set and F26 stays clear. The party walks to Y29 and arrives at Map66 (31,9). Its next South triggers Geshp. Lines 3003–3011 play before the first movement selection. Confirm opens ActionChoice. Joined/active rosters, carried equipment, gold, item custody and the Roft refuge reach the battle. |
| Other bridge visits | First F920-clear entry without a following Zynk still plays the audience and returns a free step. Held F920 skips the audience and keeps the init move-outs. Y22 with F76 clear returns control without line 879 on both pre-departure and already-completed histories. A joined Zynk retains membership. Walking north through the bridge exit returns to town and a further ordinary step. |
| Local town and castle | Talk resolves the young man’s two lines and the hole’s two speakerless lines with Bowie's name. Search selects the History of Galam shelf. Both source shop inventories open and close, and the Caravan returns control with the held property. The church returns to the Roft refuge on ordinary exit and after a save offer. Only successful Record publication updates the refuge to Map16 (27,7) Up. The throne-room door crosses to Map17 (11,8) and back. The early F663 entry also remains usable. |

The managed palette model represents the indexed terrain bank, two exploration control words and
one actor offset. An ordinary warp with a scene palette, a script warp without a copy, and one
with a changed scene after the copy still fail admission. The original 64-byte loop and the
managed fade observations have different evidence boundaries. [Palette behavior cases](../../tests/Sf2.Remake.Engine.Tests/ScenePaletteTests.cs)

**Unknown:** Native palette banks and timing, inherited saves, natural whole-battle outcomes,
travel from Roft without a controlled start and the other regional frontiers remain outside
these observations. The [publication owner](campaign-ending-publication.md) gives the canonical
readback, save compatibility and rollback procedure.

## Reproduce the runtime candidate

Use the retained composed Battle00 terminal candidate as `$base`, its paired opening data,
the registered canonical map import as `$canonical`, and the pinned checkout as `$upstream`.
The [producer](../../../src/sf2tool/remake_galam_return_content.py) uses inherited prepared media
and the registered full-text Chinese source and names. It adds no extracted media.

Preflight measured 258 input files and 660,191,491 bytes with over 19 GiB free. The plan reads
the pinned sources and traverses the world/program graph once, then copies the inherited files
in bounded streams. Runtime and I/O scale with input and selected output bytes. Peak producer
memory includes the decoded world and canonical import. Reserve one candidate of at most 700 MiB,
16 MiB metadata growth and 1.25 GiB total additional allocation including build, caches and logs.
Run SDK and consumer processes serially in 2 GiB Jobs. Reassess before new media or a larger run.

```powershell
. ./local/private-inputs.ps1
# Select the task's own uv environment/cache, TEMP, NuGet directories and build outputs.
uv sync --locked
uv run --locked sf2 rom verify
$fullText = Join-Path $env:SF2_SHARED_INPUT_ROOT 'sources/localization/v1/full-text'
uv run --locked python -m sf2tool.remake_galam_return_content --base $base --canonical $canonical `
    --upstream $upstream --corpus "$fullText/source.jsonl" --names "$fullText/names.zh-CN.jsonl" `
    --output "$task/produced/candidate" > "$task/producer-receipt.json"
```

Copy the receipt beside the candidate and move their parent to a new task-owned readback directory.
Check that the producer path is absent. With the [locked SDK](../development-and-verification.md#locked-net-workflow),
restore Engine.Tests, the actual Godot adapter and PrivateAdmission in locked mode, then build Release.
Use the original lock-matching NuGet archives. Godot.NET.Sdk sets its own output paths even with
`--artifacts-path`. For isolated adapter builds, pass a task-local `DirectoryBuildPropsPath` that
imports `remake/Directory.Build.props` and sets `BaseOutputPath`, `OutputPath`,
`BaseIntermediateOutputPath` and `IntermediateOutputPath` under the task root for
`Sf2.Remake.Godot`. Use that property on both restore and Release build. Set `SF2_PRIVATE_GALAM_WORLD` to the relocated candidate
and run the following filters from `remake/` through the bounded SDK launcher. Select the same
artifact root for restore, build and test.

```powershell
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$tests = 'tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj'
$filter = 'FullyQualifiedName~GalamReturnTests|FullyQualifiedName~ScenePaletteTests'
& $env:DOTNET_BIN test $tests --no-restore --no-build -c Release --artifacts-path $build --filter $filter
$env:SF2_PRIVATE_BATTLE38_WORLD = $env:SF2_PRIVATE_GALAM_WORLD
& $env:DOTNET_BIN test $tests --no-restore --no-build -c Release --artifacts-path $build `
    --filter 'FullyQualifiedName~MarkedSouthernStepArmsGeshpAndPlaysTheOpeningBeforeFirstControl'
```

**Confirmed:** The successor has 258 members and 660,264,509 bytes, a net gain of 73,018 bytes.
The world is 105,412,975 bytes and the catalog is 352,692 bytes. Deep comparison removes just the
three appended variants, 34 reached programs, nine new pinned source records and 43 appended
world-text translations. The two inherited documents then compare equal, including the complete
presentation and all encounter transports. All other 256 members compare byte-for-byte, including
the separate Battle01 opening input. The reader admits all 45 encounters. No profile write is
required for church publication in the session case.

The original north-gate refusal was reproduced against the retained pair. Compiling the complete
late setup exposed a second refusal at the special map actor. After that admission, the first
connected audience ended at `full-fade-state/story.display` because warp-out rejected its active
half-dark bank. The targeted replays cover both corrected boundaries. Local verification also
corrected an early regression start missing prison wake-up F660 and a test operand that looked
for the audio timer on music progress instead of the selected cue binding. Main-gate retains the accepted candidate and its producer receipt
as the source of the canonical byte comparison.
