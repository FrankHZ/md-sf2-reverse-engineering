# The witch’s farewell and the bonus-battle handoff

The private candidate begins the witch’s farewell on the black screen after the castle procession. The old witch explains what the
player has done for her. White light reveals her restored form. She thanks the leader by name. Two falling
jewels lead into the final jewel picture. The picture holds through the music fade and the full ending delay
before the player acknowledges the bonus notice. The implementation stops with an identified Battle 00 request.

**Design agreement · High.** A view change retires field services, dialogue still needs the live party, and
crossing white initiates a durable profile write. The wrong owner at any of these boundaries can resume walking,
lose the name, or overwrite a save. Give the story one continuation, the adapter one special-screen view, and
the host one write-once profile record. The following contracts and acceptance apply to one implementation
packet under [#2620](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2620).

**Confirmed:** The retained #2753 castle predecessor reaches `witchend:0` with Piano selected, black, an empty call stack and ordinary
input unavailable. The relocated candidate passed the managed reader/session checks. Its WitchEnd body is a
native refusal. The earlier credits draw/input/removal was observed on the pre-rebuild adapter. **Inferred:**
that credits observation applies to the final valid payload. **Unknown:** exact-final-binary native credits
behavior, native castle delivery, bonus combat and reset. The [verified remake boundary](#verified-remake-boundary)
records WitchEnd and completion storage in the successor. Formal
selection is Battle31 and the Moun EntrySkip qualification still applies.
[Castle finale](ending-castle-finale.md) · [Credits evidence](ending-credits-design.md#verified-remake-boundary)
· [Campaign agreement](remaining-campaign-risk-baseline.md)

## One story across the white transition

**Confirmed:** The zone jumps to WitchEnd. WitchEnd jumps via `j_EndGame` to EndGame. Neither jump pushes a
caller. EndGame’s first instruction sets bit 7 at SRAM-mapped `SAVE_FLAGS` ($202035) and preserves the other
bits, including slot occupancy. It calls no slot writer. Configuration can also set or clear this bit. Hardware
durability and natural campaign completion are **Unknown**. The source requests the following ordered
transitions. The service clock and delivery rules here are remake decisions.
[Pinned WitchEnd and EndGame account](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#witchend-text-and-completion-storage)

Keep the existing zone jump. Lower two real programs with the following typed operations. Names below describe
proposed operations. Each blocking operation keeps its instruction cursor until completion.

```text
witchend    EnterFarewell → Text(238) → CloseText → LeaveOldWitch → Jump(endgame)
endgame     RecordCompletion → RevealRestoredWitch → Text(239) → CloseText
            → PlayEndingJewels → Text(465) → CloseText → RemoveEndingScreen
            → RequestBonusBattle(map 63)
```

`GameSession` owns a single ending state in `StoryState` from entry to handoff. It carries the form/phase,
elapsed services, active palette offsets and fade period, eye and mouth state/counters, foreground vertical
scroll and jewel patch index. Its active wait is **either** a token-bound ending service/delivery **or** the
existing explicit text/close wait. The context survives text and the jump. Use the normal program runner for
text, close and jump. Completing the final screen operation advances to the bonus request. No RTS, field input,
title entry or suspended zone callback follows that request.

| Step | Player-visible sequence and owner |
| --- | --- |
| 1. Enter from black | Keep the black castle and service its existing context for Sleep(60). At the witch initializer detach field map planes, camera tracking, entity/motion updates, sprite/portrait and map-animation projection. Discard field input and held actions. Keep party, names, flags, refuge and Piano 17/C9 in the same session. The special screen starts with zero scroll, old-witch background and the 7×7 head patch. Mount it under black, fade in, initialize the dialogue window service and give it one logical service before enabling blink (30) and mouth phase (6). Select bleep 4. |
| 2. Speak and turn white | Play 238, close the text, disable old face updates, restore the original old-witch layout, fade fully to white and retire the old blink. Require a submitted white draw. Tail-jump to EndGame with the call stack still empty. The white screen covers the next operation. |
| 3. Enter EndGame | Issue the completion request **once at instruction zero**, before installing the restored form or advancing its 60-service hold. Wait for the host result below. Install restored witch on plane B and the two-row jewel overlay on A. Both palette banks start from the same 16 source colors. Hold white 60, fade in from white, set blink to 30 and enable it. Carry the mouth counter from the old form. Select bleep 2 and deliver 239. |
| 4. Separate the falling jewels | After closing 239, hold 90 with the restored face service active. Start bank 1 fading to black, age it for 60. Disable blink and start the A-layer fall for 30. Start bank 2 fading to black and continue falling for 60. Decrement signed foreground V once per active service (90 decrements). Stop the fall, clear both A pairs, install the jewel layout and its two independent palettes. The A scroll keeps its last value behind the cleared layer. |
| 5. Reveal the jewel picture | Start bank 1 in from black. Wait 120. In order, apply patches 0 through 6 to the same rectangle. Commit each replacement, submit its draw and give it four logical services. Wait 120 after the seventh hold. Start bank 2 in from black. Wait 300, then issue sound-driver fade-out once against the carried music generation. Keep the jewel picture mounted. |
| 6. Wait and announce | Count **10,800** non-skippable logical services after the fade-out request. No local input poll, acceleration, text acknowledgment or early reset here. 10,800/60 is a nominal three minutes of unpaused remake service. At 10,799 the picture still owns the screen. At 10,800 start 465. Its W1 takes a separate input after reveal. Close the window, set fade period 3 and fade to black. The final submitted black frame precedes removal and the entity/bonus handoff. |

Use the existing 60 Hz session stepping, bounded catch-up and token validation. During mount, required draw,
storage inspection, removal or suspension, accrue no time debt. Pause honors the host’s applied focus policy and
pauses audio. A pause/resume neither simulates missed services nor replays a completion effect. While mounted,
drive only special-screen timers, the active text/window work and session music on each due service. Simply
calling the field service with `entityEnabled: false` still steps the field view and portrait. Select the ending
service before those steps. Keep distinct text reveal and acknowledgment commands. Route UI focus, pointer and
keyboard through the current wait, and suppress ordinary save/load, walk, menu, whole-segment skip and opening
acceleration. The host can still surface a storage error and handle Quit.
[Session clock](../../game/src/Exploration/ExplorationSessionView.Clock.cs) ·
[Field dispatch](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationDispatcher.cs)

Use the existing fade period from the black caller until the explicit change to 3. Use the existing full-fade
cadence (seven saturated MD channel steps, a termination step and final service, totaling 8 × period + 1) for
black and its white counterpart. A bank-selective fade advances concurrently with its specified hold. Apply it
only to the selected colors, including the backdrop when selected. Source palette numbers 1 and 2 correspond to
layout bank bits 0 and 1. Reduced flash can soften projection while preserving the logical phases, order and
waits. Keep Piano through the farewell and both forms. There is no startup Witch music request. For the final
driver command use the existing music fade delivery, with no replay of previous music.
[Palette sequence, scroll and timer](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#restored-witch-falling-jewels-and-final-jewel-screen)

### Face, text and draw delivery

Use a 256×224 logical surface at nearest integer scale, centered with a dialogue layer above it. Draw the active
indexed layout with a backdrop, flips, bank selection, transparent index zero and the visible foreground overlay
in source order. For the old face, patch the 7×7 head from byte offset 0x700 at B+0x15C. On blink counter 3
patch 3×2 from 0x762 at B+0x21E. At 0 restore 7×5 from 0x700 at the head and reload 30 + RNG(120). Mouth patches
are 3×1 at B+0x29E from 0x780 (open) and 0x77A (close). For the restored face, use 4×3 at B+0x0DC from 0x700 /
0x720 (blink / restore) and 4×1 at B+0x19C from 0x718 / 0x738 (open / close). Use the same blink countdown. In
both forms decrement mouth phase while logically typewriting, open at 5, close at 0 and reload 10 + RNG(5). On
idle, close/reload if phase ≤5. Process eye then mouth on each enabled service, using the party’s ordinary main
RNG. The ending state carries the phase across forms. The source does not initialize it again on entering
EndGame. These are ordered patch writes to the current layout. As a remake scheduling choice, service
window/typewriting transitions first, then the enabled face, then the phase countdown once per step. Original
VInt interleaving, actual pixels, audible timing and the global escape pointer remain **Unknown**.
[Old-face routine](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/specialscreens/witch/witchfunctions.asm)
·
[Restored face and jewel routines](https://github.com/ShiningForceCentral/SF2DISASM/blob/c834c652b6862bc5679fd7f69a38a7093206efc6/disasm/code/specialscreens/witchend/witchend.asm)

A’s jewel pairs are 0x2138/2139 at A+0x21E and 0x2142/2143 at A+0x25E (all hexadecimal). V decreasing by one
moves the overlay down one logical pixel. Clear it before replacing B. Each 5×3 jewel patch reads byte offset
`0x700 + 30*i` and writes at B+0x31C, with 32 destination words per row. A draw receipt for a patch stands for
queued layout delivery. Never derive the next patch, blink, palette or delay from a Godot frame number.

Use the existing field text binding, token timing, matched catalog, reveal delivery, W1 input and window-close
movement with the ending as speaker context. Supply its speech command directly. The old and restored forms have
no field entity or portrait. Mouth control is enabled for dialogue (source toggle zero). Only the logical
typewriting state drives the mouth. The display reader owns localized reveal/page delivery. 238/239 run their
ordered newlines and automatic D2 sleeps (119 services each), then close after both logical completion and final
reveal delivery. Reader pagination or finishing a visible span never skips a D2. 465 has one W1. Poll and accept
it through the ordinary text wait once revealed, with a fresh input edge. Keep text windows serviced across the
face/fall changes. Reuse the incremental non-space bleep policy with commands 72 and 70, respectively. Instant
reveal suppresses burst sounds. The retained world supplies both commands’ finite CB defaults when Piano
requests timer C9. Report the requested and selected timers distinctly.
[Text runner](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationTextRunner.cs) ·
[Display catalog](../../src/Sf2.Remake.Content/Localization/DisplayCatalog.cs) ·
[Speech and input](../../game/src/Exploration/ExplorationSessionView.cs)

Keep one ending Control inside the existing exploration host. Reuse the credits pattern of session identity,
wait token and actual `_Draw` submission. Require matching receipts at initial black mount, old-form white exit,
restored/jewel material swaps, each queued jewel patch, and final black removal. A material swap receipt
identifies the material and submitted layers even under full white or black. During timed animation, project the
latest committed state and expose its last submitted form, face patches, A scroll, jewel index, bank offsets and
text ID/locale. Issue fresh wait tokens at those barriers and require the receipt from the same session, phase
and token before resuming its clock. Detach and dispose screen-owned textures and connections exactly once on
final black delivery, replacement, error teardown or host exit. Retain the covered view for recoverable
persistence errors. A queued callback from another session, prior token or disposed view has no authority.
[Credits draw and removal](../../game/src/Exploration/EndingCreditsView.cs)

## Private indexed material and dialogue

**Confirmed:** Direct read-only inventory used the pinned USA ROM, SF2DISASM
`c834c652b6862bc5679fd7f69a38a7093206efc6`, product-assets `bae351a75fe36d1675877ef6af36e4b0ba6cc317`, the
registered full-text corpus and the relocated #2753 world/catalog. The retail-v1 UI index names these three
decoded 4bpp pools. Its raw layout, palette and compressed tile members matched the corresponding ROM spans.
Across every layout word (including patch words), all nonzero tile IDs resolve within the named pool,
subtracting tile base 0x100.
[Source addresses and transfer bounds](../../../tests/fixtures/h2/special-screen-graphics-decode-v1.json) ·
[Layout and palette spans](../../../tests/fixtures/h2/special-screen-presentation-static-v1.json)

| Retail-v1 UI symbol | Packed → decoded tiles (bytes) | Layout / palette (bytes) | Highest tile ID | Layout banks (zero-based) |
| --- | ---: | ---: | ---: | --- |
| Witch | 6,460 → 13,568 | 1,926 / 64 | 679 | 0, 3 |
| EndingWitch | 4,176 → 7,808 | 1,864 / 32 | 499 | 0 |
| EndingJewels | 888 → 1,856 | 2,002 / 64 | 313 | 0, 1 |

**Choice.** Publish one optional `world.presentation.endingWitch` with three named components, each containing
the packed-nibble **decoded** tile pool, big-endian layout words and palette words. Base64 bytes suffice. Derive
plane B from the first 32×28 words. Keep the remaining words as source patch data. Palette placement follows the
call site: old witch first/second set to banks 1/4, restored palette duplicated to banks 1/2, jewels
first/second to banks 1/2 (source numbering). The overlay references the restored pool. The reader checks exact
field set, decoded sizes, BE word counts, allowed bank/MD color values, tile references including the overlay,
patch endpoints and destination bounds before linking the new opcodes. Keep the scoped definition optional for
older worlds. Fault a service with missing material at admission. No read past a layout or synthesis of the
fixed 16,384-byte transfer tails is needed. Physical tail contents and original pixels are **Unknown**.
[Special-screen asset contract](../../../docs/design/contracts/graphics/special-screen-asset-data.md#implementation-neutral-import-model)
· [Retail preparation](../../../src/sf2tool/remake_retail_assets.py)

A set of flattened frames could reuse the four original-resolution startup PNGs for some old-witch poses. It
cannot represent independent eye/mouth writes, the moving A jewels and selective fades without baking
combinations or adding layers back. The registered entry screens contain title/numeral and old witch only. Their
strict reader, wall-clock blink, menu music, reveal and Continue callbacks belong to startup. Reuse their
verified old-layout mapping, nearest sampling and texture lifetime practices. Take all three source components
from retail UI in this private world so relocation needs no entry sidecar. Keep `SessionEntryView` out of the
ending. [Entry producer](../../../src/sf2tool/remake_entry_content.py) ·
[Entry reader](../../src/Sf2.Remake.Content/Scenarios/EntryPresentationReader.cs) ·
[Backdrop](../../game/src/Entry/EntryBackdrop.cs) · [Assets](../../game/src/Entry/EntryPresentationAssets.cs) ·
[Startup lifecycle](../../game/src/Entry/SessionEntryView.cs)

The predecessor already contains the three English world texts, matching the pinned script and registered
corpus. Its paired zh-CN catalog has **none** of these three `world.text` rows and already contains `name.ally`
0. The three registered translations match their source control sequences. Add precisely the missing catalog
rows via the existing source/translation topology check. Leave canonical texts in place. Preserve `{NAME;0}` in
239. Bind member 0 through the scenario and live story names at speech time and pass that token’s
custom/canonical name binding into localized projection. A renamed leader keeps the player’s spelling in either
locale. Never choose the first active ally or embed a name in a texture or translation. The entry catalog’s
216–221 menu dialogue has separate identity.
[Name binding](../../src/Sf2.Remake.Application/Runtime/CharacterNames.cs) ·
[Catalog extension](../../../src/sf2tool/remake_battle34_content.py)

To reproduce the inventory, set `$base` to the retained candidate and load the checkout’s private-input
configuration. Read `world.json` once. Inspect IDs 238, 239 and 465 in `world.texts` and in the paired catalog’s
`world.text` namespace. Compare them to hex keys 00EE/00EF/01D1 in the pinned script and decimal IDs in the
registered `full-text/source.jsonl`. Compare control tokens in order, without emitting their text. For each
symbol above read `runtime/retail-v1/ui/index.json`, its named tile pool and the three split members. Compare
split bytes to the ROM ranges in the linked fixtures. Recheck tile references with
`0x100 <= (word & 0x7FF) < 0x100 + decodedBytes/32` for each nonblank reference. Compare only structure and
identity. Private dialogue, layouts, bitmaps, recordings and generated packages stay local.

The following inventory prints byte counts and row IDs only. Run it in PowerShell from the assigned checkout
with `$base` set as above.

```powershell
. ./local/private-inputs.ps1
$ui = Join-Path $env:SF2_PRODUCT_ASSET_ROOT 'runtime/retail-v1/ui'
Get-Item -LiteralPath ('Witch','EndingWitch','EndingJewels' | ForEach-Object {
    Join-Path $ui "tiles_$_.4bpp"
}) | ForEach-Object { '{0} {1}' -f $_.Name,$_.Length }
$inventory = 'import json, sys
from pathlib import Path
base = Path(sys.argv[1])
ids = {238, 239, 465}
world = json.loads((base / "world.json").read_bytes())["world"]
catalog = json.loads((base / "world.zh-CN.json").read_bytes())
print(sorted(t["id"] for t in world["texts"] if t["id"] in ids))
print(sorted(t["id"] for t in catalog["texts"] if t["namespace"] == "world.text" and t["id"] in ids))'
& python -X utf8 -c $inventory $base
```

## Completion record and recovery

The host resolves the existing absolute, external `SF2_SAVE_ROOT` and validated `SF2_SAVE_NAMESPACE`. Use **one
immutable file** at `<root>/<namespace>/sf2-completion/ending.json` with the UTF-8 v1 record
`{"version":1,"endingCompleted":true}`. Absence means no recorded completion. Presence means this profile has a
confirmed completion record, including an earlier visit. No timestamp, slot number, party, F543, save sequence
or whole-campaign provenance belongs in it. The separate path preserves other profile records, unrelated
unlocks, numbered slots, backups and seeds by construction. It also survives removal of any checkout. Leave save
history and Continue eligibility with the slot reader. This packet implements no extra naming or Sound Test
menu. [Opening persistence](../../game/src/Entry/OpeningPersistenceHost.cs) ·
[Local store](../../game/src/Persistence/LocalSaveStore.cs) ·
[Save profile contract](opening-session-lifecycle.md#format-compatibility-and-local-storage)

Bind `RecordCompletion` to session ID, current revision and wait token. The host takes one request for that
token. Resolve and validate the destination before opening it using the existing profile/path and no-reparse
rules. Never infer a destination from cwd, a selected save, a seed, `--save-output`, or an ambient manual
profile during an explicit-file run. For this packet, explicit-file mode has no completion destination. It stops
at the pending write with a named storage diagnostic and leaves the seed/output and manual profile untouched.
Controlled acceptance uses ordinary profile-mode storage in its own disposable external namespace.

| Store result | Publication rule and story response |
| --- | --- |
| Missing | Read under the validated namespace. Write the canonical bytes to a fresh same-directory temp, flush to disk and validate by reopening the temp. Recheck path operands. Publish with an atomic **no-overwrite** move. Reopen and validate the final path before returning confirmed. Only confirmed delivery releases the white hold. |
| Already present | Read/validate the small record (strict v1 UTF-8 object, no duplicates/extra fields, bounded to 256 bytes). A valid record satisfies the request without rewriting. A competing publisher that wins the move is handled by the same final read. No slot lock, backup rotation or read/merge/write of other records is required. |
| Invalid or inaccessible | A malformed, oversized, incompatible or unreadable record is a distinct failure from absence. Leave the bytes untouched. Keep the white screen, offer inspection/re-read or Quit. A known pre-publication write failure allows explicit Retry from this instruction. No automatic success or fallback to a slot. |
| Uncertain after attempted publication | Stay on the same held continuation and report publication uncertain. Reopen the final path. A valid completed record releases it, a definite absence permits an explicit create-only retry, and corrupt/unavailable remains blocked. Never blind-replace. Clean only this attempt’s temp. Ignore stale host replies after teardown. |

A successful write remains valid if the session exits before the jewels or the bonus battle. On a cold host the
same profile query opens the marker from disk and distinguishes absent, present and unreadable. It does not need
the old session, selected world path, or an in-memory unlock. Only reuse the path, flush and validation
primitives from the slot publication pattern that the completion store actually needs. A write-once marker needs
neither a mutable profile database nor incompatible-record recovery.

## Battle 00 frontier

After removal, clear field entities, aliases and walking scratch while retaining the live party and its
resources. Set F400. Use the explicit CheckBattle argument **map 63** and the actual index-0 row: area
(0,12,32,36), trigger axes FF/FF. The wildcards ignore inherited coordinates. Match and publish the area first.
Keep F400 when F500 is clear. Clear F400 when F500 is held, still returning index 0. Preserve F500 and suspend
flag F88. No walking warp to map 63 is implied. Existing ordinary battle-entry filters can reject completed rows
or require mounted encounters. Bind this specific EndGame caller and its pinned row before invoking any ordinary
entry policy.
[CheckBattle and reset suffix](../../../docs/research/chapters/final-confrontations-ending/ending-credits-finale-and-bonus-admission.md#battle0-admission-and-normal-return-reset)
· [Current battle entry](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs)

Publish a typed, terminal
`BonusBattleRequested(map: 63, battle: 0, area, suspendFlag, return: ResetAfterBonus)`. Keep black, with no
walkers, battle turn or active ending view, and report Battle 00 execution as the named unsupported frontier.
Link it without demanding a fabricated encounter or a natural map trigger. An invalid input row fails admission.
The original unconditionally passes CheckBattle’s D7 to BattleLoop and has no safe general no-match fallback.
The successor owns BattleLoop entry (including the F88 branch), combat and outcomes. **Only a normal BattleLoop
return** permits the white fade, context retirement and jump to the start vector. Interruption, failed storage
and receipt of a bonus request never perform reset.
[Battle 00 owner](../../../docs/research/chapters/final-confrontations-ending/battle00-bonus-battle-and-reset.md)
· [Bonus work item](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1370)

## Implementation packet and acceptance

One executor owns the following dependencies in sequence. Keep changes bounded to the actual consumers of this
sequence.

1. **Package and reader.** Extend `remake_ending_content.py` with an ending-witch preparation beside
   `remake_ending_finale.py`. Verify the predecessor’s native WitchEnd, real zone jump, pinned source symbols,
   installed audio and paired catalog. Copy its candidate once to fresh ignored output, admit the indexed
   definition and three catalog rows, and relocate it by same-volume rename. Only `world.json` (service
   programs, source bindings and indexed material) and `world.zh-CN.json` should differ. Use
   `ExplorationAssetReader`, a scoped reader beside `EndingCreditsReader`, `ExplorationContentReader` and its
   program linker and the Application scenario types.
   [Ending producer entry](../../../src/sf2tool/remake_ending_content.py) ·
   [Asset reader](../../src/Sf2.Remake.Content/Scenarios/ExplorationAssetReader.cs) ·
   [Linker](../../src/Sf2.Remake.Content/Scenarios/ExplorationProgramLinker.cs)
2. **Session, host and view.** Add the scoped ending runner beside `EndingCreditsRunner`. Wire its context and
   commands in `StoryState`, `ProgramRunner` and `ExplorationDispatcher`. Reuse explicit window and text waits,
   with an ending branch at the field-context guard and the service/delivery boundary. Add one completion-store
   consumer beside `LocalSaveStore`, wired through `GameRoot` to the pending session token. Project the Control
   beside `EndingCreditsView` and expose its submitted draw and lifecycle through the existing exploration
   observation. The field adapter currently lacks both a speakerless special-screen speech binding and a
   material owner for bank-selective animation.
   [Credits runner](../../src/Sf2.Remake.Application/Runtime/Exploration/EndingCreditsRunner.cs) ·
   [Exploration projection](../../game/src/Exploration/ExplorationSessionView.Observation.cs)
3. **One connected managed visit.** Extend the relocated candidate’s existing Map20 bedside Yes → credits →
   castle case through the real final returns and zone jump. Use a custom member-0 name and the carried party.
   Drive the typed storage request/result at the session boundary. Verify 238, white with no prior request,
   confirmed readback required before restored art, 239 with the live name, falling overlay and separate fades, seven patches, music fade
   and jewel hold. Advance simulation in bounded batches up to the timer edge. Confirm movement/skip at the hold
   cannot release it, then deliver 465/W1, black removal and the exact request with no reset. Check preserved
   party/custody and flags apart from declared effects, with F500 held in a small authored alternative to
   exercise the F400 branch. A small failure case holds white on corrupt/unavailable publication and accepts
   only confirmed readback. Keep disk access in the host acceptance below.
   [Connected predecessor case](../../tests/Sf2.Remake.Engine.Tests/Ending/EndingFinaleTests.cs)
4. **One short native observation.** Use the owned debug instance and a controlled black Map20 start at
   `witchend:0` on the candidate, with matched world/catalog and a disposable profile. This observes projection
   independently of the managed caller proof. Identify the loaded module, submitted old face with 238, an eye or
   mouth patch change, the white crossing and actual restored draw with 239 bound to this start’s leader. The
   connected managed case exercises the renamed leader. Read effective locale, input ownership, token, actual
   music context, requested/selected speech cue and errors from the running adapter. The managed visit verifies
   the Piano inheritance from the castle. Follow the same native visit through the falling A layer, jewel
   replacement and one submitted patch with its bank offset. Stop there. The managed case owns the long delay
   and terminal removal. At the white crossing use the actual store in the assigned disposable profile. Inspect
   the named write result, then reopen with a fresh store after releasing the session. Require a valid cold read,
   an idempotent second request and byte-identical neighboring slot data. Exercise one corrupt marker directly
   in a sibling disposable namespace and verify that the store refuses publication and preserves the bytes. No screenshots, native three-minute wait, repeated whole endings or new probe suite.
   [Debug port](../verification/debug-port.md#wire-contract-version-2)

**Resources and release.** The retained input is 254 files / 652,444,852 bytes including the 105,264,063-byte
world and 347,923-byte catalog. The three decoded tile pools, layouts and palettes total 29,184 bytes (about 39
KB in base64). Upstream source, a 2 MiB verified ROM, the 2,858,848-byte streamed corpus and 105,738-byte names
input suffice alongside the registered UI index and castle package. Expected growth is under 128 KiB including
programs and catalog, with no new WAVs, frame collection or duplicated entry bundle. Preparation is linear in
copied package, parsed world and streamed corpus bytes. A 32×28-cell surface, three small immutable pools,
bounded face/jewel patches and two palette layers suffice. Allow under 2 MiB extra for bounded CPU/GPU screen
rasters. Hold and per-step state cost constant space apart from ordinary command results. Consume batches
without accumulating a frame log.

Use the retained castle package read-only. Main-gate owns it until the successor accepts a replacement or
releases the dependency. Budget one new candidate (~653 MB) plus up to 1 GiB for builds/imports and bounded
receipts, in addition to the existing input. Use serial preparation and managed read/build jobs at 2 GiB each,
and allow up to 3 GiB for the single native process. On a 60 Hz service clock the long hold alone is nominally
180 seconds. Managed acceptance can submit up to 600 services per command, stopping at eligible token/phase
changes. Its work is linear in service count. Allow minutes each for preparation and locked build, and under two
minutes for the selected native projection. These are estimates. Check actual growth, peak and duration on the
first run. Stop and reassess before expansion if a tile, text or timer binding differs, a budget is exceeded, or
native launch needs another installation. No network acquisition, model batch or shared-cache rebuild is
required. The implementation executor owns its worktree’s isolated builds, NuGet, TEMP, debug instance and task
run. Pin the registered SDK and shared CLI home under the
[locked workflow](../development-and-verification.md#locked-net-workflow). Declare a distinct disposable
external profile under the operator run root. Main-gate clears released scratch and external runs after
acceptance and owns any selected candidate retention. This design run uses no external run or SDK/native
process.

## Verified remake boundary

**Confirmed:** The relocated candidate contains 254 files and occupies 652,485,365 bytes, a 40,513-byte
increase. A direct comparison preserved 252 files byte for byte, all 76 maps, 43 additional encounters,
canonical text, prior source records and unrelated programs. The world replaces the WitchEnd refusal, adds
EndGame, two previously unregistered source paths and the indexed material. All nine tile, layout and palette
members matched the registered UI or ROM span. The catalog adds only 238, 239 and 465. The relocated world
loads with its own opening inputs, main scenes and catalog. Preparation took 1.70 seconds. Its Job
reported only the Python launcher’s peak. A bounded read-only replay in the interpreter, including world
serialization and catalog comparison, peaked at 283,811,840 Job bytes. It created no duplicate candidate.
The passing connected managed run peaked at 1,608,638,464 Job bytes.
[Producer](../../../src/sf2tool/remake_ending_witch.py) · [Reader](../../src/Sf2.Remake.Content/Scenarios/EndingWitchReader.cs)

| Consumer | Observed result |
| --- | --- |
| Connected GameSession | A north step at the bedside and Yes reached the kiss, full credits, castle returns and the black tail jump with an empty stack and Piano 17/C9. Both forms delivered their text and D2 waits. The translated 239 retained the live name Nova. White held at EndGame instruction zero until confirmed storage delivery. |
| Jewels and Battle 00 | The restored foreground fell 90 pixels while the banks faded separately. Seven patch deliveries, four services each, the second bank reveal and a driver fade preceded the 10,800-service hold. Movement at 10,799 retained the picture. The next service began 465. Its W1 and final black draw released the typed map 63, battle 0 request for (0,12,32,36) with ResetAfterBonus. The session stopped with an empty field, retained actors, gold, item custody and refuge. F400 remained set on the connected visit. An authored case with F500 and F88 retained both and cleared F400. |
| Godot projection | Final Debug adapter module `cfb62a0c-8dcb-470a-b7d7-13f6bf31662d`, PID 39944, session `c6c3f975-e47f-4a01-99e6-7b00073626aa`. A controlled black Map20 entry submitted the old witch with zh-CN 238 and changed the mouth patch. Up was refused. Both offsets reached +7 on the submitted old-form white draw. The restored B and visible A submitted zh-CN 239. At foreground V −5 the two offsets were −7/0. Patch 0 submitted on the jewels with A cleared, V −90 and offsets 0/−7. The silent background visit took 44.6 seconds and peaked at 2,195,963,904 Job bytes. The adapter reported no audio failure and native stderr was empty. |
| Speech and localized name | The controlled program entry selected Castle music with requested timer D2. The actual command 72 voice used CB and command 70 used D2. The managed castle caller carried Piano, whose C9 resolves both voices to the registered CB defaults. The initial native name check compared against English. A focused read through 239 on the same module (PID 38204) confirmed member 0 and the catalog’s localized name in the displayed span. |
| Independent profile | The first white crossing created the v1 record in an isolated external namespace. A fresh instance of the actual Debug store after host release returned Confirmed. A second create-only request preserved bytes and modification time. Neighboring slot bytes remained identical. A sibling duplicate-key marker returned Invalid and retained its bytes. Authored behavior cases kept corrupt and uncertain results at the white instruction and refused a stale token. |

**Unknown:** Natural campaign completion, native castle playback, the long jewel hold and final removal in
Godot, original hardware persistence, Battle 00 execution and reset. The predecessor’s managed castle and
inference about its final credits binary retain their stated scope. Formal selection remains Battle31.
[Connected and branch cases](../../tests/Sf2.Remake.Engine.Tests/Ending/EndingWitchTests.cs) · [Store](../../game/src/Persistence/EndingCompletionStore.cs)

### Reproduce the private visit

Use the retained castle candidate as `$base`, its registered USA ROM, canonical import, pinned upstream and
the two registered full-text files. Select `runtime/retail-v1` as the library. Run in the assigned checkout,
with a fresh worktree-local output. After moving it, the production path must be absent.

```powershell
. ./local/private-inputs.ps1
$library = Join-Path $env:SF2_PRODUCT_ASSET_ROOT 'runtime/retail-v1'
uv run --locked python -m sf2tool.remake_ending_content --witch --base $base --rom $registeredRom `
    --upstream $pinnedSource --canonical $canonical --library $library --corpus "$fullText/source.jsonl" `
    --names "$fullText/names.zh-CN.jsonl" --output "$scratch/produced" > "$scratch/producer.json"
if ($LASTEXITCODE) { throw 'WitchEnd preparation failed' }
Rename-Item -LiteralPath "$scratch/produced" -NewName relocated
$env:SF2_PRIVATE_ENDING_WITCH_WORLD = (Resolve-Path -LiteralPath "$scratch/relocated").Path
```

From `remake/`, run the connected case in the locked SDK environment.

```powershell
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests --no-restore -c Release `
    --filter FullyQualifiedName~BedsideYesReturnsThroughCastleAndWitchToBonusRequest
```

The full-world controlled reader checks can each run in a separate
2 GiB Job. An earlier combined reader case held two admitted worlds and exhausted its budget.

For the native entry, use the protected background desktop and debug wire with a 1920×1080 client, Dummy
audio, incremental zh-CN text and an isolated ordinary profile. A 1280×720 launch remained below the supported
client size and mounted no session. Supply the candidate’s opening inputs, scene and catalog. The controlled
campaign start selects Map20, player entity 0 at (19,53), facing 1, speed 32, flags 0/32/80/543/982, text
settings 2/0/0 and the whole WitchEnd program at instruction zero. Display period is 3, BASE is the map’s
palette and CURRENT is black. Ordinary campaign map starts still enter with their base palette. A black
special screen requires its admitted entry operation and matching base palette. The other program and entity
phase restrictions remain with the controlled reader. Stop the visit at the first submitted jewel patch.
[Debug wire](../verification/debug-port.md#wire-contract-version-2) · [Campaign reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleContentReader.cs)
