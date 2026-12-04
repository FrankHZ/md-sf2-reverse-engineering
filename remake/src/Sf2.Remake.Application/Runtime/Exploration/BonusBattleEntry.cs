using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class BonusBattleEntry
{
    internal static void RequireParty(ScenarioDefinition definition, BattleStartInput party, BattleDefinition encounter)
    {
        var allies = encounter.Deployments.Where(d => d.Faction == BattleFaction.Ally).Select(d => d.Actor).ToHashSet();
        var previousEnemies = definition.Encounters[party.Encounter].Deployments
            .Where(d => d.Faction == BattleFaction.Enemy).Select(d => d.Actor).ToHashSet();
        if (party.NewBattle is null || !allies.SetEquals(party.Actors.Select(a => a.Actor).Where(id => !previousEnemies.Contains(id))))
            throw new BattleRuleException("bonus-party-roster", "entry.party", true);
    }

    internal static SessionResult Consume(ScenarioDefinition definition, SessionSnapshot current,
        List<SessionObservation> observations, SessionRules rules)
    {
        var story = current.Story;
        if (story.Wait is not BonusBattleRequested { Return: BonusReturn.ResetAfterBonus } request ||
            story.Cursor is not { } cursor || !definition.Programs.TryGetValue(cursor.Program, out var program) ||
            (uint)cursor.Instruction >= program.Instructions.Count || program.Instructions[cursor.Instruction] is not RequestBonusBattle ||
            definition.Exploration?.Maps.GetValueOrDefault(new($"map-{request.Map}")) is not { } map ||
            map.Battles.SingleOrDefault(route => route.ResetAfterBonus is not null) is not { } route ||
            !definition.Encounters.TryGetValue(route.Encounter, out var encounter) || route.Encounter != $"battle-{request.Battle}" ||
            encounter.SourceMapRegion?.Origin != new Domain.Maps.MapPosition(request.X, request.Y) ||
            encounter.Width != request.Width || encounter.Height != request.Height)
            return ProgramRunner.Failure(current, observations, new BattleRuleException("bonus-battle-execution", "battle.0", true));
        var flags = ProgramRunner.Flags(story, 399, true);
        if (request.SuspendFlag)
        {
            current = ProgramRunner.Commit(current, current.Active, story.Copy(cursor, request, flags: flags),
                observations, "bonus-suspended-entry");
            return ProgramRunner.Failure(current, observations, new BattleRuleException("suspended-battle-entry", "entry.flags", true));
        }
        bool seen = story.Flags.Contains(route.IntroFlag!.Value);
        story = story.Copy(seen ? null : route.BeforeProgram, flags: flags, enteringBattle: route, callers: [],
            continuation: ProgramContinuation.BeforeBattleFinished, clearCameraEntity: true, clearCameraTarget: true,
            clearSpeaker: true, clearSegmentSkip: true, clearEntrySkip: true, clearLogicalView: true,
            clearFieldPlayer: true, clearMapMusicPending: true, clearDefeatedScene: true);
        current = ProgramRunner.Commit(current, current.Active, story, observations, "battle-selected", route.Encounter);
        return ProgramRunner.Run(definition, current, observations, rules);
    }
}
