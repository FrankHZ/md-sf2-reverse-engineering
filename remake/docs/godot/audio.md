# Audio Delivery and Source Boundaries

The ordinary `SessionAudio` adapter consumes admitted private audio and semantic session cues.
Application retains logical waits and completion authority. This owner records the reached audio
policies, source provenance and limits; [asset admission](../content/presentation-assets.md) owns
private payloads and [retained comparisons](../evidence/retained-comparisons.md#scoped-audio-consumer-comparison)
owns the bounded evidence.

Battle persistence uses a separate native battle-context observation and restores the saved
map/area/battle selector, current looping cue and actual bounded history. Battle-scene attack/defence
pushes update that history; field observation is never used for an active battle. Finite/helper
music is still refused. See the [persistence contract](../application/battle-save-and-continue.md#implemented-ordinary-host-boundary-c)
and [native restart observations](../verification/battle-save.md), including retained exit warnings.

## Battle music across Burst Rock explosions

[BattleSceneView](../../game/src/Battles/BattleSceneView.cs) remembers whether Initialize
started close-up music until the scene ends. When an attack leads into one or more
[explosion passes](../domain/burst-rock-design.md#scene-delivery), the last End uses the ordinary
half-second fade and restores the remembered battlefield cue once. A rock acting on its own
leaves the battlefield loop running. Its [short presentation](../../game/src/Battles/BattleSceneView.BurstRock.cs)
does not request a fade or push another music history entry.

Check the [Battle38 cases](../application/battle38-geshp.md#battle-music-after-an-explosion)
with `ReadAudioObservationJson`. Follow receipt sequence numbers through the close-up and the next
independent attack. Sample during long animations as well as at token changes to stay within the
64-receipt window. Check the actual menu observation and Continue against the playing cue and
bounded history. The paused menu can report `musicPaused` while the battle holds the loop.

## Map initialization and field music

**Confirmed, original source.** At pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`LoadMap` (`code/common/maps/mapload.asm`) stores `MAP_AREA_MUSIC_INDEX`.
`ExplorationLoop` (`code/gameflow/exploration/explorationfunctions_2.asm`) calls
`RunMapSetupInitFunction`, then calls `PlayMapMusic` and `FadeInFromBlack` only when the two
current palette words differ from the base words. Map3's F506 setup uses `cs_5137A` to request
`MUSIC_SAD_THEME_2` and fade in. Map19 and Map20's F507 branches use `cs_53FD8` to request
`MUSIC_BOSS_ATTACK` and fade in. Their area defaults are TOWN and CASTLE, respectively.
`@IsSameMusic` in `code/common/tech/interrupts/applyfadingeffectandz80busupdate.asm` suppresses a
request matching the top of `MUSIC_STACK`, including when the finite cue has already ended.

Application tracks the destination setup through its return. While it owns music,
`SessionAudio.Observe` leaves the current stream in place and the existing presentation cues
deliver explicit music, fade, cut and previous commands. When Application selects the area's
default for the automatic reveal, the adapter can select it even if map and area are unchanged.
When the setup has restored the palette, the adapter instead adopts the reported map/area for
history observations and leaves playback where the setup left it. A duplicate request for a
playing cue retains its stream and position. The [session owner](../application/session-and-programs.md#map-initialization-music)
owns selection timing and the scope of the carried logical history.

**Confirmed, bounded Godot playback.** On the complete pre-voyage package, use a disposable copy
of the registered Map3 slot 1 or post-tower slot 4 and enter through ordinary Continue.
Use the [package and opening input selection](../application/pre-voyage-campaign.md#castle-to-quake-handoff-from-a-player-save-2167)
with the locked Debug adapter. The local #2165 handoff retains the input-only driver, receipts,
logs and exact runs. The driver reads live map, player, cue, stream position and receipts
through the existing observation methods. It runs headless with the Dummy audio driver.

| Ordinary inputs | Observed playback |
| --- | --- |
| F506 Map3, walk from (32,13) to the house at (3,3). Return from (54,3), stepping off the stair at (55,3) upstairs and (4,4) downstairs. Repeat. | Four transfers reached usable field control. SAD advanced from about 0.20 s at Continue to 12.00 s at the last arrival. Each transfer emitted zero music stops or starts. |
| F507 Map19, walk from (4,3) to (6,2). Step off at Map20 (5,37) and return via (6,37). | Both arrivals kept BOSS_ATTACK, advancing from about 0.20 s to 2.71 s with zero music stops or starts. |
| F506 Map3, exit east from (50,23) to Map44 and return west via (0,25). | The ordinary reveal selected TOWN once in Map44. The Map3 setup explicitly selected SAD once on return. Each transition stopped the previous cue once and delivered field control. |

The unchanged adapter reproduced the earlier Map3 SAD → TOWN → SAD and the post-tower
BOSS_ATTACK → CASTLE → BOSS_ATTACK sequences, each with both replacements at the same revision.
The corrected stair routes retained the restored generation and previous stack. Each changed cue
in the Map44 round trip pushed one history entry. The ordinary system menu accepted the live
music and history for Record in all three cases. The runs exited successfully with no audio or
session error and left the selected save bytes unchanged. Audible and hardware timing parity and
other save locations remain **Unknown** at this boundary.

## Scene music context observation

`SessionAudio.Observe` and Application music consume the same immutable `ExplorationViewContext`
selection. A logical view owns the loaded area even with playerA/cameraB or an off-area retained
player. Autoscroll registers do not change source-area identity. Only an absent logical view permits
player traversal fallback; missing/ambiguous view identity is an explicit error. The
[session owner](../application/session-and-programs.md#modern-finite-music) owns history/wait semantics.

**Scene loads with bound music.** In the castle finale, the wrapper publishes a Piano
`Sound` wait. Presentation plays that cue before acknowledging the wait. The following
`LoadSceneMap` binds the new logical view and commits it. In the baseline, the commit
invalidated music history on the area change, then the adapter's observation selected
Castle from the destination area. The cue string survived in Application after its history
and finite completion binding had been dropped.

A field scene load carries music bound to the outgoing context into the destination view.
The adapter adopts the destination context when its current cue already agrees with
that bound music. The live stream, previous stack, and finite generation stay in place,
including a stopped or naturally finished stream. A scene with only implicit map music
continues to select the new area's default. Explicit field selections, map-initialization
handoffs, battle selectors and restore continue through their existing owners. Save
eligibility still requires the ordinary settled location and music checks.
[Finale delivery evidence](../evidence/ending-castle-music.md)

The focused [`SceneMusicContextObservation`](../../game/probes/SceneMusicContextObservation.cs)
loads the public authored [`scene-music-context`](../../content/authored/scene-music-context.json)
fixture, then changes the retained-player coverage for a second case. Authored silent PCM keeps this
independent of private content. It drives ordinary session commands and actual
`ExplorationPresentation.Update` completions; it never manufactures a `CompleteMusic` receipt.
Semantic samples retain selected area, logical generation and history, native playback, and
Finished receipts. The probe repeats the finished finite cue and checks that it stays completed.
It observes the playing loop through a duplicate request, the partial and completed fade, the
next request, and the cut. Stream identity and position distinguish continuation from a restart.

From the owning checkout root with the existing shared installations and local caches, a needed
rerun uses the following bounded headless instance. The original isolation reason was the changed
adapter selection while the user's H play checkout/instance remained reserved. Use a fresh ignored
output directory to preserve completed failures; expected runtime is a few seconds, limit60 seconds,
total observation budget15 MiB. No editor import was needed with the existing imported G project.

```powershell
. ./local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
Push-Location remake
try {
    & $env:DOTNET_BIN restore game/Sf2.Remake.Godot.csproj --locked-mode
    if ($LASTEXITCODE -ne 0) { throw 'locked restore failed' }
    & $env:DOTNET_BIN build game/Sf2.Remake.Godot.csproj --configuration Debug --no-restore
    if ($LASTEXITCODE -ne 0) { throw 'Debug build failed' }
} finally { Pop-Location }
$run = Join-Path (Get-Location) 'local/observations/scene-music-context-review'
New-Item -ItemType Directory -Path $run -ErrorAction Stop | Out-Null
$env:SF2_SCENE_MUSIC_OUTPUT = Join-Path $run 'adapter.json'
$argsForGodot = @('--headless', '--path', ('"' + (Join-Path (Get-Location) 'remake/game') + '"'),
    '--audio-driver', 'Dummy', '--log-file', ('"' + (Join-Path $run 'godot.log') + '"'),
    '--script', 'res://probes/engine_scene_music_context_observation.gd')
$process = Start-Process -FilePath $env:GODOT_BIN -ArgumentList $argsForGodot -WindowStyle Hidden -PassThru `
    -RedirectStandardOutput (Join-Path $run 'stdout.log') -RedirectStandardError (Join-Path $run 'stderr.log')
if (-not $process.WaitForExit(60000)) { Stop-Process -Id $process.Id; throw 'observation timed out' }
$process.Refresh()
$process.ExitCode
Get-Content -LiteralPath (Join-Path $run 'stderr.log')
```

**Confirmed:** the completed headless Dummy observation selected areaB in both variants, played the
finite cue with the matching generation, received exactly one native Finished callback per case,
and actually restarted areaB after the logical wait. The report passed and the process exited0;
stderr retained the existing two-instance ObjectDB exit warning, separately owned by #1570.
This is actual adapter delivery/completion evidence on authored silence, not audible-fidelity or
clean-shutdown acceptance. The [F8 disposition](../evidence/structure-and-quality-review.md#f8-bounded-repair-disposition)
retains the engine baseline reproduction and observation limits.

**Confirmed in the #2495 replay.** The playing loop kept its native stream and position, including
its active fade. After the player stopped at fade completion, the next request started a new stream
with the existing cue history and generation binding. The cut stayed silent. Both completed finite
repeats stayed silent and retained their original completion. [Polca return observation](../application/polca-first-raft.md#battle13-return-audio-check)

## Resource lifetime and shutdown

**Confirmed, bounded adapter behavior:** on Godot 4.7.2 .NET, four repeated cycles in one
`SessionAudio` release replaced music, naturally finished effects and interrupted effects without
retaining their native objects. Finite music reports its actual completion once; disjoint effects
retain independent tails. Explicit disposal disconnects callbacks, releases active music/effects and
frees their players without inventing completion. The observation uses authored silence, native
object IDs and both Dummy and WASAPI; it does not establish original audio timing or audible fidelity.
The [reproduction and failure record](../verification/host.md#audio-resource-lifetime-observation)
also explains why C# validity polling can itself retain a resource.

**Confirmed current F8 attribution (#1570):** on accepted production base `626eb627`, the
scene-music observation's two leaked instances are exactly the WAV and playback of the second
variant's restored areaB music, both refcount1. `SessionAudio.Dispose()` has already stopped the
player, cleared/disposed its stream and queued the node for deletion. Native IDs from the first
variant are gone by the second variant's disposal; the last pair survives until immediate exit.
The same final observer code with a diagnostic native-ID release predicate reaches zero live IDs
and clean exit. A separate GDScript Stop/clear/queue-free reproduction retains its own identified
pair without any project audio owner. Current backend and actual SessionAudio repeated-release
observations pass without accumulation. These are headless Dummy observations over authored
silence; the earlier WASAPI/window-close findings retain their original scope, not new coverage.

**Confirmed upstream teardown limitation:** the pinned Godot build can report `AudioStreamWAV` and
`AudioStreamPlaybackWAV` pairs at immediate exit, including with a standalone GDScript player and
with ordinary host window close. `Stop()` requests deferred mixer deletion; it is not synchronous
resource destruction. Godot's audio-server shutdown stops drivers without draining live playback
entries. Running the event/mix loop until the observed objects disappear releases the same pairs.
Thus an exit-zero gameplay report is not a clean-shutdown report. See the pinned source and exact
cases in the reproduction owner.

No project audio-lifetime defect was established by either bounded investigation. Keep normal release and
finite-completion behavior; do not add GC, fixed sleeps, delayed gameplay completion or log filtering
to hide upstream teardown. The appropriate repair is an upstream audio-server shutdown change,
followed by the bounded reproductions on an explicitly accepted Godot version. The current warning
remains visible. **Unknown:** behavior on other versions/drivers, exact race-dependent exit counts,
and arbitrarily long sessions beyond the exercised cycles. Historical non-verbose two/four/eight
instance warnings, including the original F8 report and the #1539/#1540 campaign logs, lack IDs;
their exact classes, owners and causes remain **Unknown**. The current F8 reproduction supports an
**Inferred** common cause for the older same-case F8 warning, not retrospective identification or
resolution of every campaign warning. No whole-campaign replay, current native-window close or
save/restore leak-free claim follows. See the
[current evidence and reproduction](../verification/host.md#current-exit-attribution-1570).

## Invasion Map3 sad theme

**Standard rigor.** This bounded content correction replaces the known command-12 placeholder,
preserves the complete pre-voyage package and uses the existing producer and adapter. The local
asset Git owns capture identity and runtime bytes. Acceptance covers candidate identity, loop
bounds, package preservation, repeatable assembly and native cue delivery. Human listening is pending.

**Confirmed.** The previous issue2106 world and issue1966 ancestor contain the exact #1045 authored
defeat PCM, 44,100 mono frames at 22,050 Hz with a two-second loop. The producer now recognizes its
complete metadata and decoded PCM identity. Preparation includes it despite the historical inventory
marking it present. Mount replaces that recognized placeholder with the selected same-cue/C4 candidate.
Identical admitted rows are idempotent. Differing original resources still raise an audio-binding
conflict. An absent requested candidate cannot silently retain this placeholder.

**Confirmed source and capture.** The pinned sound fixture identifies bank 0 music12 at ROM offset
0x1FD818, SF2DISASM c834c652b6862bc5679fd7f69a38a7093206efc6. The verified USA ROM reads Timer B C4.
The existing BizHawk 2.11.1 Genplus-gx producer dispatched command 12 at frame 243 and matched complete
driver-channel state at frames 2111 and 3977. Its 42,685,004-byte source WAV yielded 2,747,385 stereo
frames at 44,100 Hz, about 62.30 seconds. The forward loop is [1374107, 2747385), about 31.14 seconds.
The 10,989,584-byte runtime WAV uses the unchanged cropped PCM.
[Sound inventory](../../../docs/research/presentation/sound-data-inventory.md)

The local-only asset commit 206f42802ccd06ddb880bcd453069f0c6284c8a6 contains
runtime/retail-v1/music/12 and source/retail-v1/music/12. Its existing manifests/retail-v1.json records
capture/candidate identities and selection. The complete package is
derived/issue2158/pre-voyage-sad-theme-v1 under the registered shared root. It has 148 files and
325,146,081 bytes. Of the base files, 146 remain byte-identical. Only the command-12 row differs in
the parsed world, and one external WAV is added. Gameplay definitions, save contracts, scenes,
other media, entry and opening inputs retain their base values. The separate Chinese catalog
continues through its existing selection.

### Rebuild and validate

Load the owning checkout configuration. Set $library to the private Git runtime/retail-v1 directory,
$base to registered derived/issue2106/pre-voyage-spells-v2, and $candidate to a fresh registered output.

    uv run --locked python -m sf2tool.remake_retail_assets --root $library --base $base --mount $candidate --family music --command 12

The [current complete package](../content/asset-inventory.md#complete-private-package-and-rebuild-2156)
derives from this cue-12 publication and is the base for later mounts. An independent
reconstruction of the cue-12 package from private Git reproduced all 148 files after the
production library was renamed out of selection. Native admission can select the rebuilt world,
main scenes and six opening inputs directly.

For capture reproduction, use the existing Prepare-PrivateAssets.ps1 launcher with the owning Repo,
Operation Prepare, Family music, Command 12 and a fresh ignored Library. Its registered pinned source,
H1 listing and ROM remain read-only. The observer and crop owners are tools/bizhawk/retail_audio.lua
and sf2tool.remake_retail_audio. Preserve failed native scratch. The single-cue budget is 14,500
emulator frames, 300 seconds and 1 GiB disk headroom including a full package. Work scales linearly
with selected sample and file bytes.

Build the Debug adapter through the locked SDK workflow. Select the package using the existing
SF2_PRIVATE_* variables. The existing engine_finite_audio_default_observation.gd accepts
SF2_AUDIO_LOOP_CUE=MUSIC_SAD_THEME_2 and an absolute SF2_AUDIO_SELECTION_OUTPUT.
Run headless with audio driver WASAPI. It admits through OpeningNewGameReader, repeats the same cue,
seeks near the loop end, observes a native wrap, selects Town and uses PlayPrevious.

**Confirmed native consumer.** WASAPI retained playback across 30 same-cue requests, wrapped with
playback active and zero Finished callbacks, and restarted the previous cue once after Town.
The controlled Map3 prelaunch input uses flags [32,33,34,35,506], entity-0 at (32,13), facing 0,
speed 24 and program ms-map3-flag506-initfunction. Ordinary initialization selected Town followed
by command 12. Actual right input moved the player one cell while command 12 retained its sole start
receipt and advanced beyond three seconds. Session/audio errors were null. Natural preceding story
reach and human listening acceptance remain **Unknown**.

Private receipts under derived/issue2158/receipts retain the field script, start input and reports.
Initial field attempts failed due to observer window setup, an absent settings override and an
invalid starting cell. Corrected playback and field runs exited zero without error or leak warning.
Earlier failed field attempts retain two-instance ObjectDB warnings. The old inline/external conflict
experiment remains recorded. The instruction-based pause was reassessed before local-input
preparation, and capture completed without a tool refusal.

## Volume preferences

**Standard rigor.** This is a player preference and a recording control for the ordinary
Godot adapter. It covers three independent gains, settings transactions and native output.
Playback selection, fade progression, waits, save-game state and original mixing fidelity
keep their existing owners.

**Confirmed, original source.** The pinned USA source `c834c652b6862bc5679fd7f69a38a7093206efc6`
separates the driver command families in `sounddriver.asm` and `sf2enums.asm`. The
[command and header inventory](../../../docs/research/presentation/sound-data-inventory.md#music-command-and-bank-selection)
records the banks and hardware slots. `battlefunctions_0.asm` requests `SFX_VALIDATION`
inside battle menus, and `battlesceneengine_0.asm` submits hit, heal and `SFX_LEVEL_UP`
effects. `mapscriptengine_2.asm` requests `MUSIC_JOIN` and `MUSIC_SAD_JOIN`, and
`churchactions_1.asm` requests `MUSIC_PROMOTION`. The USA Witch `j_SoundTest` stub just
returns. These are static command and caller observations.

The remake applies these categories to the existing playback paths.

| Settings row | Godot bus | Routed output |
| --- | --- | --- |
| Music | `Music` | Title, opening, Witch, field and battle music, plus finite musical cues such as JOIN, SAD_JOIN and PROMOTION |
| System & exploration effects | `SystemEffects` | Existing menu confirmation and return sounds in either mode, dialogue syllables, scripted field sounds, interactions, doors and warps |
| Battle effects | `BattleEffects` | Battle movement, attacks and hit reactions, spells, level-up notification, death and the authored retreat tone |

A shared SFX command follows its caller. For example, an exploration effect and a battle
reaction may both use a source death sound, with independent settings. Source interruption
groups and Timer-B selection operate across the voices as before. The three native child
buses send to Master. At 100% the gain is unity. Intermediate percentages scale linear
amplitude, and 0% uses native bus mute. Each player retains its own fade or cue gain.
Changing the preference does not start, stop, seek or complete a player. A muted finite
cue still reports its native completion and participates in story continuation.

### Effects-only recording

Open **Settings → Audio**, set **Music** to **0%**, and leave both effects rows at the
desired level. Return to Settings and select **Apply**. Click or Confirm at 100% cycles
straight to 0%. The Audio page reset stages 100% for all three rows. Format-1 preference
files that omit any of `musicVolume`, `systemEffectsVolume` and `battleEffectsVolume` use
100% for that row.

For a disposable showcase journey, supply `--settings` with
`{"formatVersion":1,"musicVolume":0,"systemEffectsVolume":100,"battleEffectsVolume":100}`
as the initial template to `debug_dev.py --entry --journey --audio`. Use the usual explicit
port and run directory. That launch copies the template into the journey's ordinary
editable preferences. Add `--audio` at each `--entry --continue-journey` launch to hear
or record effects. [Debug launch and Movie Maker](../verification/debug-port.md#development-default).

### Volume boundary observations

**Confirmed, native mixer output.** The [volume observer](../../game/probes/audio_volume_observation.gd)
uses Godot 4.7.2 .NET with the WASAPI driver on the hidden Windows desktop. It measures
normalized stereo peaks on Master after the child buses mix. It also reads live players,
preferences and completion receipts. Each sample is 0.35–0.9 s at entry or in the field,
or a 12 s battle window, with peak and frame counts retained as JSON. The save copies
keep their exact bytes.

| Ordinary path | Master peak and behavior |
| --- | --- |
| Opening, title and Witch Settings | At unity, opening 0.0092 and title 0.4035. After Apply, the playing Witch cue contributes 0. Cold launch reads the preference before opening and title. Both measure 0, and the finite title cue delivers one Finished. |
| Map3 Church record | Town measures 0 at Music 0%. Apply 10% raises output to 0.0279 while the same cue's position advances. Apply 0% returns to the effects-only mix. Incremental priest dialogue measures 0.2157 with system effects enabled and 0 after muting them in field Settings. |
| Battle06 Kazin's stored turn | With Music 0%, the regular command list and learned BLAZE 1 sequence measure 0.3154 for battle effects alone, 0.2396 for system effects alone, and 0 for all three muted. The action still reports cast 77, hit 83, menu 65, at least two fade commands and return to the battlefield cue. The ordinary cast resolves enemy HP 16→10 and caster MP 17→15. |

English and Simplified Chinese Settings exercised mapped keyboard and pad, mouse, Apply,
Cancel with exact preference bytes, page reset and cold restart. In the separate authored
[scene music context observation](#scene-music-context-observation), muting the Music bus
before the fixture runs still yields each finite native completion and restores areaB
after the logical wait. The ordinary muted JOIN recruitment route and human listening
remain **Unknown**. The numeric measurements establish output at the Godot mixer.

For reproduction, load the registered [Kiwi, HD opening, Witch and catalog selections](../evidence/opening-loop-acceptance.md#launch-and-checkpoints)
and build the Debug adapter. Use the same hidden native desktop helper as
[debug development](../verification/debug-port.md#development-default), with `--audio-driver WASAPI`
and `--script res://probes/audio_volume_observation.gd` on the Godot command, no Movie Maker.
Set `SF2_HOST_UI_OUTPUT` to a fresh ignored JSON path. Use separate disposable save namespaces
beginning with `issue2361-`. Put a format-1 preference file with `runInBackground: true`
in the namespace; use the ordinary storage path so inputs can Apply.

- Set `SF2_HOST_UI_CASE=entry` with no volume keys and no save argument. Run `restart`
  with that same namespace and a fresh report.
- Set `field` or `field-muted` with Music 0% and adjustable text at 30 characters/s.
  Pass the #2357 `continuous-slot2.json` Church copy via `-- --load-save <copy>` and
  set `SF2_AUDIO_VOLUME_SEED` to that same copy.
- Set `battle`, `battle-menu` or `battle-muted` with Music 0% and the copied
  `blaze-ready.json`. Seed system/battle effects at 0/100, 100/100 or 0/0 respectively.
  `battle-menu` mutes battle effects through Settings. Select an unused debug port.
  After the observer creates `<output>.ready`, use the existing showcase driver's
  `demonstrate_battle(client, state, {"blaze"}, 0)` to act from the restored turn and let
  the observer exit.

For the authored completion case, extend `engine_scene_music_context_observation.gd`
in an ignored script and override `run()` to call
`AudioServer.set_bus_mute(AudioServer.get_bus_index("Music"), true)` before `super.run()`.
Use the scene music reproduction's Dummy driver and report setting. The debug launcher
also ran its ordinary authored field start with the default silent driver and quit through the menu.

The first entry report failed because its row expectation omitted the Reset footer.
The first battle reports captured the expected mix and HP/MP outcome but failed the
receipt assertion while comparing JSON numeric values to integer array members. Both
report failures are retained and the corrected observations passed.

## Audio Boundary

Music and sound effects follow the same explicit local-pack rule as graphics. Their source and accepted
runtime forms are versioned in the local asset repository. The product uses the user's current
material; it does not generate replacement tracks or substitute sound effects. Application emits
semantic audio cues, and the Godot audio adapter resolves those cues to admitted local asset IDs.

The private audio implementation uses the existing version-1 pack with `kind: audio` entries.
Each entry retains its original command, semantic cue, source capture identity, derivation identity,
and one PCM16 WAV runtime payload. `timerB` identifies the original scheduling context. Music commands
are unique; finite SFX may have multiple reviewed `(command, timerB)` variants. Cue IDs remain unique.
Preflight verifies the pinned local Git payload, SHA-256, rate, channel count, sample-frame count and
explicit loop range. Missing content is an error; the former synthesized JOIN chords are removed.

`python -m sf2tool.remake_audio --help` describes the offline candidate materializer. It accepts a
reviewed capture SHA-256, command/timer context, explicit inclusive/exclusive sample-frame interval,
and optional loop boundaries. It creates a new candidate under the worktree's ignored `local/`
directory. It neither launches an emulator nor promotes assets. Original captures, native observer
configuration, failed attempts and runtime WAVs remain private. The source capture and its observed
boundaries must be reviewed before the existing local asset admission transaction.

The private world carries admitted audio metadata and either inline PCM or a checked reference
to a world-relative candidate WAV. The [Hawel preparation](../application/pre-voyage-campaign.md#hawel-media-prerequisite)
owns the reference format, per-file bounds and measured resource costs. Content verifies the PCM identity
at admission. The Godot session owner creates `AudioStreamWav` resources at their admitted rate and channel
layout, with no gain normalization or pitch change. Streams are resident; resource ownership survives
exploration/battle view replacement. Looping is enabled only when both admitted sample boundaries
are present. Natural `Finished` and deliberate replacement/stop remain distinct observations.
`GameRoot.ReadAudioObservationJson()` exposes the live players and the last 64 ordered start/stop/
finish receipts, including PCM identity, command/timer, loop range, session revision and wait token.
Inspectors must collect these during execution; sequence gaps are not complete playback evidence.

**Confirmed source structure:** pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`sounddriver.asm:Load_Music` writes the music header's Timer B value; `Load_SFX` initializes channel
records without replacing it, and `UpdateSound` advances them under that timer. Note-frequency
register writes use separate frequency tables. SFX variants therefore retain the reached timer
context; `pitch_scale` is not a tempo substitute because it would transpose the sampled sound.
The existing [sound inventory](../../../docs/research/presentation/sound-data-inventory.md) owns the ROM/source
parity, command identities, type-specific channels and stream termination facts.

**Confirmed in a bounded private host observation:** JOIN opens its text window, waits for the
actual finite stream to finish, reissues previous music, and then accepts acknowledgement. The
source `csc08_joinForce`, `FadeOut_WaitForP1Input`, `PlayMusicAfterCurrentOne` and
`ApplyFadingEffectAndZ80BusUpdate` support this order. The source previous operation reissues the
prior command; it does not restore a PCM offset. Map-area field/battle music selection uses imported
area music and `PlayMapMusic` substitutions. Application retains wait tokens and player input
ownership; Godot reports service completion.

The selected inventory contains six music resources and 27 finite SFX timer variants. The additive
continuous world is 103,329,576 bytes, within the existing 100 MiB reader limit. Other package limits
are unchanged. A WASAPI Godot run observed Town's natural forward-loop
wrap while `Playing` stayed true without `Finished`, then ordinary Map 3 inputs reached JOIN.
An early acknowledgement retained the sound wait token. The finite stream ended naturally;
previous Town restarted at its beginning before acknowledgement returned to the field with flag 603.
The ordered player receipts were start 8, stop 8, start 19, finish 19, start 8. Native exit was zero.
This checks real resource playback and input ownership in that bounded route; it does not establish
original waveform/timing equality. The selected private resource inventory is admitted at local asset
commit `293c9460818f4768905be809e83488d77f698fba`, tree
`70196dde88e94b52bc482ecd2a8c8662c743787b`, manifest SHA-256
`C3951D26CE7E05996584A959AC9177A79DC6FF933F249B3766651B337A36326E`;
checkout and export preflight passed. Complete reached 7C provenance remains an H4 obligation. Its tracked
`manifests/audio-town-join-provenance.json` retains original capture identities, sample cuts,
reproduction parameters, loop evidence and the host receipts. Source WAVs and capture observers
remain in that private repository. Use the explicit asset commit/tree/manifest pins with
`python -m sf2tool.remake_assets checkout`; the temporary world is not an implicitly selected pack.

`manifests/audio-reached-inventory-provenance.json` owns the remaining capture protocols, exact
sample cuts and actual host receipts. Music commands 2, 5, 34 and 38 passed actual forward-loop,
continued-playing and clean-release observations through explicitly controlled field-music selections.
That tests their resource consumption, not natural battle-action triggers. The finite SFX variants
passed original driver termination, native lifecycle, complete WAV and unchanged-installation checks.
Their cuts retain unchanged PCM, including 441 samples before and after the selected audible interval;
the measured quiet separation permits at most one PCM16 unit. No normalization, noise gate or waveform
rewrite is applied. Initial-context variants retain their explicit inferred Map 3/Town context.

**Confirmed exact speech additions:** command 70 (`SFX_DIALOG_BLEEP_2_TIMER_BD`) and command 73
(`SFX_DIALOG_BLEEP_5_TIMER_BD`) retain inherited Timer B 189 from original music 34. The isolated
finite protocol dispatched at frame 243, observed channel 8 termination at 249 and all 13 channels
inactive through the 60-frame tail ending at 309. Pinned source spans end with `FF 00 00`; observed
cursors 6022 and 6055 match that terminal. Independently reviewed cuts retain samples
`[179311,187805)` and `[179313,187892)`, respectively 8,494 and 8,579 stereo PCM16 frames at
44,100 Hz. Both candidates equal the original selected sample bytes; no resampling, gain or pitch
change. These two isolated exports cost 49.3339547 seconds and 2,400 dump frames; retained natural
route/RNG accounting is unchanged. They do not prove natural original timing or waveform phase.

The private admission appends only two source WAVs, two runtime WAVs and their records in the two
existing manifests; all prior resources, provenance and host history remain unchanged. The selected
continuous world adds only those two audio rows, with its other content and old PCM/modernEndStep
values directly equal. Completed A/B/C observations retain their earlier selection: their actual used
rows are unchanged and they did not invoke these previously unresolved pairs. Partial receipt windows
are not claimed as an exhaustive trace; the existing exact-or-unique selector would reject those
requests in the old catalog. The D selection explicitly contains the two additions.

**Confirmed bounded D consumer:** natural adjustable20/remapped-gamepad/swapped/reduced-flash D
completes the ordinary winning route and settled Left/Down return without an added audio Wait.
Actual receipts match requested BD, asset BD, format and PCM identity: command 70 has 23 starts,
22 legitimate replacements/stops and one `Finished`; command 73 has eight starts, seven replacements/
stops and one `Finished`. All 31 starts are paired, with no sampled sequence gaps. Replacement is the
existing whole-clip covered-slot policy; these results do not claim original per-channel mixing.
The earlier D attempt's `audio-command-ambiguous` failure remains preserved; selector/runtime policy
is unchanged. Unvisited playback and full 7C/H4 bindings remain open.

Ordinary accepted field warps publish `warp-started` before transfer; rejected destinations and script
transfers do not. `WarpIfSetAtPoint`, `ProcessMapEventType1_Warp` and the source `WARP_SFX` reset own
this distinction. Audio consumes that origin marker once, before selecting destination music.
An actual R1 input prefix observed command 89 starting once in Town's inherited Timer B context.
The existing `door-opened` result selects command 92. Reattaching a result does not replay its effects.

Adjustable text consumes the imported sprite speech identity on alternating non-space revealed
characters; acknowledgement and choices consume command 67. Accepted battle spell/item selection
and cancellation use 66, and confirmation uses 67. These are modern UI bindings, not reproduction of
every original menu/window edge. An authored two-text adapter fixture with the original Bowie
sprite/speech binding observed command 73 replacement and natural `Finished`, plus ordinary Enter's
67, under both CB and D2 timer contexts. It collected every audio receipt without sequence gaps.
The full inventory includes the original Woman sprite 195's 72/CB voice; a failed reduced fixture
omitted that entry while incorrectly assuming the entity was Sarah. That fixture failure does not
establish a missing reached asset. The complete pack and source-derived speaker metadata agree.

### Explicit previous music

**Confirmed source structure.** At SF2DISASM
[`c834c652b6862bc5679fd7f69a38a7093206efc6`](https://github.com/ShiningForceCentral/SF2DISASM/tree/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm),
`ApplyZ80BusUpdates` in
[`applyfadingeffectandz80busupdate.asm`](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/tech/interrupts/applyfadingeffectandz80busupdate.asm)
delays queue processing when `WAIT_FOR_MUSIC_END` is set and channel 1 is still in use. Command
`$F0` sets that gate. The `$FB` branch consumes the previous stack entry and submits its command
when reached. `PlayMusicAfterCurrentOne` in
[`music.asm`](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/tech/sound/music.asm)
queues the gate and then its desired command. The Map30 [fixed-wait caller](../application/dwarven-mine-cannon.md#explicit-music-return-2549)
submits `$FB` directly. Original hardware timing and acoustic behavior are **Unknown** at this seam.

In the remake, `SoundWait` keeps its logical and actual delivery gates. Direct `PreviousMusic`
consumes the known stack for the current context, even while the profiled finite stream is still
playing. The ordinary adapter pops the same entry, starts it from the beginning and acknowledges
the presentation. A replacement records a stop when the old stream was still playing. A stale
completion cannot satisfy a watch on the new generation. Missing and invalidated history still
reject. See the [finite-music policy](../../../docs/design/contracts/interface/music-wait-service.md#accepted-modern-finite-music-policy).

**Confirmed bounded inventory.** For the roles recorded by
[the Tristan selection](../content/metadata/selection.json) at `f1d62010`, the gameplay world
has 1,429 programs, 26 `PreviousMusic` instructions and 25 `SoundWait` instructions. The
producer lowers direct requests through `remake_exploration_items.py` and helper pairs through
`remake_exploration_joins.py`. The helper sites all have a preceding text instruction and adjacent
`SoundWait` and `PreviousMusic` in the same program.

| Current world family | Sites | Boundary |
| --- | ---: | --- |
| Recruit and outcome text | 24 | 23 `MUSIC_JOIN`, including three `abcs-battle*` sites and eight `cs-5a8e6`–`cs-5aa7a` sites, plus one `MUSIC_SAD_JOIN` in `cs-540c0`. Keep the helper gates and the existing eligible join Confirm path. |
| Item text helper | 1 | `byte-54c8e:10–11` waits explicitly on `MUSIC_ITEM` after the item-116 text and before restore. The Map30 rule introduces no shortcut through this wait. |
| Map30 fixed wait | 1 | `loc-5a296:7` has `MUSIC_ITEM`, text, 100 ticks, close and F761 before direct restoration. Both ordinary and accelerated reading use this request. |

The generated Caravan service is separate from the serialized inventory. Its explicit previous
request follows headquarters music, the service, a fade and walking restoration. It already
uses the same history pop. Segment skip still requires presentation delivery. Engine checks cover
nested replacements and repeated pops, stale receipts, empty history and map/area invalidation.
The counts describe the selected prepared world. Natural execution of every helper site remains
**Unknown**.

Reproduce the inventory from the configured checkout against the same selection:

```powershell
. ./local/private-inputs.ps1
$selection = uv run --locked python -m sf2tool.remake_media_selection | ConvertFrom-Json
@'
import collections, json, sys
from pathlib import Path

programs = json.loads(Path(sys.argv[1]).read_bytes())["world"]["programs"]
counts = collections.Counter()
for row in programs:
    instructions = row["instructions"]
    for index, op in enumerate(instructions):
        if op.get("kind") == "SoundWait":
            counts["SoundWait"] += 1
        if op.get("kind") != "PreviousMusic":
            continue
        helper = index > 0 and instructions[index - 1].get("kind") == "SoundWait"
        family = next((r["resource"] for r in reversed(instructions[:index])
                       if r.get("kind") == "Sound"), "unbound") if helper else "direct"
        counts[family] += 1
        print(f"{row['id']}:{index} {family}")
print(len(programs), counts)
'@ | uv run --locked python -X utf8 - $selection.SF2_PRIVATE_EXPLORATION_CONTENT
```

### Accepted fast-text speech policy

The user accepted [the 9A/10A fast-text omission](../../../docs/decisions/0010-map3-battle01-product-acceptance.md#accepted-fast-text-speech-omission):
instant text and reveal-all input skip speech for omitted character reveals. Reveal itself leaves
already-playing tails intact; later legitimate cue replacement still applies, including normal
source-defined confirmation replacement. Normal source-specific confirmation cues remain required,
without adding67 to every Ack. Reveal-only emits no Ack, confirmation cue, tick/RNG advance or wait
for omitted speech, and Ack does not wait for a tail to finish. Adjustable text retains the configured
modern reveal speed and imported speaker identity. These rules use the existing adapter and whole-PCM
replacement policy; they do not introduce another cue or audio scheduler.

**Confirmed bounded actual coverage:** the accepted A-D settings matrix compares the executed route's
semantic inputs, ordered logical observations and gameplay/RNG state. C contains84 synchronous
early Confirm inputs with unchanged token, revision, tick, RNG and input state, and no submitted
result; D confirms naturally delivered text. New A's instant session has a gap-free1049-receipt
audio stream with no speech commands70–74 and51 starts of67 (36 replacements/stops and15 natural
completions). These totals prove bounded consumption, not a cue-to-Ack binding for every occurrence.
D's62 speech receipts cover70/73 at BD:31 starts,29 replacements and two natural completions.
The [settings and same-session observation owners](../evidence/retained-comparisons.md#same-session-actual-observation)
retain the selected inputs and reproduction routes; these observations do not backfill old sessions.

**Unknown actual reveal-tail interval:** C's synchronous input records carry gameplay fields but no
before/after sound identity. Its sampled audio retains391 distinct receipts, including74 playback
and confirmation67;47 early inputs have a same-token/revision sample with a playing voice. Such samples
cannot prove that the same voice remained playing across reveal. A sparse later `Finished` is not
sufficient. That historical C claim therefore retains this observation limit: a
bounded actual reveal while speech is playing would need the same startSequence/voice before and
after, no reveal-induced stop/restart/new speech or67, and actual later completion or legitimate
replacement. No new acceptance family or route/settings rerun follows from this limit.

**Confirmed controlled reveal-tail mechanism:** the accepted
[consumer boundary review](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/600#issuecomment-5957595317)
at commit `1c26b48640b1ef16401d23893e05a237a26ec9c5` independently read the real window-06 reveal:
the same speech voice startSequence2/cue/slots remains Playing before and after input, with unchanged
logical context/result range, no new dispatch receipt, and one later natural Finished at sequence3.
This disclosed controlled program establishes the mechanism; it does not fill C's natural interval.
Direct readback verifies the voice PCM against the current selected world. RevealText,
SpeakRevealedCharacters and HandleAction are unchanged since that accepted witness. Later capture,
resource and view observations do not alter those input/speech methods; SessionAudio's additions
record immutable receipts/session identity and expose state without changing replacement or callback
behavior. Reuse this evidence when those dependencies remain unchanged; a commit change alone does
not require another native observation.

The [continuous contract](../../../docs/design/contracts/milestones/map3-battle01-continuous-scenario.md)
reports the accepted omission independently of state equivalence and actual lifecycle coverage.
Normal-reveal speech, actual completion and7C provenance remain required where applicable; unobserved
coverage stays Unavailable. Historical CB/D2 speech consumption PASS is not state-equivalence evidence,
and the completed instant-fixture observation failure remains preserved. Full H4 remains incomplete.

Town's inferred PCM loop uses an exact recurrence of all ten original driver channel records at
frames 2757 and 8618 in the controlled export. The reviewed candidate loop is sample frames
1,894,900 through 6,208,289 (exclusive), at 44,100 Hz stereo PCM16. The export bridge's startup
buffer and possible adaptive resampling prevent claiming exact hardware sample phase. Reproduction
requires the retained private capture/configuration, candidate manifest and ordinary-input host
observation; neither the loop interval nor a waveform seam metric alone proves the host result.

### Ordinary door obstruction and audio

For source-populated exploration, entity obstruction is checked at the resolved candidate position
before door copying, ordinary warp dispatch or movement. The mover's `FlagsA` bit5 enables the
check; other host-visible entities obstruct only with bit7 set and either their current or reserved
position within strictly 256 fixed-point units on both axes. The existing `EntityMotion` predicate
owns that geometry. A rejected move updates facing but leaves the door layout unchanged and emits
no `door-opened`, so it cannot request sound92. A clear approach still copies the door before map
traversal, then selects any step event from the copied layout. Non-populated authored maps retain
their existing occupancy/warp policy.

**Confirmed source structure:** pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`code/common/scripting/entity/entityscriptengine_2.asm:esc02_controlCharacter`,
`loc_51A8` through `loc_5218` checks mover bit5, other bit7, current and reserved positions before
`loc_5278` calls `OpenDoor` for marker `0x0400`. `code/gameflow/exploration/exploration.asm:OpenDoor`
applies the matching copy before requesting92. The source scan itself uses flags and coordinates;
host `Visible` filtering remains the existing engine abstraction, not a claim of a separate original
visibility predicate. Removed entities are off-map; natural reach of a particular obstructed doorway
remains **Unknown**, while changed valid engine states are covered directly.

**Confirmed bounded consumer:** `engine_private_exploration_observation.gd` case `map3-door`
uses a controlled ordinary approach from Map3 `(4,7)` to the existing door at `(4,8)`, the unchanged
private audio pack and real key input. It observes one `door-opened`, one playing92 at inherited
TimerB `0xCB`, natural `Finished`, post-copy traversal/input availability and no replay on redraw,
repeated projection or revisiting the opened doorway. It does not run the full Map3-to-battle route
or establish original timing. Engine cases vary positions, current/reserved obstruction, the strict
distance threshold, disabled flags, hidden/retired entities, non-doors and repeat-open behavior;
blocked attempts preserve layout, gameplay time and RNG. SessionAudio's existing event consumer is
unchanged. This slice does not close other cue bindings, JOIN or gameplay-opportunity differences.

### Action-choice menu audio

A successful battle submit that enters or leaves `BattleSelectionStage.ActionChoice` plays command
65 once through the existing UI audio callback. This boundary takes precedence over generic 66/67
selection/confirmation sounds: entry, cancel back to movement, and selection of Stay or a target
action all use 65. Rejected submissions, accepted operations that remain in the same stage, and
redraws do not add a menu-boundary cue. Other existing UI bindings are unchanged. The rule uses
before/after selection state for any actor; it adds no engine event, window RNG or gameplay delay.

**Confirmed source structure:** pinned SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`,
`code/gameflow/battle/battlefunctions/battlefunctions_2.asm:ProcessBattleEntityControlPlayerInput`
selects the outer action menu after movement/stop validation. Its `ExecuteDiamondMenu` caller in
`code/common/menus/diamondmenu.asm` uses `MoveWindowWithSfx` for both opening and A/C-confirm or
B-cancel closing. `code/common/windows/windowengine.asm:MoveWindowWithSfx` submits command 65
before moving the window; directional menu selection's 66 is a separate edge. The retained original
65 request PC `0x48F4` identifies this shared window routine, not all its parent callers. No original
request-count target or cue on every dialogue/window follows from it.

This is the current modern ActionChoice lifetime's source-backed audio mapping, not complete
original diamond-menu/window presentation, nested menu behavior, timing or input-polling parity.
The consumer uses the already admitted original 65 resource and current music timer context.
Set `SF2_BATTLE_SCENE_MENU_AUDIO=1` with the source-world scene observer below to exercise ordinary
entry, cancel/reentry, Stay, target selection, rejected and same-stage inputs for two actual actors.
The observer checks exact per-input starts, the actual 65/BD player, natural `Finished`, legitimate
same-slot replacement and no redraw replay or gameplay work during playback-tail collection.
Normal/reduced-flash runs preserve the same semantic inputs and ordered session observations;
this bounded check does not establish the separate instant/adjustable text or full host Option A
requirements. Missing or ambiguous SFX content remains an explicit error under the finite selection
policy below.

### Finite SFX overlap

The session audio owner uses a modern whole-PCM mixing policy: disjoint and partially overlapping
groups continue playing together; equal or fully covered groups replace the old clip. Partial
overlap preserves the old whole clip and starts the new one, so a Herb tail cannot block ordinary
menu input. Repeated requests replace their previous group instead of accumulating voices.
An admitted command without a
reviewed slot classification fails with `sfx-slots-unavailable`. Missing or ambiguous content remains
explicit. No extra action wait or gameplay tick is introduced for a cosmetic effect's tail.

Finite SFX selection prefers the exact command/current-music Timer B pair, then the explicit
same-command default, then the legacy unique admitted finite PCM. Without a default, zero finite
candidates fail as unavailable and multiple candidates fail as ambiguous. Named resource playback
resolves the named cue's command through this same selection, including when a different resource
has the exact requested timer. This accepted modern approximation changes neither music selection nor PCM,
cue identity, recorded Timer B, sample rate or pitch. Playback receipts retain the asset's `TimerB`
and separately record `RequestedTimerB`. It does not change the original `Load_SFX` inheritance fact.

### Explicit finite defaults

High rigor for [#1888](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1888):
selection failure can stop presentation completion and subsequent input. The bounded outcome is
stable existing finite-cue fallback as timer variants are added. Preserve music/history, slot
compatibility, PCM, source facts and the existing replacement groups. Acquisition, retiming, new
asset infrastructure, lifecycle changes and a hardware-fidelity expansion are outside this slice.
Acceptance covers real Content/selector behavior and the actual adapter at the retained death seam,
a different unmatched command/context, named playback, completion and later ordinary input.

The existing private selection's `audioDefaults` maps decimal command strings to selected cue IDs,
for example `"116": "SFX_BATTLEFIELD_DEATH_TIMER_BD"`. These explicit modern presentation choices
include the selected finite commands, even when presently unique, so another admitted variant does
not implicitly redefine fallback. They are not original driver timing findings. The existing
producer marks only that row with optional `defaultForCommand: 116`; omission retains old-package
behavior. Missing selected cue, another command, music or a looping resource rejects preparation.
Content rejects a row whose designation differs from its own finite SFX command, and rejects a
second designation for that command. The designation is on an existing row, so it cannot name a
dangling cue. Existing command/timer and cue uniqueness still apply. No save field is introduced.

`ExplorationAudio.SelectCue` owns the single resource decision consumed by `SessionAudio`, including
entry suppression and named cues. The integer command and a named cue for that command therefore
choose the same resource in the same music context. The requested named cue must itself exist;
its name does not force a mismatched recording or bypass exact/default selection. Missing resources
and undeclared ambiguity remain explicit errors.

Run the actual engine selection/Content cases with the locked SDK from `remake/`:

```powershell
. ../local/private-inputs.ps1
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj `
    --configuration Release --no-restore `
    --filter 'FullyQualifiedName~FiniteAudioSelectionTests|FullyQualifiedName~SceneMusicContextTests'
```

The bounded native entry is `probes/engine_finite_audio_default_observation.gd`, backed by
`FiniteAudioDefaultObservation.cs`. Load the same ignored input configuration, select the unchanged
private inputs and the explicitly prepared review world with the existing `SF2_PRIVATE_*` variables,
and set `SF2_AUDIO_SELECTION_OUTPUT` to a fresh ignored report path. Build the actual Debug adapter
with the locked SDK, then launch the existing selected Godot/project with `--headless --audio-driver
Dummy --script res://probes/engine_finite_audio_default_observation.gd`. No import, screenshots,
emulator or original recording is needed. This controlled observer consumes admitted existing PCM,
uses native Finished and records actual/requested timers; it does not prove natural original reach.
The registered `handoffs/issue1888` preparation/launcher and reports own exact private selections.

Resource plan: one 100 MB accepted-world read plus bounded JSON/PCM processing, linear in selected
input size, estimated peak memory below 1 GiB. The review candidate keeps old-slot music history and
all non-audio data, omits unrelated music and the exact116/194 and67/194 resources to expose fallback,
and copies only its required relative WAVs/encounter inputs. Measured candidate plus inputs is
156,744,153 bytes; total preparation/reports budget160 MiB on the selected H-volume scratch, serial
native observations bounded60s (renderer case120s). No API/model cost, media acquisition or full-pack
copy. Replan before exceeding this bound. Accepted inputs, original failures and earlier outputs
remain read-only. The candidate is a controlled review selection, not a complete player pack.

**Confirmed bounded consumption:** the Content/selection and existing scene-music selection totals
17 passing behavior cases. Six actual SessionAudio starts each receive one native Finished: death
by command and named cue at requested194/actual189, validation by name at194/203 and command at198/203,
then integer and named exact65/194 despite the CB default. Music returns from ATTACK to MAIN_THEME
through the existing history. All receipt PCM identities and sample rates match the admitted rows.
The direct run exits0; its existing two ObjectDB warnings remain separate.

From the unchanged retained `en-fight04` input slot, ordinary Continue and native combat consume
death116 at requested194/actual189 (start48, Finished56), then regain player control, Save and product
Menu Quit0. Its94 sampled receipts are contiguous. A separate cold Continue/Save preserves the full
decoded slot data exactly. The stable published `battle-en` input also completes ordinary combat,
Save and Quit0. These are actual inputs on a controlled audio selection, not a complete natural
journey. Renderer runs retain two ObjectDB warnings and NVAPI diagnostics; #1716 remains open.

Preserved preparation/observation failures: the first direct candidate lacked required relative
encounter inputs; the initial new unit fixture expected a battle rather than exploration result;
the stable earlier-round battle slot did not reach death and its explicit observer assertion failed.
The corrected death observation uses the exact historical input, without editing its state. Old
`en-fight03/04` ambiguity failures and #1876's completed aggregate/targeted correction remain in their
original handoff; no old aggregate rerun or retroactive pass is claimed. This slice adds no captures.

**Confirmed source structure:** pinned `sounddriver.asm:Load_SFX` initializes only non-FF channel
entries, and its type-2 effects have separate temporary YM records. `StopMusic` preserves these
extra records. The existing H2 sound inventory's `sfxModel.entries.activeSlots` supplies the bounded
classification in `SessionAudio`; command names and type numbers alone are insufficient. Commands
76 (Desktop arrival), 83 and 102 occupy PSG tone3, YM6 and PSG tone3 respectively; 113 occupies YM4/5 while 67 occupies PSG tone3.
The former single player truncated 83 on level sound 102 and recovery 113 on confirmation 67 in
retained ordinary controlled scene observations. These are independent cue-lifetime defects, not
waveform-fidelity requirements. Classification of PSG noise and tone slots expresses replacement
identity only; it does not prove acoustic independence or reproduce their chip coupling.

`ReadAudioObservationJson()` includes each live effect's cue, command, source slots, actual
`Playing`/position and start receipt sequence in `sounds`. Every voice retains its own actual
`Finished` callback. Already-ended voices await that callback; `Playing == false` alone is not
reported as completion. Replacement and disposal disconnect callbacks and release streams/nodes.
The receipt window remains bounded; inspectors must collect it without sequence gaps.

For the existing controlled physical reward and Herb source-world observation modes below, set
`SF2_BATTLE_SCENE_DISJOINT_AUDIO=1`. The observer samples actual simultaneous players and checks a
pair of independently completed instances (83/102 or 113/67). Rapid later tone input may replace a
tone; it must not truncate the independent reaction sound. After product input release, the observer
collects the playback tail and requires unchanged gameplay state. This is observation latency,
not a product wait. Pair normal/reduced-flash runs using the same semantic inputs and compare their
session observations; no full host Option A conformance follows from an audio overlap check.

**Confirmed, bounded actual consumer observations:** the controlled physical reward and Herb modes
each passed normal/reduced-flash WASAPI runs with concurrent players and independent natural
completion. Each settings pair produced identical ordered session observations and final shared RNG;
playback-tail collection left the input-ready gameplay state unchanged. An independent adapter-only
owner additionally observed reverse arrival, starts after completion, same-slot/full-coverage
replacement, preserved playback on unknown/missing rejection, duplicate-result
suppression and stream/callback disposal. It reused admitted PCM and did not mutate a game session.
PSG noise/tone coverage was a slot-lifetime check only. Earlier observations that ended before the
queued `Finished`, or required a rapid UI tone to survive legitimate same-slot replacement, remain
failed observations; no engine or source rule was changed to satisfy them.

**Accepted modern approximation:** source slots are inexpensive replacement groups, not hardware
output masks. Partial overlap can retain a source voice that the original would replace. Exact
channel masking, chip coupling, sample-perfect mixing and live timer changes within a PCM clip are
outside the current audio goal and do not block the playable milestone. The proposed #554 stem/core
investigation was abandoned as unnecessary under this policy, not delivered.

`SF2_BATTLE_SCENE_PARTIAL_AUDIO=1` observes ordinary Herb-to-menu overlap, actual completion and
unchanged gameplay during tail collection. Independent adapter observations cover partial overlap,
rapid bounded replacement, full/disjoint groups and disposal.

### Sound-fade request and effect lifetime

**Confirmed source structure:** pinned SF2DISASM `c834c652b6862bc5679fd7f69a38a7093206efc6`,
`disasm/code/common/tech/interrupts/applyfadingeffectandz80busupdate.asm:ApplyZ80BusUpdates/@IsFadeOut`
forwards command253 asynchronously; the F0 `WAIT_FOR_MUSIC_END` gate is separate.
`disasm/code/common/tech/sound/sounddriver.asm:Fade_Out`, `UpdateSound` and `StopMusic` distinguish
shared music/type-1 records from the extra type-2 records. `PSG_ParseToneData:loc_DF2` excludes tone3
from incremental attenuation; `PSG_ParseNoiseData:loc_F88` attenuates noise. Type-2 YM/DAC paths bypass
fade attenuation and survive StopMusic. `Load_Music` stops shared records and resets fade state;
`Load_SFX` does not. Same-music suppression can prevent that reload. These named source seams establish
structure, not natural caller reach, original fade duration or a reproduced audible defect.

**Implemented bounded modern policy:** the existing half-second service ramps whole music/noise PCM,
leaves tone3 gain unchanged until terminal stop, and preserves type-2 lifetime. Admitted tone3 commands
are66/67/70/72/73/74/79/102, noise89, and type-2 commands65/77/81/83/92/113/116. New noise inherits active
fade gain. Repeated requests/progress cannot brighten playback; each actual begin records253 even
without playing music (asset metadata is then null). Actual new music cancels the old fade and stops
shared effects. A same-cue request preserves an active fade. Once the fade completes, a later
request for the same looping cue starts playback at its ordinary gain and keeps the existing music
history and generation binding. Finite requests that match the current cue stay suppressed even
after completion. An explicit cut clears the fade state and stays silent on a duplicate request.
Later canceled progress cannot stop the replacement. Terminal stops do not manufacture `Finished`.
Already-ended players retain queued actual callbacks. Existing whole-clip replacement and disposal
rules remain in force.

The generic `SoundFade` presentation issues one begin per token and retains its existing completion
and input ownership. Battle entry/end retain their own existing service boundaries. Neither wait is
proof that original253 waits: `InitializeBattlescene` requests253 then performs background/palette
work, while `EndBattlescene` requests253 and closes windows. No asynchronous source-script mapping or
logical clock/RNG policy is added here.

**Confirmed bounded actual consumption:** independent Godot/WASAPI players with unchanged admitted
assets cover gain/terminal stop, effects started during fade, surviving type-2 natural completion,
no-music/already-ended cases, repeated begin, suppressed same music, replacement interruption, bounded
rapid replacement and disposal. The tracked `engine_private_exploration_observation.gd` case
`SF2_PRIVATE_EXPLORATION_CASE=sound-fade` takes an explicitly authored host resource through
`SF2_FADE_FIXTURE_HOST`: pending SoundFade, early ordinary input blocked, actual gain/stop, one completion
and one253 despite redraw. Its host reuses admitted content in memory with PresentCue(SoundFade),
WriteFlag(7,true), EndProgram. The existing host continues simulation ticks during presentation;
those observations remain explicit, and RNG is unchanged. This is authored service coverage;
no naturally reached generic SoundFade instruction was established in the admitted source world.

The [composed audio consumer binding](../../../docs/design/contracts/milestones/map3-battle01-continuous-scenario.md#composed-reached-audio-consumer-binding)
now associates the complete selected A playback inventory with legitimate replacement/fade causes
and the actual scene/JOIN releases. Source slot headers are read from the pinned original driver,
using the maintained sound inventory parser. A cue with one outstanding start has a unique actual
terminal association; current service tokens may change while its tail plays. No new playback ID is
needed for that selected channel. Ambiguous simultaneous same-cue starts remain Unavailable.
The terminal looping battlefield music needs no invented end. Finite effects retain real Finished
callbacks or legitimate covered-slot replacements, including tails surviving shared music release.

**Incomplete:** original hardware/per-channel timing, historical C reveal intervals and other H4
consumer families remain outside this A binding. The
[physical scene consumer](battle-scenes.md#physical-battle-scenes) implements a bounded battle-action music/SFX and
input-release subset; the bounded HEAL consumer is described below. The modern half-second service
is not source-timing evidence. Neither successful resource
requests, counters nor a build proves actual audible consumption or continuous 7C/8D/H4 acceptance.
JOIN uses the [accepted modern finite-music clock](../../../docs/design/contracts/interface/music-wait-service.md#accepted-modern-finite-music-policy)
in addition to actual PCM completion. Explicit `modernEndStep` metadata belongs to Application
content; SessionAudio binds actual playback to its semantic generation and cue. The host's finite
completion receipt never creates logical work. Previous music becomes logically eligible at the
gate sample but actually restarts after both the complete helper group and whole-PCM finish.
Duplicate current requests preserve playback/generation; changed active-helper playback reports an
error. No source clock claim follows from the profile or actual callback. Field-Wait eligibility and
PCM duration cannot supply an original clock binding. The accepted
[fast-text speech omission](#accepted-fast-text-speech-policy) retains its separate deviation report,
same-semantic-Wait/acknowledgement comparison and bounded actual coverage limits.

## BUFF PSH delivery

[BUFF playback](spell-presentation.md#buff-family-playback-2282) emits one77 and fourteen accelerating97 cues. Pinned `sounddriver.asm:sfx_21` type2 activates only YM5; SessionAudio admits97 in the existing replacement group. Its prepared Timer CB clip uses the existing sole-variant fallback in battle Timer C6. This is modern bounded playback, not a hardware timing claim. The original missing-command and missing-slot failures remain in the consumer owner.

`CanSelectSceneEffects` checks optional effects using `ExplorationAudio.SelectCue` against the
upcoming scene music's Timer, so Initialize and subsequent phases make the same selection.
Unavailable/ambiguous groups return false; no media admission error is caught or repaired.
[BUFF compatibility and direct observations](spell-presentation.md#buff-optional-group-compatibility).
