# Full message corpus layout review

## Scope and result

**Standard rigor:** this #1583 review checks every pinned English message and its accepted Chinese
counterpart, the separate name tables and entry aliases. Acceptance separates exact source/control
integrity, per-row semantic review, production parser/resolver compatibility, native font/layout and
actual consumer admission. It does not translate or mount new content, implement missing controls,
replay the campaign, or establish human reading approval. The
[display policy](../godot/presentation.md#source-line-reflow-1583) remains unchanged.

**Confirmed:** all 4,267 IDs 0–4266 were reviewed, not just the opening subset. Production parsing
supports 4,010 rows; 257 retain unsupported controls/operands. Native measurement of the supported
projections, plus separately identified literal/name glyph checks, found no missing glyph or
character-bounds overflow at the measured widths. This is not a claim that all game text has been
admitted, that every original line break is expendable, or that every caller/screen has been tested.

| Boundary | Denominator and result |
| --- | --- |
| Exact source and Chinese controls | 4,267 rows; 173,995 source / 87,515 target characters; zero mismatches |
| Source `{N}` | 2,742 rows / 3,616 occurrences; zero literal LF in either message corpus |
| Separate name tables | 337 entries: ally30, class32, item128, spell44, enemy103; source-expression checks pass |
| Production-compatible messages | 4,010: 3,426 without name/class operands, 584 with controlled bindings |
| Unsupported messages | 257 unique rows; literal glyph checks only, not successful message consumption |
| Existing Chinese world subset | 209 rows resolve as `zh-CN`, zero diagnostics/fallbacks in the isolated check |
| Entry aliases | IDs216–221; six aliases of existing message IDs, not six additional messages; zero fallback |
| Godot Label measurements | 40,676 records / 1,870 distinct characters; zero missing glyphs or bounds overflow |

The accepted implementation baseline is `0b6398dbedffc1ccdcfbc1eadffb3e9af9005148`.
Source identity is `ShiningForceCentral/SF2DISASM` at
`c834c652b6862bc5679fd7f69a38a7093206efc6`,
`disasm/data/scripting/text/gamescript.txt`, with USA ROM SHA-256
`9ADF662D09881F58EC37D174AB01E87A7FCFB24700B5F84B26C0CD4F351509E9`.
Source table keys are hexadecimal; message IDs below are decimal. The private full-text authority,
name namespaces and frozen runtime subsets remain owned by the
[localization agreement](../application/localization-design.md#current-full-text-chinese-corpus).
No private source/translated prose, assets or review transcripts accompany this report.

## Semantic line breaks

Every source/translation pair was read in two non-overlapping slices, IDs0–2133 and2134–4266;
the coordinator independently read all 107 preservation candidates and the three ambiguities.
Classification is **Inferred editorial interpretation**, not new evidence of original caller intent.
Source token locations and coverage are **Confirmed** by direct comparison. No global deletion of
`{N}` follows from this review.

| Classification | Rows |
| --- | ---: |
| No source line break | 1,525 |
| Ordinary prose layout | 2,564 |
| Existing explicit/control-adjacent boundary | 68 |
| Preserve a semantic line break | 107 |
| Ambiguous semantic line break | 3 |

The following compact index identifies the exact preservation candidates. `N1` means the first
`{N}` occurrence within that source row, not token index1. The private per-ID disposition additionally
records zero-based token indexes, unsupported/unbound operands and frozen Chinese admission status.

| Suggested breaks | Rows | IDs |
| --- | ---: | --- |
| N1 and N2 | 7 | 1350, 4043, 4047–4048, 4135, 4137, 4141 |
| N1 and N3 | 2 | 1709, 4134 |
| N1 | 98 | 1361, 3484–3487, 4035–4036, 4039–4042, 4044–4046, 4049–4053, 4055–4057, 4059, 4061–4063, 4065–4072, 4074–4075, 4079–4081, 4083–4089, 4091, 4093, 4097–4100, 4105–4111, 4114, 4117–4130, 4132–4133, 4136, 4138–4140, 4142–4145, 4152–4153, 4162–4163, 4165–4166, 4171–4176, 4184–4185 |

These include title/body, inscription/byline and verse boundaries. Mixed rows such as4041,4128,4134
and4138 also contain ordinary internal wrapping; admission should preserve the relevant
semantic breaks instead of applying a whole-row blacklist. At the review boundary Search retained
all source line breaks through the default whole-row resolver. The **21 historical209-subset**
preservation candidates are Search descriptions:
`4035–4036, 4039–4053, 4055–4057, 4059`. Those boundaries were already preserved;
they were not newly discovered reflow defects. The remaining86 candidates are outside the frozen
Chinese subset. That status does not establish absence of an English consumer or natural reach.

**Unknown:** row330 N1 may distinguish narration from a vocalization; rows3207 and3529 N1/N2 may
express chant or refrain cadence. All three are outside the frozen Chinese subset. Their original
intent, caller and timing remain unresolved; a blanket prose-folding pass is not semantic acceptance.
No story-ID blacklist or new rendering mechanism is introduced for these future admission questions.

### Current source consumers (#2496)

The reviewed table applies to the admitted English US world source and its accepted translations.
`SourceTextLayout` locates each marked occurrence in the canonical tokens. `DisplayCatalog`
uses the existing source-token map for translated rows. The three ambiguous rows, unknown source
identities and the four world additions at 60000–60003 keep explicit breaks. Literal paragraphs,
consecutive breaks and boundaries next to controls also keep their layout. Authored ordinary
dialogue retains its existing typed soft-wrap opt-in.

The [Nazca council and Prism handoff](nazca-dialogue-reflow.md) show this policy on
the native field label in English and Simplified Chinese, including a retained terminal break.

| Runtime path | Source of display text and layout |
| --- | --- |
| Direct field Search, including result and reward | `GameText.Search` resolves each source ID separately with reviewed breaks. The typed item, full, gold and unavailable messages retain their existing localized templates and operands. A complete-row separator stays between the sources and reward. Search programs use their existing dialogue and wait. |
| Typed `FieldTextWait`, ordinary `DialogueWait` and append | `DisplayCatalog` applies one policy within the current source span or row. Captured names, source indices, W1/W2, delays, CLEAR, continuation and reveal work stay with Application. The opening world uses this same projection for its 81 selected rows. |
| Legacy `W1TextWait` and open-window compatibility display | The English W1 span uses the same break metadata up to its existing end token. The raw compatibility body uses the same source policy and its existing name/control substitutions. An attached choice can retain the previous resolved question. |
| Choices and town services | Source dialogue around a choice or service shares the field cases above. Choice buttons, church, shop, Caravan/depot, result notices and menu labels use typed localization keys. Their intentional composition and native wrapping remain in place. |
| Witch / title entry | `EntryPresentationAssets` resolves the separate entry catalog. The admitted format-1 producer turns source `{N}` into LF and the existing entry projection reflows interior single LFs. All nine selected entry rows match their greeting or Continue producer, including the captured name in 226. Title and slot labels use typed keys. |
| Scripted battle dialogue | `BattleStoryView` displays the authored Jaro region program through `StoryDialoguePanel`. The two authored rows contain no source-width break. The selected private encounter reader supplies no battle-region dialogue program. Private before-battle and aftermath scripts use the field panel. |
| Battle action, reaction, reward and raw fallback | `BattleSceneView` keeps semantic message keys separate. Its raw English operands are substituted once, and known source text uses the same break decisions when it matches the admitted world row. A raw row without that matching source identity keeps explicit breaks. Healing's internal source text drives glyph work, while its displayed body, battle search, inventory and retreat use typed messages. |
| Source operations beyond the admitted caller | Unsupported operands/interpreter frontiers stay with their original owners. Static graph walks over map and setup alternatives establish references. They do not establish natural reach across every condition. |

**Confirmed** — The selected Fairy Woods world contains 4,271 rows including four authored rows.
The selected catalog has 2,379 rows and 204 names. All matched rows have the same ordered control
topology as their source. Across 55 maps, direct Search refers to 134 IDs, of which 104 contain
`{N}`. The old pre-voyage surface excluded 65 of these across 16 maps. Sixty of the 65 occur in the
semantic table. Current private Content admission changes the projected text of eight of the 65,
including 4113 and three rows with both retained and folded breaks. The 1,620 Chinese rows with
`{N}` describe the input corpus, independent of this change count.

The full review's 107 candidates match pinned source and accepted corpus order. Ninety-two are in
the selected Chinese catalog. For 4128 and 4138, N1 maps to canonical and selected token index 1.
For 4134, N1 and N3 map to indices 1 and 5. Those three selected projections keep one, two and one
hard breaks respectively. The monument row 4113 has no semantic break, while row 4114 keeps N1.
The 27 selected combat-scene descriptors supply 24 distinct IDs used by the raw message selector.
All match their world rows, including 15 with `{N}`. The selected Witch and opening catalogs pass
their existing admission and operand checks.

#### Native field and reading checks

Use the current four-role selection, an isolated Debug run and the normal campaign-field start.
For the Hassan witness supply Map9 (14,14), facing 1, speed 32 and text settings
`messageSpeed: 3`, `mouthControl: 0`, `viewSpeed: 0`. Join F0–F10, activate F32–F42 and
hold F64/F67/F68/F80, F501–F513, F516, F700–F703, F705–F722 and F799. The start uses
the ordinary initialized party. Set Chinese, instant text and regular text size. [Controlled field reproduction](../verification/debug-port.md#preparing-a-progression-start)

| Ordinary action at a live panel | Confirmed observation |
| --- | --- |
| Search the monument one cell Up | Both runs show `zh-CN`, IDs 423 and 4113, and a 1,392 px body at 30 px. The baseline shows three lines and a hard break after 的. The repaired panel shows two lines and one hard break between the two source messages. Confirm returns to the same field pose. |
| Search one cell Down from (17,20) | The three displayed lines keep the 425 / 4114 boundary and the reviewed heading break inside 4114. |
| Search the chest from (2,11) Left, Confirm and search again | The first panel separates source 403 from the typed reward. The party gains one item with F201. The next panel shows 403 and 408, and the item count is unchanged. |
| Talk from (12,19) Down | The normal field spans for 1365 and 1366 resolve in Chinese. The appended 1366 span retains the explicit break, and Confirm returns to player input. |

The native W1 witness uses the existing reflow probe with `SF2_READING_CASE=w1`,
`SF2_REFLOW_LOCALE=en` and `SF2_REFLOW_W1_RESIZE=1`, with adjustable English text at 120 cps
and Large text on. The same `W1TextWait` survives a 2560×1440 to 1600×900 resize.
Both sample the 1,392 px logical body, 36 px font and 31 shaped lines. Confirm pages to scroll
944 while preserving the wait token. The next span appends to the existing text, and the final
Confirm restores field input. The initial name resolves before the soft break is folded. [Probe launch](../verification/field-programs.md#source-line-reflow-observation)

#### Combat source projection and observation boundary

The selected Battle01 scene and world agree on IDs 284, 285, 287 and 288. The managed
projection binds name and damage once. It folds the interior width break in 284 and 285;
287 and 288 keep one break adjacent to D1. Under the existing controlled encounter bootstrap,
Battle01 admits ally-1 at (8,14) with enemy-0 at (8,13), with Attack enabled against enemy-0
after movement confirmation. [Controlled encounter input](../godot/battle-ui-composition.md)

**Confirmed.** The ordinary Debug host on Godot 4.7.2 .NET restored the controlled Battle01
save with the opening inactive, no Witch page, English instant text and battle animations On.
Movement Confirm, Attack and target Confirm reached the animated close-up. The mounted
physical damage body matched selected
scene/world row 284 after binding the target name and damage. Its 23 characters had zero hard
breaks and shaped into one line at 30 px. At 1,920×1,080 logical pixels, the panel was 1,440×280,
the reading area 1,392×181 and the shaped content 1,392×44. Scroll stayed at zero and
`moreBelow` was false, so the damage page needed zero ReadMore inputs.

The fresh Confirm advanced `ResultMessage` token 46 to `Reward` token 49. Enemy-0 had one HP
receipt, 5→1 for 4 damage, and kept 1 HP through the reward page. After its ordinary Confirm,
round 2 reached ally-2's `Movement` / `PlayerInput` and accepted System Menu. The host quit through
its ordinary confirmation and exited 0. The scene and audio reported no runtime errors. Godot
reported four leaked ObjectDB instances at exit. The identities and cause remain **Unknown**.

For the controlled preflight, use the selected four roles and the [Battle01 tower start](../verification/battle-save.md#method-and-reproduction)
at Map57 (8,14) facing 3 with the joined/active trio and F66/F80/F401/F451. Use
`OpeningNewGameReader` with the existing localization observer's seeds (305441741 and 305397760)
and the initialized party, gold 60 and Map3 egress. Deliver the ordinary entry and settle at
ally-1's first Movement. Bind the selected battlefield loop through `ObserveBattleMusic` for the
detached capture. Use `CaptureBattleSave`, set ally-1 and enemy-0's **saved current positions** to
(8,14) and (8,13), and write a disposable slot 1 with `OpeningSaveJson.WriteRecord`. The production
`OpeningRestoreReader` and `SaveRecordRestore` must restore those two cells and admit Attack
after Movement Confirm before the native launch.

Select format 1, English, instant text, regular text size, battle animations On and hit/coin
messages On. Load the checkout-local input configuration, then pass the disposable slot,
settings file and fresh external run directory to the normal Debug launcher.

```powershell
python remake/tools/debug_dev.py --port 42496 --run-dir $freshRun --save $slot `
  --settings $englishSettings --selection remake/docs/content/metadata/selection.json
```

Observe host, state and scene via the [semantic client](../verification/debug-port.md#wire-contract-version-2).
Send `battle confirm`, `battle attack`, and `battle confirm` from the adjacent Movement, then
Confirm the announcement and read the damage panel before acknowledging it. Page only when
`moreBelow` is true and require the same wait token and HP on any such page turn. Finish the
reward page, read the returned Movement and use System Menu → Quit. This native witness covers
284. Rows 285, 287 and 288 retain the managed source projection above.

Earlier native attempts reached a movement rejection or round four without a strike. An
adjacent-start attempt reached Movement under an overlapping opening and its replacement
confirmation and exited at the observer deadline. The timeout and ObjectDB warning remain
recorded for that attempt.

### Current Search consumer layout (#1608)

This section records the earlier pre-voyage acceptance. The runtime table above supersedes its
limited list of Search rows.

**Standard rigor:** a bounded display-only correction owns `GameText.Search`, the existing
`DisplayCatalog` projection and `SourceTextLayout` metadata. Preserve the reviewed semantic
boundaries, source/canonical work, result identities, row order, reward commits, reveal and
Confirm/ReadMore behavior. No Search admission/rules, translation, theme, save or input change is
included. Adapter compilation, affected existing localization assertions, direct real-consumer
observations and the committed verification plan are the acceptance boundary; no new engine rule
or verification-tool unit tests and no full campaign/corpus/native sweep are required.

**Confirmed modern-host reproduction:** real Map3 Search429+4041 at controlled position42,7,
facing1, produced five lines in both languages at the actual1392px body width. The source-width
break in429 split the investigation prefix, and4041 N2 split an unfinished clause. The corrected
consumer produces three lines, retains4041 N1 and the boundary between the two complete rows.
Real Map43 Search427+4065 similarly changes four lines to three while preserving4065 N1.
These are actual Search/Label projections, not hypothetical full-corpus layout results.

`SourceTextLayout.SearchBreaks` contains display metadata for the pinned US source identity and
the admitted pre-voyage Search rows: prefixes/results403–405,408–410,412,423,425–430 and
descriptions4035–4059,4065–4073. It preserves N1 for the29 semantic candidates in the current
806-row selection, plus N2 in4043/4047/4048. In these descriptions N1/N2 are canonical token
positions1/3; Content checks that each preserved position is a source Newline. The catalog's
already validated translation mapping carries those source positions into Chinese. All other
typed breaks in this finite selection use `SourceTextLayout.Break`; consecutive/control-adjacent
breaks and literal paragraphs keep that helper's existing explicit boundaries. Other source
identities and unreviewed Search rows retain whole-row preservation. This is source/display
metadata supported by the reviewed table above, not an Application story-ID exception or a
punctuation heuristic. The semantic interpretation remains **Inferred**.

`GameText.Search` still joins complete resolved rows and the typed item/gold/full result with one
LF. Reflow never concatenates a description into its reward or crosses a row's wait/CLEAR boundary.
Canonical tokens, whole-row fallback, captured/default/custom-name resolution, the Search wait
and reward submission are unchanged. The shared panel retains its existing wrapping and reading
behavior under the [presentation policy](../godot/presentation.md#source-line-reflow-1583).

Native observations use the existing `StartPreVoyageLocalizationObservation` bootstrap followed by
ordinary key events and `ReadObservationJson`, with no live snapshot setters. Controlled Map3
positions7,10 /42,7 /44,7 /56,7 face1 to exercise4037/4041/4043/4047; Map43 uses the existing
controlled Hawel start for4065 and11,4 for item receipt135. Initial placement does not establish
preceding natural reach. A tiny authored harbor-derived Search supplies the absent gold shape and
a36-line notice through the same consumer: ReadMore keeps the Search wait/reward until the final
fresh Confirm. These authored strings are not original-game evidence. English/Chinese observations
and repeated item/gold searches preserve reward/state/RNG boundaries. A separate tiny authored
start uses the actual name editor to enter `WWWWWWW`; both locales' Search retain that explicit
custom name instead of the translated default. Human typography approval,
all optional natural reach and the pre-existing ObjectDB shutdown warning remain **Unknown**.

The finite recipes/reports are retained under ignored `local/issue1608/` in the assigned checkout:
`run.ps1 -Run <fresh-name> -Start mixed|ordinary|semantic|double|hawel|item -Locale en|zh-CN`;
`-Authored authored-gold.json|authored-pages.json` selects the tiny controlled packages instead.
`-Authored authored-custom.json` also exercises the real name editor before Search.
The runner loads current local private selections, reuses owned imports/binaries, overrides saves
with its independent G-drive disposable root/namespace, and records native report plus process
exit/timeout/errors. No source/catalog/world mutation or large-world copy is involved. Paired
baseline/candidate4041 EN/ZH and4065 ZH checkpoints have identical canonical revision, wait,
Search result, party, gold, flags, seeds and simulation tick. The native records and scope checks
support this correction only; historical full-review and failed observation records stay intact.

## Unsupported and unbound context

These token groups overlap; their union is **257**, not the sum of the row counts. They remain
unsupported by the production exploration parser/resolver in this check. Glyph coverage of their
literal fragments does not validate delay semantics or item/spell/dictionary/number expansion.

| Token | Rows | IDs |
| --- | ---: | --- |
| `{D2}` | 83 | 238–239, 4186–4266 |
| `{D3}` | 34 | 2, 6–8, 12, 158, 177, 194, 306–309, 326–329, 348–360, 397, 421, 448, 463, 3338 |
| `{ITEM}` | 72 | 25–26, 29–30, 37, 40–42, 44–48, 50–51, 54–55, 62, 65–67, 69–74, 84, 87–88, 96, 143, 163, 207, 213–215, 257, 275, 316, 372–391, 394–396, 413, 415–416, 420–421, 2022, 3357, 3373, 3375 |
| `{SPELL}` | 14 | 107, 243, 271–272, 274, 283, 348–353, 370–371 |
| `{DICT}` | 4 | 98, 362, 471, 476 |
| `{#}` | 69 | 101, 123, 130, 150–155, 163, 178, 183, 187, 202, 237, 242–244, 263, 265–270, 272, 274, 284–285, 287–288, 298–300, 307, 311, 314, 317, 332–334, 341–345, 356–357, 360, 364–369, 371, 392–393, 398–402, 414, 463, 470–471, 475–476 |

Of the584 supported rows requiring name/class operands,484 identify fixed members; **100** contain
generic `{NAME}`/`{CLASS}` whose natural bindings are not established by this audit:
`17, 19, 21–22, 34, 39, 59, 64, 77, 80, 121–122, 126–127, 129, 131–133, 138–142, 145–146,
149, 156–157, 167–168, 175–176, 185, 208, 211–212, 241, 260–261, 273, 276–282, 286, 289–296,
301–305, 310, 313, 315, 318, 322–325, 330–331, 335–340, 346–347, 361, 403–405, 418–419,
423–433, 442, 445–446, 2874`.

The isolated resolver uses pinned default member names, a legal synthetic generic-name/class binding
and a seven-character wide Latin custom-name variant. These are controlled fixtures, not evidence
that every caller supplies those values or that every possible name/class expansion fits. In total264
corpus rows contain generic operands when unsupported item/spell/dictionary/number forms are included.

## Admission and typography limits

**Confirmed:** the historical209-row world overlay remains independently readable. Thirty-four of its
translations differ from the later accepted full corpus:
`447, 480, 483, 487, 491, 495, 497, 504, 520, 538, 544, 545, 551, 553, 560, 568, 569, 579,
590, 591, 2178, 2187, 2192–2193, 2197, 2203, 2206, 2211–2212, 2299, 2304, 4044, 4048, 4052`.
They are frozen historical admission evidence, not an alternate full-text authority. Both forms were
measured separately; this review does not overwrite them. Entry216–221 source and target mappings
match exactly after the existing entry-format control projection. Resolving the209 plus six aliases
offline does not replay all actual callers. Pre-voyage/full-game Chinese admission remains incomplete.

The native sweep uses the actual ordinary host's Theme, WordSmart Label settings and30px Noto Sans
CJK SC body font, with1392px no-portrait and1176px portrait body widths; entry uses592px. A measurement
Label grows to its shaped minimum height. It checks `font.has_char` and each nonempty character bound
against width/height with1px tolerance. The largest result is7 lines /326px. This is **not** proof of
whole-screen clipping, all page/input states, every name-widget width, physical raster appearance or
human readability. Existing finite reading/page observations retain those separate boundaries.

The40,676 layout records comprise37,972 corpus projections,1,504 historical-subset projections,
514 unsupported-row literal checks,674 standalone name checks and12 entry aliases. Name checks use
the body font only, not every actual name UI. The corpus reader batches128 rows beneath the unchanged
256-row/256KiB limits; no full-game overlay is mounted and no capacity change is implied.

## Reproduction and retained evidence

The one-off scripts and private reports remain under ignored `local/issue1583-full/` in the assigned
review checkout; they are not a new verification platform. Configure the current private inputs
through the [local input owner](../../../docs/operations/local-private-inputs.md). Inspect the retained
scripts' explicit selections before reuse in another checkout, keep canonical inputs read-only, and
choose fresh output names. Reuse the existing configured SDK, compiled Content/Application/Domain
and Godot imports; no production source changed in this review.

1. `static.py` compares every message with the pinned table, exact control order and per-control-segment
   parameter multisets; checks337 name source expressions and exact ID coverage. `semantic-a.json`
   and `semantic-b.json` retain the complete pairwise reviews; `disposition.json` is the merged per-ID
   index. `heuristic.json` has no visible placeholders, literal control codes or over-limit rows.
   Repeated-target candidate213/395/415 was read directly and denotes the same result, not template
   contamination. These heuristic checks supplement, rather than replace, semantic review.
2. `projection/Program.cs` uses actual `AuthoredScenarioPackageReader`, `ExplorationTextTokens`,
   `DisplayCatalogReader`, `DisplayCatalog` and `EntryPresentationReader`. It constructs an offline
   immutable text definition with the pinned strings/provenance and a tiny authored map skeleton.
   Reflection reaches internal constructors only; it never mutates a live session. It projects wait/
   append/CLEAR source-token ranges, separate default-preserving rows, historical overlays and aliases.
3. `run-layout.ps1` runs `layout.gd` on the ordinary authored host with the actual panel typography,
   isolated worktree-local writable paths, a90s deadline and no screenshot. The pilot's first32 shapes
   matched the following process frame. `layout-summary.py` checks every recorded bound/glyph result.
4. `admission01/admission.json` separately asserts `zh-CN`, zero fallback reasons and zero reader
   diagnostics for all209 historical world rows and six entry aliases. `entry-alias-check.json`
   records the exact alias transformation. Input size/mtime checks preserve the read-only boundary.

From the owning checkout, load its current ignored input configuration **in the same process**, set
absolute `DOTNET_BIN`/`DOTNET_CLI_HOME`, force `DOTNET_ADD_GLOBAL_TOOLS_TO_PATH=false`, and direct
TEMP/TMP to this worktree's ignored review directory. The retained runner has already been restored:

```powershell
python -X utf8 local/issue1583-full/static.py
$reviewRoot = (Get-Location).Path
Push-Location remake
& $env:DOTNET_BIN run --project ../local/issue1583-full/projection/Projection.csproj --no-restore -- $reviewRoot <fresh-projection>
& $env:DOTNET_BIN run --project ../local/issue1583-full/projection/Projection.csproj --no-restore -- $reviewRoot <fresh-admission> admission
Pop-Location
pwsh -NoProfile -File local/issue1583-full/run-layout.ps1 -Run <fresh-layout> -Projection <fresh-projection>
python -X utf8 local/issue1583-full/layout-summary.py
```

The summary helper selects the retained `layout-full01`; adjust that explicit report selection to
inspect a fresh run. Full production projection produced20,938 text records. Pilot layout:840 records,
1,227ms, peak185.4MiB. Full native layout:40,676 records,3,144ms, peak198.3MiB, exit0, stopped,
no timeout and empty stderr. Initial budgets were32MiB local outputs and512MiB native peak; measured
outputs are about26.3MiB including local compilation artifacts. Work is linear in corpus characters
times the finite projection/width variants; no world acquisition, network download or shared write is
needed. Replan before exceeding those bounds rather than deleting retained evidence.

Completed setup failures remain failures in the local handoff/logs: an inline inventory syntax error;
decimal parsing of hexadecimal source IDs; local runner constructor/namespace compilation errors;
the wrong accepted-result variant; and a fixture provenance repository spelling rejected by the
actual catalog reader. Their narrow corrections changed the observer/fixture, not production
validation. Earlier #1583 long-observation failures and ObjectDB warning Unknown remain with their
existing owner; this successful separate process does not erase them. Final documentation uses direct
scope/link/private-boundary checks and the committed dependency plan; no aggregate suite is rerun.
