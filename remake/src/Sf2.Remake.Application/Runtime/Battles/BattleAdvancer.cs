using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Battles;

internal static class BattleAdvancer
{
    internal enum Dispatch { Act, Absent, Sleeping, Stunned }

    internal static Dispatch Classify(BattleActorState actor)
    {
        if (actor.Hp == 0 || actor.Position is null) return Dispatch.Absent;
        if ((actor.Status & 0xC0) != 0) return Dispatch.Sleeping;
        return (actor.Status & 1) != 0 ? Dispatch.Stunned : Dispatch.Act;
    }

    internal static SessionResult Start(BattleDefinition definition, BattleStartInput start) =>
        Start(definition, start, Gameplay.RuleCompositions.Sf2().Bind([definition], start.Actors));

    internal static SessionResult Start(BattleDefinition definition, BattleStartInput start, SessionRules rules,
        Content.Scenarios.ExplorationMapDefinition? map = null)
    {
        foreach (var deployment in definition.Deployments)
            if (start.Actors.FirstOrDefault(input => input.Actor == deployment.Actor) is { } input)
                rules.RequireStart(deployment, input);
        var battle = BattleTurnFlow.Start(definition, start);
        battle = BattleMapLayout.Install(battle, map, start.StoryFlags);
        List<SessionObservation> observations = [];
        if (start.NewBattle is not null) observations.Add(new(1, 0, "new-battle-initialized"));
        var result = Advance(new(Guid.NewGuid(), 0, observations.Count, new ActiveBattle(battle, null),
            new Exploration.StoryState(start.StoryFlags, partyLists: MapPartyMembership.Rebuild(start.StoryFlags, Content.Scenarios.BattleStoryDefinition.PartyFlags)), SessionStopReason.SimulationWait), observations, rules);
        // A private new-battle entry is one transaction through supported initial control.
        if (start.NewBattle is not null && result.Failure is { } failure)
            throw new BattleRuleException(failure.Code, failure.Field,
                failure.Kind == SessionFailureKind.UnsupportedCapability);
        return result;
    }

    internal static SessionResult Advance(SessionSnapshot current, List<SessionObservation> observations) =>
        Advance(current, observations, Gameplay.RuleCompositions.Sf2().Bind([current.Battle.Definition]));

    internal static SessionResult Advance(SessionSnapshot current, List<SessionObservation> observations, SessionRules rules)
    {
        return AdvanceCore(current, observations, rules);
    }

