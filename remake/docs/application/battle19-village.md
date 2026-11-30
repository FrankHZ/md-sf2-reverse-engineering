# Elven Village and the first Battle19 return

**Confirmed** in the private campaign with ordinary Godot input. The accepted post-Taros shrine and Southwest Parmecia landing slots both open in English and Simplified Chinese. The shrine route crosses the river and reaches the same walking fork as the landing slot. The landing witness has eleven joined and active members, three living, 9,174 gold, F64/F65, a Map6 return town and a raft at Map69 (28,55). F419/F469/F519 start clear. [Caravan controls and shrine route](caravan-travel.md)

## From the landing

From (56,27), walk Left three, Down three, Left four. Allow the Caravan to board and land as the party crosses the dry riverbed. At Map68 (49,30) choose a direction.

| Input | Observed result |
| --- | --- |
| Left | Enter Map23 at (22,29) facing Right. The default setup deploys six village residents alongside the field party and selects Elven Town music. Walk Down through the south exit to Map68 (48,31) facing Down. Walking, the raft berth and clear F419/F469/F519 survive the round trip. |
| Up, Left twice | The marked cell at (47,29) sets F419 and admits Battle19. First start sets F469. Content supplies twelve placement templates, fifteen enemy rows, three regions and one point. The inherited party produces eleven ally records with Bowie, Sarah and Peter on the board. Actual equipment, current HP/MP and the learned spell books feed the existing battle rules. |

The private selection imports the village's default setup, warps, music and the encounter. The High Priest's healing command tries wounded allies in priority order. Its local spell level can change between targets. The chosen HEAL level supplies the actual MP cost and casting range. BLAST and FREEZE use their affordable learned levels. A behavior test exercises HEAL3 at distance three, alongside checks for the source's self-target, wound and MP thresholds. [Original selection and initialization](../../../docs/research/chapters/southern-travel-creed/battle19-initialization-and-first-control.md) · [Engine behavior checks](../../tests/Sf2.Remake.Engine.Tests/EnemySpellDecisionTests.cs)

## Victory and the next slot

Defeat the leader Orc in source slot 128 while Bowie lives. The leader outcome clears the surviving opposition. In both runs Peter first killed the High Priest in slot 129, received its held Shining Ball (item 16) into an empty slot and kept it through Continue. The drop requires a qualifying lethal action, the matching held item and clear item-custody bit 6. It makes no rarity roll. A full pack routes this rare item to Deals. Leader cleanup alone gives no receipt. Full-pack and cleanup cases have engine coverage. Using the Ball as an attack item remains outside this chapter. [Drop and cleanup behavior](../../tests/Sf2.Remake.Engine.Tests/EnemyItemDropSessionTests.cs) · [Full-pack and custody rules](../../tests/Sf2.Remake.Engine.Tests/EnemyItemDropTests.cs)

The first active member's final position and facing determine the return. The field adds (5,19) before rejoining the force. F419 clears, F469 stays set and F519 is set. The English and Chinese input sequences produced different positions.

| Run | Final Bowie position | First walking Map68 position | Save after one Right step |
| --- | --- | --- | --- |
| English | (16,14) Down | (21,33) Down | (22,33) Right |
| Simplified Chinese | (19,17) Down | (24,36) Down | (25,36) Right |

Use F10 → Save on the settled tile. Both saves hold 13,264 gold. A new process loaded each through title-screen Continue and walked Right once. The next serialized save changed only X and the step counter (9,999 to 9,998). This comparison includes names, members, levels, HP/MP, packs, equipment, both RNG words, flags, item custody, gold, berth and return town. The slots are the playable handoff for the next chapter.

## Other outcomes and equipment

- **Defeat.** Bowie's defeat returned the party to Map6 (11,22) facing Up with 4,587 gold from 9,174.
- **EGRESS.** Bowie's cast spent eight MP (15 to 7 at payment) and preserved 9,174 gold. The return refreshed his MP to 15.
- **Retry.** Both routes reset the raft to Map69 (42,15), retained F419/F469 and left F519 clear. Walk through Maps73, 72 and 69. The scroll into Map68 retains the field. Enter Taros Shrine, then leave it. Fresh Map68 admission starts Battle19 before another marked step. Both runs reached player Movement again.
- **Equipment.** From the old landing, use the field party's Equip menu to select Unarmed and save. Continue that copy and enter Battle19. Bowie's third pack slot still holds the unequipped Achilles Sword. The ordinary system menu saved this state at the first Movement input. On a separate run the battle Equip menu restored the sword in that slot and the party won. Another run kept Bowie unarmed and lost.

