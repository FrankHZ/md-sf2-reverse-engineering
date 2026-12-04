# The royal chamber choice and ending-kiss picture

An ordinary north step from Map20 (19,53) onto (19,52) should let Bowie refuse,
walk away and ask again, or accept, approach Elis and see the kiss picture.
Acceptance ends when the picture window has been deleted, the map script has
returned and its caller enters `PlayEndingCredits`. The [chamber candidate](ending-granseal-return.md#exploring-the-royal-chamber)
currently stops before the question. This is the design for one implementation
ticket under [#2620](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2620).

High rigor applies to the handoff between the source compiler, GameSession,
private content and the Godot field view. The scope ends before credits playback,
the end cutscene, WitchEnd, bonus battle, restart, completion storage and release
selection. Natural victory and original frame timing remain **Unknown**.

## From the step to the branch

**Confirmed:** The F543 Map20 setup dispatches the marker to
`Map20_21F_ZoneEvent0` in table order. F982/F983 gate the first Minister hint
and F984 gates the second. The kiss callback has no flag predicate. It requests
sound fade, calls `cs_632EA` (Bowie init, wait 1, shiver), clears the speech
word and displays 4014. The raw Yes/No prompt defaults to Yes. Left selects
Yes, Right selects No, confirm accepts the selection and cancel returns No.
The return word is zero for Yes and −1 for No/Cancel.
[Chamber callback, approach and service](../../../docs/research/chapters/final-confrontations-ending/granseal-chamber-interactions-and-ending-kiss.md#zone-admission-flags-and-complete-choice-route)

Use the existing movement, text, choice and return owners. Lower the bare
speech clear at this site to a null current speaker and bind 4014 as narration
with no event speaker, portrait open or speech SFX. Leave the stored portrait
selection alone. Preserve normal text reveal and paging.
`services.direct_prompt` already emits `prompt-yes-no` with
a `noTarget`. Its choice owner handles held-entry release, selection and menu
closure. Neither branch writes F89, a hint, an awakening or an ending flag.
Use the existing `SoundFade` delivery before the helper. Its half-second modern
service serializes the fade here. Original $FD is queued asynchronously.

| Result | Program and player control |
| --- | --- |
| No or Cancel | Branch to `byte_632E0`, play command 32 followed by Town (8), then `rts`. Let the ordinary zone return close its windows and finish arrival. The next free step works, and a fresh marker crossing can ask again. Preserve the current party, flags and room. |
| Yes | Keep script ownership through `cs_EndingKiss`. Close text, release the camera target, request a right turn for Bowie, set speed 8/8 and wait 30 before playing Ending (41). Run the asynchronous up-right and two right moves with their 10/10/16 waits and waiting stop-motion scripts. Preserve the intervening 80/50 waits, animation-stop request, change to 4/4 and final wait 120. Let the motion runner determine positions when moves are interrupted. Then enter the picture service. |

**Confirmed:** `SOUND_COMMAND_INIT_DRIVER` and `MUSIC_STOP` both equal $20.
The 68k's same-music test and bounded stack update apply to this music command.
Bank 0's `Music_32` uses Timer C8 and points all ten channels at channel end.
The driver's normal music load stops shared playback and clears fade state.
The chamber candidate already binds 32 to one silent stereo frame.
[Command routing](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/tech/interrupts/applyfadingeffectandz80busupdate.asm) ·
[Driver load](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/tech/sound/sounddriver.asm) ·
[Bank target and existing prepared cue](../content/music-command-inventory.md) ·
[Audio delivery](../godot/audio.md#sound-fade-request-and-effect-lifetime)

Resolve the alias at lowering and emit ordinary `Sound(MUSIC_STOP)` followed by
`Sound(MUSIC_TOWN)`. On a Town start, fade retains the music identity. Changed
requests advance the generation to 32 and then 8, leaving 32 and the earlier
Town at the head of Town's previous stack, subject to its existing depth and
context rules. SessionAudio cancels the fade on replacement, applies normal
shared-effect lifetime and starts Town at ordinary gain. `CutMusic` would leave
the current identity in place and lose the silent history entry. On Yes, deliver
41 once as finite PCM. Its natural finish gives the picture no completion signal.

### Live HP at the two approach writes

**Confirmed:** `csc23_setEntityFacing` reads the actor byte followed by a
separate facing byte. `csc1C_stopEntityAnim` and its start counterpart
`csc1B_startEntityAnim` read a big-endian actor word. Before resolving a field
entity, all three call `AdjustScriptPointerByCharacterAliveStatus`. It tests
bit 7 and the ally count on the low byte. For character IDs 0–29 it reads the
party member's current HP. Zero skips the two operand bytes and the write.
Bowie is member 0 at both approach sites. The Minister's `setFacing 128,DOWN`
bypasses the HP lookup. [Source operands and guard](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/map/mapscriptengine_1.asm) ·
[Approach and known engine gap](../../../docs/research/chapters/final-confrontations-ending/granseal-chamber-interactions-and-ending-kiss.md#complete-approach-script-and-motion-boundary)

Today's field `face` and `entity-animation` instructions perform their writes
unconditionally. Add an optional `aliveGuard` actor ID to each. In the source
compiler decode the first operand at the macro's width, then use the character
byte for the entity reference and, only for 0–29, emit `"aliveGuard":"ally-N"`.
For a word this byte is `operand & 0xff`. The existing `follow` reader uses
the high byte of its own operand. Keep that decoding specific to `follow`.
Only the three named map macros emit this field. Older authored or private
rows without it continue to execute as written.

Read the field as a nullable `ActorRef` on `SetEntityFacing` and
`SetMapEntityAnimation`. In their exploration runner cases look up that actor
ID in `Exploration.Party.Actors` before resolving the target entity or alias,
as `FollowEntity.AliveGuard` and `BranchAlive` do for their HP tests.
An explicit guard whose party record is missing follows the
existing `missing-party-member` failure. At HP zero advance to the next
instruction without changing facing, requesting a sprite refresh/wait or
writing the animation counter. Otherwise perform the existing operation.
The source character selects the guard even when aliases change the target's
physical slot. This keeps instruction addresses stable and the separate
battle-facing dispatch intact. Camera, speed, motion, waits and the picture
service execute at either HP value. The approach preserves the actor's HP.

## One picture service in Application

Add one `play-ending-kiss` instruction. A generic `PresentCue` lets the host
complete a whole effect, which would put the reveal order, palette changes and
return point inside Godot. Instead the runner parks the **current** cursor on
this instruction and installs an immutable `EndingKissWait(Token, Phase, Elapsed)`.
The phases are `AwaitMount`, `Running` and `AwaitRemoval`. The single resource
is `ExplorationVisuals.EndingKiss`. Window intent, fill count and palette
targets are derived from the wait. Existing callers and `SimulationTick` stay
in StoryState. The view owns only disposable drawing and audio resources.

| Boundary in the modern service | Required result |
| --- | --- |
| Enter, elapsed 0 | Publish one blank bordered window and suppress gameplay input. After the view actually draws that window, accept `CompletePresentation(token, EndingKiss)` at the current session/revision. Replace the mount token with a fresh running token. |
| Steps 1–64 | Advance one source fill pass per admitted simulation step. After pass 48 (source D7=$10), start darkening banks 1, 3 and 4. Bank 2 retains the picture colors. |
| Steps 64–424 | Hold the complete image for 360 steps. At 424 target bank 1 to black. |
| Steps 424–1294 | Keep the picture on screen for 870 steps. At 1294 target all four banks to black and return from the inner renderer into the outer hold. |
| Steps 1294–1474 | Hold for 180 steps, then request window removal. Retain black field display for the caller. Only after the view detaches the window and releases its texture may the matching completion return the service. |

`AdvanceSimulation(wait, ticks)` uses the existing field program clock and
bounded tick batches. Run the normal service with the caller's entity-update
policy once per step, advance `Elapsed` once, and stop the batch at removal.
Palette interpolation consumes
those same steps inside the holds. Both delivery edges are presentation waits.
Reject early completions while running, mismatched kinds/tokens, duplicate
edges and submissions for a stale session/revision. Reserve the EndingKiss
completion kind for this instruction. A redraw, audio finish, timer callback,
lost focus, confirm, menu action or skip cannot finish it.

On successful removal, clear the wait, advance exactly one instruction and
execute the real `csc_end`. Its normal cleanup pops the script caller. Lower
the following `jsr PlayEndingCredits` as a call to a named program with the
existing unsupported native instruction at entry zero. That is the sole new
reachable frontier. Preserve the call site and symbol in the stop. The host
keeps its normal stopped-program UI. Field input, a successful campaign result
and subsequent ending calls are unavailable there.
[Session and programs](session-and-programs.md) · [Original control boundary](../../../docs/design/contracts/system/special-screen-control-flow.md#ending-control-boundary)

## The private picture and its field projection

**Confirmed:** The window starts at tile (7,7), 18×14 tiles including a
one-tile border. The 16×12 interior references 192 sequential 8×8 tiles in
palette 2. The $8080 destination retains the window position. The routine
sets the fade maximum to 5, copies current palette 3 to 4 and base 3, installs
the kiss palette in bank 2 and snapshots the current banks to base. It blanks
the working tiles before the fill. Requests to update base palettes back up
current colors for interpolation. Normal return deletes the allocated slot and
balances the window count. It leaves the hiding override, fade maximum, palette
targets, scratch/VRAM contents, camera target, actor state and music as reached.
[Window and palette operations](../../../docs/research/chapters/final-confrontations-ending/granseal-chamber-interactions-and-ending-kiss.md#kiss-service-resourcewindow-interface-and-return) ·
[Graphics contract](../../../docs/design/contracts/graphics/special-screen-asset-data.md) ·
[Special-screen evidence](../../../docs/research/presentation/special-screens.md#ending-screens)

Use the exact visible nibble order. For pass `p = 1..64`, tile `t = 0..191`
and the source's 64-byte permutation `P`, the revealed in-tile pixel is
`k = P[(64 - p + P[t & 63]) & 63]`. Read its high nibble for even `k`, low
for odd. Its image coordinates are `8*(t % 16) + k % 8` and
`8*(t / 16) + k / 8`, using integer division. A pass publishes one pixel per
visible tile. The assembly visits 256 slots, but the two $600-word transfers
publish only tiles 0–191. Pass cadence and interpolation on the modern clock
are implementation choices. [Pinned fill loop and table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/specialscreens/endkiss/endkissfunctions_0.asm)

Prepare a single optional object at `candidate/world.json#/world/presentation/endingKiss`
with `indices` (base64, 12,288 row-major bytes in 0..15), `colors` (16 legal
Mega Drive palette words) and `fillOrder` (64 integers, permutation of 0..63).
Read the pinned `tiles_EndingKissPicture` and `palette_EndingKissPicture`
spans from the verified US input and the one table from SF2DISASM `c834c652`.
Reuse the Stack decoder and 4bpp tile decoder. The lengths are 6,144 decoded
bytes and 32 palette bytes. Use the same optional object and reader for the
small authored pattern. Require a valid binding whenever a program contains
the instruction. Existing packages may omit both. Keep the private object,
table values and WAV in ignored candidate output. [Registered decode](../../../tests/fixtures/h2/special-screen-graphics-decode-v1.json) ·
[Palette identity](../../../tests/fixtures/h2/special-screen-presentation-static-v1.json) ·
[Existing indexed asset reader](../../src/Sf2.Remake.Content/Scenarios/ExplorationAssetReader.cs)

Mount one noninteractive Control on `FieldUi` under `PresentationCanvas.Field`,
below the failure UI. Center a uniformly fitted 256×224 logical box in the
viewport. Draw the 144×112 border at (56,56) and the nearest-filtered 128×96
picture at (64,64). Use a project-authored frame in the one-tile margin.
Treat unrevealed and index-zero texels as transparent. Resolve the remaining
indices through their original slots even when RGB values coincide. These frame
and transparency choices specify the modern composition.

Keep the current field and neutral camera behind it. Suppress dialogue chrome,
guidance, field menu, walking and save entry while the sequence owns input.
Use field terrain/backdrop, actor/frame and picture as the three modern color
groups for source banks 1, 3/4 and 2. At pass 48 halve the terrain and
actor/frame channels (on MD words, `(word >> 1) & 0xEEE`). At 424 only the
terrain group targets zero. At 1294 the frame, actors and image also fade to
zero. Use the existing 32-step color interpolation arithmetic from each
request's current colors. For baked field art use the corresponding per-group
tint as a modern approximation. The independent field UI canvas keeps the
picture visible even when the field owner's modulation is black. A global
overlay over both would lose the bank-2 hold. Commit terminal
`ExplorationDisplay` with black base/current, black visibility and period 5
before deletion. The view disposes its image, mask/cache, Control and pending
receipt on removal, session replacement or exit. Replacing the session during
a hold abandons that delivery. Never restore a previous camera, palette or
Town track as part of teardown. [Field canvas](../../game/src/UI/PresentationCanvas.cs) ·
[Palette interpolation](../../src/Sf2.Remake.Application/Runtime/Exploration/PaletteColorTransition.cs)

## Implementation ticket

Use one mechanisms worktree based on this accepted design. The following paths
are relative to the repository root. Keep the current chamber owner and its
adjacent routes available throughout the change.

| Write owner | Concrete change |
| --- | --- |
| `src/sf2tool/remake_ending_content.py`, new sibling `remake_ending_kiss.py` | Add `--kiss` to the existing producer. Verify the #2742 predecessor’s exact frontier and pins, register the Map20 zone and `scripts_2.asm`, compile its reachable bodies, admit only the credits entry as native, add 4014 to the paired catalog and include source provenance. Prepare the indexed object with `compression.decode_stack_compressed` and `texture_extract.decode_md_4bpp_tile`. Use `mount_prepared_audio` for library `music/41` at pin `bae351a7`, writing `audio-29-c6/command-29-timer-c6.wav`. |
| `src/sf2tool/remake_exploration_programs.py` and `remake_exploration_services.py` | At 993 lines, extract the scoped narration/speaker recognition into the services owner and extend it for the bare clear. Lower the source byte/word guard there for `setFacing` and `startEntity`/`stopEntity`. Keep direct prompt lowering. Bind the zone fade, suffix alias/Town, kiss service alias and credits call at their named sites. |
| `remake/src/Sf2.Remake.Application/Content/Scenarios/{StoryProgram,ExplorationDefinition}.cs`, new sibling `EndingKissPicture.cs` | In `StoryProgram.cs`, add the instruction and `PresentationCueKind.EndingKiss`, and append `ActorRef? AliveGuard = null` to both field-write records. Bind the optional immutable indexed resource on `ExplorationVisuals`. |
| `remake/src/Sf2.Remake.Content/Scenarios/{ExplorationAssetReader,ExplorationContentReader,ScenePaletteReader}.cs` | Decode the optional indexed object and reuse 16-word color validation. In the 967-line content reader admit the kiss opcode, check its binding in `Link`, and parse an optional canonical `ally-0` through `ally-29` on the two writes. Both authored v8 and private world loading reach this reader. |
| `remake/src/Sf2.Remake.Application/Runtime/Exploration/{ProgramRunner,ExplorationDispatcher}.cs`, new sibling `EndingKissRunner.cs` | Define `EndingKissWait` with its entry, tick, palette-stage and release rules in `EndingKissRunner.cs`. Route the instruction, stop reason, simulation and receipt in the existing owners. In the 942-line `ProgramRunner`, share the existing party-HP lookup for the two guarded writes while preserving its caller-specific failure fields. |
| `remake/game/src/Exploration/{ExplorationSessionView,ExplorationSessionView.Clock,ExplorationPresentation}.cs`, new sibling `EndingKissView.cs` | Own canvas drawing, one incrementally updated texture and the two delivery edges in the view. Route the running wait through `NeedsTicks`, apply terrain/actor tint in the field draw, and expose the drawn result through `ObservationFacts`. Keep the 976-line session view to mounting, lifecycle and projection hooks. If those exceed its headroom, move the existing observation methods intact to `ExplorationSessionView.Observation.cs`. Keep the 915-line presentation owner to draw hooks. |
| `remake/tests/Sf2.Remake.Engine.Tests/EndingKissTests.cs`, `remake/content/authored/ending-kiss.json`, and this chapter's application docs | Carry the new candidate's chamber visit through its choice, reusing the existing chamber test actions. The retained predecessor still reproduces its named frontier. Use a project-authored asymmetric tile pattern, palette and permutation for the public case. Document what the actual consumers reach after verification. |

## Minimum acceptance and cost

With the next ticket's producer in place, use the registered US ROM and the
[chamber recipe's source, library and text inputs](ending-granseal-return.md#reproduce-chamber-exploration).
The new mode takes the retained chamber as its base and writes to a fresh
task-local directory. Its proposed command is

```powershell
uv run --locked python -m sf2tool.remake_ending_content --kiss --base $base --rom $registeredRom `
    --upstream $pinnedSource --canonical $canonical --library $library --corpus "$fullText/source.jsonl" `
    --names "$fullText/names.zh-CN.jsonl" --output $produced > "$scratch/producer.json"
```

Select the affected engine and adapter gates. Follow the chapter recipe for
the locked build and serial private test process. Run the `EndingKissTests`
filter with `SF2_REQUIRE_PRIVATE_TESTS=1` and the new case's
`SF2_PRIVATE_ENDING_KISS_WORLD` set to the relocated candidate.

1. Load the authored world with `AuthoredScenarioPackageReader` and dispatch
   normal GameSession input. Exercise No and Cancel (include held F89 and
   clear hint flags), the next step and re-entry. Check 4014's null speaker and
   silent delivery, command/generation/history order, carried party and flags.
   On Yes check camera and approach requests, 41, all wait boundaries, known
   partial pixel positions from the authored pattern, terminal black, window
   removal and returned caller/credits entry. Reject a premature receipt and a
   replayed mount token. Drive the actual reader, reducers and clock. A fixture
   cursor jump or an immediate generic cue completion cannot establish return.
   Exercise the approach with living and HP-zero Bowie from distinguishable
   starting facing and animation values. Sample at each write before later
   motion can change it. Living Bowie turns right, requests the facing sprite
   refresh and stops animation at 255. At zero HP both writes and the refresh
   wait are skipped. Observe subsequent motion installation, the picture and
   the same credits entry with HP still zero. Through the same reader, run
   unguarded NPC 128 in an aliased field slot with Bowie down and observe its
   facing and animation writes. Include an older authored ally row without
   `aliveGuard` to verify its unconditional behavior.
2. Prepare **one** private candidate from the retained chamber and relocate it
   once before use. With its own opening inputs and zh-CN catalog, start in the
   F543 chamber one move from the marker. Decline, step away, re-enter and
   accept. Resolve 4014, the prepared indices/palette/permutation, 32/C8, 8/CB
   and 41/C6 through the normal readers. Check that the compiled approach
   binds `ally-0` on both writes and the Minister's NPC facing carries no
   guard. Compare the private package delta
   against its predecessor. Carry forward all other maps, party and encounters.
3. Use the owned Godot install and current debug instance with the updated
   assembly and candidate. Rebuild/reload only as needed to mount that change.
   Use `field up`, the ordinary story choice, `observe state` and `observe audio`
   through the same local route. Sample actual blank, partial and complete
   texture draws, the pass-48 dim, terrain-black/picture-visible hold, all-black
   hold, removal and credits stop. Reuse the current token, camera, music,
   caller and error projections. Add a compact `endingKiss` draw record with
   resource key, token, window rect/visibility, applied pass, submitted texel
   count and applied color groups. A mount sample can be retained once for the
   live token. Check suppressed input, actual Town restart, Ending playback and
   no unexpected errors. Use state/input/projection/errors only. Screenshots,
   bulk frame capture, emulator acquisition, full ending/save replay and a
   resolution matrix are outside acceptance. [Debug port](../verification/debug-port.md#wire-contract-version-2)

The measured input is 252 files and 597,245,619 bytes, including a
105,201,502-byte world. Copy the base once with the existing candidate writer.
The 26,763,384-byte finite WAV and under 0.25 MiB of picture, programs, catalog
and metadata give about 624 MB output. Set the producer growth allowance to
27 MiB for this mode. Keep the WAV external to the world document and preserve
the reader's 128 MiB ceiling. Budget about 1.25 GB on disk for retained base and
candidate together, plus 1 GiB working headroom for builds/import, temp and
bounded logs. Retain only the new candidate and producer receipt for the next
consumer under the existing retention procedure.

Preparation is linear in copied bytes plus parsed world and selected source.
The visual fill performs 192 writes per pass, 12,288 total. Rebuild from a
snapshot in at most 64 passes and skip unchanged uploads. One index plane,
the permutation, palette and a single RGBA image/texture take under 0.25 MiB
of pixel storage including CPU and GPU copies. Run producer, SDK checks and
native observation serially. Allow roughly 1–2 GiB peak per producer/SDK job
and 2–3 GiB for the loaded native world, including PCM decode and import
overlap. These are estimates. Allow minutes for preparation/build and under
two minutes for the mounted route at ordinary speed. Reassess if the world
exceeds its existing limit, the delta exceeds 27 MiB, simultaneous resident
jobs become necessary, or the owned instance cannot load the candidate within
the memory allowance. Preserve a failed consumer or discrepant decode before
expanding work.
