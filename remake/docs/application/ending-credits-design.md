# Ending credits and the return to the castle finale

After the chamber picture closes, the player sees a staff roll over portraits of the joined Force.
The two advance independently. After both finish, the screen fades to black and the chamber zone
calls `PlayIntroOrEndCutscene(-1)`. The extended world stops at that unsupported entry.
The kiss-only predecessor retains its `PlayEndingCredits:0` frontier.
[Bedside visit](ending-granseal-return.md#the-bedside-choice-and-picture) · [Issue #2748](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2748)

This High-rigor boundary covers a returning story program, two concurrent display activities
and an actual view. Application owns its time, RNG and
return condition. Godot owns the first submitted draw and removal of its view. A movie or music-end
callback could show the retail roll but could neither select live members nor consume their draws.

## What the source establishes

**Confirmed:** The pinned US source clears contextual VInts and display state, initializes a 32×32
tile layout, loads the generated font and prepares eight rows of six portrait tiles with source
stride eight. It zeroes both planes' scroll, fades in, installs the staff pointer and registers
`VInt_EndCredits`. Only then does the 120-service lead-in to `UpdateForce` begin. The joined list
uses ally ID order (0–29), independently of active selection and HP. Each iteration loads its
class-selected portrait, clears **current** palette 2, draws two scroll values, fades that bank
in during Sleep180 and out during Sleep44. After the loop the CPU waits for the staff pointer to
address FF, clears **base** palette 2, sleeps 180, fades the whole display out, sleeps 120 and
returns. No new music command appears. The routine has no local skip or contextual-handler removal.
[Credits entry, portraits and completion](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#credits-entry-portraits-and-completion) ·
[Display and staff code](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/endcredits.asm)

**Confirmed:** `VInt_EndCredits` decrements background H on every even frame, including after FF.
On an even frame with a live staff record it uses the **old** foreground V for row selection,
consumes one record if V is divisible by 16, then increments V by one. Odd frames consume nothing.
The tail submits scroll registers and enables DMA on both parities. The last ordinary record still
gets its increment. FF is observed at the new pointer and stays there.
[Pinned VInt and row writer](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/endcredits.asm)

**Inferred:** The byte columns and high-priority foreground words describe intended left-aligned
staff lines over a drifting portrait. **Unknown:** the leading byte load leaves D1.W's high byte
ambient, and the unguarded DBF body is entered even if the joined count is zero. Original live
registers, zero-force outcome, guarded global Start escape, VInt/CPU phase, actual elapsed times,
pixels, natural victory roster and audio at the return remain unobserved. The clock, zero-extension,
geometry and admission decisions below specify remake behavior.
[Source limitations](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#credits-entry-portraits-and-completion)

## Prepare once and read through the world

Add optional `world.presentation.endingCredits` to the existing package. Require it on linking a
`play-ending-credits` instruction. Older worlds with neither the service nor its data retain their
current behavior. Read staff as immutable records once during package admission.

| Field | Wire data and checks |
| --- | --- |
| `staff` | Base64 byte stream. A zero column consumes exactly one byte and clears a line. Columns 1–31 consume bytes 0x20–0x5F through one NUL. Require a terminated string, column plus length ≤32, and one final FF at a record boundary with no trailing bytes. Preserve spaces and every blank. Use the record index at FF as the end cursor. |
| `fontIndices`, `fontColors` | Base64 of 64 consecutive glyphs, each 8×16 pixels, row-major, one index 0–15 per pixel (8,192 bytes). Exactly 16 legal MD color words. Glyph index is character minus 0x20. Index zero reveals the layer beneath it. |
| `memberPortraits`, `classPortraits` | Dense base portrait IDs indexed by the world's party-flag member number, and unique `{classId,portrait}` override rows. Validate the member count against the party layout and all IDs against the mounted 64×64 portrait table. Use the same format with smaller authored inputs. |

**Staff.** From the identity-verified USA ROM read `table_GameStaff` at
[0x4201E,0x425E7), bound by the pinned staff pointer and table. Expand source `dcb.b N,0` as N blank
records for the source/ROM comparison. At this pin the 1,481 bytes hold 222 records, 90 with text
and 132 blank, then FF. There are 1,168 character bytes, columns 2, 10 and 12, with rightmost
exclusive column 30. A second locale catalog or reflow would change alignment. Keep the private
bytes in the ignored world and the existing zh-CN catalog byte-for-byte.
[Staff table](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/scripting/gamestaff.asm)

**Font.** The retail-v1 entry set has no credits font. H2 identifies and decodes the shared base
tiles and checks the consumer's source shape. It supplies no generated credits glyphs. Use the
registered ROM span for `tiles_Base` (0x1EF5E6 to 0x1EFE32), the existing Stack decoder
(8,192 decoded bytes) and `palette_Base` at 0x309E (32 bytes, 16 big-endian words).
`InitializeDisplay` installs that palette in bank 3, the bank selected by the foreground tile words.
[Base tiles and consumers](../../../docs/research/presentation/technical-graphics.md#decompression-contract) ·
[UI asset addresses](../../../tests/fixtures/h2/ui-graphics-decode-v1.json) ·
[Base palette identity](../../../tests/fixtures/h2/map3-original-player-reference-frame-static-v1.json)

Implement the four passes of `GenerateEndingCreditsFont` over big-endian longwords in preparation.
These bounds matter for the low half of the shadow and the last row.

1. Starting at decoded offset 0x400, take 64×8 packed 4bpp rows. Write
   `((row & 0x22222222) ^ 0x22222222) >> 1` to the even rows of each 16-row glyph.
2. Fill each intervening odd row with the bitwise intersection of its two neighboring ink
   rows (nibble bits 0x1). Clear row 15 of each glyph.
3. For the **whole** 1,024-longword output, set shadow word 0 to zero. For i=0..1022 set
   `shadow[i+1] = ((ink[i] >> 4) & 0xFFFF) * 2`. The source uses unsigned word multiply.
4. For i=0..1022 OR into `ink[i]` the bits of `shadow[i]` selected by the 32-bit complement
   of `((ink[i] & 0x1111) * 15)`. Leave the final ink word as produced. The DMA is 0x800
   **words**, 4,096 bytes. Decode each consecutive upper/lower 8×8 tile pair with
   `decode_md_4bpp_tile` into one glyph. Inspect representative decoded pixels against the
   pinned operations during private preparation. Only project-authored glyphs enter Git.
   [Font instructions](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/scripting/endcredits.asm) ·
   [4bpp decoder](../../../src/sf2tool/texture_extract.py)

**Portraits.** Bind ordinary portrait IDs 0–29 to members of the same number. Match the effective
class first, exactly as `GetAllyPortrait` does. HERO 12 selects 47, PHNX 26 selects 48, WFBR 24
selects 49, NINJ 27 selects 50 and MNST 28 selects 51. Use the carried actor's progress class or
its deployment's initial growth class when progress omits it. Resolve the member through
`Initialization.AllyPartyMember` and the carried actor identity, searching the available encounter
definitions as the party code does. A reserve need not be deployed in the current encounter.
Do not select a walking sprite, an NPC alias or a dialogue pose. The retained world's 52 mounted
portrait rows already include **all 35 required IDs**. A direct comparison against the pinned
retail-v1 portrait index matched 31 `rgba8` payloads to the prepared PNG scanlines and four
embedded PNGs byte-for-byte. Reuse the existing raster reader for both encodings, including alpha
and source tile order. Use the original-resolution raster even when the field displays HD assets.
[Class selector](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/common/menus/getallyportrait.asm) ·
[Party data lookup](../../src/Sf2.Remake.Application/Runtime/Exploration/PartyDetailsQuery.cs) ·
[Existing portrait reader](../../src/Sf2.Remake.Content/Scenarios/ExplorationAssetReader.cs)

## One session clock and one return

Enter `PlayEndingCredits` as a real called program containing the typed service and a normal RTS
(`end`). Hold the program cursor on the service, with the zone continuation on the story stack.
Start from the picture's reached black display and fade period 5. Reset the credits planes,
scrolls, row buffer and visible portrait. Take ownership of the field display, close any dialogue
portrait work and suspend field entity services. Preserve the field, camera, party, flags and music
generation. Keep the black field palette pair behind the credits for the return.

Store an `EndingCreditsWait` in the story with its delivery token, running phase and remaining
services, staff cursor, unsigned 16-bit foreground V, and 16 two-tile row slots. A slot references
an immutable text record or blank. Store the joined snapshot, current member index and portrait ID,
signed scroll words H/V, and the fade phase/age for palette 2 and the credits display. Publish
immutable snapshots and replace row slots only on insertion. The current staff and portrait
positions, opacity/color offset and terminal conditions must be available without querying a view.

1. **Mount and entry fade.** The running view acknowledges the first submitted black draw. Mint a
   new token. Advance on token-matched `AdvanceSimulation` using the field view's existing 60 Hz
   program accumulator, including its capped batch behavior. Each admitted step calls
   `ExplorationDispatcher.Service(..., entityEnabled: false)` once for music and
   `Story.SimulationTick`. Use the post-service tick's parity for the contextual work. The mount,
   setup and blocking VDP operations are coalesced at the display boundary. Use the existing
   black-fade schedule for both helpers, with seven color changes at the reached period,
   an eighth (terminator) period, then one extra service. At period 5 this is 41 steps. Enable
   the contextual service **after** the entry fade. Its first opportunity is the following step.
2. **Service the planes first on every registered step.** On even parity decrement background H
   with word wrap. If the staff cursor has not reached FF, test `(V & 15) == 0` before increment.
   At a crossing, clear both 32-tile rows starting at `r = ((V >> 3) + 28) & 31`. Replace slot
   `r / 2` with the new record and advance the cursor. Zero-extend the column byte. Each glyph
   occupies tile words `0xC100 | (2 * glyph)` and its successor in row `r+1`. Increment V even
   on a service that consumed the last record. On subsequent services at FF hold V and its rows.
   Keep even-step background motion through all portrait and tail waits, including at FF. The
   screen can project the current scroll on any step.
3. **Advance the portrait phase second.** Count 120 registered steps, then rebuild from the live
   flags with `MapPartyMembership.Rebuild`. Publish the source counted lists and freeze its
   `Joined` sequence. Include reserves and fallen members, exclude unjoined ones. Require a
   nonempty list, one carried identity and a resolvable class/portrait for each. Invalid state
   gives a named service failure before the first draw from the RNG. Do not heal, change
   active order or manufacture an actor. Static missing resources fail reader/link admission.
   For each member in order, call `BattleRandom.NextMain` on the carried main seed with ranges
   64 then 96, chaining and committing the result. Install `H=128+x`, `Vbg=-(32+y)`, replacing
   any same-step drift. Start the portrait black. The next 180 steps include its fade-in and
   full-color hold. The following 44 include its fade-out. Apply the seven MD channel offsets
   used by the existing black fade at period boundaries, saturating to 0..14. The portrait
   waits include this work. Use `ScenePaletteState.Offset` on the base color with offsets −6..0
   for fade-in and −1..−7 for fade-out. At the end of step 224 install the next member or mark
   the loop done. A new load resets the bank's fade cursor. Continue any unfinished final fade
   while waiting for staff. No RNG use on redraw, delay, blank or FF.
4. **Join and retire.** Check both conditions after the plane and portrait work. If staff finished
   first, continue the portrait sequence and drift. If portraits finished first, keep running the
   staff clock. At period 5 the last portrait is already black. On the first step with both done
   clear base palette 2.
   From the next step count 180, run the full-screen black fade, then count 120. Commit terminal
   black visibility/current, retain the reached black field pair and period, and enter
   `AwaitRemoval` with a fresh token. A batch stops there. The actual removal receipt advances
   the held cursor once. RTS pops the zone continuation and the next call enters the finale.

The phase transitions above define the remake's scheduling order. A cache of elapsed playback
time cannot determine staff completion. Reject out-of-phase, skipped, repeated or wrong-token
receipts and hold the cursor on a failed delivery. No local skip, input shortcut or credits speed
preference. Disable gameplay acceleration for this wait. Walking, story confirm/cancel, menus,
save and battle/dialogue skip cannot advance it. Use the existing gameplay pause/background
policy. On suspension discard clock debt, keep the wait and resume from the same state. A permitted
background run still services the clock. Session replacement or view exit cancels the delivery.
Finite Ending 41/C6 continues under the normal music service and may finish during the roll.
[Membership](../../src/Sf2.Remake.Domain/Maps/MapPartyMembership.cs) ·
[Session clock](../../game/src/Exploration/ExplorationSessionView.Clock.cs) ·
[Fade arithmetic](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) ·
[Existing picture wait](../../src/Sf2.Remake.Application/Runtime/Exploration/EndingKissRunner.cs)

## Screen and caller

Mount one noninteractive full-viewport Control on `FieldUi`, below failure UI. Cover the field,
letterbox, actors, dialogue chrome and guidance with black. Uniformly fit and clip a nearest-filtered
256×224 logical screen. Draw the leftmost 48×64 pixels of the current 64×64 base raster (six tiles
across, stride eight). Use `x = H mod 256`, `y = -Vbg mod 256` for its origin, wrapping pieces at
the plane edges before clipping. Apply the palette-2 fade only to that raster, preserving alpha.
Draw the ring above it at `x=8*column`, `y=(8*r - V) mod 256`, wrapping vertically. Index zero
is transparent. Apply the global fade to the composed screen. These are logical modern draw
coordinates. No dialogue border, blink/mouth motion, font substitution or inferred hardware frame
positions. Keep a glyph atlas and one current portrait texture. Record submitted crop, position,
text row/column, scroll, fade and texture identity from the draw. Detach the control and release
its textures and pending delivery on removal, fault or replacement. Only normal removal of this
session's mounted control acknowledges the return. Leave the field black under the finale stop.
[Field canvas](../../game/src/UI/PresentationCanvas.cs) · [Raster loader](../../game/src/Exploration/ExplorationRasterImages.cs)

Extend the **retained caller** in the credits producer. Check its prefix against the existing kiss
compiler and its final call to the old entry-zero frontier. Read the entire pinned zone symbol,
including the adjacent `jsr PlayEndingCredits`, `moveq #-1,d0`, `jsr PlayIntroOrEndCutscene`,
`jmp (WitchEnd).w`. Replace that credits frontier body with the typed service and RTS. Append to the
zone's existing call a second ordinary call specialized to the literal signed word −1. Use
`playintroorendcutscene-end:0` with an unsupported `PlayIntroOrEndCutscene(-1)` instruction
carrying the actual routine's source location. This binds the register at this call site without
importing the intro branch or adding a general register interpreter. The existing terminal-call link
rule admits this final call because its entry is explicitly unsupported. The caller stack at the
stop identifies the zone position after the finale call, whose source successor is the WitchEnd JMP.
Compilation stops at the call. Preserve the No branch and the old kiss producer's original cutoff.
The successor slice owns the finale body and caller suffix, WitchEnd, completion storage and bonus
battle. Ordinary field control and Town music never resume on this Yes path.
[Zone caller](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/maps/entries/map20/mapsetups/s3_zoneevents_543.asm) ·
[Finale receiver](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/data/scripting/map/cs_introendroutine.asm)

## Verified remake boundary

**Confirmed:** The private candidate contains 253 files / 624,044,670 bytes. Only `world.json`
changed, by 14,104 bytes. All 76 maps, 43 encounters, the catalog, opening inputs, rasters and
recordings match the predecessor. A comparison expanded every pinned staff directive, including
embedded numeric bytes and repeated zeros, and matched all 1,481 bytes against ROM and wire
data. An independent per-nibble reconstruction matched all 8,192 font indices and all 16 palette
words. The producer verifies the retained zone and its terminal call before extending them.
[Producer](../../../src/sf2tool/remake_ending_credits.py) · [Program linker](../../src/Sf2.Remake.Content/Scenarios/ExplorationProgramLinker.cs)

The authored reader/session cases cover staff finishing first and portraits finishing first. On
reuse, the seventeenth record clears the first line's paired rows. A fallen reserve uses his
carried promoted class. The ordinary main-seed draws are adjacent on each portrait load.
Malformed bindings fail admission and an empty group fails before the first draw.
[Behavior cases](../../tests/Sf2.Remake.Engine.Tests/Ending/EndingCreditsTests.cs)

**Confirmed:** One silent, background native visit started on Map20 at (19,53), stepped
north and confirmed the default Yes. With zh-CN selected, the native dialogue projection
reported `displayLocale=zh-CN` for text 4014 (revision 1873) and its choice (2062).
At entry (1837), during credits (5416) and at the finale stop (20341), it reported
`displayLocale=en` with no active text. Staff glyphs came from the prepared credits data.

Debug-port `hello` identified PID 36372 and adapter MVID
`4fac941a-e0bb-4716-b182-dca6d9299349`. This instance submitted the following logical
draws. X and Y are logical pixels.

| Submitted milestone | Tick / revision | Readback |
| --- | --- | --- |
| Credits mount after picture removal | 3750 / 5409 | Black, empty rows, no portrait, new atlas |
| First staff line | 3801 / 5512 | Row 28, column 2, first glyph at (16,219), foreground V=5 |
| First portrait fading in | 3917 / 5746 | Member 0, 48×64 crop, (182,96), bank offset −6 |
| Same portrait and atlas | 3927 / 5766 | (177,96), offset −4 after five more even services |
| Portrait loop finished | 5950 / 9828 | Member 28 black, staff record cursor 68, 63 glyph submissions |
| Final hold | 11112 / 20152 | Staff at FF, cursor 222, V=3537, global offset −7 |
| Final black draw and removal | 11205 / 20338 | Fresh removal token, detached Control and textures |
| Caller resumed | 11205 / 20341 | `playintroorendcutscene-end:0`, caller `map20-21f-zoneevent0:9` |

The nine joined members included seven reserves. The ordinary music generation stayed 2150.
Audio reported one 41/C6 start and its finite finish. During the roll, Up, Confirm and Menu
returned `action-unavailable`. The native stderr was empty. The stopped session reported the
expected `program-opcode` at the signed −1 call. The operator stopped the owned process after
readback. Original frame phase, natural victory, the finale body and cold continuation remain
**Unknown**. Formal selection remains Battle31 with the existing Moun EntrySkip qualification.

**Confirmed:** The final Debug rebuild followed native shutdown. Its adapter PE metadata gives
MVID `8e558e3a-cc09-4270-b978-f4d517800a5a`. The intervening product edit changed base64
admission in `EndingCreditsReader` and gave malformed input a named failure. On the retained
world, the earlier and final decoding APIs produced identical bytes for `staff` (1,481) and
`fontIndices` (8,192). The final managed reader/session cases passed on that world.
[Credits reader](../../src/Sf2.Remake.Content/Scenarios/EndingCreditsReader.cs)

**Inferred:** The earlier native draw, input and removal evidence applies to playback of this
same admitted payload with the final sources. The 465 mirrored C# and project files match the
final checkout. Only `EndingCreditsReader.cs` carries a source timestamp later than the first
Debug build. **Unknown:** native draw and input behavior on the exact final Debug binary.
The rebuild overwrote the earlier adapter, precluding a direct comparison of the two binaries.

## Reproduction and resource budget

1. **Authored reader → GameSession.** Use an invented fixed-cell pattern, short staff and small
   color-distinguishable portrait rasters. Enter via a caller with a continuation. Exercise a
   joined active, a promoted HP-zero reserve and an unjoined member, with deployment order differing
   from ID order. Check the two ordinary RNG draws on each load, ranges, carried state, visible
   class override, crop, glyph index, blanks clearing reused slots, alternate-step scroll and drift
   through FF. With two joined members, eight authored records reach FF during the portraits.
   Twenty-two records wrap the ring and keep scrolling after both portraits. Put ink in the
   first slot and a blank in the seventeenth insertion to exercise clearing. Check both holds, black,
   token-bound mount/removal, blocked inputs and the actual caller and unsupported finale cursor.
   Include an empty joined set and a dangling portrait binding at their respective failure boundaries.
   Exercise existing reader/reducer operations directly. Assert the adjacent draws at member load.
2. **One private candidate and consumer.** Use the [bedside preparation](ending-granseal-return.md#reproduce-the-bedside-visit)
   with the retained kiss world as base, registered USA ROM and SF2DISASM at
   `c834c652b6862bc5679fd7f69a38a7093206efc6`. Switch the existing producer command from
   `--kiss` to `--credits`. Use retail-v1 pin `bae351a75fe36d1675877ef6af36e4b0ba6cc317`.
   Copy once to fresh scratch and relocate by same-volume rename. Compare candidate membership and
   bytes with the base. Only `world.json` should change (definition, programs and source provenance).
   Read from the relocated root, its own opening inputs, zh-CN catalog and finite Ending WAV.
   Run the affected engine/adapter gates and the private `EndingCreditsTests` case with
   `SF2_REQUIRE_PRIVATE_TESTS=1` and `SF2_PRIVATE_ENDING_CREDITS_WORLD` pointing to that root.
   Use the existing local F543 Map20 (19,53) Up start with a consistent joined/carried roster.
   Take the ordinary step, accept 4014 once and run through credits. Verify the private staff
   shape, font, portrait bindings, stack/black/music at the finale refusal and preserved party.
3. **One native route.** Load the same candidate and controlled start in the owned debug Godot.
   Use the existing background launcher, `field up`, default Yes and ordinary clock. Check the
   submitted black mount, a visible aligned staff line and a moving/fading portrait on two distinct
   even-service positions, a cleared blank or changed row, the final black hold, resource removal
   and the finale stop with its caller. Observe the actual crop/atlas/scroll facts, continuing
   41/C6 without a replacement command, unavailable input and errors. Bound receipts to milestones
   and the expected unsupported diagnostic. Use state/input/draw/error readback only. Keep formal
   Battle31 selection and the qualified Moun EntrySkip observation separate from this local visit.
   [Debug port](../verification/debug-port.md#wire-contract-version-2)

The retained input is 253 files / 624,030,566 bytes, including a 105,222,973-byte world. New data
costs about 10.7 KiB of base64 glyphs, 2 KiB of staff, plus palette, IDs, code and provenance.
Budget **32 KiB growth** and one 624.1 MB candidate. The world document stays below 105.26 MB,
within the reader's 128 MiB limit.
Reuse the existing recording. The transform uses 8 KiB base tiles, 4 KiB ink and 4 KiB shadow.
Preparation is linear in copied bytes, parsed world, and selected input rows.
Index the available deployments and carried actors once at the roster snapshot, then resolve up
to 30 joined IDs. Other steps do bounded work (32 cells on a row insertion, at most 16 line pairs
per draw). One atlas and portrait need under 0.25 MiB additional pixel
storage including CPU/GPU copies. Allow 1–2 GiB peak per producer/build/test job, 2–3 GiB for
native with loaded world, about 1.25 GB for base plus output and 1 GiB extra disk for builds,
imports and bounded receipts. Run jobs serially and preserve the first discrepant result.

After entry fade the last retail record is consumed on contextual service 7,073 or 7,074
(first even opportunity plus 221×32). Even 30 portraits finish by 120 + 30×224 = 6,840.
With period 5 the credits therefore need 7,455–7,456 running services including both full fades
and the two terminal waits, about 124 seconds at the chosen unpaused 60 Hz. This excludes mount,
unmount, scheduler stalls and the chamber approach. Allow minutes for preparation/build and
roughly three minutes for the local native route. Reassess before expanding if required portrait
IDs are absent, the private source/table span disagrees, growth exceeds 32 KiB, or one native
consumer exceeds the memory budget. No complete ending replay, save chain or emulator acquisition
is required for this boundary.
