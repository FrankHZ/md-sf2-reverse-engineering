using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime;

public sealed record SetEnemyTargeting(EnemyTargeting Choice) : SessionCommand;

public sealed record EnemyTargetingSelection(Guid SessionId, long Revision, ActorRef? Actor,
    EnemyTargeting? ThisBattle, EnemyTargeting? NextBattle, string? Error)
{
    public bool Allowed => Error is null;
}

internal static class EnemyTargetingCommand
{
    internal static EnemyTargetingSelection Query(SessionSnapshot current, SessionRules rules)
    {
        var field = current.Exploration;
        var policy = field is null ? current.Battle.StartPolicy : field.Party.NewBattle;
        var active = field is null ? policy?.EnemyTargeting : null;
        var next = field is null ? current.Story.FieldPlayer?.NextEnemyTargeting : policy?.EnemyTargeting;
        EnemyTargetingSelection Offer(string? error) =>
            new(current.SessionId, current.Revision, current.Selection?.Actor, active, next, error);

        if (policy is not { Origin: BattleStartOrigin.NewGame, Difficulty: 0, AllyAutoBattle: false, OpponentControl: false })
            return Offer("enemy-targeting-unavailable");
        if (field is not null)
            return Offer(SettledFieldSnapshot.HasStableControl(current) ? null : "enemy-targeting-busy");
        if (current.ForbidsBattleSuspend || !policy.BeforeBattleRouted || next is null)
            return Offer("enemy-targeting-unavailable");
        try { BattleSave.RequireStable(current, rules); }
        catch (BattleRuleException) { return Offer("enemy-targeting-busy"); }
        catch (BattlePolicyFault) { return Offer("enemy-targeting-unavailable"); }
        return Offer(null);
    }

    internal static SessionResult Submit(ScenarioDefinition definition, SessionSnapshot current, SessionRules rules, SetEnemyTargeting command)
    {
        if (!Enum.IsDefined(command.Choice))
            return BattleCommandDispatcher.Reject(current, "enemy-targeting", "command.choice");
        var offer = Query(current, rules);
        if (offer.Error is { } error) return BattleCommandDispatcher.Reject(current, error, "command");
        // The two-choice host may still edit its own journeys until the picker cutover.
        if (command.Choice < EnemyTargeting.UsaNormal && offer.NextBattle >= EnemyTargeting.UsaNormal)
            return BattleCommandDispatcher.Reject(current, "enemy-targeting", "command.choice");
        if (!BattleInitializationRules.SupportsEnemyAttack(definition.Encounters.Values, command.Choice))
            return BattleCommandDispatcher.Reject(current, "enemy-attack-domain", "command.choice");
        if (offer.NextBattle == command.Choice) return new(current, [], current.StopReason);

        var active = current.Active;
        var story = current.Story;
        if (current.Exploration is { } field)
            active = new ActiveExploration(field.WithParty(field.Party.WithEnemyTargeting(command.Choice)));
        else
            story = story.Copy(null, fieldPlayer: story.FieldPlayer! with { NextEnemyTargeting = command.Choice });
        var snapshot = new SessionSnapshot(current.SessionId, checked(current.Revision + 1),
            checked(current.ObservationSequence + 1), active, story, current.StopReason);
        return new(snapshot, [new(snapshot.ObservationSequence, snapshot.Revision, "enemy-targeting-changed",
            Before: (int?)offer.NextBattle, After: (int)command.Choice)], snapshot.StopReason);
    }
}
