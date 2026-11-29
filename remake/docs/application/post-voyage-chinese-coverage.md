# Post-voyage Chinese field coverage

**Standard rigor.** [Issue #2407](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2407)
extends the existing field display catalog through Battle26, first Pacalon and the Map71 departure
boundary. It includes shipboard chatter and the accepted Map46 tactical base. Source control flow,
party membership, inventory, gold, flags and canonical English stay with their existing owners.
The [campaign agreement](remaining-campaign-risk-baseline.md) owns later-stage admission.

## Selected inputs and accepted delta

The audit predecessor uses the four roles in [selection.json](../content/metadata/selection.json) at
`444585c379aacdfe8c939669d2f3027cd5219c9e`. It pairs gameplay `fairy-woods-v1` with display
catalog `campaign-zh-cn-fairy-v1`, opening `hd-v1` and entry `witch-v1`. That predecessor has
2,285 world messages and 204 display names, including authored IDs 60000–60003. The independent
accepted catalog `campaign-zh-cn-post-voyage-v1` has **2,379 world messages and 204 names**.
Only the display-catalog role changes. It appends 94 accepted full-corpus
translations and preserves every prior text and name entry in order. Each added ID matches the
exact world text, the registered USA provenance, and
the pinned SF2DISASM message occurrence at `c834c652b6862bc5679fd7f69a38a7093206efc6`.
The six Witch entry aliases belong to the separate entry role.

## Field reference audit

**Confirmed, static.** The selected world contains 55 maps, 43 setup alternatives and 1,392
programs. The interval in scope includes 35 map roots and 869 program-root occurrences.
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

- **Confirmed, unimplemented.** The Map71-to-Map74 continuation, the Map50-to-Map63 tunnel and the
  F530 replacements to Map78 from Maps 2, 70 and 72 end at five installed unsupported warp
  instructions. Map2's Battle31 route is marked unavailable. The accepted Map24/Battle44 trial
  and its four authored rows have their own scope. [Fairy Woods](fairy-woods.md)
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
$baseCatalog = Join-Path $shared 'media/display-catalog/campaign-zh-cn-fairy-v1/world.zh-CN.json'
$corpus = Join-Path $shared 'sources/localization/v1/full-text/source.jsonl'
uv run --locked python -m sf2tool.remake_localization --scope post-voyage `
  --world $world --base-catalog $baseCatalog --corpus $corpus --upstream $pinnedSource `
  --output local/issue2407/review-catalog
```

This recipe reproduces the 94-row delta from the retained predecessor with gameplay
`fairy-woods-v1`; do not substitute a later gameplay version without reviewing its closure.
Using the current selected catalog as the base instead produces no added rows and the same
catalog bytes. Compare the report's ID set and per-map counts with the matrix. Check that the candidate's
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
The two independently produced candidate files were byte-identical. The initial Windows resolver
comparison changed only the catalog binding among its 196 inputs. The accepted Fairy Woods pair
has 200 inputs; its comparison likewise changes only the catalog, while Debug bindings retain
the selected world, opening and entry. These are offline observations.

The candidate is 237,662 bytes, an increase of 9,451 bytes with 24,482 bytes of reader headroom.
Derivation reads the world once. It is linear in input JSON size plus visited instruction,
call-stack and cursor states, with one decoded world in memory. A measured derivation against
the preceding package took under one second and peaked at about 360 MiB working set.

### Native acceptance

**Confirmed, remake.** Three ordinary Debug Godot runs used the unshown desktop, Dummy audio,
disposable preferences and semantic field, story and menu inputs. All sampled Chinese readings
returned zh-CN with zero fallback. These are controlled starts with ordinary progression within
each sample. [Controlled-start and observation route](../verification/debug-port.md#preparing-a-progression-start)

| Start and ordinary input | Observed result |
| --- | --- |
| Map44 F507 dock at (11,14) Left, captain 138 | The localized choice on 1009 took No to 1010 and returned to Map44 with F700 clear. A fresh Talk and Yes reached stable Map14 (40,8) with F700 set and F458 clear. [Dock and arrival route](continuous-voyage-design.md) |
| Ship after ordinary arrival, Talk to actors 2, 5, 6, 128, 129 and 130 | Confirmed all six readings 2255–2260 and return to field input. Each Talk preserved party, item custody, gold and flags. Ordinary Settings Apply switched to en while preserving those values, position and facing. Repeating actor 130's Talk read English 2260 with zero fallback. |
| Map8 at (16,17) Up, F708 and F709 set | Walk through the ordinary shop door to actor 135 at (7,11), then Talk from (7,12). Confirm advances 1332–1336, including both continued readings 1333 and 1335. Talk to resident 132 gives 1327–1329, with the captured member 11 operand rendered as its selected Chinese name on 1327. |
| Map62 at (7,6) Up, F77 and F729 set, F258 and F732 clear | Talk to actor 128 yields 3624–3626 and sets F258. A fresh Talk from the same tile yields 3639–3640. Party, gold and item custody match before and after. [Shrine progression](east-shrine-panel.md) |

The dock and ship used the preceding accepted `hassan-talk-v1` pair. Direct comparison found the
same sampled map, program, text and presentation rows in the accepted Fairy Woods pair, and the
same 94 candidate translations. Ribble and the shrine used the Fairy Woods pair with the new
catalog. All three acceptance processes exited through ordinary Quit with code 0. Their logs retain
the two-instance ObjectDB shutdown warning. Continued source page advancement was observed. Human
reading quality and viewport overflow behavior for other rows remain **Unknown**.

### Publication and recovery

Main-gate owns the paired publication and tracked role selection. The candidate derives from
the accepted Fairy Woods pair and retains authored IDs 60000–60003 alongside this slice's
94 IDs. Derivation checks the accepted base rows against their canonical world IDs and
control topology. A missing non-ROM row required by the closure fails derivation. Additions
come from the approved ROM corpus. For any later published gameplay or catalog revision, pair
the latest accepted roles, compare both predecessor deltas, and rerun the paired readers.
Recovery selects the preceding immutable pair and its metadata through the existing workflow.
[Four-role publication and rollback](../content/asset-pipeline-workflow.md)

The published catalog is one independent regular file, byte-identical to the accepted candidate;
with the task scratch temporarily unavailable, the accepted Debug Content reader admitted all 27 encounters and the catalog (2,379 messages, 204 names, zero diagnostics). The initial isolation check used an obsolete Release reader and rejected the encounter count; it was not a catalog failure. The gameplay, opening and entry roles stay unchanged.
The public media projection also stays byte-identical: this table inventories media bindings,
not individual translated text rows. The old catalog remains available. Rollback selects
`campaign-zh-cn-fairy-v1` with the same three other roles and verifies the metadata projection;
it restores the previous coverage, including authored 60000–60003, but loses these 94 additions.
Publication does not upgrade a running or explicitly pinned manual-play installation.
