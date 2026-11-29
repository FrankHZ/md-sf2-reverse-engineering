# Post-voyage Chinese field coverage

**Standard rigor.** [Issue #2407](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2407)
extends the existing field display catalog through Battle26, first Pacalon and the Map71 departure
boundary. It includes shipboard chatter and the accepted Map46 tactical base. Source control flow,
party membership, inventory, gold, flags and canonical English stay with their existing owners.
The [campaign agreement](remaining-campaign-risk-baseline.md) owns later-stage admission.

## Selected inputs and candidate

The audit uses the four roles in [selection.json](../content/metadata/selection.json) at
`a088c215cebd5874292335fbf2f8b52a2cde346f`: gameplay `hassan-talk-v1`, opening `hd-v1`, entry
`witch-v1` and display catalog `campaign-zh-cn-base-v1`. The selected catalog has 2,281 world
messages and 204 display names. The independent candidate has **2,375 world messages and 204
names**. It appends 94 accepted full-corpus translations and preserves every prior text and name
entry in order. Each added ID matches the exact world text, the registered USA provenance, and
the pinned SF2DISASM message occurrence at `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The six Witch entry aliases belong to the separate entry role.

## Field reference audit

**Confirmed, static.** The selected world contains 54 maps, 43 setup alternatives and 1,387
programs. The interval in scope includes 35 map roots and 870 program-root occurrences.
The [producer](../../../src/sf2tool/remake_localization.py) reports unique text IDs per map
after following the actual instruction locations from the installed default and alternate setup
tables. Roots include Talk and default events, item-use and zone events, load and input
programs, Search programs and direct Search rows, and Battle08–26 route start and outcome
programs. Unavailable routes contribute no programs.

The walk keeps both arms of conditional jumps and `prompt-yes-no`. The `yes-no` instruction
writes a result flag for the subsequent conditional instruction. The walk also accounts for the
item-full edge and random encounter request edge. Calls push a return address and share the
current text cursor. An implicit `show-text` consumes and increments this cursor, while an
explicit ID leaves it in place. Setting a cursor alone contributes no row. Return, unconditional
jump and unsupported native instructions end local fallthrough. The bounded audit found 19
distinct choice instructions and zero unresolved cursor reads in this scope.
[Program runner](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs)
· [Choice runner](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationChoiceRunner.cs)

Setup flags choose the last matching table. Talk considers current flags, the first eligible
event row, actor presence and facing. The reference walk retains both sides of predicates and
reports the installed tables even where a particular cast state or tile needs native
confirmation. See the [live setup rules](live-map-event-selection.md) for current-visit
selection and missing alternates.

| Map or route | IDs in selected catalog | Added candidate IDs | Caller and stage |
| --- | ---: | --- | --- |
| Map14 | 32 | 2255–2260 | Default Talk, before F458. Event1 and events3–7 on actors 2, 5, 6, 128, 129, 130. Events0 and2 already read 2253 and 2254. |
| Map7 | 116 | 1156–1197 | Base, F701 and F805. F702 selects the default table. F701-specific actors use 1186–1187. F805 removes the resident 139 callback. |
| Map8 | 50 | 1321–1346, 1349 | Default and F708-set Ribble. Event7 calls `cs-56172`. Event5 reads 1330–1331 or takes the F731 branch through `byte-560dc` to 1349. |
| Map62 | 24 | 3624–3626, 3639–3641 | Actor 128 in base and F77 setups. F732 has priority and selects 3641. Otherwise F258 selects the repeat pair. The first branch sets F258 when F729 is set. |
| Map10 | 132 | 1590–1591 | Actor 146, ordinary `map10-entityevent18` in base and F722 setups. |
| Map23 | 4 | 1690–1700 | Default village. Actor 132 branches on F13 between 1697–1698 and 1699–1700. F762 alternate is absent. |
| Map46 | 60 | None | Accepted base, force residents and Search. All current references have bindings. |
| Map71 | 0 | None | Departure frontier at row2, Y0. No dialogue beyond that frontier enters this candidate. |
| Map2, 6, 9, 11, 12, 13 | 22 / 134 / 50 / 53 / 31 / 152 | None | Town, Haj and Hassan populations, Bedoe, Taros and Polca. |
| Map22, 25, 26, 27, 30, 32, 33, 34, 36 | 54 / 35 / 9 / 7 / 28 / 0 / 167 / 73 / 39 | None | Desktop, Pacalon, Floor World, Willard, cave, pond and Creed-area paths. |
| Map48, 49, 50, 51, 52, 61 | 8 / 8 / 11 / 28 / 19 / 7 | None | Battle, shrine and local routes. |
| Map67, 68, 69, 70, 72, voyage-sea | 30 / 1 / 1 / 1 / 110 / 0 | None | Overworld and sea transition. |

Across the matrix, **1,546 unique world IDs** are referenced, of which 1,452 are already bound.
Shared text IDs can occur on multiple maps. All 30 ally IDs used by caller name fields or
explicit name parameters have selected name rows. The additions use 19 name operands across
`{LEADER}` and numbered `{NAME;…}`, with zero unsupported controls or parameter mismatches.
Both continued readings and single-message reads use the existing field window consumer.
Previously bound bare operands retain their contexts: Search supplies the implicit member, join
446 supplies its member and class, 213 uses the actual item receipt, and both Map72 callers of
3357 supply item 116 before invoking `cs-5023e`. The resolver maps translated text to canonical
source-token segments and keeps custom player names. Its missing-row and missing-name diagnostics
remain active.
[Field name capture](../../src/Sf2.Remake.Application/Runtime/Exploration/ExplorationTextRunner.cs)
· [Catalog reader](../../src/Sf2.Remake.Content/Localization/DisplayCatalogReader.cs)

## Remaining boundaries

- **Confirmed, unimplemented.** Map23's Map24/Battle44 trial, the Map71-to-Map74 continuation,
  the Map50-to-Map63 tunnel and the F530 replacements to Map78 from Maps 2, 70 and 72 end at the
  six installed unsupported warp instructions. Map2's Battle31 route is marked unavailable.
  [Optional-area coverage](campaign-optional-area-coverage.md#transition-inventory)
- **Unknown, natural reach.** An installed event and a validated translation establish a binding.
  Cast presence, facing, inventory, setup-flag order, source-zone activation and timing still
  determine whether a particular branch can be exercised in ordinary play. In particular,
  F762 and F530 selectors have no admitted alternate table at the named seams. The installed
  live Talk lookup retains the visit table when the alternate is absent.
  [Live selection audit](live-map-event-selection.md#cross-map-audit-of-the-selected-package)
- **Separate consumers.** Shop, Church, Caravan and choice controls have their existing UI
  and feedback bindings. The Battle08–26 battle-scene assets share 25 legacy combat message keys.
  Semantic battle messages use the existing localized templates. Where a legacy combat message
  reaches the raw text path, `BattleSceneView` reports `unmigrated-consumer`. A field catalog
  addition cannot repair that path.
  [Battle scene consumer](../../game/src/Battles/BattleSceneView.cs)
- **Outside this interval.** The same static scan identified pre-voyage Map5 IDs 790–809 and the
  late shrine Map41/42 references 3511 and 3334. They stay outside this delta. The precedent
  `current` derivation's narrow Map23/46 Talk and Search collection alone does not reproduce
  this audit. [Optional-area callback boundaries](campaign-optional-area-coverage.md#callback-and-interaction-follow-up)

## Reproduce and verify

Load the [ignored private input configuration](../../../docs/operations/local-private-inputs.md)
in the launching process. Set `$pinnedSource` to the registered read-only checkout of the commit
above and choose a fresh ignored output under this worktree's `local/`.

```powershell
. ./local/private-inputs.ps1
$selection = Get-Content -Raw remake/docs/content/metadata/selection.json | ConvertFrom-Json -AsHashtable
$shared = $env:SF2_SHARED_INPUT_ROOT
$world = Join-Path $shared "$($selection.gameplay)/world.json"
$baseCatalog = Join-Path $shared "$($selection['display-catalog'])/world.zh-CN.json"
$corpus = Join-Path $shared 'sources/localization/v1/full-text/source.jsonl'
uv run --locked python -m sf2tool.remake_localization --scope post-voyage `
  --world $world --base-catalog $baseCatalog --corpus $corpus --upstream $pinnedSource `
  --output local/issue2407/candidate
```

Compare the report's ID set and per-map counts with the matrix. Check that the candidate's
`texts` prefix and entire `names` array equal the base and that both key sets are unique.
The producer checks source/control identity and the 256 KiB reader limit. With selected world
and opening encounter inputs, use `OpeningNewGameReader` and `DisplayCatalogReader.Read` on the
base and candidate. Compare diagnostics and resolve the added IDs and their wait-token ranges
using the existing `DisplayCatalog`. The [Windows resolver](../../../src/sf2tool/remake_windows_package.py)
and [Debug binding resolver](../../../src/sf2tool/remake_media_selection.py) take the original
four roles with an explicit candidate catalog override. A proposed gameplay override must
independently identify the paired accepted world. Keep opening and entry bound to their selected
roles. These checks can read the published gameplay directly.

**Confirmed, direct consumer.** The actual Content reader admitted both catalogs with zero reader
diagnostics. All 94 candidate rows and 188 source-token spans resolved in zh-CN without fallback.
The 19 name operands resolved, and 18 rows accepted a supplied custom name. The base gave
`missing-translation` for each of the 94 full-row reads and returned canonical English.
The two independently produced candidate files were byte-identical. The Windows resolver
changed only the catalog binding among its 196 inputs, and the Debug binding resolve kept the
selected world, opening and entry. These are offline observations.

The candidate is 237,311 bytes, an increase of 9,451 bytes with 24,833 bytes of reader headroom.
Derivation reads the 113,531,846-byte world once. It is linear in input JSON size plus visited
instruction, call-stack and cursor states, with one decoded world in memory. A measured
derivation took under one second and peaked at about 360 MiB working set.

### Native acceptance

Pending serial Godot handoff. Use an ordinary Talk action at the stable, pre-F458 Map14 start
for each of the six ship rows. Use the nearest legal controlled predecessor for a multi-row
continuation or callee with a name operand, a setup-switched Talk and a repeat or party-flag
branch. Exercise an already bound Yes/No branch and the English switch in the same consumer
path. Read the actual delivery, page advancement, choice results, locale diagnostics and
settled state. Compare the canonical English and relevant state, including roster, gold and
flags, across the locale change. Keep native receipts compact and local.
[Controlled-start and observation route](../verification/debug-port.md#preparing-a-progression-start)

### Publication and recovery

Main-gate owns the paired publication and tracked role selection. If the trial catalog lands
first, run the producer on the latest accepted gameplay and catalog together. It preserves
preexisting authored rows only when the selected world contains their canonical IDs and the
base row matches the world control topology. It fails on a missing non-ROM row required by
this closure and derives additions solely from the accepted ROM corpus. Confirm the four trial
authored rows 60000–60003 and this slice's 94 IDs in the integrated catalog, compare both
predecessor deltas and rerun the actual paired readers. If this slice lands first, the trial
publisher uses this accepted catalog as its base. Recovery selects the preceding immutable
pair and its metadata through the existing workflow.
[Four-role publication and rollback](../content/asset-pipeline-workflow.md)
