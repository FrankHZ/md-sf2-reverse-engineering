using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay.Sf2;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class BonusBattleContinuation
{
    internal static SessionResult Begin(ScenarioDefinition definition, SessionSnapshot current,
        BattleOutcomeKind kind, List<SessionObservation> observations, SessionRules rules)
    {
        var story = current.Story;
        var caller = story.EnteringBattle!.ResetAfterBonus!;
        var battle = current.Battle;
        try
        {
            if (kind == BattleOutcomeKind.Retreat)
                return Refuge(current, observations, kind, caller);
            bool victory = kind == BattleOutcomeKind.Victory;
            if (victory)
            {
                var layout = definition.Exploration!.PartyFlags ??
                    throw new BattleRuleException("party-flag-layout", "world.partyFlags", true);
                var lists = MapPartyMembership.Rebuild(story.Flags, layout);
                battle = battle.With(actors: battle.Actors.Select(BattleInitializationRules.RecoverAlly));
                var first = battle.Actors.FirstOrDefault(actor => actor.Deployment.Initialization?.AllyPartyMember == lists.Active.FirstOrDefault(-1));
                var origin = battle.Definition.SourceMapRegion!;
                if (first?.Position is not { } position)
                    throw new BattleRuleException("outcome-first-member-position", "battle.outcome", true);
                story = story.Copy(null, partyLists: lists, outcomeReturn: new(origin.Map,
                    new(origin.Origin.X + position.X, origin.Origin.Y + position.Y), first.Facing));
            }
            else current = ClearCompletedUnlock(current, observations);
            if (!victory) story = current.Story;
            var program = victory ? OutcomeReturnRules.Completed(story) ? null : (ProgramLocation?)caller.After : caller.Defeat;
            story = story.Copy(program, callers: [], continuation: victory ? ProgramContinuation.BonusVictory : ProgramContinuation.BonusDefeat,
                textWindow: new ClosedTextWindow(), portraitWindow: new ClosedPortraitWindow(), logicalText: new());
            current = ProgramRunner.Commit(current, new ActiveBattle(battle, null), story, observations, "outcome-program-started", kind.ToString());
            return ProgramRunner.Run(definition, current, observations, rules);
        }
        catch (BattleRuleException error) { return ProgramRunner.Failure(current, observations, error); }
    }

    internal static SessionResult Finish(ScenarioDefinition definition, SessionSnapshot current, List<SessionObservation> observations)
    {
        var story = current.Story;
        var route = story.EnteringBattle!;
        var caller = route.ResetAfterBonus!;
        try
        {
            if (story.Continuation == ProgramContinuation.BonusDefeat)
            {
                var battle = current.Battle;
                var leader = battle.Definition.Outcome!.Leader;
                uint gold = battle.Gold ?? throw new BattleRuleException("unspecified-gold", "party.gold", true);
                var recovered = battle.With(actors: battle.Actors.Select(actor => actor.Actor == leader ?
                    actor.With(hp: actor.MaxHp) : actor), gold: gold >> 1);
                current = ProgramRunner.Commit(current, new ActiveBattle(recovered, null), story, observations, "defeat-recovered");
                return Refuge(current, observations, BattleOutcomeKind.Defeat, caller);
            }
            var joined = MapPartyMembership.Join(story.Flags, definition.Exploration!.PartyFlags!, caller.JoinMember);
            current = ProgramRunner.Commit(current, current.Active, story.Copy(null, flags: joined.Flags, partyLists: joined.Lists),
                observations, "after-battle-join", caller.JoinMember.ToString(System.Globalization.CultureInfo.InvariantCulture));
            current = Flag(current, observations, route.UnlockedFlag!.Value, false, "battle-unlock-cleared");
            current = Flag(current, observations, route.CompletedFlag!.Value, true, "battle-completed-set");
            return End(current, observations, BattleOutcomeKind.Victory);
        }
        catch (BattleRuleException error) { return ProgramRunner.Failure(current, observations, error); }
    }

    private static SessionResult Refuge(SessionSnapshot current, List<SessionObservation> observations,
        BattleOutcomeKind kind, ResetAfterBonusRoute caller)
    {
        if (kind == BattleOutcomeKind.Retreat) current = ClearCompletedUnlock(current, observations);
        var story = current.Story;
        bool inBattle = story.Flags.Contains(399);
        if (inBattle && story.EgressMap is null)
            return ProgramRunner.Failure(current, observations, new BattleRuleException("egress-map", "story.egressMap", true));
        var town = story.EgressMap;
        var target = !inBattle ? new FieldReturnAnchor(new("map-3"), new(56, 3), 3) :
            caller.Savepoints.GetValueOrDefault(town!) ?? new FieldReturnAnchor(town!, new(1, 1), 1);
        var raft = inBattle && story.Flags.Contains(64) ? Sf2OutcomeReturnPolicy.ResetRaft(target.Map) : story.Raft;
        current = ProgramRunner.Commit(current, current.Active, story.Copy(null, outcomeReturn: target, raft: raft),
            observations, "bonus-refuge-selected");
        return End(current, observations, kind);
    }

    private static SessionSnapshot ClearCompletedUnlock(SessionSnapshot current, List<SessionObservation> observations) =>
        OutcomeReturnRules.Completed(current.Story) && current.Story.EnteringBattle?.UnlockedFlag is { } flag &&
        current.Story.Flags.Contains(flag) ? Flag(current, observations, flag, false, "battle-unlock-cleared") : current;

    private static SessionSnapshot Flag(SessionSnapshot current, List<SessionObservation> observations, int flag, bool value, string kind) =>
        ProgramRunner.Commit(current, current.Active, current.Story.Copy(null, flags: ProgramRunner.Flags(current.Story, flag, value)),
            observations, kind, flag.ToString(System.Globalization.CultureInfo.InvariantCulture));

    private static SessionResult End(SessionSnapshot current, List<SessionObservation> observations, BattleOutcomeKind kind)
    {
        current = ProgramRunner.Commit(current, new ActiveBattle(current.Battle, null, Outcome: kind),
            current.Story.Copy(null, callers: [], continuation: ProgramContinuation.FieldInput), observations, "bonus-returned", kind.ToString());
        return ProgramRunner.Result(ProgramRunner.Stop(current, SessionStopReason.BattleEnded), observations);
    }
}