    private static SessionResult AdvanceCore(SessionSnapshot current, List<SessionObservation> observations, SessionRules rules)
    {
        if (current.Story.DefeatedScene is { CompletedWorld: null } || current.BattleRound is not null || current.BattleScene is not null || current.BattleMovement is not null)
            return new(current, observations.AsReadOnly(), SessionStopReason.PresentationWait);
        var battle = current.Battle;
        long revision = current.Revision, sequence = current.ObservationSequence;
        // A bounded host tick yields real automatic work; the next frame resumes through the same facade.
        for (int steps = 0; steps < 256; steps++)
        {
            try
            {
                if (BattleOutcomeSelection.Check(rules.Outcome, battle) is not null)
                    return new(new(current.SessionId, revision, sequence, new ActiveBattle(battle, null), current.Story, SessionStopReason.SimulationWait),
                        observations.AsReadOnly(), SessionStopReason.SimulationWait);
                if (BattleTurnFlow.AtRoundEnd(battle))
                {
                    var prefix = BattleRoundContinuation.Begin(new(current.SessionId, revision, sequence,
                        new ActiveBattle(battle, null), current.Story, SessionStopReason.SimulationWait), observations);
                    if (prefix.Failure is not null || prefix.Snapshot.BattleRound is not null) return prefix;
                    battle = prefix.Snapshot.Battle; revision = prefix.Snapshot.Revision; sequence = prefix.Snapshot.ObservationSequence;
                    continue;
                }
                var actor = BattleTurnFlow.QueuedActor(battle);
                var dispatch = Classify(actor);
                if (dispatch == Dispatch.Absent)
                {
                    if (battle.Definition.LeaderCleanup is not null)
                    {
                        var skipped = new SessionSnapshot(current.SessionId, revision, sequence,
                            new ActiveBattle(battle, null), current.Story, SessionStopReason.SimulationWait);
                        var skippedCommit = BattleActionCommitter.Publish(skipped, battle, actor.Actor, actor.Position, [], observations, rules);
                        if (skippedCommit.BattleScene is not null) return new(skippedCommit, observations.AsReadOnly(), skippedCommit.StopReason);
                        battle = skippedCommit.Battle; revision = skippedCommit.Revision; sequence = skippedCommit.ObservationSequence;
                    }
                    else { battle = BattleTurnFlow.ConsumeEntry(battle); revision++; }
                    observations.Add(new(++sequence, revision, "dead-entry-skipped", actor.Actor));
                    continue;
                }
                if (dispatch is Dispatch.Sleeping or Dispatch.Stunned)
                {
                    var skipped = new SessionSnapshot(current.SessionId, revision, sequence,
                        new ActiveBattle(battle, null), current.Story, SessionStopReason.SimulationWait);
                    observations.Add(new(++sequence, revision, dispatch == Dispatch.Sleeping ? "sleeping-action-skipped" : "stunned-action-skipped", actor.Actor));
                    skipped = new(current.SessionId, revision, sequence, skipped.Active, current.Story, skipped.StopReason);
                    var pending = BattleActionCommitter.Publish(skipped, battle, actor.Actor, actor.Position, [], observations, rules);
                    return new(pending, observations.AsReadOnly(), pending.StopReason);
                }
                bool temporary = BattleControlRules.UsesTemporaryAllyAi(actor);
                if (actor.Control == BattleControl.Player && !temporary)
                {
                    var controlled = BattleControlRules.EnterPlayer(battle, actor.Actor);
                    var preview = BattleMovement.Preview(controlled, actor.Actor, actor.Position!);
                    battle = controlled;
                    revision++;
                    observations.Add(new(++sequence, revision, "player-control", actor.Actor));
                    var selection = new BattleSelection(actor.Actor, preview, BattleSelectionStage.Movement);
                    var snapshot = new SessionSnapshot(current.SessionId, revision, sequence, new ActiveBattle(battle, selection), current.Story, SessionStopReason.PlayerInput);
                    return new(snapshot, observations.AsReadOnly(), SessionStopReason.PlayerInput);
                }
                var beforeAction = new SessionSnapshot(current.SessionId, revision, sequence, new ActiveBattle(battle, null), current.Story, SessionStopReason.SimulationWait);
                var strategyRef = temporary ? SourceAllyAi.Strategy : actor.AiStrategy;
                if (strategyRef is not { } strategy || !temporary && actor.Control != BattleControl.Automatic)
                    throw new BattleRuleException("control-ai", "placements.control/aiStrategy", true);
                var decisionRule = rules.Decision(strategy);
                if (MuddleRules.Confused(actor.Status) && decisionRule is not (SourceEnemyAi or SourceAllyAi))
                    throw new BattleRuleException("muddle-automatic-turn", "actor.status", true);
                var action = BattleDecisionRules.Decide(decisionRule, battle, actor.Actor, rules.Physical, rules.Progression, rules.Actions);
                SessionResult delivery;
                if (action.QueueOnly && (battle.Definition.LeaderCleanup is not null || BattleActionCommitter.NeedsAfterTurn(battle, actor)))
                {
                    // Source standby still returns to the post-action hook. It never
                    // initializes BATTLESCENE_FIRST_ALLY or fabricates a battle scene.
                    var standby = BattleActionCommitter.Publish(beforeAction.WithStory(current.Story), action.Battle,
                        actor.Actor, action.Destination, action.Effects, observations, rules);
                    delivery = new(standby, observations.AsReadOnly(), standby.StopReason);
                }
                else delivery = BattleMovementContinuation.BeginAutomatic(beforeAction.WithStory(current.Story), actor.Actor, action, observations, rules);
                if (delivery.Failure is not null || delivery.Snapshot.BattleMovement is not null || delivery.Snapshot.BattleScene is not null) return delivery;
                var committed = delivery.Snapshot;
                battle = committed.Battle; revision = committed.Revision; sequence = committed.ObservationSequence;
            }
            catch (BattlePolicyFault error)
            {
                return new(new(current.SessionId, revision, sequence, new ActiveBattle(battle, null), current.Story, SessionStopReason.Faulted),
                    observations.AsReadOnly(), SessionStopReason.Faulted, BattleChoices.Failure(error));
            }
            catch (BattleDecisionRuleFault error)
            {
                return new(new(current.SessionId, revision, sequence, new ActiveBattle(battle, null), current.Story, SessionStopReason.Faulted),
                    observations.AsReadOnly(), SessionStopReason.Faulted,
                    new(SessionFailureKind.InvariantFailure, "decision-rule-failure", "rules.decisions",
                        $"{error.Identity}: {error.Operation}"));
            }
            catch (BattleActionRuleFault error)
            {
                return new(new(current.SessionId, revision, sequence, new ActiveBattle(battle, null), current.Story, SessionStopReason.Faulted),
                    observations.AsReadOnly(), SessionStopReason.Faulted, BattleChoices.Failure(error));
            }
            catch (BattleRuleException error)
            {
                // Keep the last committed state. A rejected round, control admission or
                // enemy action cannot publish partial changes or random draws.
                var reason = error.Unsupported ? SessionStopReason.Unsupported : SessionStopReason.Faulted;
                return new(new(current.SessionId, revision, sequence, new ActiveBattle(battle, null), current.Story, reason), observations.AsReadOnly(), reason,
                    new(error.Unsupported ? SessionFailureKind.UnsupportedCapability : SessionFailureKind.InvariantFailure,
                        error.Code, error.Field, error.Code.Replace('-', ' ')));
            }
        }
        return new(new(current.SessionId, revision, sequence, new ActiveBattle(battle, null), current.Story, SessionStopReason.SimulationWait),
            observations.AsReadOnly(), SessionStopReason.SimulationWait);
    }
}
