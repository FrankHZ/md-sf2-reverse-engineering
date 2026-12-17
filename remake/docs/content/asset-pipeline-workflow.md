# Private media production and publication

The [tracked selection](metadata/selection.json) resolves four runtime roles through the canonical
media junction and projects public bindings to [current-media.tsv](metadata/current-media.tsv).
The `#2370` migration exercised Debug, metadata projection, Windows export, and relocated Release
ordinary Continue on that migration's recorded selection (`media/gameplay/kiwi-v1`); the subsequent
`#2427` cutover to `media/gameplay/voyage-v1` verified four-role resolution, regenerated metadata,
and 168-member byte equivalence against the accepted candidate without rebuilding an installed
Windows package ([Continuous Voyage](../application/continuous-voyage-design.md#selected-publication)).
Already-exported installations and explicitly pinned older launchers retain their own content. Keep
the previous version available for rollback. Start with the
[asset production guide](asset-production-guide.md) for task-oriented specifications, current
coverage, and supported daily edit workflows.

> **Executed vs. planned boundary:** Canonical `private-media/` relocation, the shared `media`
> junction, four-role `selection.json`, `remake_media_metadata` projection, and the Windows/Debug
> resolver are accepted on `main`. The incremental publisher (`sf2tool.remake_media_pilot`) remains
> a **bounded checkout-local pilot** covering Witch `numeral.png` and Witch command `10` / timer
> `C1` loop points—not a unified one-click publisher across all asset families; wider families still
> use their specialist producers before custodian publication.

[#2370](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2370) has High rigor because
a producer, two kinds of launch, multiple checkouts and irreversible source retirement share these inputs.

## What an asset edit should cost

An artist changing one Witch layer should prepare that layer and its required variants. Unchanged
gameplay, opening and campaign text should cost zero publication bytes. A new sound for an existing
command and timer can also change its world binding. A spell frame embedded in 26 scene documents
may require rewriting all 26. The edit unit is a resource or atomic variant group. The smallest
write unit is the file its real reader opens. Budget both before generating anything.

| Approach | Consequence | Decision |
| --- | --- | --- |
| Produce a complete campaign successor and ZIP after each edit | Today's closed inputs work, but a six-frame change can publish hundreds of MiB of unrelated data. | Use full assembly for actual delivery or an explicitly costed recovery. |
| Maintain a single directory edited in place | Cheap individual writes, but a stopped writer can leave a mixture of world, scene and audio revisions visible to every checkout. | Keep accepted inputs immutable. |
| Publish a new revision of each changed reader root, reusing unchanged immutable files | Preserves today's sibling names, relative dependencies, Original/HD grouping and rollback. Fixed-layout JSON still costs its full rewritten size. | Default. Generate changed records in scratch, then publish the smallest changed roots together as one selection. |

A selection names gameplay, opening, entry and display catalog independently. Keep a
reader-compatible tree in each revision of an affected role. Within the canonical entity only,
reuse regular **files** from the preceding immutable revision with same-volume NTFS file hard
links. This is the optimization already used for some mount paths. An unchanged role keeps its
existing revision, with no new directory. A delivery is a regular self-contained copy. A separate
runtime overlay, a general asset service and filesystem-wide fingerprints are unnecessary here.

## What exists today

| Owner | Reuse | Remaining production work |
| --- | --- | --- |
| [Prepare-PrivateAssets](../../../tools/Prepare-PrivateAssets.ps1) and [retail preparation](presentation-assets.md#prepare-and-mount-retail-resources) | Prepare selects families, and SFX/music accept command IDs. The audio producer verifies existing command, cue, timer and WAV identities and can resume by command. Coverage joins an inventory to prepared results. | The wrapper selects a versioned preparation root for the inventory and base, and separates the writable candidate library from the published selection. File existence or a valid *previous* result alone cannot prove an unchanged recipe. |
| [Private asset preflight](../../../src/sf2tool/remake_assets.py) and [local product assets](presentation-assets.md#local-asset-repository) | Exact private Git identities, versioned manifests, checked source/master/runtime relationships. Keep the existing checks on real Git roots. | Import the permitted identity and derivation fields into main Git once. Retain detailed operand, byte identity and custody records with their private source. |
| [Private package mount](../../../src/sf2tool/remake_private_package.py) and [Kiwi producer](../../../src/sf2tool/remake_kiwi_mount.py) | Existing family-specific transforms, fresh destinations, relative dependency closure and selected-file comparison. Kiwi derives six frame pairs, then writes each selected encounter's raster banks. Some mount modes already link unaffected files and copy the rest. | Separate calculation of changed outputs from role assembly. The current mount prepares a complete destination and can silently fall back to copying on link failure. Do not run a writer on a candidate tree sharing writable files with an accepted revision. |
| [Windows input resolver](../../../src/sf2tool/remake_windows_package.py), [ordinary entry](../evidence/opening-loop-acceptance.md) | Resolve the actual world, encounter inputs, opening documents, named Witch PNG siblings and catalogs. Packaged startup reads adjacent content. Content readers check semantic admission. | The pilot uses one selection for the resolver, Debug environment and projected reader bindings. Debug and Windows export both consumed the real shared entrance. The relocated executable completed ordinary Continue. |
| Historical full successors and one-off wrappers | Existing evidence identifies a source or past observation. Atlas and the indexed opening subtree are still producer inputs. | Rebuild Aqua into checkout scratch from the selected Atlas and retail inputs. Once supported consumers and unique sources are accounted for, retire surplus successors and scripts through the cleanup owner. Git preserves tracked recipes. |

## Tracked metadata and private records

Main Git is the lookup for a resource at an accepted code revision, even on a machine without
private media. The selection and lookup are tracked. Keep existing definitions in
their owning tables or reader code and reference their keys.

| Information | Who writes it | How it is used |
| --- | --- | --- |
| Family identity, intended IDs/groups, Original/HD policy, source/rights class, recipe with relevant tools/parameters and intended consumers | Family owner in the existing [inventory](asset-inventory.md), [music command table](music-command-inventory.md) or maintained binding/producer. Add missing machine-readable expectations only for the family under implementation. | Supplies intent, including expected but missing assets. A private manifest can supply a pinned source key. Changes to source meaning or permission need review. |
| Accepted gameplay, opening, entry and catalog shared-relative roots | Release owner in [selection.json](metadata/selection.json). Change only affected role/version values. | The default private Debug launcher, resolver, projection and Windows build read the same four values once per launch/build. [Debug candidates and named overrides](../verification/debug-port.md#development-default) are explicit exceptions. Machine configuration supplies the shared root and tool locations. A checkout on an older code commit can select its own retained revision. |
| Current semantic bindings, variants, consumer and selected relative resource | Generate the sorted [current-media.tsv](metadata/current-media.tsv) from that selection, supported Content structures and declared expectations. Commit the generated diff with the selection. | Lookup key is family + semantic ID + binding context where coverage differs. Record Original and HD availability separately, mode-independent audio, missing and inapplicable states distinctly. Join the family key to its source/rights and production rule. |
| Private payload records | Existing private manifests, prepared indexes and candidate receipts | Exact input identity, tool revision/parameters, palette/frame operands, captures, full local paths and byte checks stay private. Use a reviewed private revision or existing input identity to reference them. |

For example, the public key `aqua-2/frame-0` identifies a spell raster. Its row selects a scene
and a member of its Original/HD banks. Audio keys distinguish command **and** timer/context when
the selected versions differ. A missing expected HD member records the actual reader fallback for
its group. A prepared cue with no selected binding remains prepared-only. Deleting a binding must
remove its stale selected row or expose the missing expectation. Do not infer HD coverage from a
directory name, infer licensed distribution from a successful export, or publish embedded rasters.
The [battle gauge owner](../../game/assets/ui/battle-status/README.md) already records the public
project assets it ships.

Generate rows from the *complete logical selection* in stable order even when generation touched a
single family. Resolve a scene or bank once and join expected keys to the admitted set. Compare a
fresh projection directly with the staged TSV. Unknown IDs, duplicate/conflicting bindings, paths
outside the selected roots or a changed row with no selected input/intent change must be resolved
before publication. A change to payload bytes with the same ID and coverage still advances the
affected role revision. CI without private media can check shape, keys and portable paths. The private
projection and Content admission establish correspondence to actual material. The projector joins the six required entry names, their optional HD siblings, the two required
entry music contexts and the music owner's prepared command/timer records to the actual bindings.
Kiwi and Aqua frame groups report missing members and whole-group HD fallback. Other banks report
the selected resources at the reader's bank or semantic key granularity. Extend expectations in
their family owner when changing those families. An Original-only image selects the base bank;
`mode-independent` marks audio, `missing` an expected absent binding and `prepared-only` a reviewed
cue without a selected consumer. The detailed pixels, palette data and PCM stay private.

From the owning checkout, use `uv run --locked python -m sf2tool.remake_media_metadata --public-check`
for offline shape/key/path checks. With the private configuration loaded, omit `--public-check`
to compare the tracked bytes with a fresh projection. Pass `--write` to replace the table after
reviewing changed inputs. An explicit `--selection`, `--shared-root` and `--table` select a private
candidate without touching the tracked table.

## Incremental run

1. **Identify the change.** Start from the accepted selection and producer revision. Compare pins
   for the relevant source paths in private Git, the registered ROM/upstream, the prepared family
   index, derivation parameters and versions of the modules/tools actually invoked. Record a newly
   edited master under its source owner's version control or existing reviewed identity before
   using it for publication. An unversioned or ambiguous input invalidates its consuming family.
2. **Compute the work.** A changed master invalidates its dependent variants and mounts. A palette
   or shared donor also invalidates all keys that borrow it. A change to a command's capture
   context invalidates the affected command/timer bindings and the worlds that select them. A
   scale/filter change invalidates the derived bank using it and leaves original extraction alone.
   A pure consumer remapping reruns binding/projection and rewrites only affected documents. Follow
   both old and new edges so removal and rename reach former consumers. A common extractor change
   reaches all its consuming families. If inputs cannot be narrowed, rebuild the smallest full
   dependent family and report the expansion. Compare only recorded dependencies between the old and proposed pins, for example with
   a path-scoped Git diff on the generator, imported helpers or private source subtree. A changed
   timing rule for SFX must also reach any cue sharing that context. Reuse a reviewed unchanged
   upstream object or existing private manifest identity without hashing the asset library.
3. **Size and assign the batch.** List selected families, output files/banks, dependency fan-out,
   expected bytes read/written and required tool slots. One checkout owns a family's candidate.
   Serialize families touching the same world/scene or private Git writer, and all use of the
   registered emulator. Start with one image group and one audio command serially. Increase the
   batch only after the measurements below fit. Batching multiple edits to one scene should
   rewrite it once.
4. **Generate into checkout scratch.** Use a fresh candidate under the owning checkout's `local/`.
   Retain the existing family/command receipt with the exact inputs, recipe revision/arguments,
   output list and successful admission result. Resume completed units only when these still
   match and the output passes its existing checks. Retry an incomplete unit in fresh scratch.
   A missing source stays missing until its owner supplies it. Preserve the last working selection.
5. **Assemble the candidate.** A single publication owner reserves the affected roots and checks
   that the base selection is still current. Stage unpublished role revisions in fresh directories
   on the canonical volume. Run the [hard-link preflight](#hard-link-preflight) before any
   assembly that requires links. Write independent new files for the entire changed set, including
   rewritten JSON containers. Link only explicitly unchanged, final regular files from the same
   canonical entity after all transforms. Never patch, truncate or change attributes through a
   linked name. The producing worktree never receives a link to an accepted writable file.
   Stop on link failure or a stale base. Any copy needs a separately budgeted plan and cannot
   satisfy an identity check. Never silently copy a full campaign or add directory links.
6. **Check, publish and switch.** Resolve the four candidate roots, compare selected relative
   paths and bytes for unchanged dependencies, check changed groups with the Content reader and
   regenerate the public projection. Move each verified role into its fresh final version by
   same-volume rename. Keep it unselected while other roles are being staged. Then integrate one
   tracked change selecting the entire set and its generated metadata after the private owner
   confirms availability. Restart private Debug after a switch. The launcher replaces inherited
   media paths and checks the effective startup bindings via the [Debug handshake](../verification/debug-port.md#verify-the-operating-connection).
   A direct Godot shell must reload the selection itself. Each consumer reads one Git selection. Mixing roots from two reads of
   a changing checkout is unsupported. A crash before integration leaves the prior selection
   usable. Restart by verifying any unselected final directory against the same candidate before
   reusing it. A conflicting existing version needs a fresh name.
7. **Rollback and reclaim.** Revert the selection **and** its generated rows together and restart
   the affected reader with the previous retained roots. Release the previous revision only
   after actual consumers, registered checkouts and the agreed rollback window have released it.
   Retire exact directory entries under the cleanup owner. Never edit or erase a shared file's
   contents to free space. Physical space returns after the last hard-linked name is removed.

### Hard-link preflight

Skip this for [campaign readback](../application/campaign-ending-publication.md#reproducing-the-readback).
Read the selected roles in place even across volumes. For immutable file reuse, the custodian
assigns one writer a fresh absolute child path under an existing real staging parent within
the same canonical entity. Never stage inside a published role, the shared entrance or an
unassigned root. Without an eligible assignment, stop and request a same-volume lane.

In the locked Python session call `reserve_stage(stage, sources, required_bytes)` before
writing any payload. Supply that path (or `None`), **all** approved unchanged file paths and
the batch's physical space requirement including overhead. Use the returned empty directory
exclusively through verification. The disposable link probe uses only a new scratch file.

```python
import os
import shutil
from pathlib import Path

def reserve_stage(stage, sources, required_bytes):
    if not stage or not Path(stage).is_absolute():
        raise ValueError("No assigned same-volume staging directory")
    stage = Path(stage)
    parent = stage.parent.resolve(strict=True)
    if parent != stage.parent or not parent.is_dir():
        raise ValueError("Use the assigned real staging parent")
    device = parent.stat().st_dev
    files = [Path(p).resolve(strict=True) for p in sources]
    if not files or any(not p.is_file() or p.stat().st_dev != device for p in files):
        raise ValueError("Need regular files and an assigned stage on the same volume")
    if required_bytes <= 0 or shutil.disk_usage(parent).free < required_bytes:
        raise ValueError("Insufficient staging budget or free space")
    stage.mkdir()  # Exclusive creation. Even an existing empty directory is ineligible.
    if stage.resolve(strict=True) != stage or stage.stat().st_dev != device or any(stage.iterdir()):
        raise ValueError("Staging directory changed or occupied")
    probe, alias = stage / "probe", stage / "alias"
    with probe.open("xb") as stream:
        stream.write(b"probe")
    os.link(probe, alias)
    if not alias.samefile(probe):
        raise OSError("Hard-link identity check failed")
    alias.unlink()
    probe.unlink()
    return stage
```

Treat any exception as a stop. Report the failed reservation to the owner for scoped cleanup.
During assembly require `os.link(source, target)` and `target.samefile(source)` for each approved
member. A successful probe cannot guarantee an individual file's permissions or link count.
Keep the stage until the verified rename or explicit release by the publication owner.

## Directory responsibilities

| Location | Writer, contents and lifetime |
| --- | --- |
| Main Git, `remake/docs/content/` and existing source/binding owners | Reviewable rules, current selection and generated public lookup. Main Git also retains existing licensed/authored public resources with their provenance. |
| Canonical checkout, ignored `private-media/source/<family>/` and `private-media/masters/<family>/` | Custodian owns unique raw material and editable masters that are currently outside private Git. Use a family/version below these roots. For already versioned private Git sources, keep history authoritative and materialize only pinned inputs needed by current production here. Edit their originals in the owning private repo, never edit both copies. |
| Canonical `private-media/{mods,reviews}/<version>/` | The custodian stages a reviewed script and two independent pins in fresh versions. Preserve [the build and its roles](../application/campaign-ending-publication.md#resolved-content) together for rollback. |
| Canonical `private-media/{gameplay,opening,entry,display-catalog}/<version>/` | Publication owner writes fresh immutable reader roots. The [location table](asset-inventory.md#pre-voyage-package-locations) names the initial versions and required seed locations. Prepared inputs, including the retail preparation, stay available while a supported producer reads them. One complete gameplay base can be a necessary seed. |
| Configured shared root, `media` | One NTFS **directory junction**, pointing **to** canonical `private-media/`. Worktrees resolve the shared root and select a role through this entry. Verify both the link path and its resolved final target. This is the only directory link in the layout. |
| Shared `sources/{product-assets,graphics,audio}/` | Three real independent Git roots. Product assets retain binary source/master history and private byte-level manifests. Graphics owns pinned transforms and their development inputs. Audio owns MIDI/source projects and tools. Preserve refs, uncommitted work, required ignored sources and local-only history. Private production records can reference main's semantic ID; the main selection and its public lookup have one writer in main Git. |
| Checkout `local/`, shared `packages/windows-demo/<version>/`, operator data | Staging, cache and failed scratch belong to their worktree. The packager assembles a complete delivery only for a requested export. SDKs, archives selected for a rollback, player data and backups have separate [storage owners](../../../docs/operations/local-private-inputs.md#single-volume-local-layout). |

A normal scratch path must resolve under its owning checkout's `local/` with no reparse ancestor
beyond that authorized root. Skip link entries when enumerating a parent for cleanup. To unload
the shared entrance verify the exact junction and target, then remove only that link entry under
its own authorization. Deleting the canonical entity is a separate operation. Do not use a reader
path resolved through the shared alias as a cleanup target.

## Campaign recovery and reconstruction

[#2484](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2484) uses **High** rigor
because recovery depends on unique inputs, the gameplay and catalog pair and the readers
that admit a release. **Published** means an immutable role exists. **Readable** requires
its consumer to admit it. **Reconstructed** requires a fresh output from declared inputs
with the published successor used only for comparison. The #2484 pilot proves Atlas to
Kiwi. The [earlier plan](#selected-route) extends to Fairy Woods and the post-voyage catalog
as selected at `47578fdb`. Full reconstruction of today's selection remains **Unknown**.

### From the selected roles back to custody

Start with [selection.json](metadata/selection.json) and its [media table](metadata/current-media.tsv).
Check the [current four roles](../application/campaign-ending-publication.md#resolved-content)
together. Follow the rows backwards. Each revision selects its own inputs. To recover one
predecessor binding set from the checkout root after [controlled setup](../development-and-verification.md#locked-net-workflow),
set `$revision` from the table and use an existing fresh ignored `$task` directory.

```powershell
$selection = 'remake/docs/content/metadata/selection.json'
& git show "${revision}:$selection" > "$task/$revision.json"
$bindings = & uv run --locked python -m sf2tool.remake_media_selection --selection "$task/$revision.json" |
    ConvertFrom-Json -AsHashtable
$base = Split-Path -LiteralPath $bindings.SF2_PRIVATE_EXPLORATION_CONTENT
$catalog = $bindings.SF2_DISPLAY_CATALOG
```

Use `uv run --locked python -m sf2tool.<producer>` and a fresh output per stage.
A **pair** consists of gameplay and the separate display catalog `world.zh-CN.json`.
Preserve the full gameplay directory, including `fairy-woods-zh-CN.json` even though
Windows delivery omits it. For producers requiring a joined base, use the
complete retained candidate or a verified private copy of the union. For separate inputs,
keep the catalog outside gameplay even when the preceding producer emitted a joined candidate.

| Selected role or dependency | Required predecessor and command | Recovery limit and fallback |
| --- | --- | --- |
| Epilogue world and @3 | Run [the epilogue producer](../application/ending-granseal-return.md#reproduce-the-unselected-castle-route) on the marked village release. Reuse the village catalog. Update only the version and base header of reviewed @2. | Verify against the [independent review](../evidence/epilogue-publication.md#independent-readback). No new media rows. |
| Village world, catalog and @2 | Run [`remake_dwarven_village_content --smithing`](../evidence/dwarven-village-smith.md#reproduce) on the marked tunnel roles. Keep the registered upstream and preparation inputs. For the script change only the unique version and base header of reviewed @1. | Verify both against the [independent village review](../evidence/dwarven-village-publication.md#independent-readback). Keep Map29 terrain and animation in the media projection. |
| Marked tunnel world and @1 | [Offline split](modding-design.md#prepare-the-private-pair-offline) from the accepted tunnel pair. Keep Kiwi and the independent review. | [Publish and roll back](../application/campaign-ending-publication.md#marked-tunnel-build) the tunnel world, separate Mod and trusted pins with the matching build. No new media rows. |
| Tunnel gameplay and Chinese catalog | [Accepted interaction candidate](../application/magic-tunnel-access.md#interaction-candidate). Historical `remake_magic_tunnel_content --interaction` reads the checkout selection directly. Use `06cbee21c90059eb801e762ec64fa389f8bef69f` with the inert board, paired catalog, pinned source, canonical import, full text and prepared media including command 78. | [Publication and rollback](../application/campaign-ending-publication.md#rollback) switch both roles and the projected table together. Retain the Peter-staged gameplay and Late Search catalog. The older board rejects tunnel visits. |
| Gameplay `campaign-ending-peter-staged-v1` | `cbe920af` late Search pair → [`remake_ending_finale --stage-peter`](../application/ending-castle-finale.md#peter-staging-candidate). Requires the unstaged 121-instruction castle program and the paired catalog. | Reverse only `endcutscene` instructions 4–5 and compare the full world and every inherited byte. Peter reuses the catalog. [Peter staging rollback](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/06cbee21c90059eb801e762ec64fa389f8bef69f/remake/docs/application/campaign-ending-publication.md#rollback) used the complete `cbe920af` selection. |
| Late Search gameplay and `campaign-zh-cn-ending-late-search-v1` | `c086ec1c` ending Search pair → [`remake_field_search_content --ending-search`](../application/campaign-field-search.md#reproducing-the-late-field-search-candidate). Nine ordinary setups and item name 51. | Both Search modes need pinned SF2DISASM, the checked canonical map import, tracked Search selection and full-text `names.zh-CN.jsonl`. Retain the previous pair together. |
| Ending Search pair | `2c4f3c38` Yeel pair → [same producer without `--ending-search`](../application/campaign-field-search.md#reproduce-the-prism-flowers-candidate). Map53/77 and item name 80. | The producer requires missing tables and hard-links inherited members. Budget a private input copy and fresh output on one volume before replay. Do not alias shared inputs into scratch. |
| Yeel and Galam pairs | `e0c2af8c` joined Galam → [Yeel](../application/late-yeel-return.md#resources-and-reproduction) with `--library` pointing to `media/retail-preparation/v1/retail-v1` (SFX 101). Galam uses the [joined ending candidate](../application/galam-late-return.md#reproduce-the-runtime-candidate). Both need pinned source, canonical import, full-text `source.jsonl` and names. | Stop at main-gate's retained [connected Battle00](../application/battle00-terminal-design.md#reproduce-the-connected-visit) #2762 candidate and receipt. The [#2766 ending pair](https://github.com/FrankHZ/md-sf2-reverse-engineering/blob/047ec9160208eb7e42ae43cd69b374bf1d614a75/remake/docs/application/campaign-ending-publication.md#resolved-content) at `047ec916` preserves the same union. Recheck equality before substitution. Its earlier Witch and standalone Battle00 donors remain outside this proof. |
| Opening `hd-staged-v1` | [Intro2 staging](asset-production-guide.md#program-only-opening-preparation) from retained `hd-v1/opening`. [HD production](hd-rollout.md#opening-terrain-and-palette-banks-2324) takes `indexed-v1`, pinned graphics and Pillow 11.3.0. [Indexed production](presentation-assets.md#four-scene-startup-package-2252) takes Atlas, canonical import, pinned source, USA ROM, corpus and tracked party. | Only the HD → staged transformation was rebuilt below. Retain both predecessors. [Source-order rollback](../application/camera-composition-review.md#opening-rollback-and-cache-comparison) requires matching renderer and roles. |
| Entry `witch-v1` | [`remake_witch_continue`](presentation-assets.md#witch-continue-entry-bank-2255) takes Atlas `entry/entry.json` and sibling images, pinned Witch script, `sources/localization/v1/full-text/source.jsonl` and `witch-entry/entry.zh-CN.json` under that localization root. | Keep the six-greeting predecessor and overlay. The selected bank adds 224–226. Keep its descriptor, pictures and nine-row catalog together for rollback. Atlas assembly remains open. |

**Confirmed** by input inspection, the Yeel → Search → late Search catalogs retain 3,693
texts and have 274 → 275 → 276 names. For Yeel, SFX 101 metadata and the runtime WAV matched
the product library at `bae351a75fe36d1675877ef6af36e4b0ba6cc317`. The Peter-staged pair at `fcb58f27` (#2883) passed the
[#2766 compatibility reader](../application/campaign-ending-publication.md#retained-compatibility-reader).
Keep its controlled records and reader under main-gate custody independently of the ending
media. Earlier pair readbacks stand on their publication evidence. This trace did not replay
those producers, entry admission or native play. Keep the current and rollback pairs until
independent acceptance of replacements. Older selections cannot guarantee newer save recovery.

### Isolated opening reconstruction

Run the [program-only command](asset-production-guide.md#program-only-opening-preparation)
with `$role = Join-Path $task 'rebuilt'`. Keep the receipt outside the role. Run the
[wrapper and catalog console](../application/camera-composition-review.md#reproduce-the-canonical-checks)
in a serial 2 GiB Job with `staged` and the absolute `$role/opening/opening.json` before
comparison. Clear inherited media overrides and `SF2_SHARED_INPUT_ROOT` in the reader process.
Require only local dependencies and an independent file identity for every output.

For the selection check use a scratch copy with paths relative to the common ancestor of
the configured shared root and task on the same volume. Preserve the three other absolute
targets and set only the opening target to `$role`. Pass the scratch selection and that
common root explicitly to the [resolver and projection checks](#selected-route). Compare
each binding key, role and role-relative file. Never change the tracked selection.

**Confirmed at `fcb58f27`.** All 13 fresh files (27,249,369 B) matched the selected opening
directly. Twelve matched the predecessor. Swapping Intro2 instructions 9 and 10 back restored
the entire parsed predecessor world including provenance. `OpeningSequenceReader` admitted
the four acts with reload at 9 and fade at 10. The sibling catalog admitted 81 texts and
two names without diagnostics. Both selections resolved the same 12 Debug and 285 Windows
bindings (698,460,153 B for Windows). The reconstructed projection matched all 3,218 data
rows and the header byte for byte. No campaign copy, publication or player save was needed.

### Input custody and the first missing assembly

| Input class | Current registered dependency and owner | Reconstruction boundary |
| --- | --- | --- |
| Original source and evidence | The [private input owner](../../../docs/operations/local-private-inputs.md#selections) registers USA ROM, pinned SF2DISASM and tools. The ROM verifier passed and the registered source is at `c834c652b6862bc5679fd7f69a38a7093206efc6`. | `derived/canonical-map-import.json` is present and is a reproducible intermediate. The [map-content recipe](../../../docs/research/world/map-content.md#reproduction) owns its regeneration through `sf2 h2 map-import`. Production uses its checked import and the source compiler. Preserve original evidence under its research owner. |
| Authored gameplay and locale | The [campaign selection](../../content/private/pre-voyage-opening.json), [voyage producer](../../../src/sf2tool/remake_voyage_content.py) and [trial producer](../../../src/sf2tool/remake_fairy_woods_content.py) carry original project decisions and authored additions. The [localization owner](../application/localization-design.md#current-full-text-chinese-corpus) registers the accepted corpus, names and the reviewed opening-world and Witch seed catalogs. | Preserve these inputs and roles independently of ROM/source. In particular, the sea passage and the four authored trial text rows cannot be recovered by extracting the ROM. |
| Independent private source and prepared assets | The [production input owner](../../../docs/operations/local-private-inputs.md#single-volume-local-layout) registers product assets, graphics and audio at independent Git roots. The selected product checkout passed strict manifest preflight. `media/retail-preparation/v1` contains the prepared library, inventory and closed `issue1966-original` baseline. | Keep product manifests, approved masters, graphics revision/filter, and prepared command/timer recordings with their source/loop boundaries. The [retail preparation owner](presentation-assets.md#prepare-and-mount-retail-resources) distinguishes prepared Original resources and audio captured from the original driver from standalone MIDI tooling. The ROM and Git code alone do not reproduce these materials. |
| Older composed gameplay | `media/gameplay/atlas-v1` is the retained complete gameplay/scene/entry checkpoint before Aqua and Kiwi. The older `issue1966-original` role is also available. | **Confirmed:** the historical closed-package example selects the now-absent #1966 and #1857 handoff paths, although the closed result survives. The [Atlas recipe](presentation-assets.md#atlas-successor-2314) still starts at the absent historical Neptun path. The named #2158, #2242, #2266, equipment, Wind, Desoul, Dao and Apollo historical successors checked at their documented locations were also absent. This establishes broken historical operands, with no current launch failure or loss of their contents established. |
| Older composed display catalog | The retained `campaign-zh-cn-v1` has 2,221 world messages and 197 names. It seeds the Map46 catalog stage. | The current general derivation and historical [pre-voyage](../application/pre-voyage-chinese-admission.md) 806-row command do not identify the exact accepted baseline composition. Keep the retained catalog as an explicit checkpoint. The localization owner must select the exact earlier world, name overlays and derivation that match its full ordered keys and values, or record this catalog as an approved prepared input with its own recovery custody. |

The unresolved gameplay seam is **closed retail baseline plus prepared families → Atlas
checkpoint**. The [world compiler](../../../src/sf2tool/remake_exploration_content.py) requires
explicit encounter rows when assembling the connected encounters. It can prepare presentation
with a ROM and presentation root, and accepts reviewed audio candidates. The separate
[scene producer](../../../src/sf2tool/remake_battle_scene_content.py) prepares source scene banks.
The [private package assembler](../../../src/sf2tool/remake_private_package.py) closes an
already prepared world, main scene, entry and opening encounter inputs. These interfaces do
not specify the accepted join of world/encounter rows, prepared audio, HD map and actor banks,
equipment and spell mounts that is inherited by Atlas. Individual family recipes exist. No
tracked end-to-end recipe or earlier registered closed replacement for this join was identified
in the named producer and role owners. The availability of every unique input to replay that
earlier join remains **Unknown**. The asset production owner should trace the first missing
world/scene/entry binding from the registered retail baseline to the retained Atlas target,
using the exact family and private manifest records. Close the first unmatched edge before
expanding the batch. If an approved source revision or prepared artifact is missing, report
its semantic key and custodian and retain the corresponding checkpoint for recovery.

### Selected route

Use explicit, serial stages with the existing producers, existing role resolution and ordinary
Content readers. Every stage names its predecessor, input pins, one fresh destination and an
observable boundary. This allows the downstream route to be verified from retained checkpoints
while the earlier joins are resolved. A new orchestrator would automate paths that still rely
on those unresolved inputs and would duplicate portions of the existing publisher. Consider a
small driver after the stage contracts are demonstrated, only if operator repetition warrants it.

| Stage in dependency order | Existing command and accepted boundary |
| --- | --- |
| Atlas → Aqua → Kiwi | Run the [Aqua](presentation-assets.md#aqua-successor-2315) and [Kiwi](presentation-assets.md#kiwi-successor-2316) mounts with the registered prepared library, pinned graphics revision and documented Pillow versions. The [checkpoint pilot below](#atlas-to-kiwi-checkpoint-proof) reproduces both stages from an independent Atlas copy. Partition with `remake_media_selection --copy-gameplay`, using the existing four-role delivery mapping and separate retained entry/opening/catalog roots. Its 168 gameplay members equal registered Kiwi byte for byte; 13 inherited entry members are excluded. |
| Kiwi → Voyage → Tactical Base | Run `uv run --locked python -m sf2tool.remake_voyage_content $kiwi $voyage` for the current ordered voyage and its corrected landing. Use the result in the [Map46 mount and bounded catalog commands](../application/tactical-base-design.md#private-preparation-and-verification), with the retained baseline catalog or an independently proven equivalent. The general catalog is an intermediate. Use the bounded catalog command to preserve existing rows and add only the base keys. |
| Tactical Base → Hassan → Fairy Woods | Run the [Hassan mount](../application/polca-optional-interactions.md#candidate-repair-and-reproduction). It expects the old callback frontier, recompiles that callback via the shared `OriginalPrograms` lowering and verifies the change. If a newly compiled upstream stage already emits the repaired form, compare its program and reachability with the accepted replacement and reconcile in the compiler/caller contract. Do not synthesize a frontier or reapply a scratch patch. Pass the resulting closed role and bounded base catalog to the [Battle44 scene, field-death, and trial mounts](../application/fairy-woods.md#prepare-a-private-candidate). The trial uses the registered ROM, product and graphics inputs and current Battle26 resource donor. Its fresh-directory evidence establishes the result from a closed Hassan base. |
| Fairy Woods → Post-voyage catalog | Feed the freshly mounted world and its `fairy-woods-zh-CN.json` into the [post-voyage derivation](../application/post-voyage-chinese-coverage.md#reproduce-and-verify). The resolver expects the final role member `world.zh-CN.json`. The trial's companion catalog contains the four authored rows and is an intermediate for the selected post-voyage role. The companion file in the gameplay directory is outside the Windows delivery closure. The 94 later additions yield 2,379 messages and 204 names and have their own tracked scope and direct reader evidence. |
| Independent opening and entry | For a lost output use the [HD opening command](hd-rollout.md#opening-terrain-and-palette-banks-2324) with the retained indexed opening, and the [Witch command](presentation-assets.md#witch-continue-entry-bank-2255) with Atlas's entry descriptor and registered localization inputs. The result of the indexed-opening producer has its own [recorded recipe](presentation-assets.md#four-scene-startup-package-2252). If an unchanged published role is used, record it as an explicit retained input. |

The later stages remain entry points for an authorized reconstruction. Load
`local/private-inputs.ps1` and use `uv sync --locked` from the owning checkout. For the source
boundary, substitute the registered pinned source and private ROM paths and a new absolute
`$mapImport` under checkout-local scratch:

```powershell
uv run --locked sf2 rom verify --rom-path $rom
uv run --locked sf2 h2 map-import --rom-path $rom --upstream-path $source --output-path $mapImport
```

For completed role candidates use a scratch copy of the four-role selection and a scratch
shared root containing the actual role-relative trees. Use the [private projection command
above](#tracked-metadata-and-private-records) with explicit `--selection`, `--shared-root` and
`--table`; `--write` targets the scratch table only. Resolve Debug via
`python -m sf2tool.remake_media_selection --selection $candidateSelection --shared-root $candidateRoot`
under locked `uv`. Use `remake_windows_package.inputs(**package_arguments(roles, root))` for
the Windows dependency check without an export. The trial and catalog owners describe admission
through `OpeningNewGameReader` and `DisplayCatalogReader.Read` using the actual paired candidate
files. Compare old and new relative dependency sets, unchanged files directly, and declared
intentional changes by world/scene/program/catalog semantics. Include ordinary entry and opening
payload admission if either role was rebuilt. Report the exact source and roles consumed and
exclude retired scratch and published gameplay/catalog successors from the inputs to every fresh
stage being claimed. Matching timestamps, JSON formatting and natural gameplay RNG are outside
this gate. Existing native observations carry only where the reconstructed inputs support them.

### Atlas to Kiwi checkpoint proof

**Confirmed.** The bounded reconstruction starts with registered `media/gameplay/atlas-v1`,
prepared `media/retail-preparation/v1/retail-v1`, and graphics revision
`172662709b31cb296b55f51894754ce810c30f6c`. ROM identity verification passed. The family mounts
check prepared effects identities and the prepared 104/CB WAV. Aqua uses Pillow 11.3.0;
Kiwi uses 13.0.0. A one-scene sample for each family reproduced the retained Original/HD
groups and the Aqua cue before complete generation. No new capture is involved.

| Fresh stage | Files / logical bytes | Observed generation time / process peak |
| --- | --- | --- |
| Independent closed Atlas seed | 180 / 379,964,163 | 1.63 s / 260 MiB |
| Aqua from that seed | 181 / 380,536,562 | 1.66 s / 371 MiB |
| Kiwi from fresh Aqua | 181 / 380,806,286 | 1.24 s / 261 MiB |
| Gameplay partition | 168 / 369,879,323 | 1.31 s / 260 MiB |

Every gameplay member matches registered `media/gameplay/kiwi-v1` directly, including its
relative name and bytes. That retained role is a comparison oracle, never a mount predecessor.
The semantic comparison across all 26 scene documents preserves every inherited value and adds
14 Aqua and six Kiwi resources to each Original/HD bank. The only world change is the prepared
104/CB binding; the only added dependency is its WAV. Partitioning removes the 13 inherited
entry files without rewriting gameplay files. It resolves actual dependencies rather than
maintaining a file allowlist, requires independent gameplay/other-role roots and a fresh output,
copies regular files, and checks the copied closure. A failed copy remains private scratch.

The four-role proof retains opening `media/opening/hd-v1` (13 files), entry
`media/entry/witch-v1` (14), and catalog `media/display-catalog/campaign-zh-cn-post-voyage-v1`
(one). These are explicit retained inputs, not newly produced roles. Independent copies plus
the new gameplay role resolve 12 Debug bindings and 196 Windows members / 408,295,748 bytes.
All 196 files match the corresponding retained-role closure and have independent file identities.
The role-relative projection has 2,836 data rows and equals the retained Kiwi projection. This
is the Kiwi checkpoint's closure, not the later selected gameplay role's delivery count.

The actual Content readers passed through the existing
`GalamShopContentTests.ActualOpeningPrstGrowthRetainsSarahLevelFourDetoxOne` and
`TowerFieldSearchTests.TowerExteriorSearchAtOrdinaryInputHandlesEmptyCellsAndTheSourcePickup`
private cases, one process at a time. The latter supplies the main scene to `OpeningNewGameReader`
as well as admitting all world encounter scenes. No new reader harness or engine assertion was
added. An attempted `RequiredPrivateDetoxUsesOrdinaryCastContentWithoutHealingFairyAndKeepsHealGuard`
case failed with `scene-ally-member`: its controlled Battle01 definition set is narrower than
this complete scene's members. Preserve that failed case; do not weaken the scene or the reader
to reuse it. The successful campaign reader's largest sampled process peak was 1,001 MiB.
No Godot, export, save or publication was performed.

#### Reproduce the checkpoint and partition

From the owning checkout, load private configuration and use a fresh absolute scratch path.
Copy Atlas first: family mounts can hard-link unchanged inputs, and all such links in this
proof must remain within disposable scratch. The copy and final partition use regular files.

```powershell
. ./local/private-inputs.ps1
uv sync --locked
$pilot = Join-Path $PWD 'local/rebuild-pilot'
$atlas = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media/gameplay/atlas-v1'
$library = Join-Path $env:SF2_SHARED_INPUT_ROOT 'media/retail-preparation/v1/retail-v1'
uv run --locked python -m sf2tool.remake_private_package `
  --world "$atlas/world.json" --scene "$atlas/main-scenes.json" `
  --entry "$atlas/entry/entry.json" --opening-inputs "$atlas/opening-inputs" `
  --destination "$pilot/atlas"
if ($LASTEXITCODE) { throw 'Atlas copy failed' }
uv run --locked --with pillow==11.3.0 python -m sf2tool.remake_retail_assets `
  --root $library --base "$pilot/atlas" --mount "$pilot/aqua" `
  --family aqua-family --gfx-root $env:SF2_GRAPHICS_ROOT
if ($LASTEXITCODE) { throw 'Aqua mount failed' }
uv run --locked --with pillow==13.0.0 python -m sf2tool.remake_retail_assets `
  --root $library --base "$pilot/aqua" --mount "$pilot/kiwi" `
  --family kiwi-family --gfx-root $env:SF2_GRAPHICS_ROOT
if ($LASTEXITCODE) { throw 'Kiwi mount failed' }
```

Select the three retained roles explicitly and copy only their real dependencies. This uses
fresh Kiwi for the delivery mapping; no downstream gameplay successor is needed. The separate
catalog remains a retained later catalog and is not evidence of early-catalog reconstruction.

```powershell
@'
import json, shutil, sys
from pathlib import Path
from sf2tool.remake_media_selection import package_arguments
from sf2tool.remake_windows_package import inputs
pilot, shared = map(Path, sys.argv[1:])
roles = {"gameplay": "media/gameplay/atlas-v1", "opening": "media/opening/hd-v1",
         "entry": "media/entry/witch-v1",
         "display-catalog": "media/display-catalog/campaign-zh-cn-post-voyage-v1"}
arguments = package_arguments(roles, shared)
arguments["campaign"] = pilot / "kiwi"
files = inputs(**arguments)
selection = {"gameplay": pilot.name + "/kiwi"}
for role in ("opening", "entry", "display-catalog"):
    source, target = shared / roles[role], pilot / ("retained-" + role)
    target.mkdir()
    for path in files.values():
        if path.is_relative_to(source):
            output = target / path.relative_to(source)
            output.parent.mkdir(parents=True, exist_ok=True)
            shutil.copyfile(path, output)
    selection[role] = pilot.name + "/" + target.name
(pilot / "selection-full.json").write_text(json.dumps(selection), encoding="utf-8")
selection["gameplay"] = pilot.name + "/gameplay"
(pilot / "selection.json").write_text(json.dumps(selection), encoding="utf-8")
'@ | uv run --locked python -X utf8 - $pilot $env:SF2_SHARED_INPUT_ROOT
if ($LASTEXITCODE) { throw 'Retained role assembly failed' }
uv run --locked python -m sf2tool.remake_media_selection `
  --selection "$pilot/selection-full.json" --shared-root "$PWD/local" `
  --copy-gameplay "$pilot/gameplay"
if ($LASTEXITCODE) { throw 'Gameplay partition failed' }
uv run --locked python -m sf2tool.remake_media_metadata `
  --selection "$pilot/selection.json" --shared-root "$PWD/local" `
  --table "$pilot/current-media.tsv" --write
if ($LASTEXITCODE) { throw 'Candidate projection failed' }
```

For consumer admission, resolve `debug_environment` from `selection.json` with `local/` as
the shared root and set its 12 values in the child process. Also set
`SF2_REQUIRE_PRIVATE_TESTS=1` and `SF2_PRIVATE_TOWER_SEARCH_WORLD` to that resolved world.
Use `shared_dotnet_environment` to keep NuGet/TEMP in this checkout and the configured CLI
home shared. From `remake/`, locked-restore and Debug-build the existing
`tests/Sf2.Remake.Engine.Tests/Sf2.Remake.Engine.Tests.csproj` only if its reader is unavailable
or stale, with `-m:1 -p:UseSharedCompilation=false -p:BuildInParallel=false -nodeReuse:false`.
Run `dotnet test <project> --no-build --no-restore --configuration Debug --filter
FullyQualifiedName~<one named case above>` separately for the two successful cases, using the
configured absolute `DOTNET_BIN`. Require zero skipped cases. Preserve failed attempts and
resource measurements. The existing narrow ROM verifier, family identity checks, byte/semantic
comparison and actual readers cover different boundaries; none replaces another.

### Budget and next implementation acceptance

The serial **Atlas → Aqua → Kiwi** pilot above closes this checkpoint edge and exercises scene,
prepared audio and entry partitioning. Its one-scene samples precede full generation. Allow
500 MiB per closed stage, 2 GiB total writable space for output, transient staging,
diagnostics and a failed copy, and 2 GiB peak working set. The pilot baseline gameplay role was
391,590,746 logical bytes, Atlas 379,964,163, and one retained retail baseline 284,132,227. The
Aqua owner measured a 1.52 s batch and a reader below 900 MB; reserve two minutes for an initial
generation or reader stage and measure this checkout. I/O is proportional to each copied role and
its rewritten banks, and memory includes one decoded world or scene bank per producer. Do not run
multiple full-world processes together. The completed proof, including the extra independent Atlas
copy, retained-role copies, samples, logs, Python/NuGet caches and build outputs, fits the 2 GiB
allowance: the conservative inventory was 1.81 GiB, including the entire pre-existing Python
environment/relevant builds and counting scratch hard links again. Generation and reader peaks
stayed below 2 GiB. This does not authorize the next batch.

The 3 GiB estimate covers the earlier Fairy Woods plan only. It assumes six roles near
375 MiB each, one staging or failed role and smaller catalog, scene and tool outputs.
Rebudget the larger ending roles before replay. Measure free space and actual allocation
at each stage and stop before crossing a bound. Reserve another 1 GiB for independent
staging and headroom before any separately approved publication. Retain prior roles and
prepared inputs. Raw-to-checkpoint recovery stays open until the joins or input custody are
verified. Publication and paired rollback continue to use the [incremental run](#incremental-run).

## Migration and acceptance

### 1. Run the incremental pilot

Run PowerShell in the owning Windows checkout. The registered graphics root selects the pinned code used
by the [HD entry producer](presentation-assets.md#switchable-entry-layers). The seed copy costs
about 390 MiB once per fresh trial and keeps all reader-relative paths. Allow 1 GiB free for the
pilot and a 2 GiB process working set. Count previous trials, interrupted candidates and tool caches
when budgeting another batch.

```powershell
. ./local/private-inputs.ps1
[void][IO.Directory]::CreateDirectory($env:TEMP)
$root = Join-Path $PWD 'local/media-pilot'
$pilot = @('run','--locked','--with','pillow==11.3.0','python','-B','-m',
           'sf2tool.remake_media_pilot','--root',$root)
& uv @pilot init
if ($LASTEXITCODE) { throw 'Seed selection failed' }
& uv @pilot publish --base base --revision v1 --gfx-root $env:SF2_GRAPHICS_ROOT
if ($LASTEXITCODE) { throw 'Initial pilot failed' }
& uv @pilot publish --base v1 --revision png9 --png-compression 9 --gfx-root $env:SF2_GRAPHICS_ROOT
if ($LASTEXITCODE) { throw 'Image pilot failed' }
& uv @pilot publish --base png9 --revision loop --png-compression 9 --loop-begin 279420 --gfx-root $env:SF2_GRAPHICS_ROOT
if ($LASTEXITCODE) { throw 'Audio pilot failed' }
```

The Original input is the 1,055-byte `numeral.png`. The HD producer uses its existing 4× filter.
The audio input is the 6,245,032-byte prepared Witch WAV, command 10 / timer C1. Its PCM must
match the admitted entry cue. The one-sample loop-point edit is an isolated invalidation witness.
The entry reader requires a loop; this trial keeps every PCM sample. No capture is needed.

The publisher holds one OS writer lock. Cache keys include each unit's reviewed source, actual
generator and helper revisions, relevant parameters and tools. The entry reader and Python version
are shared dependencies. Entry assembly has its own identity for the binding and serialization
code. A revision without this identity receives one assembly refresh. When the assembler changes,
replay both verified unit outputs against the original entry role and write an independent
descriptor. Unchanged units can be read directly from their checked caches.
The result lists the affected stages. The `generated` field identifies
work actually performed after checking completed units. A PNG-only change preserves the old
`entry.json` by file identity. An audio-binding or HD-bank membership change rewrites that document
once. The role carries immutable regular-file hard links only inside the trial. The prior selection
and table remain readable until one atomic replacement of `ACTIVE`.

Read `ACTIVE` once and use `versions/<name>/selection.json` with the sibling `current-media.tsv`.
A metadata-only revision can still select an older entry role. Retain that referenced role when
retiring a revision. Roll back both records with `activate --base <active> --revision <retained>`.
For a no-op, publish with the active base, the same parameters and a fresh proposed revision name.
It returns the same active name. Use `--omit-hd` to withdraw this layer and omit the switch to
restore it. Entry names are fixed by the production reader. A new arbitrary entry name requires
a consumer change.

**Confirmed.** The following measurements are for serial units on the pilot host. File allocation
was measured by NTFS file identity to count hard links once. Working set is the publisher process
peak; candidate disk is the change in allocated bytes for that operation.

| Operation | Time | Peak working set | Candidate disk change |
| --- | ---: | ---: | ---: |
| Copy and verify 196 inputs, then project the base | 2.28 s | 260 MiB | 409,229,664 B |
| Stop after the image unit | 0.34 s | 73 MiB | 8,848 B |
| Resume audio and stop before the selection switch | 1.11 s | 272 MiB | 15,156,672 B |
| Resume the completed pair, then separately repeat unchanged | 0.94 / 0.92 s | 272 MiB | 0 B |
| Change PNG compression only | 1.13 s | 273 MiB | 587,224 B |
| Change the loop point only, including the 10,734,157-byte entry document | 1.11 s | 272 MiB | 25,884,096 B |

Both requested interruptions returned failure with the prior selection intact. Repeating the same
base, revision and arguments with `--stop-after image` or `--stop-after assembly` removed resumes
the completed work. The generated image and audio agreed byte-for-byte with fresh targeted
derivation, including the complete cue binding. Switching Python 3.13 to 3.12 with the same
pinned Pillow invalidated both units. The production EntryPresentationReader admitted six tested
selections, including Original fallback after HD withdrawal and the restored HD binding. Rollback
and removing one disposable version preserved the prior descriptor, shared PNG and edited image.
A recipe-link change updated the public projection while generating zero media.

The resolver preserves logical source names beside each delivery key and checks containment
against the resolved owner directory. Seed initialization maps those logical names to checked
physical sources. **Confirmed.** Read-only resolution through a disposable shared junction
selected the same 196 files and 2,836 public rows as the direct roots, including the logical
`media/` prefix. A separate nested-world fixture copied 22 members through the link into
independent files with those same relative names. These checks exercised input resolution and
seeding. The runtime migration below covers full Windows export.

A disposable change to the assembler alone adjusted the Witch loop binding by one sample.
The production entry reader reported 279420, then 279421, then 279420 on restoration.
Both media keys stayed constant, all three assembly refreshes generated zero media, and the
restored descriptor matched the first byte for byte. Repeating the restored recipe was a no-op.

The peak observed checkout-local allocation including the retained preliminary run, interrupted
outputs, alternate-interpreter cache, clean comparison and assembly counterexample was
1,032,197,440 B. The regenerated
tracked lookup was about 0.55 MiB. The highest observed publisher working set across both trials
was 303,878,144 B. The first measurement wrapper used a truncated Windows process handle and
failed to report its peak after seeding. The corrected measurement is the fresh seed above.
Logical file sizes include repeated hard-linked names and can exceed physical allocation. Recheck
headroom before any additional trial. These observations cover the selected entry reader and
input closure. The runtime migration below covers the real shared junction.

### 2. Runtime migration and validation

The custodian copied only the delivery closure selected by the existing Windows input resolver.
Each file kept its source-relative name within its role. After comparing the staged files directly
with their predecessors, the custodian renamed each checked version into its immutable directory on
the same volume. The shared `media` junction points to the real canonical `private-media/`.
All four final role directories are real directories inside that target. The checkout selection
changed after the complete set was readable.

**Confirmed.** The old and relocated selections resolved the same 196 delivery keys and
408,278,969 bytes. Every pair compared equal. Of 2,836 projected rows, 2,821 changed only their
shared-relative selection and 15 remained identical. A second checkout reproduced the tracked
projection from outside Git with an explicit selection and table. The comparison and projection
took 1.82 seconds and peaked at 260 MiB in the Python process. Staging and final publication used
one payload copy. After Debug, the project volume showed roughly 0.53 GiB less free space than
before staging, including tool caches and run output. The exporter required 4,740,314,411 free bytes at preflight. After export and unpacking for
validation, the volume used about 2.73 GiB more than before staging, within the 3 GiB allowance.
The compiled Debug adapter ran on the second checkout with an isolated namespace.
[Ordinary opening, Witch and Continue](../evidence/opening-loop-acceptance.md#launch-and-checkpoints)
read the relocated inputs.

For the current selection check, load the checkout configuration and run
`uv run --locked python -m sf2tool.remake_media_metadata`. The 196-member comparison above
used both complete selections during migration. Several predecessor directories have since been
retired. For recovery use the registered installation or select a complete available version;
verify its private projection before switching a source launcher.

**Confirmed.** The first full junction-backed export attempt was refused before process creation.
With automatic approval enabled, the maintained exporter read all four roles through the real
junction. The unpacked Release used adjacent content and restored Map44 with an isolated slot
through ordinary Continue. The [Windows observation](../windows-local-candidate.md#build-and-run)
records the exit diagnostic. Retain any previous selections still used by an operator launcher.

**Production inputs.** Atlas, the indexed opening subtree and the selected retail preparation
families now live under the [versioned media roots](asset-inventory.md#pre-voyage-package-locations).
The independent source repositories moved on the same volume. Comparing Git roots, HEADs, refs,
working state and file identities before and after the move covered ignored masters as well as Git
objects. A subsequent product-repository commit updated four private manifest selections. The
previous commit remains reachable. Graphics and audio kept their original commits.

The copied preparation inputs total 4,501 files and 2,666,855,494 bytes. Initial Coverage found
music command 12 missing from the previous library. Its recorded candidate, WAV, driver boundaries
and source recording were recovered from the pinned product checkout. Coverage then reported
3,375 prepared, 32 present, 204 not applicable and zero missing. With reads of former producer
packages blocked in the Python producers, icon Prepare, Coverage and command-12 Mount succeeded.
The relocated graphics filter reproduced the entry numeral HD PNG. The prepared-audio recipe
reproduced the C4 WAV and binding. Both outputs matched the accepted bytes. The two units ran
serially in 0.83 seconds with 289 MiB peak working set. The four runtime selections stayed fixed.
[Production commands](presentation-assets.md#prepare-and-mount-retail-resources)

To reproduce a previous production result, select its retained stable inputs or restore the
matching private Git revision into an isolated checkout and run the existing strict preflight.
An old Git pin identifies the original bytes but does not restore a removed machine directory.

**3. Retire exact obsolete consumers and data.** Depends on accepted launch/build/producer checks
and a retained rollback. Main-gate reviews the selected script and directory list. Resolve active
callers, ownership, sole sources and pending work. Retire obsolete fixed-path scripts and historical
collection copies when supported production no longer needs them. Compare the size of any
remaining unique material with destination and rollback headroom before including it in a batch.
Review any remaining worktree with Git before retirement and preserve unique sources first.
Keep the canonical checkout and three to four reusable worktrees including the manual-play
maintenance checkout. Check recovered space and closure again. Hold the old root through the
agreed rollback window. After deletion, recovery uses the retained source/recipe or approved
backup for that item. Keep any unique item without such a recovery path out of the retirement set.
Perform any remaining project-volume migration in measured batches under the
[cutover owner](../../../docs/operations/local-private-inputs.md#cut-over-a-local-selection).
Player saves/backups, both designated video projects, independent history, unique inputs and the
previously excluded handoff stay protected.

The manual-play launcher now uses the canonical selection and ordinary slot Continue was
verified after its switch. The former Kiwi bank’s thirteen entry files match the retained Atlas
bank byte for byte. The independent Witch role supplies the runtime entry. Regenerating it
from Atlas and the relocated localization sources reproduced all fourteen selected files.
The indexed producer input already has identical copies of the historical opening’s second
scene and preparation record. The HD producer writes its own report with elapsed time and output
size. None of these extra files requires keeping a previous complete runtime package.

The retirement executor records exact paths, current readers, successors and exclusions in a
private operator batch. Apply it only after independent review and a fresh writer, link and
ownership check. Remove historical launchers with their old operands. Keep the current installation
and ZIP, private source repositories, explicit player profiles and backups, named fixtures,
designated video projects and the excluded video handoff. The [lantern study](hd-art-pilot.md#one-lantern-three-treatments)
and [localization authority](../application/localization-design.md#current-full-text-chinese-corpus)
have durable selections. The [open native-exit investigation](../verification/map3-commission-save.md)
owns its evidence independently of package retention.