[Original outcome and return selectors](../../../docs/research/chapters/southern-travel-creed/battle19-outcomes-through-elven-village-entry.md) · [Map23 departure](../../../docs/research/chapters/southern-travel-creed/elven-village-departure-through-harpy-pond-entry.md)

## Reproduce

The registered private handoff `handoffs/issue1834` includes the runtime package, bilingual catalogs, both old starting profiles, both victory saves, the unarmed field and battle slots, input drivers and captured state. Follow its `HANDOFF.md` from a prepared isolated checkout. Use a fresh sample name and disposable save namespace for each seeded run. Modes `village`, `win`, `escape`, `loss` and `restore` send input to the game and read its live observations. Compare serialized slots after a cold Continue with the included comparison. The two additional private audio cues use bounded original-driver captures. Their selection checks do not establish original hardware timing.

A [post-rescue repeat with Elric](battle20-elric.md#return-to-battle19-with-elric) reaches Movement and cold Continue with F519 set. Other return towns retain their individual admission boundaries. The [Harpy Pond chapter](harpy-pond-approach.md) continues from these saves. [Campaign scope and following stages](remaining-campaign-risk-baseline.md#chapter-handoffs)

## Return after Creed

The Fairy interaction at Creed writes F762. Fresh entry to Map23 then selects
`ms-map23-flag762`, with four residents and their later callbacks. F69 separately admits the
travelling Fairy. The default visit still has six residents and its own F13-dependent dialogue.
Both setups share the stairs, the Map68 exits and the church anchor at (61,4), Up.
[Creed flag writers](../content/campaign-flags-creed.md#creed-choices-and-departure) ·
[Original map and event tables](../../../docs/research/chapters/southern-travel-creed/elven-village-conversations-and-local-exploration.md#supplied-f762-table)

**Confirmed.** [#2514](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2514)
recorded a failed ordinary Left step from Map68 (49,30). The pre-fix `fairy-woods-v1` world
has the F762 dispatch row but lacks the referenced setup and the church anchor. Both rows
are already absent in the retained `issue1966-original` retail baseline and the Atlas
checkpoint. The first canonical `kiwi-v1` selection and the Voyage, Tactical Base, Hassan
and Fairy Woods successors carry the omission forward. The selected world and catalog both pass
initial reader admission. The live warp fails at `map-setup / ms-map23-flag762`. The tracked
pre-voyage selection still requests both the alternate setup and the anchor. The exact earlier
assembly that excluded those rows is **Unknown**.
[Recovery boundary](../content/asset-pipeline-workflow.md#input-custody-and-the-first-missing-assembly)

The [paired preparation](#prepare-the-paired-candidate) installs the existing source-compiled
variant and church anchor on the retained Map23 body. It keeps the selected warp to Map24 in
both setups, with the existing invitation and Battle44 on the independent encounter route.
It adds the three resident programs and four translated messages 1701–1704. The old Map23
body, six-resident callbacks and Search selections remain in place. The current visit is
captured by the ordinary v6 field record, including the actual population, actors and working
layout. The original game's natural visit and church timing remain **Unknown**.

The earlier #1973 run used an English post-Creed mine-approach save. It observed later residents,
both stairs, church cancellation and publication, Chinese cold Continue and paid Battle19 EGRESS
to the priest. That run used the older region-specific format and the private #1949 runner.
A separate historical run reached the next overworld step before Godot finalized with
`0xC0000005`. [#1716](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1716)
The current check uses controlled inputs and fresh ordinary v6 saves.

### Prepare the paired candidate

Use the registered pinned SF2DISASM source at `c834c652b6862bc5679fd7f69a38a7093206efc6`
and the checked USA canonical map import. Prepare a fresh candidate path on the same volume
as the retained gameplay role. The two commands read the named predecessors and write under
the owning checkout's ignored `local/`. The active opening and entry roles supply their existing inputs.
[Private configuration](../../../docs/operations/local-private-inputs.md#fresh-worktree-setup) ·
[Locked SDK](../development-and-verification.md#locked-net-workflow)

```powershell
. ./local/private-inputs.ps1
$shared = $env:SF2_SHARED_INPUT_ROOT
$upstream = Join-Path (Split-Path -Parent $shared) 'upstream/SF2DISASM'
$base = Join-Path $shared 'media/gameplay/fairy-woods-v1'
$baseCatalog = Join-Path $shared 'media/display-catalog/campaign-zh-cn-post-voyage-v1/world.zh-CN.json'
$canonical = Join-Path $shared 'derived/canonical-map-import.json'
$corpus = Join-Path $shared 'sources/localization/v1/full-text/source.jsonl'
$trial = Join-Path (Get-Location).Path 'local/village-return-review'
uv run --locked python -m sf2tool.remake_elven_village_content --base $base `
  --upstream $upstream --canonical $canonical --output "$trial/gameplay"
uv run --locked python -m sf2tool.remake_localization --scope post-voyage `
  --world "$trial/gameplay/world.json" --upstream $upstream --corpus $corpus `
  --base-catalog $baseCatalog --output "$trial/catalog"
```

The candidate's only changed gameplay member is `world.json`. Inside it, Map23 gains
`churchSavepoint` and `setups`, the program list gains `map23-2fa-entityevent0` through
`map23-2fa-entityevent2`, and provenance adds the pinned `s1_entities_762.asm` source.
The 172 other members have the same bytes and share the immutable predecessor's backing files
through NTFS hard links. Keep these linked members read-only. For publication, use fresh role
directories, the normal four-role projection and independent world and catalog files. A rollback
selects the retained `fairy-woods-v1` and `campaign-zh-cn-post-voyage-v1` together and
regenerates the corresponding table. A v6 slot saved in the later setup requires the paired fix.
[Selection and rollback workflow](../content/asset-production-guide.md#7-validate-a-candidate-and-request-selection-cutover)

The Chinese candidate has 2,383 messages and 204 names. Appending IDs 1701–1704 preserves
all 2,379 preceding text rows, including 60000–60003 and the #2407 additions, and all name
rows. The actual `OpeningNewGameReader` admitted 27 encounters. `DisplayCatalogReader`
accepted both catalogs with zero reader diagnostics and resolved all four added IDs in zh-CN
without fallback. The accepted English lines come from the existing canonical world text table.
The Windows resolver finds the same 200 inputs, with changes limited to the world and catalog.
The generated media binding projection matches the tracked table byte for byte.
With the same controlled inputs, a production `GameSession` reproduced the missing-setup
failure on the base and traversed the entrance with four or six residents on the candidate,
according to F762.

### Selected repaired pair

The current selection pairs `media/gameplay/elven-village-v1` with
`media/display-catalog/campaign-zh-cn-elven-village-v1`. Opening and entry are unchanged.
All 173 gameplay files match the accepted repair candidate. The new world and separate
catalog are independent ordinary files; the other 172 members reuse the immutable canonical
predecessor through hard links. The publication copies 113,394,237 bytes. It does not select
worker scratch or change any player installation.

**Confirmed (published-input admission):** with the producing world and catalog directories
made unavailable, the actual readers accepted 27 encounters and 2,383 texts / 204 names.
The production GameSession restored the native church v6 record, walked through the stairs,
accepted the Map24 invitation prompt and declined it, returned to the later village, then
left south and moved once on Map68. The original slot bytes, party/custody, flags and refuge
were preserved. This is a managed published-input check, not new native route evidence.
The native limits in the table below still apply.

The existing resolver finds 12 Debug bindings and 200 Windows delivery inputs totaling
428,920,217 bytes. Only the world and display catalog payloads change. The role-relative
2,855-row media projection remains byte-identical; no metadata row is added or removed.
The preparation commands above deliberately keep the two fixed pre-fix inputs. Rollback
selects that retained pair together and rechecks its projection; it cannot load a saved
F762 visit that requires the repaired setup.

### Check ordinary entry and the v6 record

Use the [controlled-start helper](../verification/debug-port.md#preparing-a-progression-start)
and the campaign flag tables to begin at Map68 (49,30), Left. The later witness has allies
0–14 joined, allies 0–11 active, the travelling Fairy (F69), F64/F65 and the completed
Battle19–23 sequence. It includes F751, F762, F774, F776–781, F783–787 and F802. F68, F399,
F419–423 and F444/F544 start clear. The default witness stops after Battle19 with allies 0–12
joined, the same active formation, and F762 clear. These pre-session inputs use the campaign's
source-initialized loadouts, 60 gold and the opening refuge. Use the full current roster and
supply flags through `start.flags`. The helper takes `start.map`, `position`, `player`,
`facing` and `speed`; this route sets `player` to `entity-0`, `facing` to 2 and `speed` to 32.

Run the [observation](../../game/probes/engine_elven_village_return_observation.gd) with the
locked Debug adapter, a fresh checkout-local start JSON, and a disposable save namespace.
The probe modes are `later`, `cold` and `default`. Using the preceding command variables,
set `$run` to an explicit, fresh external run directory.
Place preferences with `{"formatVersion":1,"language":"zh-CN","runInBackground":true}` in
the namespace's `sf2-preferences/input.json` before launch.

```powershell
$early = @(0..12) + @(32..43) + @(64,65,80,411) + @(458..469) + @(508..519) +
    @(700,701,702,705,706,707,710,712,713,714,715,716,718,725,728,729,730,732,799)
$later = $early + @(13,14,69,470,471,472,473,520,521,522,523,751,762,774,776,777,
    778,779,780,781,783,784,785,786,787,802)
foreach ($sample in @('default', 'later')) {
    $flags = if ($sample -eq 'later') { $later } else { $early }
    $start = @{
        map = 'map-68'; position = @{x = 49; y = 30}
        player = 'entity-0'; facing = 2; speed = 32
        flags = @($flags | Sort-Object -Unique)
    }
    @{start = $start} | ConvertTo-Json -Depth 5 |
        Set-Content -LiteralPath "$trial/$sample.json" -Encoding utf8
}
$selected = uv run --locked python -m sf2tool.remake_media_selection | ConvertFrom-Json -AsHashtable
foreach ($item in $selected.GetEnumerator()) {
    [Environment]::SetEnvironmentVariable($item.Key, $item.Value)
}
$env:SF2_PRIVATE_EXPLORATION_CONTENT = "$trial/gameplay/world.json"
$env:SF2_DISPLAY_CATALOG = "$trial/catalog/world.zh-CN.json"
$env:SF2_SAVE_ROOT = "$run/saves"
$env:SF2_SAVE_NAMESPACE = 'issue2514-review'
$env:SF2_HOST_UI_START = "$trial/later.json"
$env:SF2_HOST_UI_CASE = 'later'
$env:SF2_HOST_UI_OUTPUT = "$run/later.json"
$probe = 'res://probes/engine_elven_village_return_observation.gd'
& $env:GODOT_BIN --headless --audio-driver Dummy --path remake/game --script $probe
```

For the cold process use mode `cold` and a new explicit output and TEMP directory. Keep
the same disposable save namespace for that Continue. For `default`, use the early start and
a separate empty namespace. Each run uses the ordinary input host and reads state, dialogue
locale and save observations. Keep the process result with each receipt.

| Boundary | Observed result |
| --- | --- |
| Later village entry and talk | **Confirmed**, native. Left enters Map23 (22,29). Four village residents and the travelling Fairy appear. Facing the old man from (18,12) delivers 1703 and 1704 in zh-CN without fallback. The stair at (21,8) leads to (57,3). |
| Priest cancel and Save | **Confirmed**, native and direct record inspection. Cancel leaves the previous refuge, clear F399 and an empty slot. Confirm publishes v6 with Map23 as refuge, F399 set, the later population and the player at the priest (61,4), Up. The slot contains 60 gold. |
| Cold Continue and return stair | **Confirmed**, native. A new process used the Witch's Continue and restored the priest landing. The attached record agrees on map body, population, actors, layout, allies, active formation, custody, gold, flags and refuge. The stair lands downstairs at (21,8) with the same later population. |
| Fairy Woods and overworld | **Confirmed**, managed GameSession from the native v6 slot. Walk to (30,24), then Right to the invitation on Map24 (1,27). No reads 60002 and returns to Map23 (30,24), Left, with four residents and F444/F544 clear. The south exit reaches Map68 (48,31). Down reaches (48,32) with F762, F399, 60 gold and the refuge intact. The original slot bytes stay intact. |
| Earlier visit | **Confirmed**, managed GameSession. The ordinary entrance with F762 clear selects the six-resident default. |

The bounded native series used four process starts, all completed. The first route targeted a
blocked tile near the old man. The second reached the priest and canceled, then missed Save on
the second service visit because the menu retained focus. The third published its v6 slot
and returned to the priest, then reported a failed probe assertion because parsed JSON numbers
were compared against an integer in the flag array. The slot and live state confirm the write.
The fourth continued and reached the stair return, then the pathfinder rejected the Fairy Woods
approach. The entrance's two consecutive marked tiles require a waypoint at (30,24) before
the (31,24) warp. The retained native receipts record those failures. The updated waypoint
has managed movement coverage. Native Map24 refusal, the south exit and the early control run
remain pending independent replay. Battle44 battle play stays with the optional challenge owner.
