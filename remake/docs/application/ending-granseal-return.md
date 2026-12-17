# Sealing Zeon and returning to Granseal

**Confirmed:** From a local F543 Map59 start at (12,11) Up, the paired private reader
and GameSession play the complete scene in source order. Bowie carries Elis out of
the tower. After the two-year narration the party returns to ordinary Granseal at
(56,3) Down and accepts a south step to (56,4).
[Session cases](../../tests/Sf2.Remake.Engine.Tests/Ending/EndingReturnTests.cs) ·
[Zeon victory and the F543 admission](battle43-zeon.md#zeons-aftermath-and-ending-admission)

From separate ordinary town starts, Bowie can talk to residents, meet the west guard
and accept or decline Astral's invitation. The invited party enters Castle2F at
(26,30) Up. From that local arrival the council candidate plays the audience,
returns control in the same room and selects a different population on a later visit.
From the post-council castle, Bowie can take the royal stairs, explore the chamber
and return. The Minister gives two hints, and Elis responds in her sleep. A local
bedside visit reaches the [choice, picture and credits entry](#the-bedside-choice-and-picture).
[Castle invitation](#granseal-residents-and-the-castle-invitation) · [Royal council](#the-royal-council) · [Chamber](#exploring-the-royal-chamber)

## One party from the tower through credits

**Confirmed** in one managed [GameSession](../../tests/Sf2.Remake.Engine.Tests/Ending/InheritedEndingJourneyTests.cs)
with the [marked tunnel roles](campaign-ending-publication.md#marked-tunnel-build). The production reader verified
`campaign-ending-tunnel-original-v1` against the registered base pin, with an empty Mod list.
The paired Chinese catalog resolved the bedside prompt. The only prepared state is Map60
(8,52) Up, with seeds 123/456, 21 joined allies, 12 active and the Map56 refuge.
`Tower` specifies the full local inputs. The [campaign flags](../content/campaign-flags-late-campaign.md#the-force-sword-and-devils-head)
include Lemon's join and following, Zynk's departure, sword receipt, the opened gate and
completed Battle41. No compatible disposable tower save was identified. Earlier travel,
recruitment, growth and save history are controlled assumptions.

| Action or handoff | Observed in the same session |
| --- | --- |
| Walk north with F999, F442 and F443 | Galam's 18 lines lead to movement input with F492. Bowie recovers from 63 HP and 2 MP to 80 and 8. Reserve Lemon goes from 1 HP to 72. Fallen Sarah stays at zero HP and MP. |
| Use `DebugWinBattle` at each first controllable turn | The same 12 allies deploy twice. Galam's 41 lines and final nod lead to the F443 write, clear F442 and set F542. Map59 queues the warp before selecting Zeon. F493 precedes the second victory. Zeon's defeated hook and aftermath post Map59 (12,11) Up. The remaining follower flags F67/F70/F71 clear. Settlement clears F443 and sets F543. |
| Follow the F543 initializer through lines 3760–3909 | The sealing tail clears both jewel flags (F384/F385). Sarah recovers to 11 HP and 10 MP with poison and 37 EXP intact. Walking resumes on Map3 at (56,3). |
| Descend the house stairs, cross town, enter the school and accept Astral's invitation | F981 leads into Castle2F at (26,30). The council sets F982 and returns control at (29,10). Both sets of royal stairs and the Minister's two hints lead to (19,53) with F983/F984. |
| Step north and confirm Yes at 4014 | All 64 picture passes finish. All 222 staff records and the 21 portraits finish in the same roll. The portrait sequence matches the live joined list, including the nine reserves. Credits return to the chamber zone, whose continuation advances from 8 to 9 as the finale wrapper starts Piano. |

At the handoffs the test compares all 30 carried records, including packed items and
equipment, spells, growth and battle accounting. Peter keeps the Force Sword and reserve
Lemon keeps the Sky Orb. Gold stays at 1,778, with drop bit 18, deal 97, two units of depot
item 0 and the refuge intact. No roster, warp, flags or program entry are supplied after start.

The run stops at the finale call. [Castle playback](ending-castle-finale.md),
[completion after a cold read](ending-witch-design.md#verified-remake-boundary) and
[Battle00 outcomes](battle00-terminal-design.md#connected-verification) retain their own
evidence. Natural victories, campaign save continuity and hardware timing remain **Unknown**.
The [native credits boundary](ending-credits-design.md#verified-remake-boundary) is unchanged.

### Reproduce the inherited ending

Use the [controlled launch and locked Release build](../development-and-verification.md#locked-net-workflow)
of Engine.Tests with the registered media and an absolute `$artifacts` directory. From the
checkout root in that shell, run the filtered case alone under the same 2 GiB Job limit.
Require one pass and zero skips.

```powershell
$PSNativeCommandUseErrorActionPreference = $true
$media = & uv @('run','--locked','python','-m','sf2tool.remake_media_selection') | ConvertFrom-Json -AsHashtable
foreach ($key in $media.Keys) { [Environment]::SetEnvironmentVariable($key, $media[$key], 'Process') }
$env:SF2_PRIVATE_INHERITED_ENDING = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
Push-Location -LiteralPath remake
try {
    & $env:DOTNET_BIN @('test','tests/Sf2.Remake.Engine.Tests','-c','Release','--no-restore','--no-build',
        '--artifacts-path',$artifacts,'--filter','FullyQualifiedName~InheritedEndingJourneyTests')
} finally { Pop-Location }
```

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
zone, search descriptions and item tables.

## Walking to the castle

**Confirmed in managed play** for [#3076](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3076).
The [village default](campaign-ending-publication.md#marked-village-build) blocks the castle
**before Astral's invitation**. Follow the [session route](../../tests/Sf2.Remake.Engine.Tests/Ending/EpilogueCastleTests.cs)
from home (56,3) to Map3 (29,2) with F543 held and F640/F981/F982 clear. With
`VoyageModJourneyTests.Read(false)`, the reviewed village pins and empty Mod list,
North against working word 0x1015 yielded Unavailable at (29,2). Acknowledge and
South reached (29,3). A controlled start south of the hall at Map19
(26,30) with F981–984 held gave the same failure after South then North.

The [epilogue producer](../../../src/sf2tool/remake_epilogue_content.py) reuses
[Map3 row 0](../../../docs/research/chapters/final-confrontations-ending/granseal-epilogue-and-castle-admission.md#west-side-restriction-and-all-nine-warp-rows)
at $978F0. From home the same North entered Map19 (26,30) Up. Leave, walk back
in and take the stairs. The Minister at (27,51) blocked the bedside and asked
for Astral (3944). Retracing the stairs and south exit reached town with F981/F982
clear. Walking to school and accepting 3933 started the escort, then the council
at 3967. From (29,10) the royal route passed the Minister, set both hints and
reached choice 4014.

The [hall positions](../../../docs/research/chapters/final-confrontations-ending/granseal-royal-council-and-chamber-admission.md#who-can-reach-the-south-exit)
correct the original risk estimate. Three South inputs from (29,10) stopped at
(29,12) in the retained 20-actor setup. The west tower approach in
[#3077](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3077)
also starts on this side. Only the controlled south-side start demonstrated the
F982 round trip. It restored 18 declarations without Sarah, Kazin or dialogue,
kept both hints and allowed walking to (29,14). West, North and East were
blocked there. The same three actors occupied the passage with F26 clear.
Setting all three reserves to zero HP in a separate rebuilt visit also left it
blocked. With F640 held the switched exit remained unavailable.

### The west tower guard

**Confirmed in managed play** for [#3077](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3077).
Start the [west tower case](../../tests/Sf2.Remake.Engine.Tests/Ending/EpilogueCastleTests.cs)
on Map20 (23,38) with F543 and F981–984 held, F640 clear. North returns to
Map19 (23,3) Left. Walk West 5, South, West 13, North 2, East to Map20 (6,37).
West twice reaches (4,37). With the reviewed village default and empty Mod list
(`VoyageModJourneyTests.Read(false)`) or the [castle-only producer](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/4db7aa22f0e3e037cb7f6e36b74390e195df66a3/src/sf2tool/remake_epilogue_content.py),
West toward (3,36) yielded Unavailable. After acknowledgement both the live session
and a serialized field snapshot restored at (4,37) allowed East to (5,37).

The [selected epilogue build](../evidence/epilogue-publication.md) takes that step to Map21 (3,16) Right. Its
[original F543 setup](../../../docs/research/rom-story-data-consumers.md#epilogue-exits)
plays Town and fades in from black. East reaches (4,16). The fixed guard at
(5,16), sprite 206 facing down, blocks another East. Talk selects entity 128.
Both 568 and 569 bind that speaker and resolve in English and zh-CN. The
window closes. West from (4,16) takes the party back to Map20 (3,36) Right.
East reaches (4,37) with the initial flags intact. The same return passed from
a cold field snapshot after Talk. No route beyond the guard was exercised.

### Reproduce the unselected castle route

To reproduce the unselected case, use the [preselection tests](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/1cfdc458a7e529f008b41fad074fea24b9e55b16/remake/tests/Sf2.Remake.Engine.Tests/Ending)
at `1cfdc458`. Current tests read the [registered release](../evidence/epilogue-publication.md#independent-readback).
Use the [locked workflow](../development-and-verification.md#locked-net-workflow)
and [serial 2 GiB Jobs](campaign-ending-publication.md#reproducing-the-readback).
Verify the registered USA ROM. Use the pinned checkout and registered canonical
map import, fresh ignored scratch and the reviewed village roles. From the checkout
root run the filter after a locked Release Engine.Tests build.

```powershell
uv run --locked python -m sf2tool.remake_epilogue_content --upstream local/upstream/SF2DISASM `
    --output "$scratch/candidate" > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Castle preparation failed' }
$env:SF2_PRIVATE_EPILOGUE_WORLD = (Resolve-Path "$scratch/candidate").Path
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
Push-Location remake
try {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter FullyQualifiedName~EpilogueCastleTests
    if ($LASTEXITCODE) { throw 'Castle session failed' }
} finally { Pop-Location }
```

All four cases passed. Compare every relative file against village gameplay plus
its separate catalog. Of 260 files, 259 matched byte for byte, including the
366,800 B catalog. Both guard translations already exist. The 660,646,710 B
bundle grew by 7,975 B (8,113 B over the castle-only candidate). Receipt growth
also includes the catalog. To recover structural equality in `world.json`, undo
the two F543 warp replacements (Map3 row 0 and Map20 row 3), restore their
removed stubs, and drop the appended Map21 setup, four programs and four source
paths. Earlier bodies retain the [guarded zone](campaign-optional-area-coverage.md#map21-and-map44-default-zone-reachability).
None of Map21's 4,096 layout words matched the zone marker.

For the castle-only comparison at `4db7aa22`, start on Map3 (29,2) before
invitation. Use the same party and `MitulaReturnTests.ColdRestore`
with each definition. Registered default, explicit @2 and the standalone candidate
(no composition) each restored its own serialized field snapshot and accepted movement.
Passing the other records to `SaveRecordRestore.Restore` rejected a different composition
in both directions between default and each alternative, and for @2 into the candidate.
These checks cover managed records only. See the [joint release](../evidence/epilogue-publication.md) for the selected identity and native Continue.

## Exploring the royal chamber

**Confirmed:** With F543, F981 and F982 held, an ordinary east step from Castle2F
(22,4) reaches the royal stairs at (23,3). Bowie arrives on Map20 at (23,37)
facing down. The F543 initializer places the Minister at (27,50) facing left,
requests Town music and fades in from black. The six physical residents include
Elis at (20,52), the Young Man, two Guards and the Maid. Walking back up from
(23,38) returns Bowie to the castle stairs. He can walk away and re-enter. The
south exit from Castle2F also returns control in Granseal at (29,2) with F640 clear.
[Castle and chamber admission](../../../docs/research/chapters/final-confrontations-ending/granseal-royal-council-and-chamber-admission.md) · [Managed sessions](../../tests/Sf2.Remake.Engine.Tests/GransealChamberTests.cs)

The (25,35) stairs take Bowie to (25,50) and back. CURRENT retains the residents
and both hint flags. In the original `ExplorationLoop`, the current-map branch
skips entity initialization and rejoins at `loc_25836` before the map initializer.
In the session the second hint turns the Minister down, then the return crossing
runs the held-F982 placement and turns him left again. Both ending Castle2F setups
bind the six Map20 destinations and the wildcard town exit with its F640 switch.
Map20 binds the six return rows and both CURRENT stair pairs in source order.
The [epilogue build](#the-west-tower-guard) also opens the west tower.
[Source interactions and warp tables](../../../docs/research/chapters/final-confrontations-ending/granseal-chamber-interactions-and-ending-kiss.md)

| Player input | Observed result |
| --- | --- |
| Talk to the Minister | With F982 clear he stands at (27,51) facing down and asks Bowie to find Astral (3942–3944). After the council he speaks about the kingdom and Elis (4010–4011). |
| Step onto an X26 zone marker | With F982 held and F983 clear, the Minister addresses Bowie by name. Lines 4009–4011 finish before F983 is set. Crossing again or crossing with F982 clear allows walking without the hint. |
| Step onto (27,52) | With F984 clear the Minister faces down and asks Bowie to kiss Elis (4012). F984 is set after the line. This also works with F981–983 clear. A repeat returns to input. |
| Talk to Elis | Her interaction opens portrait 30. During 4015 the eyes and mouth hold closed with automatic animation off. The window closes and Bowie can walk again. |
| Talk to the Maid or search the shelves | The Maid recognizes the leader in 4024–4025. Searching (17,36) returns the shelves investigation 427 with Bowie's name and the book description 4059. Both resolve in zh-CN and allow another step. |

The chamber carries six ordered descriptions, empty chest and other-item tables,
and the returning default item handler. These visits retain the party records,
joined and active lists, Force Sword, gold, item custody and Map56 refuge.
The retained chamber predecessor ends at `Map20_21F_ZoneEvent0`. The kiss
candidate extends that callback. The kiss candidate alone leaves the Map21 exit guarded.

## The bedside choice and picture

**Confirmed:** From a local F543 chamber start at (19,53) facing north, an
ordinary step opens 4014 with no speaker or portrait. No and Cancel return
through the zone, play the silent music command 32/C8 and restart Town 8/CB.
Bowie can step south and cross the marker again. Both branches preserve F89,
F983/F984 and the carried party. The authored cases exercise a held F89 with
both hints clear. The relocated private package resolves 4014 in Chinese.
[Managed cases](../../tests/Sf2.Remake.Engine.Tests/Ending/EndingKissTests.cs)

Yes releases the camera, plays finite Ending 41/C6 and runs the approach.
The facing refresh and animation-stop writes read Bowie's live HP. With HP
zero the motion still starts and reaches the picture. The unguarded NPC alias
and an older unguarded ally instruction both write their physical slot.
[Actor operands and palette service](ending-kiss-design.md)

The Godot window submitted a blank texture, partial fills and all 12,288 texels
on the same resource. The pass-48 request dimmed terrain, actors and frame
while the picture palette stayed intact. Terrain reached black during the next
hold. The final hold brought all three groups to black. Removal detached the
window and texture, leaving a black period-5 field. In the kiss-only package the map script
returns to the zone and calls its explicit `PlayEndingCredits:0` frontier. The session retained Ending and the zone's
credits-call continuation. Walking, confirming and opening the field menu
were unavailable during the reveal. The scheduled end of this local run was
an operator stop. Original timing, natural victory and cold continuation remain **Unknown**. [Window and source boundary](ending-kiss-design.md#the-private-picture-and-its-field-projection)

The native readback sampled these submitted draws on one 128×96 texture.
Tint values are linear modulation arguments encoded as RGB hex. The picture
column compares all sixteen uploaded palette slots with the installed palette.

| Elapsed step | Applied pass | Submitted texels | Terrain / actor tint | Picture |
| ---: | ---: | ---: | --- | --- |
| 0 (mount receipt) | 0 | 0 | White / white | Transparent |
| 2 | 2 | 384 | White / white | Original slots |
| 53 | 53 | 10,176 | dbdbdb / dbdbdb | Original slots |
| 82 | 64 | 12,288 | 6d6d6d / 6d6d6d | Original slots |
| 459 | 64 | 12,288 | 000000 / 6d6d6d | Original slots |
| 1330 | 64 | 12,288 | 000000 / 000000 | All zero |

**Confirmed:** In the extended private package the staff roll and joined-member portraits
run together after picture removal. When both finish the field remains black, credits return
and the zone calls `PlayIntroOrEndCutscene(-1)`. In the castle candidate the nonzero wrapper
plays Piano, stages the wordless court and companion procession, and returns to the zone’s
WitchEnd tail jump. The managed session stops at its first instruction with the field black.
[Castle finale](ending-castle-finale.md) ·
[Credits readback and reproduction](ending-credits-design.md#verified-remake-boundary)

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
retain their prior values. The formal selection at that earlier check ended at Battle31. Moun EntrySkip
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

### Reproduce chamber exploration

Use the retained council candidate as `$base` and the registered inputs above.
Produce into a fresh task directory, then rename the result before loading it.
The paired reader takes its opening inputs from inside that relocated candidate.

```powershell
. ./local/private-inputs.ps1
New-Item -ItemType Directory -Path $scratch | Out-Null
$produced = Join-Path $scratch 'produced'
uv run --locked python -m sf2tool.remake_ending_content --chamber --base $base --upstream $pinnedSource `
    --canonical $canonical --library $library --corpus "$fullText/source.jsonl" `
    --names "$fullText/names.zh-CN.jsonl" --output $produced > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Chamber preparation failed' }
Rename-Item -LiteralPath $produced -NewName candidate
$candidate = (Resolve-Path -LiteralPath (Join-Path $scratch 'candidate')).Path
```

The 252 members total 597,245,619 bytes, a 24,976-byte increase. Comparing against
the council base gives 250 identical files and two changed members. The world
adds the F543 Map20 setup, 21 reachable programs and five source rows, and changes
only the exit rows in the two ending Map19 setups. The catalog adds 13 translations.
All 43 encounters, earlier setups, assets and opening inputs compare equal.

From `remake/`, use the locked Release build and run each filter in a separate
serial 2 GiB SDK job. The council case also reads the relocated chamber candidate.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_GRANSEAL_CHAMBER_WORLD = $candidate
$env:SF2_PRIVATE_GRANSEAL_COUNCIL_WORLD = $candidate
foreach ($filter in 'FullyQualifiedName~GransealChamberTests',
                    'FullyQualifiedName~ReturningAndUninvitedVisitsUseTownMusicAndFadeStraightToInput',
                    'FullyQualifiedName~ClosedPoseSurvivesTextAndRepeatedOpenUntilANewWindowStartsAnimating') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Session failure in $filter" }
}
```

The first package inspection found raw text with no bound speaker. The entity
lines now use the interaction caller, and the zone lines use the Minister selected
by the source lookup. The first stair regression expected the second hint's facing
to survive map initialization. The corrected case observes both facing changes
and the retained physical residents. A structured comparison then caught missing
promotion appearances in freshly compiled population metadata. The F543 setup now
inherits Map20's admitted population policy, as its earlier setups do.

### Reproduce the bedside visit

Select the retained chamber candidate as `$base`. Use the same registered
source, library, canonical import and full-text files as the chamber producer.
Set `$registeredRom` to the registered US ROM. Prepare once in a fresh
worktree-local scratch directory and relocate the result before readback.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
if ($LASTEXITCODE) { throw 'ROM identity' }
$produced = Join-Path $scratch 'produced'
uv run --locked python -m sf2tool.remake_ending_content --kiss --base $base --rom $registeredRom `
    --upstream $pinnedSource --canonical $canonical --library $library --corpus "$fullText/source.jsonl" `
    --names "$fullText/names.zh-CN.jsonl" --output $produced > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'Kiss preparation failed' }
Rename-Item -LiteralPath $produced -NewName candidate
$candidate = (Resolve-Path -LiteralPath (Join-Path $scratch 'candidate')).Path
```

The 253-member candidate occupies 624,030,566 bytes, up 26,784,947 bytes.
The sole new file is the 26,763,384-byte Ending WAV. Of the 252 inherited
members, 250 compare byte for byte. The world (105,222,973 bytes) replaces
one callback, adds four programs and three source paths, and binds the image
and music. The catalog adds 4014. A structural comparison preserved all 76
maps, 43 encounters, names, previous programs outside the callback, resources
and opening inputs. A separate per-coordinate comparison checked every visible
pixel against the decoded ROM tile nibbles, all 16 words against the ROM
palette and all 64 positions against the pinned assembly table.

From `remake/`, after the locked Release Engine.Tests build, run the new and
neighboring cases in separate 2 GiB jobs. Each suite takes the opening inputs
and catalog from inside its own bundle.

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
$env:SF2_PRIVATE_ENDING_KISS_WORLD = $candidate
$env:SF2_PRIVATE_GRANSEAL_CHAMBER_WORLD = $base
foreach ($filter in 'FullyQualifiedName~EndingKissTests','FullyQualifiedName~GransealChamberTests') {
    & $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
        --artifacts-path $artifacts --filter $filter
    if ($LASTEXITCODE) { throw "Session failure in $filter" }
}
```

For the native check, build the current Debug adapter and import its project.
Set `SF2_PRIVATE_EXPLORATION_CONTENT` to the candidate's `world.json`,
`SF2_PRIVATE_BATTLE_SCENE_CONTENT` to its `main-scenes.json`,
`SF2_DISPLAY_CATALOG` to its `world.zh-CN.json` and the six opening input
variables to their matching `opening-inputs/*.json` files. Use the registered
Godot with the background, silent [debug launcher](../verification/debug-port.md#wire-contract-version-2)
and a fresh external run directory. Select zh-CN in the run settings.
The format-1 `--campaign-field` start has a declared local boundary, Map20,
entity-0 at (19,53), facing 1, speed 32, flags 0/1/2/3/4/7/8/11/28/32/39/80/89/399/543/981/982,
and text settings 2/0/0. Campaign initialization supplies the display and step
counter. Use `field up`, `story right`, `story confirm`, then `field down`
at restored input. Repeat `field up` and confirm the default Yes. Observe
`endingKiss`, the caller, display and audio until window removal and the named
credits stop. Earlier rejected starts identified a missing terminal-call link
and two unsupported controlled-input overrides. Their successful correction
kept the same candidate and ordinary zone entry.
