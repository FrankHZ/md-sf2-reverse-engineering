# Sealing Zeon and returning to Granseal

**Confirmed:** From a local F543 Map59 start at (12,11) Up, the paired private reader
and GameSession play the complete scene in source order. Bowie carries Elis out of
the tower. After the two-year narration the party returns to ordinary Granseal at
(56,3) Down and accepts a south step to (56,4).
[Session cases](../../tests/Sf2.Remake.Engine.Tests/EndingReturnTests.cs) ·
[Zeon victory and the F543 admission](battle43-zeon.md#zeons-aftermath-and-ending-admission)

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

## Granseal events and next boundary

The selected F543 setup carries 27 ordered event declarations. Five external
warps retain source-indexed frontiers (castle, west exit and three tunnel markers).
Four CURRENT warps retain their source destinations. Each of the fifteen resident
routes and the X2 zone has its own named frontier. The entity and zone defaults
return. The 17 search descriptions and chest/other-item tables compile from the
F543 source. Resident interactions, X2, castle and bedroom, kiss, credits,
completion storage and the bonus encounter remain beyond this return.
[Granseal epilogue evidence](../../../docs/research/chapters/final-confrontations-ending/granseal-epilogue-and-castle-admission.md)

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

The final 252 files total 597,103,615 bytes, up 16,301,472. Of the 251 inherited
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
