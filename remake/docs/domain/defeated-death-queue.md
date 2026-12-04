# Removing a pending field death

**Confirmed:** In pinned SF2DISASM `c834c652`, `edcs_battle43` runs `reviveAlly 128`
and ends. `csc21_reviveAlly` removes the matching combatant from the killed list.
The leader wrapper then appends living enemies and `ProcessKilledCombatants` handles
the resulting list. Action damage, EXP, gold and drops precede this field cleanup.
[Original death hook and terminal priority](../../../docs/research/chapters/final-confrontations-ending/battle43-outcomes-and-ending-admission.md#death-hook-leader-sweep-and-terminal-priority)

**Confirmed:** The compiler lowers the decimal enemy-slot operand (128–159) to
`remove-pending-death`. During a defeated program, the interpreter resolves
`sourceSlot` through the encounter's declared enemy slots and removes that actor
from the suspended action batch. The actor keeps its current HP, resources and
battle position. Physical field slots and their aliases belong to the staged
scene. Removing a bound actor already absent from the batch leaves the batch intact.
An unbound slot or a call from the after-program stops at that instruction and
preserves the preceding script effects.
[Interpreter](../../src/Sf2.Remake.Application/Runtime/Battles/BattleDefeatedProgram.cs) ·
[Refusal cases](../../tests/Sf2.Remake.Engine.Tests/DefeatedContextTests.cs)

On return from the hook, the leader sweep appends living enemies once in source-slot
order. Held completion or an empty route without a staged hook goes directly to that
sweep. The retained first-ally context owns enemy kill credit at field exit. A removed
zero-HP actor receives neither field spin nor kill credit and remains ineligible for
turns. The after-program can address its staged entity and explicitly hide it.
If the batch and sweep are empty, the session proceeds directly to outcome selection.
[Death batch](../../src/Sf2.Remake.Domain/Battles/Rules/BattleDeathBatch.cs) ·
[Action publication](../../src/Sf2.Remake.Application/Runtime/Battles/BattleActionCommitter.cs)

In the authored drop encounter a normal lethal attack pays 11 gold, grants EXP and
delivers the root item once. The hook keeps dead slot 128 on the field. Living slot 129
then receives the sole field death and kill credit. With completion held, both receive
field death. With a scene-return position table, the same attack can leave only 128
queued, remove it and enter the after-program at its restored position. The independent
`DebugWinBattle` case passes positioned enemies through the same removal instruction,
unplaces the remaining enemies and keeps both RNG streams and rewards intact.
The after-program hides the retained entity and the party walks on the returned map.
[Managed session cases](../../tests/Sf2.Remake.Engine.Tests/DefeatedQueueRemovalTests.cs)

From `remake/`, use the [locked SDK environment](../development-and-verification.md#locked-net-workflow).
With the engine tests built in Release in the worktree's selected artifact directory:

```powershell
$cases = 'FullyQualifiedName~DefeatedQueueRemovalTests|FullyQualifiedName~DefeatedContextTests|FullyQualifiedName~LeaderCleanupTests|FullyQualifiedName~BattleEndPositionTests'
& $env:DOTNET_BIN test tests/Sf2.Remake.Engine.Tests -c Release --no-build --no-restore `
    --artifacts-path $artifacts --filter $cases
```

For the source compiler, select the pinned checkout as `$upstream` and run from the repository root:

```powershell
@'
from pathlib import Path
from sys import argv
from sf2tool.remake_exploration_programs import OriginalPrograms

compiler = OriginalPrograms({"resources": {"standaloneScriptPrograms": [], "initSourcePrograms": []}}, Path(argv[1]))
compiler.register_file("disasm/data/battles/entries/battle43/cs_battleend.asm")
compiler.compile("edcs_battle43")
print(compiler.programs["edcs_battle43"]["instructions"])
'@ | uv run --locked python -X utf8 - $upstream
```

The two decoded instructions are `remove-pending-death` with `sourceSlot: 128` and
`end-map-script`. The connected Battle43 after-program and ending setup remain open.
[Zeon chapter](../application/battle43-zeon.md)
