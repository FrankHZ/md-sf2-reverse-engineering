# Battle28 bridge journey

This owner tracks [#2532](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2532)
under [#1818](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1818).
**High rigor:** encounter admission, scripted field state, outcome delivery and persistence cross
several owners. Phase B is accepted and the [formal pair](#formal-selected-pair) extends the selected
campaign through the bridge and Tristan doorstep. Command71 playback is confirmed by the ninth native run. Only
documentation changes followed that observation; production and final candidate bytes are unchanged.
The [research owner](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md)
owns original-game claims; the [Battle27 owner](battle27-tristan-approach.md) owns the predecessor.

## Selected predecessor and candidate boundary

The producer consumes the retained canonical predecessor `media/gameplay/battle27-v1` and
`media/display-catalog/campaign-zh-cn-battle27-v1`, not retired implementation scratch.
The current selection uses the [published successor](#formal-selected-pair);
opening `hd-v1` and entry `witch-v1` are unchanged.
It adds Map47/Battle28, both Map74 bridge entrances, the first/repeat result and an ordinary east
return to Map74(53,31), then walking to(52,21). Tristan town admission remains a later slice.
The implementation does not change player saves, UI or general combat policy.

## Formal selected pair

The [selection](../content/metadata/selection.json) pairs gameplay `battle28-v1` with
display catalog `campaign-zh-cn-battle28-v1`. The reproducible producer recipe below remains
pinned to the retained Battle27 predecessor; do not feed the successor back as its own base.

**Confirmed:** the 183 gameplay members and separate catalog match the accepted fresh candidate
byte for byte. The 176 unchanged gameplay files reuse immutable canonical predecessor files.
The world, four Battle28 inputs and two audio files, plus the catalog, are independent regular
files: 121,539,158 new bytes. There are no directory links in either published role. All 12 Debug
bindings and 210 Windows delivery inputs resolve within canonical media; the delivery closure
totals 443,943,206 bytes. Six delivery keys are new, no old key is removed, and only the existing
world/catalog payloads change. The generated public projection contains 2,879 rows.

With producing checkout scratch unavailable, the actual `OpeningNewGameReader` and
`DisplayCatalogReader` accept the published pair: 57 maps, 29 encounters, 2,444 texts, 207 names
and zero catalog diagnostics; ordinary `GameSession.Start` also accepts it. The previous 2,387
text rows and 206 names retain their values and order. Publication reuses the accepted final
candidate's behavior and native evidence below; it is not another native run, Windows export
or installation into the player's running session.

Rollback restores both `battle27-v1` gameplay and `campaign-zh-cn-battle27-v1` catalog with their
metadata projection. That predecessor lacks Map47/Battle28 and cannot restore a save made there.
Keep both roles together. Tristan town admission, natural whole-campaign travel, hardware and
human audiovisual equivalence remain outside this acceptance.

## Engine and persistence contract

`QueueCurrentMapWarp` resolves the live map at execution and carries the existing Preserve mode.
`ReturnBattleMap` consumes the queued destination once, overriding the fallback outcome destination,
and disables a second battle scan. Explicit map returns still rebuild. This is not a general rule
that same-map transfers preserve state.

On a settled preserve return, `MapTransfer` restores the ordinary field definition only when the
scene has no pending layout copy, shares the identical immutable map body, and has exactly equal
view areas. It retains working layout, entities, aliases, follower bindings, population/action
origins and graphics state. Map47's scene crop matches its field area. A different crop keeps the
scene marker and remains unsaveable. Both persistence owners and their admission guards are unchanged.

**Confirmed:** four `BattleRetainedReturnTests` cases cover two map identities/positions, explicit
rebuild, one-time destination consumption, no repeated encounter scan, preserved changed layout,
actual save serialization/read/restore/recapture, ordinary movement, in-flight rejection and a
non-equivalent crop counterexample. The real Map47 first result also passes capture → serialization
→ cold restore → recapture with `Visit.SameValues`, retaining program-owned population.

## Complete encounter and script closure

**Confirmed** from the fixed `c834c652b6862bc5679fd7f69a38a7093206efc6` source checkout,
registered canonical import, and current consumers. Battle28 uses Map47 crop (0,0,26,38),
12 formation positions, 16 starting enemies, three regions and one AI point. There is no upgrade,
spawn wave, region script or item drop row. All placement items are NOTHING, so definition gear
survives. Preserve the actual carried roster, dead/reserve members, inventory and church anchor.
All eight enemy types use enhanced spell power. The source's full placement and stat tables remain
in the [research owner](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#formation-enemies-and-actual-battle-population).

| Logical IDs and definition | AI, book and equipment | Candidate capability and binding |
| --- | --- | --- |
| 128 Wizard72 | LEADER, point0. BLAZE3, Flail +19, Mage. | Existing ordered AI, rank fallback, fire resistance and 150% critical/double/counter at 1/32. Bind body38/0 and map sprite136. This row owns leader cleanup. |
| 129 Master Monk82 | HEALER3, point0. HEAL4, DISPEL1, Brass Knuckles +39, Healer. | Existing HEAL4 level selection, silence, DISPEL target scoring and MasterMonk prowess, 125% critical 1/4, double1/8, counter1/16. Bind body41/2 and sprite146. Verify both a healing and a support opportunity through real AI. |
| 130 Dark Soldier18 | ATTACKER3, point0. ATTACK1, Large Axe +25, Regular. | Existing physical, ordinary prowess and book. The source support command rejects ATTACK before target scoring, matching the current support allowlist. Bind body5/1 and sprite82. |
| 131,134,141,143 Lesser Demon45 | ATTACKER1. BLAZE3 and BOOST2, unarmed, Flying. Regions15,15,0,1 respectively. | Existing flying movement, status resistance and ordinary prowess. BOOST reaches the same source support rejection as ATTACK. BLAZE remains usable. Bind body24/1 and sprite109. |
| 132 Lizardman19 | SENTRY, no orders/book. Large Axe +25, Regular. | Existing stationary command sequence, ice weakness, 150% critical1/8, double1/32, counter1/16. Bind body12/0 and sprite83. |
| 133 Dark Sniper62 | SENTRY, no orders/book. Hyper Cannon +40, Stealth Archer. | Existing range2–3, 150% critical1/32, double/counter1/16. Bind body32/1 and sprite126. |
| 135,136,142 Wyvern46 | ATTACKER1, FLAME1, unarmed, Flying. 136 follows live ally0 in region0. 142 uses region1. | Battle27 already supplies FLAME damage, zero MP cost, silence immunity, poison critical and counter1/16. Bind body26/0 and sprite110. Preserve follow-target0 as an ally reference. |
| 137–140 Worm20 | First three SENTRY, last ATTACKER1/region2. No book/gear, Stealth. | Existing poison/counter tuple, stealth movement and unarmed range1. Body13/1, sprite84 and finite WORM→(13,1) reader binding are mounted. |

Ordinary prowess above means 150% critical1/32, double1/32, counter1/16. All equipped items have
Use NOTHING. Region flags90–92 begin clear, all formations lie outside them, and 15/15 rows can
act without a region flag. Initial initiative depends on carried party and RNG. The current reader
accepts HEALER3/SENTRY, Mage/Stealth Archer and FOLLOW_TARGET0. Its region-program restriction
excludes only 32/40. The candidate admits28 through the explicit producer/reader identity pin and scene-builder allowlist.
Shared rewards, status, difficulty refresh and leader cleanup already exist. First-source runtime
choices remain **Unknown**. [Reader](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleScenarioReader.cs) ·
[Physical bindings](../../src/Sf2.Remake.Content/Scenarios/PrivateBattleActionBindings.cs) ·
[Healing and attack AI](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemySpellDecision.cs) ·
[Support AI](../../src/Sf2.Remake.Domain/Gameplay/Sf2/EnemySupportDecision.cs)

**Confirmed** by actual candidate reader and GameSession consumption. Before lowers to120
instructions and after to353; both complete without a reached `native-call`. The nine action
streams retain their existing interpreter. `warp MAP_CURRENT` lowers to `queue-current-map`,
resolved against the live map when executed. The queued `OrdinaryWarp` carries Preserve through
the outcome continuation and is consumed once with battle scanning disabled.

| Lifecycle | Population, mutation and required consumer |
| --- | --- |
| Two Map74 entries | (50,31) requests47/(1,8)/Right, (52,31) requests47/(24,30)/Left. F428 selects28. F478 clear admits before, then fresh battle initialization. Held F478 skips before/start. The start hook is empty, so the Battle27 entry projection requires no new mutation merge for this hook. |
| Before scene | `bbcs_28` loads scene47, then `ce_4C03C`. Flag followers precede fixed rows and main physical0. Peter is deduplicated when already declared. Logical128 is Caravan,129 the posed woman,130–133 four Worm scene actors. FOLLOWER_B depends on live F74/F68/F70 ordering. All nine text calls and asynchronous/waited movements must finish at their actual service boundaries before battle initialization replaces the population. No layout copy, collapse timer, item transaction or rescue reward occurs. |
| Combat | Fresh combatants replace the before actors. With F528 clear, one motionless woman at(12,24) uses sprite176. She has HP0 and does not enter initiative, collision occupancy through living combatants, targeting or victory counts. The source's alias31 points to her. Existing neutral presentation supports completed-flag gating, position and facing. The empty start/end hooks never consume this alias. Preserve the visible neutral through battle Continue using the existing completed-flag scene content. If a future script reads alias31 during combat, its authoritative projection requires separate admission. |
| After scene | `abcs_battle28` explicitly rebuilds with `ce_4C3B4`, restoring flag follower B. Logical128 becomes the posed woman/Cameela,129 Caravan,130 the effect actor. Actor128 changes sprites176→197→175→156. Actor130 uses178 and is hidden after its visual movement. Existing operations cover priority, sprite changes, quake, white flashes, camera following, jumps, resizing, orientation and motion separately. All 48 text calls, final three guarded follows and the current-map return belong to this one outcome continuation. |
| First victory | Bowie alive and Wizard128 dead admits leader cleanup, or enemy exhaustion wins. Simultaneous defeat has precedence. Heal eligible allies, run after once, shared JoinForce(0), clear428/set528 while retaining478. Preserve the final working visit and move main to(16,30)/Right. The typed current-map return preserves that visit. |
| Repeat victory | A legally supplied428/528 admission clears428 on selection, skips the neutral and after, uses the member-derived explicit47 return and fresh population. There is no level-based enemy upgrade. Scene followers and temporary aliases disappear through the ordinary rebuild. |
| Loss or escape | Use a lawful live Pacalon town/castle anchor, or Tristan only after its visit is admitted. Loss revives Bowie and halves gold. Egress costs8 MP and Wing consumes the selected item before recovery. Incomplete428 survives, completed428 clears,528 is never newly set,478 survives. Repeat combat may be supplied as a controlled case, with its origin stated. |

The nine action streams are Init, Jump, 2xRightLeft, 2xUpDown, JumpRight, StopMoving,
DeactivateAutoFacing, JumpLeft and TwirlShrinkDisappear. Current lowering handles their complete
instructions, including the last stream's43 operations and source orientation/refresh distinction.
Native02/05 completed the reached movement, entity-sprite, Nod, text and presentation waits.
Hardware-exact visual timing remains **Unknown**. The existing field renderer reads render size and sprite refresh state.
[Program lowering](../../../src/sf2tool/remake_exploration_programs.py) ·
[Action lowering](../../../src/sf2tool/remake_exploration_actions.py) ·
[Neutral binding](../../../src/sf2tool/remake_battle_scene_content.py) ·
[Neutral display](../../game/src/Battles/BattleMapViewport.cs)

## Resource closure and provenance

The fixed upstream is `c834c652b6862bc5679fd7f69a38a7093206efc6`; the registered USA ROM
verifier accepts2,097,152 bytes, header/computed checksum8921. The encounter reader pins placement,
scene and terrain identity; the producer checks the canonical import against the same upstream.
The [bounded producer](../../../src/sf2tool/remake_battle28_content.py) reuses the existing encounter,
scene, map, program, visual, audio and catalog helpers. It adds only three programs, Map47 and the
two Map74 frontier replacements. It retains all prior maps/programs/encounter rows/catalog entries,
including F762, Search, Battle44, Battle27 and item-purpose wording.

The first candidate incorrectly replaced117 accepted ally/weapon rasters with doubled-size prepared
variants. Final review corrected the merge to the predecessor producer setdefault policy. The fresh
candidate retains those donor records exactly; the original candidate and native observations remain
available. These117 legacy bank entries are unreferenced by all624 current actor representations
and every other non-bank scene field;65 have unchanged HD bank entries. They change the resource
file bytes, not any currently bound actor image. Main-gate independently accepted that equivalence;
no native observation of these unused bank entries is claimed or required.

The scene includes all16 enemies, neutral176 at(12,24), Worm body13/1 and sprite84, complete carried
allies/equipment/effects, Map47 terrain/background and portrait44. World sprites176/175/156 and the
existing197/178 cover the Cameela sequence. Native05 in HD mode observes Worm84 with hd=false, a present texture and visible node;
Original fallback remains the existing policy.
The paired Chinese catalog adds57 controlled rows2661–2717 and Worm name.enemy20 from the registered
localization authority, preserving control tokens and all accepted predecessor translations.

The existing H2 SFX inventory decoder compared fixed-source header/pointer bytes with the canonical
ROM driver slice at0x1EC000. Command71 (`sfx_07`, header0x16F5, active pointer0x1789) uses PsgTone3;
command94 (`sfx_1E`, header0x1998, active pointer0x19A2) uses Ym5. `SessionAudio.SoundSlots` adds exactly
those two bindings and retains default rejection. No audio format, playback speed or driver changes.
This establishes slot identity, not assembled-binary parity or hardware equivalence.

**Confirmed:** native02 observed94 start sequences10/12 with Playing=true and finished11/13,
Playing=false, prepared timerCB under requestedC0, through the existing unique finite fallback.
The scene continued to battle control. Native05 used instant text and native08 failed settings
validation; neither proves71 playback. The separately authorized native09 consumes the final fresh
candidate and actual story text with `textMode=adjustable`,40 characters/second, zh-CN and HD.
The launcher checks the actual copied settings file and final process arguments/content environment
before starting. Dialogue2682 naturally reveals0→2→4→6 characters under token2789:71 starts at
sequence178 with Playing=true/PsgTone3, stops179 and starts180 as the next glyph bleep replaces it,
and the last bleep finishes191. Cameela dialogue2689 binds entity-128/sprite156 and portrait44:
sequence215 starts71/Playing=true and218 finishes/Playing=false. Prepared timerCB/requestedC0 uses
the existing finite fallback. Receipts are consumed by audio sequence independently of text/cursor.
The complete after then returns Map47 control; ordinary Quit and driver both exit0. This is actual
world/text/voice consumption, not a direct playback call or a listening/hardware-equivalence claim.

## Actual consumer observations

Controlled state is explicit: the west seed uses Map74(49,31), accepted progression flags and source
party definitions, with a NewGame lifetime and a lawful map2 egress anchor. It is not a natural
full-campaign playthrough. The leader seed changes Wizard HP to1 and position to Rohde's legal range2,
keeping15 other enemies alive; victory is an ordinary physical attack and actual leader outcome.

| Boundary | Result and evidence limit |
| --- | --- |
| Full reader | Candidate accepted:29 encounters including root Battle01,57 maps,16 Battle28 enemies. |
| West entry | Ordinary East enters Map47; all120 before instructions finish; battle control and neutral presentation reach the adapter. |
| East/seen intro | Managed ordinary entry from Map74(53,31), F478 held and two active members; before does not replay. F528 variants exercise neutral gating. |
| First victory | Actual leader death with15 living others; all353 after instructions finish, sprites176→197→175→156, retained field at(16,30), F428 clear/F528 set/F478 held. |
| Repeat victory | Controlled completed battle reaches ordinary victory; no after, no neutral, explicit fresh Map47 population at(5,6). |
| Loss | Controlled Bowie HP1 plus a nearby enemy; ordinary turns cause defeat. Return map2(41,10), gold10000→5000, F528 remains clear, F478 held. |
| Paid escape | Real EGRESS consumes8 MP before recovery; Wing consumes its selected slot before recovery. Return map2(41,10), gold10000 unchanged, incomplete F428 held/F528 clear/F478 held. |
| Battle save | Native02 Save & Quit; native03 cold load followed by ordinary Confirm/Stay reaches the next actor. |
| Field save and exit | Native05 saves the retained first-result visit; native07 cold Continue restores it, then9 East cross Map47's east exit to Map74(53,31);9 North, West, North reach(52,21). No teleport bypass. |
| Bilingual presentation | Native02 English before and native05 Chinese after deliver representative actual text, including2674. No screenshot or listening claim. |
| Monk AI | Actual candidate definition has HEAL1–4/DISPEL1, commandset2 and39 MP. In a controlled wounded-neighbor state, SourceEnemyAi chooses HEAL4. With Sarah/Kazin clustered, the actual support scorer chooses DISPEL1 with score2. That state's complete command order chooses attack first; this is support-opportunity coverage, not a witnessed DISPEL cast. Existing action tests own execution. |

Field Continue provenance is precise: native05 wrote `staged-save.json`; native06's journey fixture
slot1 was a controlled byte-identical copy. Native07 read that existing native06 slot directly,
without another copy or rewrite. Direct byte comparisons establish native05 output = slot1 before
native07 and the same slot bytes after its normal Quit. Native state comparison checks map/flags,
current entities, gold/custody and each numeric-normalized slot's identity, sprite, visibility,
action cursor/program, follower and target coordinates. Managed serialized recapture additionally
checks layout, aliases, population and action origins through the snapshot's semantic comparator.

## Native launch ledger and remaining boundary

The original eight launches remain preserved. Main-gate then authorized exactly one additional
71-only observation on the final candidate, raising the hard cap to9. All nine are now consumed;
all game/driver processes and the42532 listener are absent at freeze. The separate editor import
was an import check, not an extra gameplay observation.

| Run | Observed endpoint and termination |
| --- | --- |
| native01-entry | Failed before at bbcs-28/32: `sfx-slots-unavailable` for94. Preserved; targeted owned-process termination after fault. |
| native02-entry | Corrected slot binding; complete before → battle → Save & Quit, exit0.94 started/finished receipts retained. |
| native03-cold-battle | Cold battle load and ordinary action; direct Stay initially rejected outside command selection, then Confirm/Stay succeeded. Normal Quit, exit0. |
| native04-leader | Invalid settings key `graphics`; strict schema rejects it. Correct key is `graphicsMode` (`original`/`hd`). No listener; owned process terminated. |
| native05-leader | Correct `graphicsMode=hd`, `language=zh-CN`; actual leader victory, complete after and field Save & Quit, exit0. Existing ObjectDB exit-leak warning retained (#1716). Instant text does not prove71 speech. |
| native06-cold-field | Title/Witch reached Continue selection; observer incorrectly sent Down before Confirm and selected Quit. Normal exit0; no field-restore claim. |
| native07-cold-field | Actual selected Continue confirmed, dialogue/slot/farewell stages consumed, retained field restored and normal east exit/doorstep walked. Early menu-open rejected until settled; same instance then normal Quit, exit0. |
| native08-voice | Invalid `textMode=typewriter`; allowed values are `instant`/`adjustable`. No listener; owned process terminated. The failed settings remain retained; the corrected configuration was used only in native09. |
| native09-voice-final | Actual final candidate and prevalidated final configuration;71 natural text start/Playing/finished plus lawful same-slot replacements, complete after → field control → ordinary Quit. Driver and game exit0; existing2 ObjectDB exit warnings retained. No Save/Continue/exit/AI matrix repeated. |

No tenth launch is authorized. Native09 records14 starts,7 finishes and7 replacement stops for71;
its logs/settings/compact observations/summary total763,463 bytes, below the1MiB target. The largest
recorded audio timestamp is65.666 seconds after startup, and the run completed within240 seconds.
Prior completed failures are preserved; no full matrix was repeated to replace them. H3, original
hardware timing, human visual/audio acceptance and a natural complete campaign run are outside this
slice's claims. This candidate does not close #2532 or authorize formal selection.

## Reproduction and scope

Use the registered private configuration in the same process. Producer inputs are the selected
Battle27 pair, canonical map import, fixed upstream, registered ROM, product asset root/manifest,
localization `source.jsonl`/`names.zh-CN.jsonl`, and prepared retail-v1 audio. Resolved private paths
belong only in ignored configuration. First prepare28 with `remake_exploration_battles --battle 28`,
then `remake_battle_scene_content --battle 28`, then the latter's `--field-death-base` pass. Run
`python -m sf2tool.remake_battle28_content --help` for the explicit bounded successor arguments.
The output must be a previously nonexistent directory under this checkout's `local/`.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
uv run --locked sf2 verify engine
uv run --locked sf2 verify adapter
& $env:DOTNET_BIN build remake/tools/Sf2.Remake.PrivateAdmission/Sf2.Remake.PrivateAdmission.csproj --configuration Release -p:RestoreLockedMode=true
uv run --locked sf2 verify plan --scope engine --base origin/main --head HEAD
git diff --check origin/main..HEAD
```

Use the locked SDK/NuGet environment from the verification owner. Public unit coverage completed
3441 passed/50 skipped/0 failed; adapter and private-admission Release builds pass. These builds do
not replace the actual private reader/GameSession/native observations above. The final producer
fresh/direct comparison and committed planner/CI receipts are recorded at freeze below.

The authorized budget is18 paths: five encounter/scene/producer paths, five typed-return paths,
two conditional persistence paths, one engine behavior test, three documentation owners, the exact
producer gate registration and `SessionAudio.cs`. The two persistence files required no edits.
No new platform, schema, save format or observer unit tests were added.

The final candidate is406,007,601 logical bytes; world114,262,629 and scene6,918,479 bytes. Caps remain450MiB
per candidate,150MiB changed world/scene/catalog,1.5GiB new lane output/dependencies and128MiB external
runs. Preparation/direct comparisons are linear with one worker; unchanged input payloads use the
existing read-only hardlink mechanism. Planning memory caps are3GiB producer/4GiB Godot; they are
budgets, not measured peaks. Main-gate owns cleanup after acceptance; candidates, failures and all
owned runs remain available for review.

## Final producer and gate receipt

**Confirmed** at producer commit `859baf9aa20fccbe86165223a91465f855368f64`: a previously nonexistent
`local/issue2532-implementation/candidate-final-fresh` was produced directly, without output edits.
Its184 members match the original native candidate;183 files are byte-identical. The sole changed
file is `inputs/battle28/battle-scenes.json`; all non-raster fields and raster member keys match,
with exactly117 restored donor raster records. All616 donor ally representations (including complete
animation/frame/weapon metadata), all1,427 donor rasters, healing/HD banks, names/texts and non-enemy
field-death/effect metadata match the accepted donor. The8 enemy representations match prepared28;
their frame keys have zero overlap with the117 restored keys and their weaponFrames are empty.
PNG dimensions equal each declared raster size; all actor/weapon animation indices resolve.
The117 changed keys are also absent from every ally actor and all other non-bank references.
Main-gate independently checked all1,439 rasters (1,131 PNG and308 rawRGBA8) and accepted preservation
of the complete referenced representation. No currently bound actor geometry or gameplay/state
dependency changed. Native09 observes only the71 seam and story return, not the unused bank entries.

Direct comparison also preserves56 old maps except Map74 entrance events3/4,1,409 old programs,
27 old additional encounter rows, all old presentation prefixes,2,387 old Chinese texts and206 names.
Final reader/GameSession accepts29 encounters/57 maps. The same final content yields the bounded Monk
healing/support decisions recorded above. Both full reached script bodies have zero native calls.
The original candidate remains as the native evidence sample, not a competing final deliverable.

The committed engine-scope planner selects engine-unit, adapter-build, private-admission-build,
live-inspection-build, h4-comparison-build and research-public, with zero unclassified paths.
The registry edit adds only the exact producer name; it changes no research execution semantics.
All selected local builds/public checks pass. H4 was compiled only; no H3/hardware run or full research
suite was launched. The earlier complete engine result remains valid; no engine code changed after it.
CI's actual job results belong to the accepted implementation PR check records; local success is not a claim of CI success.

The final comparison receipt is ignored `local/issue2532-implementation/final-comparison.json`;
`compare-final.py` reproduces the direct comparison while these review inputs are retained.
The exact registered-input invocation is in the ignored `produce.ps1`; the portable argument recipe is:

```powershell
# Resolve $upstream from the registered pinned checkout; keep all outputs in this checkout.
$run = 'local/issue2532-implementation'
$shared = $env:SF2_SHARED_INPUT_ROOT
$rom = Join-Path $shared 'roms/sf2-us.bin'
uv run python -m sf2tool.remake_exploration_battles --upstream $upstream --rom $rom --battle 28 --output "$run/encounter-fresh"
uv run python -m sf2tool.remake_battle_scene_content --upstream $upstream --rom $rom --battle 28 --output "$run/scene-fresh"
uv run python -m sf2tool.remake_battle_scene_content --upstream $upstream --rom $rom --field-death-base "$run/scene-fresh/battle-scenes.json" --output "$run/scene-field-fresh"
uv run python -m sf2tool.remake_battle28_content `
  --base "$shared/media/gameplay/battle27-v1" --upstream $upstream `
  --canonical "$shared/derived/canonical-map-import.json" --rom $rom `
  --encounter "$run/encounter-fresh" --scene "$run/scene-field-fresh/battle-scenes.json" `
  --catalog "$shared/media/display-catalog/campaign-zh-cn-battle27-v1/world.zh-CN.json" `
  --corpus "$shared/sources/localization/v1/full-text/source.jsonl" `
  --names "$shared/sources/localization/v1/full-text/names.zh-CN.jsonl" `
  --asset-root $env:SF2_PRODUCT_ASSET_ROOT --asset-manifest $env:SF2_PRODUCT_ASSET_MANIFEST_SHA256 `
  --audio-root "$shared/media/retail-preparation/v1/retail-v1" --output "$run/candidate-fresh"
```

Keep all9 native run directories, original/final candidates, managed failures and disposable saves
through independent review. Native09 evidence lives in the owned external `native09-voice-final`
subdirectory: `prelaunch.json`, `observations.jsonl`, `voice71-summary.json`, settings/stdout/stderr.
The ignored `launch-native09.py` explicitly selects `candidate-final-fresh`; `native09-drive.py`
uses ordinary battle/story/menu input and sequence-based audio observation. All processes/listener
are released; main-gate owns cleanup after independent acceptance of the implementation and
[published pair](#formal-selected-pair). The portable producer recipe remains after scratch retirement.

The supplementary change is documentation only (this owner, asset inventory and the existing flag
summary sentence). Direct link/scope checks and `git diff --check` apply; the original implementation
head's seven CI jobs passed, and the new head's actual CI selection is recorded on the Draft PR.
No build, import, media production or complete local suite was repeated for this supplement.
