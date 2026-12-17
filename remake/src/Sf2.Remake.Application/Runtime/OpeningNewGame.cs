using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime;

public sealed record PreparedNewGame(SessionStarted? Started, OpeningSaveData? Save, SessionFailure? Failure);

// A one-shot candidate, never the live session. No program/input is drained to manufacture a save.
internal static class OpeningNewGame
{
    internal static PreparedNewGame Prepare(IScenarioSource source, NewGameOptions options, SessionRules rules)
    {
        try
        {
            if (NewGameName.Error(options.ProtagonistName) is { } invalid)
                throw new BattleRuleException(invalid, "newGame.name");
            if (!EnemyTargetingCommand.IsPlayerChoice(options.EnemyTargeting))
                throw new BattleRuleException("enemy-targeting", "newGame.enemyTargeting");
            var read = source.Read();
            if (read is ScenarioReadRejected rejected) return new(null, null, rejected.Failure);
            if (read is not ExplorationReadAccepted { Definition.SaveRecipeRevision: not null } admitted)
                throw new BattleRuleException("new-game-content-required", "newGame");
            var old = admitted.Start;
            RequireBootstrap(old);
            if (!BattleInitializationRules.SupportsEnemyAttack(admitted.Definition.Encounters.Values, options.EnemyTargeting))
                throw new BattleRuleException("enemy-attack-domain", "newGame.enemyTargeting");
            var leader = admitted.Definition.Encounters.Values.SelectMany(encounter => encounter.Deployments)
                .FirstOrDefault(row => row.Faction == BattleFaction.Ally && row.Initialization?.AllyPartyMember == 0)?.Actor;
            if (leader is null) throw new BattleRuleException("new-game-leader-required", "newGame");
            var names = new Dictionary<string, string>();
            if (options.ProtagonistName.Length > 0) names.Add(leader.Value.Value, options.ProtagonistName);
            var start = new ExplorationStartInput(old.Map, old.Player, old.Position, old.Facing, old.Speed,
                old.Flags, old.Party.WithEnemyTargeting(options.EnemyTargeting), old.EntryProgram, old.EntityPhases, old.Display, old.TextSettings, old.StepCounter, old.EgressMap)
                { Names = names };
            var definition = admitted.Definition;
            var initial = ExplorationDispatcher.Initialize(definition, start);
            var data = OpeningSave.CaptureNewGame(definition, initial, rules);
            // Restore is also the candidate start: one ordinary on-load execution, no reroll.
            var outcome = GameSession.RestoreNewGame(definition, data, rules);
            if (outcome is SessionStartFailed failed) return new(null, null, failed.Failure);
            var started = (SessionStarted)outcome;
            return started.Result.Failure is { } failure ? new(null, null, failure) : new(started, data, null);
        }
        catch (BattleRuleException error)
        { return new(null, null, new(SessionFailureKind.ContentError, error.Code, error.Field, error.Code)); }
    }

    private static void RequireBootstrap(ExplorationStartInput start)
    {
        if (start.Party.NewBattle is not { Origin: BattleStartOrigin.NewGame,
                EnemyTargeting: EnemyTargeting.Normal, Difficulty: 0, AllyAutoBattle: false, OpponentControl: false } ||
            start.Map.Value != "map-3" || start.Player.Value != "entity-0" || start.Position != new MapPosition(56, 3) ||
            start.Facing != 3 || start.Speed != 32 || start.EntryProgram is not null || start.EntityPhases.Count != 0 ||
            !start.Flags.Order().SequenceEqual(new[] { 0, 32, 80 }))
            throw new BattleRuleException("new-game-initial-boundary", "newGame");
    }
}
