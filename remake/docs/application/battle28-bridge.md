# Battle28 bridge transition audit

This is the engine-side portion of the [#2532](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/2532)
preflight under [#1818](https://github.com/FrankHZ/md-sf2-reverse-engineering/issues/1818).
The full preflight remains open. The transition crosses encounter admission, scripted field state,
outcome delivery and persistence. Each boundary needs its own evidence before the route can be
accepted. The [original-game research owner](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md)
holds the static source observations. The [Battle27 owner](battle27-tristan-approach.md) holds the
accepted predecessor and its runtime evidence.

## Predecessor and route evidence

**Confirmed** at accepted commit `b2fb218a532ca3dff6d34d6ff615de9901a35d46`. The
[selection](../content/metadata/selection.json) names gameplay `field-search-v1`, opening `hd-v1`,
entry `witch-v1` and display catalog `campaign-zh-cn-item-purpose-v1`. All twelve entry files
returned by `debug_environment` in the [role resolver](../../../src/sf2tool/remake_media_selection.py)
exist under the configured shared root. Battle27 code and the verified successor candidate are
accepted. The candidate's world, encounter scene and paired catalog are available for review.
Formal selection of the pair was pending at this commit. The
[registered ROM verifier](../../../docs/operations/local-private-inputs.md) passed at 2,097,152
bytes with header and computed checksums both `8921`.

**Confirmed** within the accepted layout model. The ordinary walking route from the Battle27
return area to the Tristan approach crosses the bridge transfer markers. A west-side approach
already has an accepted candidate witness. The research owner records two entrance requests and
an unlock-dependent encounter scan. These facts leave an independent bypass **Unknown**. Source
exit rows establish possible destinations. A post-outcome walk reaching and consuming the far
exit is still **Unknown**. [Walking topology](battle27-tristan-approach.md#walking-topology-and-the-bridge-seam) ·
[Return and exits](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#actual-return-consumption-and-the-two-exits)

## Engine and save boundaries

| Boundary | Confirmed consumer behavior and its consequence |
| --- | --- |
| Admission | `MapTransfer.Apply` scans eligible routes against the destination setup before it rebuilds the field. The before program therefore owns any map and population changes before `BattleEntry` captures the field binding. The existing encounter producer excludes 28 from `SUPPORTED_ENCOUNTERS`. The code path establishes where selection happens and where static admission stops. [Transfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) · [Entry](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleEntry.cs) · [Producer](../../../src/sf2tool/remake_exploration_battles.py) |
| Start program | `BattleEntryProgram` stages a view of the initialized battle for text, camera, flags and finite control flow. On completion the stored combat state resumes with text RNG carried back. Movement and actor, resource or lifecycle mutations are outside its instruction allowlist. Program effects need to be evaluated at their actual hook, since a typed field operation can still fail here. [Entry projection](../../src/Sf2.Remake.Application/Runtime/Battles/BattleEntryProgram.cs) |
| Actor follow guard | The research owner's consumer snapshot predates the current source-scoped reader. The producer still supplies actor operands and offsets. The reader derives the optional HP guard from the source operand, and `ProgramRunner` checks the live party actor before resolving scene aliases. HP zero skips the instruction. A missing guard actor faults. A valid guard binding and correct live population remain separate questions from whether the instruction type exists. [Reader](../../src/Sf2.Remake.Content/Scenarios/ExplorationContentReader.cs) · [Execution](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs) |
| Outcome return | `ReturnBattleMap` consumes a pending script destination once and disables a second battle scan. It always passes `MapLoadMode.Rebuild`. The existing `Preserve` branch of `MapTransfer.Apply` instead keeps the current layout and population and validates the new position. The accepted source record distinguishes a first victory retaining scene aliases and working layout from a completed victory rebuilding the visit. An explicit return to the same map via the current outcome caller would discard the retained visit. [Return instruction](../../src/Sf2.Remake.Application/Runtime/Exploration/ProgramRunner.cs) · [Transfer](../../src/Sf2.Remake.Application/Runtime/Exploration/MapTransfer.cs) · [Source outcomes](../../../docs/research/chapters/northern-travel-mitula/battle28-bridge-and-outcomes.md#actual-return-consumption-and-the-two-exits) |
| Repeat, loss and retreat | The default source outcome policy suppresses the after program on completed victory. Loss and paid retreat resolve a live egress destination through the current church anchor and route policy. Distinct incomplete and completed flags stay material to both admission and outcome. Separate observations are required for first and repeat return and for a legal loss or retreat anchor. [Outcome policy](../../src/Sf2.Remake.Application/Gameplay/Sf2/Sf2OutcomeReturnPolicy.cs) · [Outcome caller](../../src/Sf2.Remake.Application/Runtime/Exploration/BattleOutcome.cs) |
| Save and Continue | The battle save requires settled player selection with no pending story or scene work. The settled field snapshot captures layout changes, entity origins, aliases and action bindings, and verifies reconstruction before issuing a save. Stable control by itself cannot prove a retained visit is saveable. A Continue observation must check preserved visit state and a subsequent ordinary action. [Battle save](../../src/Sf2.Remake.Application/Runtime/Persistence/BattleSave.cs) · [Settled field save](../../src/Sf2.Remake.Application/Runtime/Persistence/SettledFieldSnapshot.cs) · [Visit bindings](../../src/Sf2.Remake.Application/Runtime/Persistence/FieldVisitSnapshot.cs) |

## Evidence still needed

- Resolve the return contract before relying on a content binding. A minimal authored case can
  distinguish a same-map retained return from a rebuild using a changed layout cell and a scene
  alias. It can also observe whether the return consumes its destination once and leaves ordinary
  field input available. The repeat case should prove the expected fresh population separately.
- A settled combat save and a settled field save exercise different readers. Verify each from a
  lawful predecessor. For the field case, exercise whichever entity, alias and layout state is
  required after Continue, then walk through a normal exit. A debug landing beyond the bridge
  cannot establish traversal.
- **Unknown** for full encounter admission, reached enemy and resource coverage, bilingual scene
  delivery, native control and the complete route. The current evidence does not authorize Phase B
  or establish an exact level implementation budget.

## Reproduction boundary

From the assigned checkout, load the ignored config and verify the registered ROM. Use
`git show HEAD:remake/docs/content/metadata/selection.json` for the tracked snapshot. Resolve it
with `read_selection`, `shared_root` and `debug_environment` in the existing resolver and check
only file presence when recording the selected inputs. Keep resolved absolute paths local.

```powershell
. ./local/private-inputs.ps1
uv run --locked sf2 rom verify
uv run --locked sf2 verify plan --base origin/main --head HEAD
git diff --check origin/main..HEAD
```

This audit used static source and code inspection, file metadata and the narrow ROM verifier.
Input size was about 126 MB for the selected entry files, with file metadata inspected instead of
loading or duplicating world assets. It used the assigned checkout and created no external run.
