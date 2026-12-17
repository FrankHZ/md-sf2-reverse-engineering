# Epilogue publication checks

[Selection and rollback](../application/campaign-ending-publication.md#resolved-content) ·
[Castle before invitation](../application/ending-granseal-return.md#walking-to-the-castle) ·
[West tower](../application/ending-granseal-return.md#the-west-tower-guard)

## Independent readback

**Confirmed** on private local inputs. Use the [locked workflow](../development-and-verification.md#locked-net-workflow),
SDK 10.0.405, runtime 10.0.16 and Godot 4.7.2 Mono. Run serially in suspended-start
Windows Jobs limited to 2 GiB for SDK, tools and readers, 4 GiB for native and export.
Use fresh disposable profiles outside Git. The 10 GiB allowance covered staging, builds,
export, ZIP, relocation and logs with 13 GiB available.

- The independently reviewed [producer revision](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/1cfdc458a7e529f008b41fad074fea24b9e55b16)
  supplies the joint world. Compare the 260 reviewed files to the village roles.
  Only the world changes. Reverse the unique base and integer version header changes
  in the 84,726 B script to reproduce @2 byte for byte. Verify world and script
  against both independent pins. Keep only those pins in the registered review.
- For initial publication only, use [hard-link preflight](../content/asset-pipeline-workflow.md#hard-link-preflight)
  on three fresh sibling stages under the resolved media root. Reuse the 257 unchanged
  Windows gameplay dependencies from the registered village. Copy the additional
  `fairy-woods-zh-CN.json`, world, script and pins independently. Verify before and
  after rename. Gameplay has 259 files (660,279,910 B). With the village catalog,
  all 260 match the reviewed bundle byte for byte. No candidate file identity was
  reused. All 552 protected paths kept file identity, length and modification time.
  Regeneration and both live and offline checks of `remake_media_metadata` passed.
  The public projection is unchanged.
- Hold exclusive read handles on the retained world, catalog, producer receipt,
  script and pins during registered reads. From the checkout root use the
  [PowerShell bindings](dwarven-village-publication.md#independent-readback) with
  the current selector. Build Engine.Tests in Release and run
  `FullyQualifiedName~EpilogueCastleTests|FullyQualifiedName~VoyageModTests` and
  `FullyQualifiedName~VoyageModJourneyTests.ContinuousWithKiwi` separately.
  Eight cases passed, zero skips. The four castle cases use the reviewed default.
  The pre-invitation visit, blocked Minister, escort, council and bedside choice
  ran in one session. The F982 southern return still needs a controlled start.
  The occupied hall and F640 restriction remain in place. The tower case verified
  the two locales, speaker, fade and return including a cold restore.

## Saves and rollback

**Confirmed.** Repeat the [field start](../../tests/Sf2.Remake.Engine.Tests/Ending/EpilogueCastleTests.cs)
with `VoyageModJourneyTests.Read(false)` and `Read(true)` separately. Use the same
party, flags and seeds as the tower case, starting on Map20 (6,37). Walk West twice.
Use `MitulaReturnTests.ColdRestore`, then capture a field snapshot, serialize slot 1
with `OpeningSaveJson.WriteRecord` and pass the decoded record to `SaveRecordRestore.Restore`.
Repeat on the [village build](../application/campaign-ending-publication.md#marked-village-build)
at `1cfdc458` with its original selection and binaries. All four combinations restored
their own record and walked East to (5,37). All twelve crossed reads returned
`save-composition-mismatch`. The rollback used the older managed readers. The
[existing slot checks](dwarven-village-voyage.md#rollback-and-slot-protection) cover
foreign primary and backup protection. No protocol or migration change.

## Native west tower

Use the same disposable (4,37) records with `--load-save`, a separate `--save-output`
for saving, and [v2 identity checks](../verification/debug-port.md#verify-the-operating-connection)
before input. Verify PID, deployed module, export mode, launch UUID, readers and loaded
CLR. Use an unshown 1920×1080 desktop, OpenGL Compatibility, Dummy audio, instant
text and original graphics. Check state and errors after each command.

**Confirmed** on Debug module `776617ee-2e4d-43df-b7cc-2fd1a32d150c`.
With the default in zh-CN, Left entered Map21 (3,16), Right reached (4,16).
Interact and confirm showed 568 then 569 with entity 128. Save and Quit showed
格兰希尔城堡 and the epilogue base with no Mods. Copy the output unchanged to
`sf2-opening/slot1.json` in a fresh profile. Cold boot, opening skip, title,
Witch Continue and slot 1 showed the same location and restored (4,16).
Left reached Map20 (3,36) and Right reached (4,37) with F543 and F981–984.
English @3 completed the same talk and return without saving. Debug rejected
the previous marked selection with `private-input-selection` and @2 with
`unsupported-release`.

## Relocated Windows build

Use the [Windows command](../windows-local-candidate.md#reviewed-campaign-build)
from clean [e2ba306e](https://github.com/FrankHZ/md-sf2-reverse-engineering/tree/e2ba306efede475cf7a1cd0c4b8928c28ccceadd).
The builder reserved 5,611,478,627 B. Compare each mapped input against the output
and verify ZIP membership and lengths before extracting outside Git. Compare every
extracted file to the original and verify both pins. All 287 inputs (698,667,041 B),
482 reported files (919,650,023 B) and `candidate.json` matched. The ZIP occupies
577,796,730 B. The optional offline comparison uses the accepted producer revision
above. In `reviewed-inputs.json` supply that commit as `accepted`, the epilogue
base ID as `base`, `continuous-voyage` as `mod`, integer `version` 3 and the
same `baseSha256` and `modSha256` as the independent review.
The builder refused either village payload, previous version, previous accepted
revision and either incorrect pin.

**Confirmed** from a different working directory with system-only PATH, no developer
roots and [export reader expectations](../verification/debug-port.md#direct-endpoint-and-export-setup).
Module `f037685b-966f-4353-8d84-a06fdd14a3ea` loaded the unpacked CLR. Default
and @3 each restored their own field record, visited the guard, confirmed both
lines and walked back to (4,37). @2 failed with `unsupported-release`.

All positive native runs exited 0. Rejected launches were stopped after startup
diagnostics. Jobs drained. Godot reported two ObjectDB instances at exit as in the
[village checks](dwarven-village-publication.md#relocated-windows-build). Types
remain **Unknown**. No full playthrough, original hardware run, installation
replacement or external distribution was attempted.
