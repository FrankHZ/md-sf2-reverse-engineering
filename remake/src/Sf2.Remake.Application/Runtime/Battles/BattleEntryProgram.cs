using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Battles;

internal sealed record BattleEntryProgramState(EngineBattleState Battle, LogicalView? FieldView);

// LoadBattle has already initialized combat. The start program borrows a field
// projection for dialogue and camera delivery, then resumes that same combat state.
internal static class BattleEntryProgram
{
    internal static void RequireInstruction(StoryInstruction instruction)
    {
        // No actor/resource/lifecycle mutation has a merge contract at this boundary.
        if (instruction is not (EndProgram or ReturnProgram or JumpProgram or BranchFlag or
            CallProgram or WriteFlag or SetTextCursor or ShowText or SetDialogueSpeaker or
            OpenPortrait or ClosePortrait or WaitForTextInput or CloseText or WaitProgramTicks or
            WaitForView or SetCameraSpeed or SetCameraTarget or SetCameraEntity))
            throw new BattleRuleException("entry-program-instruction", "program." + instruction.GetType().Name, true);
    }

    internal static SessionSnapshot Begin(ScenarioDefinition definition, SessionSnapshot current,
        List<SessionObservation> observations)
    {
        if (current.Story.Cursor is not { } cursor ||
            definition.Programs[cursor.Program].Instructions.Skip(cursor.Instruction)
                .All(instruction => instruction is EndProgram or ReturnProgram)) return current;
        var story = current.Story;
        // Authored battle-only programs already have their own finite consumer.
        // A source field projection requires its admitted map, origin and population.
        if (story.EnteringBattle?.Outcome is not { BattleOrigin: { } origin } route ||
            definition.Exploration?.Maps.GetValueOrDefault(route.BattleMap) is not { } map ||
            map.SelectSetup(story.Flags).Population is null) return current;
        if (current.Active is not ActiveBattle || story.EntryScene is not null ||
            story.Continuation != ProgramContinuation.BattleStartFinished ||
            story.FieldPlayer is not { } binding || binding.Player != BattleFieldProjection.Reference(0))
            throw new BattleRuleException("entry-program-context", "story.entryScene", true);
        var battle = current.Battle;
        var projection = BattleFieldProjection.Build(definition, current, map, binding, origin, "entry");
        var leader = battle.GetActor(battle.Definition.Outcome!.Leader);
        var world = projection.Assemble(binding.Player,
            BattleFieldProjection.Reference(leader.Deployment.Initialization?.AllyPartyMember ?? leader.ProcessingOrder));
        var staged = ExplorationTextRunner.Initialize(world, story.Copy(cursor,
            entryScene: new(battle, story.LogicalView), clearCameraEntity: true, clearCameraTarget: true,
            textWindow: new ClosedTextWindow()));
        return ProgramRunner.Commit(current, new ActiveExploration(world), staged, observations,
            "battle-start-program-staged");
    }

    internal static SessionSnapshot Resume(SessionSnapshot current, List<SessionObservation> observations)
    {
        var pending = current.Story.EntryScene!;
        if (current.Exploration is not { } world || current.Story.Cursor is not null || current.Story.Wait is not null ||
            current.Story.TextWindow is not ClosedTextWindow || current.Story.PortraitWindow is OpenPortraitWindow)
            throw new BattleRuleException("entry-program-return", "story.entryScene", true);
        // Common text polling may advance thinking RNG. Combat resources, positions,
        // initialization, custody and queue all remain owned by the suspended battle.
        var battle = pending.Battle.With(mainSeed: world.Party.MainSeed, thinkingSeed: world.Party.ThinkingSeed);
        return ProgramRunner.Commit(current, new ActiveBattle(battle, null), current.Story.Copy(null,
            clearEntryScene: true, logicalView: pending.FieldView, clearLogicalView: pending.FieldView is null,
            clearCameraEntity: true, clearCameraTarget: true),
            observations, "battle-start-program-resumed");
    }
}
