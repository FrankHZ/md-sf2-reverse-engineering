# Dwarven Village publication checks

[Release decision and rollback](../application/campaign-ending-publication.md#resolved-content)
for [#3057](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/3057).
These are short controlled starts on private, local Windows inputs.
[Orders across both voyages](dwarven-village-voyage.md) and the
[bilingual smith journey](dwarven-village-smith.md#native-service-and-cold-continue)
cover the longer transactions. Natural reach and a complete campaign remain **Unknown**.

## Independent readback

Use the [locked launch](../development-and-verification.md#locked-net-workflow) with SDK
10.0.405, runtime 10.0.16 and Godot 4.7.2 Mono. Run serially. Create each process
suspended and assign it to its Windows Job before resuming. Use 2 GiB for tools,
SDK and readers and 4 GiB for native processes and export. Keep separate disposable
profiles outside Git. With 15.75 GiB available the 12 GiB reservation covered new
payloads, reproduction, isolated builds, export, ZIP, relocation and logs.

1. Resolve the registered media junction. Snapshot file identities, lengths and
   modification times of the existing roles, pins, scripts and retained inputs.
   Verify the [marked pair](../application/campaign-ending-publication.md#marked-tunnel-build)
   against #2979 and the [new inputs](dwarven-village-voyage.md#bind-the-readers)
   against #3055, accepted revision `c987abbdfcf4d596a87ce6888b9c7380491a6a21`.
   Require the reviewed base, Mod ID and integer version. Reverse the unique header
   change in @2 (84,725 B) and compare every byte with @1 (84,724 B).
2. Compare the [smith bundle](dwarven-village-smith.md#candidate-comparison) with
   registered gameplay. For initial publication only, use [same-volume preflight](../content/asset-pipeline-workflow.md#hard-link-preflight)
   on four fresh sibling stages. Link only the 258 identical dependencies from marked
   gameplay. Copy world (105,610,413 B), catalog (366,800 B) and script independently.
   Project only the two reviewed digest strings to fresh pins. Verify before and after
   rename. Never overwrite a version or link a retained candidate.
3. **Confirmed.** All 260 files matched the reviewed bundle (660,638,735 B). No file
   identity was shared with that bundle. Final readback found the same identities, sizes
   and modification times on all 814 protected paths, including both earlier releases.
   Rerunning the [producer](../../../src/sf2tool/remake_dwarven_village_content.py)
   with `--smithing` from the marked tunnel roles reproduced all 260 files exactly.
   [Offline split](../content/modding-design.md#prepare-the-private-pair-offline) still
   starts from the unmarked predecessor. Live and offline `remake_media_metadata`
   checks passed. Only Map29 terrain and animation were added.
4. Hold exclusive read handles and verify sharing violation 32 for the retained smith
   world, catalog, producer receipt, both independent reviews, both scripts and the
   offline tunnel world. Resolve the twelve [Debug paths](../../../src/sf2tool/remake_media_selection.py)
   from the tracked roles. The [registered reader](../../tests/Sf2.Remake.Engine.Tests/VoyageModJourneyTests.cs)
   uses the selected world twice. Set `SF2_PRIVATE_VOYAGE_MEDIA` and
   `SF2_PRIVATE_INHERITED_ENDING` to the registered media directory and
   `SF2_REQUIRE_PRIVATE_TESTS=1`. Run separate filtered Release processes for
   `VoyageModTests`, `OriginalWithKiwi`, `ContinuousWithKiwi`, `MithrilVillageTests`
   and `InheritedEndingJourneyTests`. Seven cases passed with no skips.
   The access-only unavailable-smith case still needs its separate control.

After [controlled setup](../development-and-verification.md#locked-net-workflow), bind
the engine cases in PowerShell. Use the absolute checkout-local Python for the
[Job launcher](../application/campaign-ending-publication.md#reproducing-the-readback)
and run one case filter per process from `remake/` with the same Release artifacts.

```powershell
$bindings = & uv run --locked python -m sf2tool.remake_media_selection | ConvertFrom-Json -AsHashtable
foreach ($key in $bindings.Keys) { [Environment]::SetEnvironmentVariable($key, $bindings[$key], 'Process') }
$env:SF2_PRIVATE_VOYAGE_MEDIA = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media'
$env:SF2_PRIVATE_INHERITED_ENDING = $env:SF2_PRIVATE_VOYAGE_MEDIA
$env:SF2_REQUIRE_PRIVATE_TESTS = '1'
```

For the old review-only reader variables use the pinned
[tunnel tests](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/37be10d84c8438038b01035553841c2229f74a0e/remake/tests/Sf2.Remake.Engine.Tests)
and the corresponding historical review. The current smith case uses the same
registered reader as the voyage checks.

## Debug and save locations

Use the [held Stone start](../application/dwarven-village-smithing.md#repeat-the-entry-check)
with the corresponding registered reader, seeds 123/456 and Normal targeting.
Capture a settled slot 1 with `CaptureFieldSnapshot` and `OpeningSaveJson.WriteRecord`
before launch. Repeat for the marked tunnel revision and for each supported Mod choice.
Use untouched copies with `--load-save` and separate `--save-output` for saving.
Run the actual native editor on an unshown desktop at 1920×1080, OpenGL Compatibility,
Dummy audio, with [v2 identity checks](../verification/debug-port.md#verify-the-operating-connection)
before input. Compare PID, deployed module, launch ID and export mode. Verify the window
is allowed. Check logs, released controls and the Job after exit.

- **Confirmed, default.** From Map77 (43,42) Left open Item, select reserve 22, Use,
  slot 0 and confirm. Text 421 preceded F900 and the (42,42) change from `C086`
  to `0004`. Three West inputs reached Map29 (15,20). Follow
  [toWorkshop](../../tests/Sf2.Remake.Engine.Tests/MithrilVillageTests.cs), waiting
  for actual movement. Talk at (38,5) showed 194, Introduction and Holder. Back
  reached 198, closed service and allowed West to (37,5). Save and Quit kept
  60 gold and pack `[115,127,127,127]`. Cold read restored the position and flag.
- **Location correction.** The first Save page showed unknown at the workshop.
  [SaveLocationNames](../../game/src/Localization/SaveLocationNames.cs) now binds
  both areas of Map29. Map30 retains its mine name. After rebuild and reimport,
  save at (37,5) in zh-CN. Separately go West, North, West through the stairs
  and save at (3,3) in English. Copy each record unchanged to a fresh profile's
  `sf2-opening/slot1.json`. Restart at the opening and use Witch Continue.
  Both the Save destination and the Continue list read 矮人村 and Dwarven Village
  respectively. East reached (38,5) and North reached (3,2).
- **Choice and rollback.** Explicit @2 saved and cold loaded at the closed crossing.
  East reached (44,42). Loading either choice with the other or a tunnel default
  record with the village default showed the required composition before play
  and left the files unchanged. The [old build](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/37be10d84c8438038b01035553841c2229f74a0e)
  with its own roles restored both its default and @1 fixtures and walked East.
  These were isolated Debug builds. No installed client or player profile changed.
- **Rejections.** Substituting the old base or script pin returned `base-mismatch`
  or `mod-mismatch`. Debug rejected @1 with `unsupported-release`, the unmarked
  predecessor plus @2 with `unsupported-mod-launch` and the marked tunnel roles
  or mixed catalog with `private-input-selection`. The builder refused mixed roles,
  the previous marked selection, #2979 review and either older payload.

The first headless launch reached window recovery at 64×64. Use the hidden desktop
above. After the first successful cold read the temporary driver timed out at Quit.
It selected the New Game row. Select Quit at index 5 in the current system menu.
Both failed instances were reaped. Subsequent positive launches exited normally.
The first village walk used Debug module `f78d824b-e2c2-40b3-91cc-04aae82ba19f`.
The location fix and reimport used `25c3e33e-5e80-422a-ab57-918f77ba8191`.
The rollback module was `183e1874-ba26-4cf8-90ca-1631875a79f8`.

## Relocated Windows build

Build from a clean commit using the [registered Windows command](../windows-local-candidate.md#reviewed-campaign-build).
Verify the report, all mapped inputs and ZIP members by direct comparison. Extract into
a fresh real directory outside Git. Run from a different directory with only system
PATH, no developer roots and the [export reader expectation](../verification/debug-port.md#direct-endpoint-and-export-setup).
Use the saved default village and @2 crossing records separately.

**Confirmed** on clean [aa89fe37](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/aa89fe37576620ccbdf61b736e84a79909117555).
The private build reserved 5,611,454,699 B. Its 287 inputs (698,659,065 B) included
286 role files and the script. All 482 reported files (919,642,047 B) and
`candidate.json` matched the extracted ZIP (577,796,319 B compressed). The first
temporary launcher used the wrong case for `SYSTEMROOT` and stopped before process
creation. The corrected environment used a system-only PATH and isolated user directory.

Both relocated starts reported the deployed Release module
`cf35a7e0-dce2-4fc4-b949-ab3b2578a768`, verified launch ID, expected PID, export
mode and a loaded `coreclr.dll` inside the unpacked runtime. With no option, the
village save restored at Map29 (37,5), F900 set. East reached (38,5). With
`--mod continuous-voyage@2`, Map77 (43,42) restored with F900 clear and East
reached (44,42). Both exited 0. The @1 option failed with `unsupported-release`
before the port opened. Rejected launches were stopped after reading their startup
diagnostics. The retained inputs remained locked through export, unpack and launches
in separate attempts. Each Job drained to zero active processes.

Godot reported two ObjectDB instances at exit on both positive exports and on both
old and new Debug field runs. Their types here are **Unknown**. No screenshot or
audio quality claim, player installation test or native replay from the docks is
included in this check.
