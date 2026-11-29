# Continuous world-map voyage

The private replacement campaign takes the player from the ordinary Map44 captain through one authored sea map to the populated Map14 hold. The candidate is prepared independently. The selected gameplay role still contains the original multi-map route. Main-gate owns independent acceptance, media selection and rollback. Player judgment of the composition remains **Unknown**. [Issue #2406](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2406) · [Modernizing campaign content](../architecture.md#modernizing-campaign-content)

## Map and story

The offline producer binds the captain's Yes continuation to `grans-to-parmecia`. No and Back keep the dock refusal and restore control. The 384-instruction program reuses dock staging and dialogue, then follows ship entity 132 (sprite 211) on the 64×64 `voyage-sea` layout. Ordinary movement, follow, waits, layout copies, choices and scene loads own travel. The Godot adapter sees field draw data and landmark coordinates. [Package producer](../../../src/sf2tool/remake_voyage_content.py) · [Field instruction execution](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs)

| Beat | Geography and handoff |
| --- | --- |
| Boarding | The dock gangway at (13,15) matches the ship at (10,33). The party boards, the royal followers debate Elis and the gangway withdraws. |
| Grans | The ship moves through (13,33) and (13,29) to (19,29). The quake copies a 5×15 patch from (5,49) to (0,23). The ten reserved source columns in rows 49–63 are outside the sailing view. |
| Crossing | The ship heads via (19,30) and (32,30) to (45,30). Conversation and the party stat reset run in story order. Kiwi's exchange depends on F6. Both branches reach the captain's landing order. |
| Landfall | The ship slows through (52,30) to (54,30). Grounding, the Minister's timber request and the move below deck follow. The bow matches shore (23,30), then the shore matches hold (45,6). |
| Return to play | The program calls the existing hold setup at `cs-50426:165`, preserving populated actor and action addresses. Control returns at (40,8) Left with F700 set and F74/F640 clear. Down reaches (40,9). The later plank interaction stays player-initiated. |

The west crop takes donor Map66 at (x+33,y) for x<31 and y<49. The east crop takes Map73 at (x−23,y+17) for x≥32 and y<47. Common water fills the gap. The producer preserves block attributes and adds the west bank length to eastern block indices except common water block 3. The admitted banks have 500 and 150 entries. The chart uses 358 distinct indices within the ten-bit limit. Content checks atlas and water compatibility, shares already admitted immutable rasters, remaps HD neighborhoods and combines compatible water phases. If either donor lacks optional animation the chart uses its base blocks. Ship HD uses the ordinary optional direction fallback. The former first-visit Map73 script route is retired in the candidate. Post-arrival overland entry remains available. [Visual binding](../../src/Sf2.Remake.Content/Scenarios/PrivateVoyageSceneContent.cs)

## Visible handoff and player input

The content instruction `field-dissolve` names the outgoing and incoming landmarks before a logical fade/load. The renderer retains one set of outgoing field draw commands under an owned child canvas RID. The sprite cache and retained terrain references keep its textures alive. When the incoming field is populated, its real palette progress controls the blend. Landmark alignment and cover scaling keep both projections registered under dialogue. The renderer releases the retained canvas and ownership on completion, cancellation, failure, session change and disposal. Redraws do not execute instructions. The three endpoint blends use the same primitive. [Transition drawing and release](../../game/src/Exploration/ExplorationPresentation.Transition.cs) · [Ordinary drawing](../../game/src/Exploration/ExplorationPresentation.cs)

The existing skip executor stops at the authored `segment-boundary` immediately before the common landing order (text 2230). Held or echoed Cancel leaves it readable. Fresh input may advance the landing passage to the first frame of player control. The choice to depart and the first player movement retain their own input. [Dialogue skip execution and reproduction](dialogue-skip-design.md#reproduce-the-field-slice) · [Native input observer](../../game/probes/engine_dialogue_segment_skip_observation.gd)

## Reproduce the private candidate

Load the checkout's registered private configuration and locked build environment. Prepare a **fresh** ignored destination outside the registered source. Supply each role by its normal member paths. For example, from the repository root in PowerShell:

```powershell
. ./local/private-inputs.ps1
$roles = Get-Content -Raw remake/docs/content/metadata/selection.json | ConvertFrom-Json
$source = Join-Path $env:SF2_SHARED_INPUT_ROOT $roles.gameplay
$package = Join-Path $PWD 'local/issue2406/review-campaign'
uv run --locked python -m sf2tool.remake_voyage_content $source $package
$env:SF2_PRIVATE_EXPLORATION_CONTENT = Join-Path $package 'world.json'
$env:SF2_PRIVATE_BATTLE_SCENE_CONTENT = Join-Path $package 'main-scenes.json'
```

Use the registered opening, entry and display-catalog roles with the two gameplay overrides above. Supplying an explicit overriding media selection to the launcher would select that package instead. Use the current compiled adapter, a disposable copy of the registered #2357 `docks-ready.json`, an isolated run directory and muted background [debug launch](../development-and-verification.md). Walk legally to (11,14), face and talk to the captain. For the ordinary route, try No, Back and Yes and advance the readings. For mapped Cancel and held acceleration use the linked input observer with explicit `SF2_DIALOGUE_SKIP_CASE=dock-voyage-skip` or `dock-voyage-hold`, and the same legal approach. The legacy `dock-skip` variant checks the selected old campaign. The six-member branch starts from the controlled castle-quake fixture with F6/F38 clear and reaches the dock via the quake. That setup is an injected starting boundary.

**Confirmed:** From the registered gameplay role `media/gameplay/kiwi-v1`, the candidate's 168 campaign members total 369,962,725 bytes. Only `world.json` changes (99,453,497 bytes, SHA-256 `85e1e1dab6b54635f42c99a3d4bc6b0395b36468650201f2073051674cf832aa`). The other 167 compare byte-for-byte. Reading the candidate and the three retained roles through media inventory yielded 2,821 rows. Publish only the fresh producer output. The working sample directory also contains failed pilot files and diagnostic variants. Before a selection change, retain the former package. Revert the gameplay selection and its matching inventory together if independent review rejects the route. [Media selection](../content/metadata/selection.json)

## Acceptance observations

**Confirmed:** The observations below use a running muted Windows adapter, state/input/projection reads and actual physical client dimensions. Sample names identify retained private run directories. No game screenshots were taken.

| Sample | Observation |
| --- | --- |
| `rid-content-near4k-save`, HD 3586×2115 | The ordinary captain route delivered the same 58 text/speaker pairs as `accepted-4k-save`. Boss Attack, Main Theme and Town started once each in that order. Lightning, falling and door cues retained their order. The field recorded outgoing, blend and arrived draws at all three handoffs. The active sea field covered the viewport, drew the 96-pixel terrain and ship sources, and retained the common ship landmark into the approach. |
| `rid-content-original-hold`, Original 1920×1080 | Ordinary reading and mapped held acceleration reached the landing order, populated hold and first legal Down step. Pausing at an endpoint, invalidating the outgoing Control and hiding/showing it gave 125, 3 and 125 canvas draw calls respectively. The retained world survived invalidation. |
| `rid-content-real-skip`, HD 1920×1080 | Mapped Cancel at 1020 stopped at `segment-boundary` on 2230 on the chart. Echo/hold stayed there. A sampled release and fresh Cancel completed the landing at `field-input`. Down moved one tile in the hold. |
| `ship-fallback-six-resize` | The F6-clear branch omitted Kiwi's optional exchange. Removing ship HD chose an actual 24-pixel source displayed at 96 pixels. HD terrain remained live through the resize from 1920-wide to 3586×2115. |
| `coast-static-fresh-skip` | With the west donor animation absent the chart drew static terrain at phase −1 and retained the HD ship. Fresh inputs reached the two semantic stops. The two optional-art variants exercised the same binding before the final hold-helper routing change. |
| `ordinary-effects-corrected` | An isolated field cue fixture exercised the ordinary draw target with a right-facing sprite, 24-pixel source and 96×96 destination. Flash-white, wipe-out, wipe-in and slide-in reached their sampled frames. This checks exercised direction, region and sampling paths, without a pixel comparison. |

At 3586×2115 the retained dock landmark projected to (1553,737.5). At the first sampled blend it was (1551.1,738.8). The two later outgoing landmarks were (2674,930) and (1841,1025.5). The incoming chart's initial partial terrain rectangle was covered by the outgoing field. On readings 2213, 2221, 2228 and 2239 the live chart reported the full 3586×2115 legal rectangle, with terrain phases 1, 0, 1 and 1. These are sampled projections.

The final settled v6 save compared with the original-route save has identical `compatibility` and `visit` sections, including population, action sources, player, aliases and working layout. All party fields compare equal except `mainSeed` and `thinkingSeed`, including membership, stats, item/equipment custody and gold. All registers compare equal except `simulationTick`, including flags, names and egress. Field text and portrait service consume shared RNG. The authored timing changes their service count/order and therefore the persistent seeds, which can affect later battle results. The camera and dissolve do not directly consume RNG. Seed equality across routes, skip or reading pace is outside acceptance. [RNG in acceptance](../development-and-verification.md#rng-in-acceptance)

**Confirmed:** `old-content-continue` and `new-content-continue` cold-opened disposable original-route and replacement-route arrived records under the candidate. Both preserved their respective saved seeds, resumed the populated hold without replay and stepped to (40,9). The predeparture record likewise restored the unspent ordinary captain event. The normal save surface captures settled visits. An in-flight legacy cursor has no defined translation to this program. These results cover the named v6 profile and staged endpoints. [Settled save admission](opening-session-lifecycle.md#unified-settled-field-snapshots)

## Resource results and completed failures

| Measured variant | Peak process working set and result |
| --- | --- |
| HD 1080p `new-hd-first` | Duplicating 427 block images reached 1,625,530,368 bytes against 1,449,254,912 at baseline. The +168 MiB result failed the +64 MiB pilot threshold. Binding donor rasters by reference reduced the difference to +47.3 MiB in `chart-reference-1080-save`. |
| Near-4K `chart-reference-near4k` | A second renderer reached 1,574,367,232 bytes against 1,453,019,136 for `baseline-reference-near4k`. The +115.7 MiB result failed. A single texture cache reached +58.4 MiB in `final-map-near4k`; that intermediate result predates the retained canvas fix. |
| Near-4K `rid-content-near4k-save` | The final retained-RID implementation measured 1,475,485,696 bytes in 80.57 seconds against the same original-route 3586×2115 baseline. The +21.4 MiB result passes the working-set threshold for that sample. Maximum retained terrain was 18,911,232 bytes and maximum combined active/retained terrain was 26,836,992 bytes, below the 32 MiB texture review threshold. The counters cover terrain and exclude the shared actor cache. |

**Disk budget failed.** The checkout's `local/issue2406` and the operator run root's `issue2406` held 1,211,596,009 and 99,359,076 logical file bytes at closeout. Deducting the 218,006,256 bytes of previously retained lane material from the starting inventory gives 1,092,948,829 incremental bytes, about 18.3 MiB over the 1 GiB cap. This measure sums file lengths, including NuGet caches and retained diagnostic package variants. The worker stopped acquisitions. Keep failed packages, source/optional variants, run reports, staged saves and sample evidence through review. Main-gate owns post-review cleanup of these reproducible copies, checkout caches and run scratch. Registered inputs and the four-role selection stay under their existing ownership.

The initial static-coast skip probe sent its second Cancel without a sampled neutral frame and failed. The corrected driver observed fresh input. The first ordinary-effect scratch fixture used an invalid facing member and failed before the corrected admitted fixture passed. The HD skip run emitted two ObjectDB instances at shutdown; prior verbose shutdown observations identify WAV playback/stream objects. The final HD normal and Original hold runs had empty stderr. Subjective appearance and other save profiles or in-flight formats remain **Unknown**.

## Historical evidence

The [dock predecessor](../../../docs/research/chapters/grans-opening/earthquake-town-through-docks-departure.md), [original voyage](../../../docs/research/chapters/grans-opening/voyage-through-damaged-ship-control.md) and [later plank interaction](map14-plank-deck.md) own original behavior. [Design PR #2420](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2420), the [original adapter candidate and 36 samples](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/c0cc0256dbfa917f0b07dd0f7d5913ba005f980d/remake/docs/application/continuous-voyage-design.md), its [review findings](https://github.com/FrankHZ/md-sf2-reverse-engineering/pull/2423#issuecomment-7248464377) and the [accepted replacement design](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/2b055615dd94fda06ce339db43f62ee2c3bdad01/remake/docs/application/continuous-voyage-design.md) retain their own results. The replacement removed the adapter voyage clock. The optional-art observations above and the [current field probe recipe](../verification/field-programs.md) address the two findings on the superseded candidate.
