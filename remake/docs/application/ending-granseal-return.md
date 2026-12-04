# Sealing Zeon and returning to Granseal

**Confirmed:** From a local F543 Map59 start at (12,11) Up, the paired private reader
and GameSession play the complete scene in source order. Bowie carries Elis out of
the tower. After the two-year narration the party returns to ordinary Granseal at
(56,3) Down and accepts a south step to (56,4).
[Session cases](../../tests/Sf2.Remake.Engine.Tests/EndingReturnTests.cs) ·
[Zeon victory and the F543 admission](battle43-zeon.md#zeons-aftermath-and-ending-admission)

From separate ordinary town starts, Bowie can talk to residents, meet the west guard
and accept or decline Astral's invitation. The invited party enters Castle2F at
(26,30) Up. From that local arrival the council candidate plays the audience,
returns control in the same room and selects a different population on a later visit.
[Castle invitation](#granseal-residents-and-the-castle-invitation) · [Royal council](#the-royal-council)

## What the player sees

The eleven Map59 declarations include Peter, Lemon, Elis, Astral and Galam. Galam's
recovery and seizure of Elis precede the change to sprite 163 on his original slot.
Lemon's temporary sprite 186 gives way to his live ally appearance. During the jewel
retaliation the first jewel loses its alias. After Lemon and Galam leave the field,
the working layout at (10,3) holds the second 7×4 copy from (20,39). The first copy
came from (12,39). Elis's registered portrait holds its closed eyes and mouth at
text 3853. Mitula speaks, appears at (13,7), and takes the other jewel. Bowie
changes to carry sprite 174 as Elis disappears. Peter follows Bowie and Astral
follows Peter during the evacuation. The tail starts with quake 5 and a 50-tick wait.
[Original scene and actor identities](../../../docs/research/chapters/final-confrontations-ending/zeon-aftermath-and-granseal-return.md)

Ordinary text reveal and acknowledgement consume all 150 requests, 3760–3909.
Each open window supplies its speaker or narration, and each catalog lookup resolves
in zh-CN with no fallback or missing name. The session requests music 7/CA, 36/CD,
15/C0, 14/CF and 6/CC in that order. The managed finite-cue selector resolves
spell cast 77/C6, lightning 82/BD, falling 88/BD, rumble 93/BD, Prism laser
108/CB and blast 114/CB. Timers are hexadecimal. These observations cover managed
requests and mounted resources. Native playback and hardware timing remain **Unknown**.

The scenery load selects Map3 and retains the old slots. Reset zeroes the working
layout and block zero. Reload keeps that layout through narration 3908 and the
question at 3909, spoken by Woman 136 (sprite 195). The tail clears F384 and F385
in order, resets the 30 ally records and posts Map3 (56,3) Down. Bowie regains his
live sprite, his HP and MP refill, and reserve Lemon recovers his full HP. Party
membership and active order, equipment, EXP, kills, gold, depot/deals and the Map56
refuge survive.

Ordinary rebuild installs the 15 Granseal declarations. Man 136 (sprite 194)
starts at (23,27), Astral 138 at (42,9), and allies 1–4 appear among the townspeople.
An independent visible town start with F609, F506 and F543 selects the same F543
population, returns from the empty initializer and accepts the same south step.
F640 was clear in both cases. The existing ordinary map switch still uses F640.

## Recovery of a fallen reserve

A controlled start can carry a fallen ordinary ally whose stored current AGI differs
from fresh calculation. The long regression uses joined, reserve Sarah at zero HP
with base AGI 100 and current 102. A different holder's Quick Chicken can raise
current AGI above the base cap. The earlier victory recovery excludes a zero-HP
nonimmortal. The sealing scene has no equipment or growth service before its reset.
[Field growth and refresh rules](../domain/permanent-growth-items-design.md) ·
[Outcome eligibility](../../src/Sf2.Remake.Application/Gameplay/Sf2/Sf2OutcomeReturnPolicy.cs)

**Confirmed:** At `cs-62658:28`, the full-party reset restores Sarah's HP and MP,
clears silence and preserves poison. Her base AGI stays 100 and the explicit
current value clears. Instruction 29 posts the ordinary warp. For each eligible
actor the validator accepts the original carried record or the existing
`RefreshStats` normalization after its independent HP, MP and status checks.
Permanent growth, equipment, accounting and all other carried fields still compare
in full. A living-only reset preserves an ineligible actor's current override.
[Recovery guard](../../src/Sf2.Remake.Application/Runtime/Exploration/IOutcomeReturnPolicy.cs) ·
[Recovery behaviors](../../tests/Sf2.Remake.Engine.Tests/PartyRecoveryContextTests.cs)

The original private regression at `eeb1ee3a` reached 3909 and reported
`battle-policy-failure` (`sf2-outcome-return: party-recovery`) at the reset.
Removing only the current override from that input allowed the warp. On the
corrected validator, the original AGI 100/102 case completes the return on the
same candidate. The recovery-policy cases reject an arbitrary current AGI, a
changed base AGI and a refresh applied to an ineligible ally.
[Stat refresh](../../src/Sf2.Remake.Domain/Battles/State/BattleStartInput.cs)

## Granseal residents and the castle invitation

**Confirmed:** In the epilogue candidate, all fifteen F543 resident rows and the X2
zone call their source programs. The 27 event declarations retain their order, including
the returning defaults, four CURRENT warps and five external frontiers (Y1 castle,
west exit and three tunnel markers). The setup carries its 17 search descriptions and
chest/other-item tables. In ordinary Talk the woman at (4,10), worker at (10,23)
and centaur at (45,18) address Bowie through their own entity callbacks. Their lines
resolve the leader, Lemon and Chester respectively in zh-CN. Bowie can walk away.
[Granseal epilogue evidence](../../../docs/research/chapters/final-confrontations-ending/granseal-epilogue-and-castle-admission.md) ·
[Managed sessions](../../tests/Sf2.Remake.Engine.Tests/GransealEpilogueTests.cs)

Talking to Woman 135 plays 3915–3918. Bowie ends at (25,28) facing up. Man 136
walks to (25,27) and faces right, and the woman faces left. She jumps twice.
Bowie then faces the man and can hear his separate 3930–3931 conversation.
A west step from (3,25) onto X2 brings Guard 137 to (1,25) facing Bowie.
After 3912–3914 Bowie can step east. Both interactions preserve the story flags.

Astral asks the player to visit the king in 3932–3933. No answers with 4034
and returns walking control. Cancel also preserves an already held F981 and F89.
Yes answers with 4033, sets F981 and starts the escort. Astral steps down.
Bowie, Kazin, Sarah, Jaha and Chester gather in order at (42,10). Bowie, Kazin
and Sarah follow Astral, Jaha follows Kazin, and Chester follows Sarah.
Astral passes (41,14) and (35,17), reaching (29,1) before the queued warp.

Ordinary transfer places Bowie on Castle2F, Map19 (26,30) facing up. The
F543 initializer uses the 20 source declarations and the campaign's live party
appearance mappings. In the observed party May was joined and visible. Sheela and
Chaz were absent and hidden, with their entity aliases preserved. The Rohde
helper installs NPC sprite 170. In the retained invitation package `cs_62D0E` stops at instruction zero
with F981 set and F982 clear. The party keeps its joined and active lists, carried
items, gold, depot, deals and Map56 refuge.

## The royal council

**Confirmed:** With F543/F981 held and F982 clear, a local Castle2F start at
(26,30) Up plays the audience with the 20 F543 declarations. The camera follows
Astral. At (29,23) his route triggers the roof service. The active roof retains the
original 38×23 words at (2,32) and that rectangle is clear in the working layout.
The camera settles at (24,5) before Astral introduces Bowie to the king.
[Source sequence](../../../docs/research/chapters/final-confrontations-ending/granseal-royal-council-and-chamber-admission.md) · [Managed sessions](../../tests/Sf2.Remake.Engine.Tests/GransealCouncilTests.cs)

With May present, all 43 text requests from 3967 through 4009 resolve in zh-CN
with their scene speakers and party names. With F8 clear, Slade's 3985 leads
directly to Higins at 3987. With F8 held, May speaks 3986 before the same
continuation. As Sarah leaves, Chester turns left, up, right, down and left again
under the source action's backward branch. His next script replaces the rotation.
Sarah's physical slot is hidden and her alias removed by 3993. Kazin answers
Chester at 3994 and 3996. By Chester's 3997 Kazin's slot is
hidden and his alias is gone too.

After Astral's final line, the initializer sets F982 and then clears the temporary
list of exploration slots. Bowie still stands at (29,10) Up in the same F543
population, facing Astral at (29,9). Ordinary Talk now dispatches Astral's F982
callback and plays 4009. A south step takes Bowie to (29,11). The roof, surviving
aliases and physical slots persist. The party keeps its joined and active lists,
actor records including HP, MP and equipment, gold, depot/deals and Map56 refuge.
A separate authored session exercises the slot rule with a live follow action
and with a replacement motion. Hint and Interact agree in both states.
[Slot-list behavior](../../tests/Sf2.Remake.Engine.Tests/FieldCurrentEntitiesTests.cs)

A fresh visit with F982 and F981 held selects 18 declarations, with Sarah and
Kazin absent from the rebuilt cast. That initializer requests Town music and
fades in from black to walking control. A separate clear-F981/clear-F982 start
uses the 20 declarations and also takes its music/fade return. Both setups
publish the source entity events (16 and 19 rows including defaults), returning
zone, search descriptions and item tables. All seven exits, including the
southern town exit and the Map20 stairs, remain explicit frontiers for these
two setups. The chamber, kiss, credits, cold continuation and native presentation
remain **Unknown** here.

## Reproduce with the paired private world

Use the [Battle43 aftermath candidate](battle43-zeon.md#reproduce-the-ending-admission-candidate)
as `$base`, including its own `opening-inputs`. Use pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`, the registered canonical map import,
the prepared retail-v1 library at product-assets revision
`bae351a75fe36d1675877ef6af36e4b0ba6cc317` and the registered full-text source
and names. Select a fresh absolute `$scratch` under this worktree's ignored
`local/`. Budget 1.8 GiB there, including a failed predecessor if needed. The
producer reads and copies O(package bytes). The new 16,130,132-byte WAV fits the
caller's 24 MiB growth allowance. [Producer](../../../src/sf2tool/remake_ending_content.py)

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_ending_content --base $base --upstream $pinnedSource `
    --canonical $canonical --library $library --corpus "$fullText/source.jsonl" `
    --names "$fullText/names.zh-CN.jsonl" --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Ending candidate preparation failed' }
```

The sealing candidate's 252 files total 597,103,615 bytes, up 16,301,472. Of the 251 inherited
relative paths, 249 compare byte for byte. Only `world.json` and `world.zh-CN.json`
change. The sole added member is `audio-0e-cf/command-0e-timer-cf.wav`, identical
to the registered file. The world replaces the ending frontier with 1,456
instructions, including the portrait hold at 991, and adds 25 program definitions
including the 31-instruction tail. It adds one setup, one walking sprite, one
music binding and two source paths. The paired catalog adds 150 translations and
reuses its names. All other maps, setups, routes, encounters, programs and media
retain their prior values. Formal selection ends at Battle31. Moun EntrySkip
retains its independently qualified scope.

Use the [locked Release build](../development-and-verification.md#locked-net-workflow)
of Engine.Tests and the actual adapter with task-local feed, packages, TEMP and
artifacts. From `remake/`, run the two readers in separate serial 2 GiB jobs.
The candidate supplies every input to these cases.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_ENDING_WORLD = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_BATTLE43_WORLD = $env:SF2_PRIVATE_ENDING_WORLD
foreach ($filter in 'FullyQualifiedName~PartyRecoveryContextTests',
                    'FullyQualifiedName~EndingReturnTests',
                    'FullyQualifiedName~SeenOpeningKeepsTheUnlockDuringOrdinaryZeonEntry') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Private session failure in $filter" }
}
```

### Reproduce the castle invitation

Use the retained sealing candidate above as `$base`, including its paired
`opening-inputs`, and choose a fresh worktree-local `$scratch`. The producer
reads the same registered sources, copies the package once and uses a 16 MiB
growth limit. The retained #2738 package's 252 files total 597,137,649 bytes (34,034 bytes
growth). Only the world and paired catalog change. The world replaces 16
callback bodies, adds 15 programs and mounts one Map19 setup. The catalog adds
3910–3941 and 4033–4034 and reuses the existing names and media.

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_ending_content --epilogue --base $base --upstream $pinnedSource `
    --canonical $canonical --library $library --corpus "$fullText/source.jsonl" `
    --names "$fullText/names.zh-CN.jsonl" --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Epilogue preparation failed' }
```

From `remake/` with the locked Release Engine.Tests build, run the local
epilogue and its adjacent F609/F506/F543 town-selection case in separate
serial 2 GiB jobs. Each case uses ordinary map setup and the paired reader.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_GRANSEAL_EPILOGUE_WORLD = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_ENDING_WORLD = $env:SF2_PRIVATE_GRANSEAL_EPILOGUE_WORLD
foreach ($filter in 'FullyQualifiedName~GransealEpilogueTests',
                    'FullyQualifiedName~EndingSetupWinsOverBothEarlierGransealPopulations') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Epilogue session failure in $filter" }
}
```

### Reproduce the royal council

Use the accepted invitation candidate as `$base`, with its own `opening-inputs`.
Use the same registered source, library, canonical import, source text and names
as above. Choose a fresh worktree-local `$scratch` and run from the repository root.

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $scratch | Out-Null
$candidate = Join-Path $scratch 'candidate'
uv run --locked python -m sf2tool.remake_ending_content --council --base $base --upstream $pinnedSource `
    --canonical $canonical --library $library --corpus "$fullText/source.jsonl" `
    --names "$fullText/names.zh-CN.jsonl" --output $candidate > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Council preparation failed' }
```

From the retained invitation package, the resulting 252 files total 597,220,643
bytes. The world and paired catalog change. The other 250 files compare byte for
byte. The world adds 38 programs and replaces the council entry and three
initializer continuations. The catalog adds 77 translations and reuses its
existing names. The candidate carries all 43 encounters and earlier setup bodies.

Use the locked Release build and task-local SDK paths described above. From
`remake/` run the council and adjacent town readers in separate serial 2 GiB
jobs. The town case uses the same council candidate.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_GRANSEAL_COUNCIL_WORLD = (Resolve-Path -LiteralPath $candidate).Path
$env:SF2_PRIVATE_GRANSEAL_EPILOGUE_WORLD = $env:SF2_PRIVATE_GRANSEAL_COUNCIL_WORLD
foreach ($filter in 'FullyQualifiedName~GransealCouncilTests',
                    'FullyQualifiedName~DecliningOrCancellingAstralPreservesTheInvitationAndTownControl',
                    'FullyQualifiedName~FieldCurrentEntitiesTests') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Session failure in $filter" }
}
```
