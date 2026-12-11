# Late Yeel return

[Issue #2809](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2809) ·
[Original evidence](../../../docs/research/chapters/moun-nazca-grans/late-yeel-chaz-and-lemon-recruitment.md) ·
[Accepted story design](../../../docs/design/synthesis/themes/story-progression.md#late-yeel-the-piano-chaz-and-lemon)

## Decision

**High** rigor. Entry, live setup, actor lifetime, working layout, recruitment, localization and
the final role selection affect the same player visit. Deliver Map5's two late variants together
as an additive successor to the selected campaign pair. An ordinary party returning after
Battle38 can walk in through either Map66 entrance, finish the local scenes, use local services
and Search, recruit Chaz and Lemon when eligible, and walk back to Map66. Early Yeel must remain
playable. The implementation ends at ordinary control after exit under the reported story
history. A different history can legitimately select an encounter on the return scan.

The minimum visit includes the first cliff scene and repeat pose, the piano and church scenes,
both usable stair directions, both F930 continuations, the resident and description rows, the
local pickups, church/shop service, and both recruitments. These are reachable parts of one visit,
with state changes that can affect the rest of the visit. An entry-only variant would leave
ordinary actions stalled after the original stop was removed. The visit consumes the existing
Map41 recruitment route and Map66 encounter arbitration as dependencies. Wider campaign progression,
global callback parity, altered or corrupt actor tables, and off-layout traversal remain with their
existing owners.

The private implementation and bounded observations below consume the registered canonical
map import and clean pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The player-selected Galam pair is unchanged and still lacks these two setup bodies.
Implementation review, independent relocated readback and formal publication are separate gates;
Issue #2809 remains open until the separately accepted publication.

## Selected inputs and failure

**Confirmed.** At base `90b2226d04738393e42b90f4e8f80565b29b5b3e`, the
[four-role selector](../content/metadata/selection.json) chooses gameplay
`campaign-ending-galam-v1`, display catalog `campaign-zh-cn-ending-galam-v1`, opening `hd-v1`
and entry `witch-v1`. Issue #2809 records Map66 (19,24) with F530/F538/F999 held and no battle
or story wait. Moving north to (19,23) requests Map5 (21,42) Up and stops at
`UnsupportedCapability / map-setup / ms-map5-flag530`. The second ordinary entrance is
Map66 (18,22) to Map5 (7,1) Down. Both warps are already in the selected world. The report's
preceding controller input remains **Unknown**.

Map5 already declares default → F650 → F530 → F28. The last held selector wins. The base
and F650 variant have bodies. F530 and F28 have selectors without bodies. F538/F999 describe
the reported history. F28 alone selects the F28 body. Keep the map's existing layout, tilesets,
area geometry, palette,
door/roof copies, F940 fresh-load copy, savepoint, and ordered warps. Preserve the default
and F650 bodies, including their Search and init. Preserve Map66's existing data.

## Source and runtime plan

| Surface | Confirmed static evidence and implementation requirement |
| --- | --- |
| Populations and callbacks | F530 has fixed Lemon, Chaz and NPCs 128–131 (priest, merchant, orb, object). F28 omits fixed Lemon and has its own init entry. Both use the same s2–s5 bodies. Load followers before the fixed rows. F71 independently declares Lemon and can suppress an otherwise duplicate fixed row. The compiler's current promotion seed would regress the selected dual-branch sprite rows for allies 2 and 12. Inherit the selected population definition for each late body, as the Galam producer does, and compile the late fixed actors separately. Resolve Chaz's sprite through the admitted ally class data. |
| Setup lifetime | [MapSetupSelector](../../src/Sf2.Remake.Domain/Maps/MapSetupSelection.cs) already implements last-held selection and [MapTransfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) selects target init even for a preserving warp. It retains the loaded population and working layout on CURRENT. Talk selects callbacks from live flags. Move and Search use the loaded body, which suffices for live F530 → F28 because both bodies share identical zone, item and description tables. Keep corresponding program and action references identical. Ordinary play does not cross back to an early setup by clearing story flags. |
| Cliff and repeated entry | F530 with F944 clear runs `cs_607DE` before setting F944. It can relocate the party even on a first north entry. Held F944 uses `cs_6060E` for the immersed pose. F28 starts after both branches. The shared tail checks the actual post-prefix position of main slot 0 (raw 1536,21888) and clear F942 for the underground scene. It then handles joined Chaz, the orb, the priest's F941 placement, F945 on held F28 and the F940/clear-F941 upstairs suffix in source order. Reuse raw-coordinate branching, action waits, camera/reload and quake. Lower the two position-only `MoveEntityOutOfMap` calls in Map5's late initializer through the typed `move-off-map` path. Keep the church's true hide of object 131 separate. |
| Talk and Search | Compile Lemon's direct line, Chaz's talk, priest, shop stock 29, orb and the empty default. The two orb handlers differ: Talk checks F28 before F945 and can return silently. Search checks F945 first and has a repeat Lemon line when F28 is clear. Preserve the two actual speaker paths and the Bowie name in the two-line hole branch. The in-memory pilot found one reachable `native-call` at `Map5_212_EntityEvent4` for the name-register clear. Bind that exact source sequence with the existing typed text/name fields and the Galam hole pattern. Bind Lemon's direct `txt 3483` to the event speaker, and keep the explicit Lemon speaker/portrait for the orb and description bodies. Verify what the reader and text runner project for each branch. |
| Piano, zone and stairs | Search from either admitted caller at (22,11) runs the description if F940 is clear. No/B plays the refusal and leaves the cell and flag clear. Yes plays Piano Theme, quake and rumble, copies (32,45) to (11,4) on the live layout and then sets F940. Held F940 returns silently as a handled search. Current lowering already emits typed `yes-no` and `copy-layout`. Fresh load applies the inherited F940 copy. Marked (11,8) admits church scene with held F940 and clear F941, then branches independently on F930 and records F941 after the continuation. The church scene does not perform the transfer. Walk through (11,4) ↔ (4,57) using CURRENT. Underground init checks F942 and exact coordinates before its own F930 branch. Preserve the working layout, entity slots and motion ownership when returning upstairs. |
| Search items and services | Inherit two chests, (15,48)/F196 and (24,60)/F197, and (24,26)/F134 from the shared map. Compile four late plain descriptions and both callbacks with `compile_search`. Use the existing layout-marker precedence, capacity handling and one-time custody. Confirm the selected s5 table has the empty default. Reuse the typed church and shop menus, including the priest's existing refuge Map5 (11,6) Up. Publish a disposable Record through the normal storage path before claiming a refuge change. Opening or leaving the menu alone does not change the refuge. Validate Continue and a subsequent step even if the active physical visit was preserved across a stair. |
| Recruitment | Chaz's talk commits F27 and normal active-capacity handling and installs the current follower at place 5. Fresh init moves joined Chaz out after the underground check. At the marked Y42 row, clear F28 and held F27 admit Lemon's scene. Join commits F28, the scene installs following, then its caller sets F71 and F945 after return. Next fresh entry selects F28 and avoids the cliff prefix. Join helpers require existing actor and start bindings and preserve live resources when already present. The selected static data has both start records and growth rows. Confirm actual reader deployment/start resolution, class/HP and capacity before treating this as sufficient. Neither join acquires the Force Sword or writes F930. |
| Exits | The ordinary north marker at Y0 returns to Map66 (18,21) Down; the south marker at Y43 returns to (19,24) Down. Preserve the two additional source warp-frontier rows with Y64 in the pair. In the selected layout (22,11) has marker zero and is approached by facing it from (22,12), so the piano callback needs Search and no off-layout warp. (11,4) has marker zero before the copy, while (32,45) carries the required warp marker. The Y64 records do not enter ordinary scope. |

**Inferred.** The typed operations and the mounted map support a content-first solution.
If ordinary traces show that serving a scene before recruitment requires a missing ally resource,
or that a preserved-body action source cannot survive an actual transition, fix the specific
shared owner using the failure and a focused behavior case. In particular, check actor 27's
pre-join HP/class guards and the F28 path with Lemon supplied by F71. F28 selection without
F71 is meaningful by itself. It does not imply allocation of a new actor for a later command.
Keep membership, live following and saved resources independent. The static original can resolve
missing aliases through physical slot 0. An engine error on a real supported history needs an
explicit resolution before release. An arbitrary missing-alias experiment is outside this visit.

**Unknown.** A full natural itinerary from Battle38, exact source timing/hardware presentation,
arbitrary interrupted script states and subsequent encounters for every carried roster remain
outside this bounded implementation. Disposable records from the visit have the observations below.
Observe the named player histories below in the remake. A new original capture is only needed if
a material source conflict cannot be resolved at the accepted evidence boundary.

## Producer and resource closure

[`remake_yeel_return_content.py`](../../../src/sf2tool/remake_yeel_return_content.py) is the narrow successor to
[late Galam](../../../src/sf2tool/remake_galam_return_content.py). Reuse its source identity
checks and the existing candidate helpers. Take explicit `--base`, `--canonical`, `--upstream`,
`--corpus`, `--names`, `--library` and `--output`. The base is a read-only joined view
of the current selected gameplay and paired catalog. Keep opening and entry pointed to the
current selected roles. For both late selectors compile Map5 with `eventMaps=[5]`,
`searchMaps=[5]`, `churchSavepointMaps=[5]` and all already admitted map IDs as potential
destinations. Register the two pointer tables, `s2_entityevents_530.asm`,
`s3_zoneevents_530.asm`, `s6_initfunction_530.asm`, `scripts_1.asm` and `scripts_2.asm`.
The map and Search compilers resolve s1/s4 from their canonical references. Check the s5 return
against source. Add only the variant bodies and their linked new programs. Reuse the already
linked warp frontiers. Keep source provenance for the newly consumed rows.

Use [OriginalPrograms](../../../src/sf2tool/remake_exploration_programs.py) for source lowering,
including Map5's scoped position-only calls, and
[field service lowering](../../../src/sf2tool/remake_exploration_services.py) for source-checked
speech/name operands if shared handling is needed. Use the current
[Content reader](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs) and
[program linker](../../src/Sf2.Remake.Content/Scenarios/ExplorationProgramLinker.cs). The
unmodified pilot produced 54 programs and 1,029 instructions across both builds, including the
two retained warp-frontier placeholders and two generic unmounted setup/input placeholders.
Successful compile of the variants does not require those two generic placeholders. Reject
any newly reachable unsupported operation starting at late init, input or an ordinary callback.
The inherited Y64 frontier programs are preserved outside that reachability gate.

| Dependency | Confirmed read-only result and successor delta |
| --- | --- |
| Layout and art | The selected world already contains Map5 and Map66 visuals, the Map5 base palette and both Town area music bindings. Field sprites 56/57 and their portraits 27/28, nonallies 172/173/192/193, and the Peter and adviser resources are already mounted. Retain existing base/HD resolver policy. No added terrain, sprite, portrait or menu payload is expected. |
| Battle and roster | Both start records already occur in the selected shared battle static data. Chaz starts WIZ 19 with the Mage Staff equipped. Lemon starts RDBN 19 with the Dark Sword unequipped. Growth rows and admitted equipment/search items exist in the base. Preserve all encounter placements, scene transports and existing start data. |
| Audio | Town 8/CB, Piano Theme 17/C9 and finite Join 19/C0 are mounted. The unmodified compiler emits names for three SFX. Use the existing typed command/timer dispatch for 88, 93 and 101, checking that 88 resolves in the Town context and that 93 resolves through existing explicit finite-default policy if Piano Theme's C9 context lacks an exact variant. Preserve the piano wait/quake/copy order and JOIN previous-music completion. Command 101 is absent from the selected world. The registered prepared library's `sfx/101` already has finite `SFX_LANDSTALKER_ITEM_TIMER_CB`, 32,242 stereo frames, with a 129,012-byte runtime WAV. Mount with `mount_prepared_audio`, taking only the prepared runtime WAV and its metadata. Reuse the same-command finite selection policy for a changed context. No audio capture is needed. |
| English and zh-CN | English keyed world texts are inherited. Extend the paired zh-CN catalog from registered full-text `source.jsonl` and `names.zh-CN.jsonl` using `extend_catalog`. Mount IDs 3388–3487. IDs 3513–3522, 412, 423, 427, 429, 446 and 4082 are already selected. Resolve joined names, WIZ/RDBN, the three local item names and any text token actually reached. The projection adds WIZ (class 17) and 100 texts, for 3,692 texts and 273 names. In-memory serialization was 361,331 B, up 8,639 B. Check both languages at the actual dialogue, shop/church and join windows. |

Resolve the four roles with `read_selection` and `shared_root` and use
`remake_windows_package.inputs(**package_arguments(roles, root))` for the closed delivery
inventory. With `checked_canonical`, `OriginalPrograms` and `compile_maps`, repeat the two
Map5 builds in memory before writing a candidate. Compare inherited map fields and sources
directly against the predecessor and verify the program graph with both setup roots. Reuse the
catalog controls and the checked audio mount. The preflight used a locked Python environment,
one decoded world and the 12,000,595 B canonical import. It wrote no candidate.

The selected gameplay role has 257 files and 659,911,817 B, including
`world.json` at 105,412,975 B. The paired catalog has one file at 352,692 B. Opening and entry
have 13 files/27,249,369 B and 14 files/10,929,394 B respectively. The existing Windows resolver
returns 284 files and 698,200,114 B. Expect one added shipped WAV and replacement world and
catalog bytes. Proposed budgets are +16 MiB for world/catalog serialization, at most 700 MiB
for one closed candidate and at most 200 MiB of new canonical allocation with verified inherited
files reused. Reads and streaming copies are linear in selected input/output bytes. Keep metadata
projection and reader processes serial, with task-local uv, temp and build outputs. Reserve
1.25 GiB additional scratch for candidate and ordinary readback before native builds, and use the
existing Windows export headroom separately if producing an installable candidate. Measure the
first candidate plus reader peak and replan if a budget is exceeded. The preflight scratch is
worktree-local with a ceiling of 128 MiB and the current preflight read budget is 1 GiB peak.

## Implementation and acceptance

The implementation owns the new producer, `LateYeelReturnTests.cs`, this application owner
and the four campaign/capability navigation owners. The shared compiler edit only adds Map5
to the existing position-only lowering allowlist. Shared speech lowering remains unchanged;
source-exact bindings stay in this producer. Main-gate additionally authorized only command 101
in `SessionAudio.SoundSlots` after the actual native failure below. The normal consumer path runs through `MapTransfer.cs`,
`ExplorationInteractionQuery.cs`, `MapEventDispatcher.cs`, `FieldSearch.cs` and
`ProgramRunner.cs` under `remake/src/Sf2.Remake.Application/Runtime/Exploration/`.
Treat a shared runtime or adapter edit as a separately declared ownership need driven by an
observed failure. Use the existing private session driver and locked SDK/adapter workflow.
Run the committed planner, the selected engine/adapter/admission checks, and the direct
private reader/runtime cases against the relocated candidate. Execute at least the following.

| Case | Ordinary player actions and observable boundary |
| --- | --- |
| Reported and second real entrance | Obtain a settled post-Battle38 history from the existing [victory path](battle38-geshp.md#geshps-aftermath-and-return-to-map66) or an equivalent retained record copy. Use flags, roster, and completed encounter state from that history. Walk north through (19,23). Repeat in a separate visit through (18,22). Record requested landing, actual selected setup, first cliff completion and resumed input even if the scene relocates Bowie. For both exits enter the real markers, observe the corresponding Map66 arrival and take another ordinary step. Include a repeat F944-held entry with no repeated scene. Confirm that the normal Map66 battle scan still applies. |
| Complete visit | Approach and face the piano. Verify No and Cancel, then Yes, copy before F940 and silent repeat. Walk into the actual church marker, finish the F930-clear scene and descend the real stair. Observe F941 followed by the underground scene/F942 and real stair return. Exercise the F930-held variations in separate valid histories, including Lemon following where the scene requires him. Verify priest and stock 29 service return, the four plain descriptions, orb Talk versus Search, and Search/one-time custody for the three placements, including full inventory refusal. |
| Chaz and Lemon | Talk to Chaz from the normal underground route. Confirm class, items, capacity-controlled active or reserve membership and immediate following. Enter the marked Y42 row with actual F27 held. Finish Lemon's join and assert the post-return F71/F945 writes. Exit and re-enter with F28, observing no fixed duplicate, no cliff replay, and the Chaz and orb outcomes. Include a prior Map41 Lemon history and F28 priority over concurrent F530/F650. Use focused state seams for F28-only selector and independent F945/28 branch order. |
| Early and persisted visits | Use default and F650 early histories through their original entry, Talk/Search and exit. Confirm a pre-change field or battle record still opens. Save a new disposable record via the Yeel church, confirm F399/refuge only on success, reopen through normal Continue and verify the working position/layout, party and return travel. Exercise record before and after the stair where an actual priest offers it. |
| Player-facing adapter | With the trial four-role selection and an isolated save profile, use ordinary native controls at both Map66 markers and on the piano-to-stair and return route, including at least one service and recruitment sequence. Read the running adapter's state, input, text/audio and errors. The accepted route can be staged from a copied record at a legal point. Do not force flags or warp between the interactions being claimed. Observe restored movement and presentation without gameplay screenshots. |

Keep the exact controlled starts and identify any advantage over the real reported history
in the handoff. A selected source table or an unprocessed map load does not pass a player case.
Exercise prefix/order edge cases through focused seams without replaying a full campaign.
Use the existing [private admission](../development-and-verification.md#private-world-mutation-probes),
[engine gates](../development-and-verification.md#repository-planner) and
[adapter workflow](../quickstart.md#path-c--work-with-the-full-private-campaign).

## Private implementation and observed acceptance

**Confirmed.** The candidate adds both late bodies and 50 linked programs. Base/F650 bodies,
Map66, shared layout/search placements, encounter inputs and inherited resources retain their
prior values. The two Map5 native position operations lower to `move-off-map`, preserving
physical slots and visibility. The source-checked hole callback supplies Bowie's name; the
three explicit Lemon orb/search lines bind `entity-28` to the text window so native speech
can use the existing sprite voice. The direct Lemon event uses the actual event speaker.
No shared runtime, search parser, recruitment rule or selector was changed.

The command 101 admission uses the existing whole-clip replacement approximation. The pinned
`sounddriver.asm::sfx_25` header is type 1 at Z80 `$1A68`; only pointer `$1A7D` is active,
while the other nine point to `$1AA1` (`FF`). The existing H2 `_sfx_contract` reproduced
`activeSlots=[psg-tone-3]` from the verified retail ROM's `$1EC000..$1EDFFF` driver slice,
checking the named source header/pointers and `Load_SFX` skip rule. The upstream checkout has
no built `sounddriver.bin`; no build or source mutation was needed. The adapter adds 101 to
`PsgTone3`, without changing replacement, concurrency or completion policy.

| Acceptance boundary | Observed result |
| --- | --- |
| Two Map66 entrances, first/repeat | Managed ordinary moves from (19,24) North and (18,21) South load Map5, complete first cliff/F944 and accept movement. A held-F944 north visit exits through Y0 to (18,21). Both entrances use the existing warp and encounter scan. |
| Piano, church and stairs | A continuous managed visit chooses No, Cancel, Yes; the rumble precedes the copy/F940. Church sets F941, the actual stair admits the F942 scene, Chaz joins, and ordinary walking returns upstairs and reaches Lemon's Y42 scene and the south exit. Working layout survives a record round trip. Separate prior-Lemon/F930-held history uses both alternate continuations (3434 and 3468) and the return stair. |
| Membership and source setup | Focused managed visits cover active room/full capacity for Chaz and Lemon, class 17/31 and live HP/following, F59/F60 independently of F27/F28, and post-return F71/F945. No F930 is granted. Fresh F28 with concurrent F530/F650 and independently clear/held F71 has zero/one physical Lemon; the alias dictionary alone is not an allocation count. |
| Talk, Search and services | Actual session commands cover orb Talk versus Search/repeat ordering, explicit Lemon speech, Bowie hole-name resolution, stock-29 shop return, church return, four descriptions, three item receipts (F134/F196/F197), repeat custody and full-inventory refusal. These are focused legal-position cases, not a claim that their initial stands were reached from the village gate in one run. |
| Early and older records | Default/F650 early populations retain their north exit. A disposable settled Map66 record generated with the predecessor pair restores against the candidate, enters the new late body and exits. This does not establish compatibility with every historical or interrupted record. |
| Native ordinary visit | **Confirmed** for the observed runs, subject to the module-identity boundary below. Dedicated English runs reached piano, church/101, underground, Chaz and Church. A separate normal-reader settled north-approach record, with zh-CN selected, continued through the same ordinary route, Chaz, Church Record, actual disk publication and menu Continue, stair return, Lemon join, south exit, F28 re-entry and another Map66 step. No flags/positions were forced within either route. Text/name projections sampled zh-CN with no fallback; original English projection was observed separately. |
| Native audio and persistence | **Confirmed** for the observed runs, subject to the module-identity boundary below. 101 played as `SFX_LANDSTALKER_ITEM_TIMER_CB` in Piano C9 context, reported `PsgTone3`, finished and returned input without errors. Piano and finite Join/previous-music transitions were observed. Church wrote a 21,774-byte disposable record; refuge changed Map38→Map5 only after publication. Continue retained (26,51), F27/F940–942, then ordinary inputs reached (11,4), recruitment and Map66. No gameplay images were captured. |

Native module-identity boundary: **Confirmed.** The retained native04 observations record
the route and presentation/persistence behavior, and its exit receipt identifies PID 7124.
**Inferred.** Launch paths and build chronology are consistent with the task-local Debug
build. **Unknown.** No runtime `hello`/module MVID or loaded-module receipt was retained,
so the observations are not independently bound to the frozen product revision. The retained
Debug assembly metadata names the pre-commit base; the later Release build establishes
compilation only and was not the observed instance. Original observations and receipts remain
unchanged; this identity gap does not establish a product failure or erase the recorded behavior.

**Confirmed.** A separate bounded `native06-identity` observation binds the affected audio
seam to the clean Debug build of `f5097254618f2bb33a5a8d2f3e1a530398d0e830`.
The build receipt retains DLL identities and source metadata; raw runtime `hello` identifies
PID 32360 and adapter MVID `56849029-d730-4592-9f78-db66f0063571`, matching the built DLL.
The retained process tree connects that instance to launch/Job root PID 33608. Product C#
and build inputs are unchanged by the subsequent accepted localization-only rebase and this
documentation update; no later compilation is used to infer the observed module.

The controlled initial history holds F940/F944 after Battle38, with F941/F942 clear, at the
Map66 north approach. Ordinary Down/Up/Up and dialogue confirmation cross `cs-6093a`'s
command 101. The retained samples record `SFX_LANDSTALKER_ITEM_TIMER_CB` playing in
`PsgTone3`, started/finished receipts 12/13 (32,242 frames, timer CB), the continuation through
`cs-60b10`, F941 set, and ordinary input restored at (11,7). A subsequent ordinary Down
reaches (11,8); session and audio errors remain null and stderr is empty. This Dummy-backend
observation covers only that short boundary, not the earlier full route, Record/Continue,
other timer contexts or acoustic fidelity. It does not repair native04's missing identity.
The Debug build peaked at 878,735,360 bytes under its 2 GiB Job. Controlled native shutdown
reports cleanup clean and Job active zero; it is not graceful Quit acceptance.

Controlled histories use flags for completed battles through Battle38, Bowie/Peter active,
Frayja/Jaro and the existing advisers/followers, and F944 where the cliff is a prior event.
Starting actor resources come from the normal reader rather than a retained natural victory;
this is an acceptance advantage and is not a continuous Battle38 playthrough. Capacity and
branch seams have their own explicit histories. Physical actor allocation, current following,
party membership and saved custody remain separate observations.

### Resources and reproduction

The single closed candidate is **660,519,373 bytes**, including world **105,530,188** and catalog
**361,331**. Against the paired predecessor, world grows **117,213**, catalog **8,639**, and the
only added file is the prepared 101 runtime WAV (**129,012**). Total growth is **254,864**;
**256 inherited files compare byte-for-byte equal**. No terrain, portrait, sprite, other WAV,
opening, entry or encounter asset was added. The final three speaker bindings were refreshed
in place from the producer's actual compiler output after exact comparison of every other
instruction; the before/after program receipt is retained. This avoided a second full package.

SDK/reader launches used serial 2 GiB Windows Jobs, absolute registered SDK/CLI home, PATH
opt-out and task-local package caches/TEMP. Observed reader/test peaks were about 1.46 GiB;
Debug adapter compilation peaked below 0.67 GiB. Native processes used 4 GiB Jobs. The initial
resource inventory excluding the read-only hardlink base view was about 1.01 GiB; generated
native imports/builds and external observations are accounted for in the final handoff receipt.
The base view is a link-only input view, not another copied package. Budgets remain 700 MiB
per candidate, 16 MiB world/catalog growth, 2 GiB total task allocation and 256 MiB external run.

From the configured checkout, with locked task-local uv environment and registered inputs:

```powershell
uv run python -m sf2tool.remake_yeel_return_content --base $BASE --canonical $CANONICAL --upstream $UPSTREAM --corpus $CORPUS --names $NAMES --library $LIBRARY --output $FRESH_OUTPUT
# Actual behavior cases; SF2_PRIVATE_YEEL_WORLD names the closed candidate directory.
# SF2_PRIVATE_YEEL_PRIOR_SAVE names a disposable predecessor field record.
& $env:DOTNET_BIN test remake/tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj --no-build --no-restore -c Release --filter FullyQualifiedName~LateYeelReturnTests
uv run sf2 verify plan --base origin/main --head HEAD
```

Artifact paths/build options must match the bounded launcher used for that run. Production
adapter Debug/Release compilation and the planner-selected gates are recorded in the freeze
receipt; no old aggregate or emulator suite is substituted for the affected checks.

### Preserved failures and verification corrections

The reported original `UnsupportedCapability / map-setup / ms-map5-flag530` remains the
predecessor failure. The earlier copyright-based no-output stop produced no implementation,
candidate or test failure; it was a scope interpretation corrected before this work resumed.

| Completed failure | Disposition and retained evidence |
| --- | --- |
| Native `cs-6093a:33`, command101, `presentation-unavailable` | `SoundSlots` omitted 101 and threw `sfx-slots-unavailable`. The source-backed one-file addition was authorized by main-gate. Original state and native01 logs retained; native02/04 crossed the same seam and continued. |
| Orb speech window had no speaker | The generic raw text operation retained the register/portrait but not the window speaker required by native incremental speech. `boundary-tests1` retained this failure. Exact producer bindings corrected three operations; `orb-tests3` passed the actual reader/session/name projection. |
| Native Record `field-snapshot-party-control` | native02/03 used `--private-campaign-start`, whose explicit Controlled party origin is intentionally not saveable. The read-only diagnostic confirmed the error. native04 used a normal-reader field record and published/continued through ordinary UI. No persistence rule was relaxed. |
| Test/control mistakes | Initial north start was blocked; choice tests needed release/input phase; a diagnostic read an off-map raw coordinate as a tile; a static planned route hit an actor and needed ordinary input/replanning; alias presence was mistaken for physical Lemon; Search completion needed acknowledgement; the common text collector deliberately records null speakers, so direct window/register checks replaced that assertion. Original entry/piano/underground/lemon/revisit/search logs are retained with their targeted passes. |
| Build/launcher mistakes | Initial suspended SDK launch used a nonexistent Job helper and its identified process was stopped. Diagnostic xUnit analyzer and C# collection/type/API mistakes were corrected before running new assemblies; one no-build diagnostic used the previous assembly and is not acceptance. A missing upstream driver binary was resolved by the verified ROM slice. A relative reader path was rejected; absolute paths passed. A prior-save filename collided with its SDK JSON receipt, causing `save-shape`; separate paths produced the actual predecessor record and the targeted pass. |
| Native route helper | It initially polled before motion settled and omitted Search acknowledgement; corrected controls resumed the same instance. A later walker reached Lemon's text earlier than its planned last step and timed out waiting for walking; the story was then completed normally. These are observer failures, not interrupted or passed product tests. |
| Identity follow-up startup | native05 paired the controlled entry with `--save-output`; the source rejects that option combination before opening the debug port. The connection refusal and launch/exit evidence are retained, with no gameplay acceptance claimed. Removing the unnecessary option allowed native06 to perform the bounded identity/audio observation above; no product code changed. |

The committed planner at `b8f88ba382c1a77f14caeb446cb952b6a5687b79` against
`12726143a464b145df8068dde8515a9720675ecc` selected engine-unit, adapter-build,
research-public and the generic public-core/tooling-python partitions for the new producer.
The producer has no research extraction or shared harness semantics; its only shared compiler
change is the Map5 allowlist entry. Under the assigned new-engine test policy, verification
uses the dedicated engine behavior project and direct public checks, not `pytest` or the old
normal/full research aggregate. The engine gate passed **3,757**, skipped **277** private cases,
with zero failures. All eleven added private behavior cases were exercised in targeted runs;
the skips in the public gate do not substitute for those runs. Public media metadata, full Ruff,
design-contract navigation and research-index checks passed. The actual Release adapter build passed with zero warnings/errors (peak 737,730,560 bytes);
the final committed planner is included in the freeze receipt. No emulator or original runtime was run.

Task storage measured **1,082,730,970 bytes** excluding the linked base view, plus **26,162,688**
bytes of native `.godot` imports/build output and **52,107,920** external observation bytes
before the final Release build. These are below their assigned ceilings. Native instances were
explicitly terminated after retaining observations; Job exit receipts report zero active processes.
This is not a graceful Quit acceptance claim. The 356 generated `.uid` files were isolated into
owned scratch and five tracked import sidecars restored; neither enters the product diff.

All failures remain in the owned ignored receipts. No completed failing aggregate was rerun to
replace its outcome. Only affected cases were rerun after their corrections.

## Publication and rollback

After runtime acceptance, main-gate independently checks the closed candidate against the
declared delta. Compare exact relative names and byte contents against the candidate before
and after materializing new immutable gameplay and display-catalog revisions. Reuse verified
immutable predecessor payload identities under the existing private policy. Keep opening and
entry on their current selected revisions. Validate canonical reprojection with
`sf2tool.remake_media_selection`, the private and public `sf2tool.remake_media_metadata` checks,
and closed Windows inputs. Diff the metadata table for the new 101 binding. Repeat the
actual Content and retained record readback on the canonical pair. Commit the corresponding
`selection.json` and `current-media.tsv` changes together in the separately approved publication,
and record that revision and selected verification in the publication owner. If a shipped Windows
build is being replaced, build and rehearse it against the accepted pair in an isolated output.
An existing installation or pinned launcher uses its own files until refreshed.
[Campaign publication](campaign-ending-publication.md) ·
[Windows packaging](../windows-local-candidate.md#build-and-run)

Rollback reselects the retained Galam gameplay/catalog pair with its matching metadata projection.
Repeat the role/readback checks using a save within that pair's supported area. Keep both package
revisions available until rollback and retained save compatibility have been independently checked.
