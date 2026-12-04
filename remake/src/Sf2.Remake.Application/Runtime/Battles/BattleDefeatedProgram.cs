using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using static Sf2.Remake.Application.Runtime.Battles.BattleFieldProjection;

namespace Sf2.Remake.Application.Runtime.Battles;

// The pending battle/death work is suspended while the ordinary field interpreter
// stages its actors. CompletedWorld retains that scene's projection through field
// death and the following after-program; combat resources remain in the battle.
internal sealed record DefeatedProgramState(EngineBattleState Battle, ActorRef Actor,
    MapPosition? Destination, BattleDeathBatch Deaths, ExplorationState? CompletedWorld = null, bool DebugVictory = false);

internal static class BattleDefeatedProgram
{
    // This interpreter stages a projection of suspended combat. Resource and
    // map/battle lifecycle work has no merge contract at Resume. Check each
    // reached instruction, including callees, before any part of it publishes.
    internal static void RequireStagingInstruction(StoryInstruction instruction)
    {
        if (instruction is not (EndProgram or ReturnProgram or JumpProgram or BranchFlag or
            BranchEntityCoordinates or CallProgram or WriteFlag or RemovePendingDeath or SetTextCursor or ShowText or
            SetDialogueSpeaker or OpenPortrait or ClosePortrait or WaitForTextInput or CloseText or
            ChooseYesNo or WaitProgramTicks or WaitForView or SetPlaneAutoscroll or SetPlanePosition or
            SetCameraSpeed or SetCameraTarget or SetCameraEntity or
            PresentCue { Kind: not PresentationCueKind.BattleLoad } or
            SetEntitySprite or SetEntityFacing or SetEntityPriority or SetMapEntityAnimation or
            SetMapQuake or MoveEntityNextToPlayer or WaitForEntityMotion or SetEntityVisibility or
            HideMapEntity or ApplyMapLayoutEvent or FlashEntityPosition or CopyMapLayout or
            SetEntityDestination or SetEntityPosition or StartEntityMotion or WaitForEntity or FollowEntity))
            throw new BattleRuleException("defeated-program-instruction", "program." + instruction.GetType().Name, true);
    }

    internal static DefeatedProgramState RemoveDeath(StoryState story, int slot)
    {
        if (story.Continuation != ProgramContinuation.DefeatedProgramFinished ||
            story.DefeatedScene is not { CompletedWorld: null } pending)
            throw new BattleRuleException("defeated-context", "program.removePendingDeath", true);
        if (pending.Battle.Definition.LeaderCleanup is { } binding)
            foreach (var (actor, sourceSlot) in binding.EnemySlots)
                if (sourceSlot == slot) return pending with { Deaths = pending.Deaths.Remove(actor) };
        throw new BattleRuleException("defeated-source-slot", "program.sourceSlot", true);
    }

    internal static SessionResult Begin(ScenarioDefinition definition, SessionResult result, SessionRules rules)
    {
        var current = result.Snapshot;
        var observations = result.Observations.ToList();
        try
        {
            if (current.Active is not ActiveBattle { Battle: var battle } || current.Story.DefeatedScene is not { } pending ||
                current.Story.EnteringBattle?.Outcome is not { DefeatedScene: true } route || current.Story.FieldPlayer is not { } binding)
                throw new BattleRuleException("defeated-context", "story.defeatedScene", true);
            if (definition.Exploration is not { } exploration || !exploration.Maps.TryGetValue(route.BattleMap, out var map))
                throw new BattleRuleException("defeated-map", "outcome.battleMap", true);
            if (map.SelectSetup(current.Story.Flags).Population is null)
                throw new BattleRuleException("defeated-population", "outcome.battleMap.population", true);
            if (binding.Player != Reference(0))
                throw new BattleRuleException("defeated-player", "story.fieldPlayer", true);
            var leader = battle.Definition.Outcome is { } outcome
                ? battle.Actors.SingleOrDefault(a => a.Actor == outcome.Leader) : null;
            if (leader is not { IsAlly: true, Hp: > 0, Position: not null })
                throw new BattleRuleException("defeated-leader", "battle.outcome.leader", true);
            if (!battle.Actors.Any(a => a.Actor == pending.Actor))
                throw new BattleRuleException("defeated-actor", "story.defeatedScene.actor", true);
            // Connected entry has no battle-story physical alias table. This field scene
            // constructs its own slots from combatants/population below; it never reads
            // a battle visual's pose or identity. Supplied tables still require valid reads.
            if (battle.Visuals is { } visuals)
            {
                foreach (var actor in battle.Actors.Where(a => a.Position is not null)) _ = visuals.Resolve(actor.Actor);
                foreach (var death in pending.Deaths.Actors) _ = visuals.Resolve(death);
            }
            var origin = route.BattleOrigin ?? new MapPosition(0, 0);
            var projection = BattleFieldProjection.Build(definition, current, map, binding, origin, "defeated");
            var entities = projection.Entities;
            var shell = projection.Shell;
            var party = shell.Party;
            var leaderPosition = projection.LeaderPosition;
            MapPosition MapPoint(MapPosition p) => new(p.X + origin.X, p.Y + origin.Y);
            // An unjoined living ally can be staged by the source position table.
            // Resolve membership identities from content, never from party-list indices.
            foreach (var row in route.DeathPositions ?? new Dictionary<int, MapPosition>())
            {
                if (row.Key >= 30 || entities.Any(e => e.Entity == Reference(row.Key))) continue;
                var deployment = definition.Encounters.Values.SelectMany(e => e.Deployments)
                    .FirstOrDefault(d => d.Faction == BattleFaction.Ally && d.Initialization?.AllyPartyMember == row.Key);
                if (deployment is null || !party.Actors.Any(a => a.Actor == deployment.Actor && a.Hp > 0)) continue;
                int sprite = SceneEntities.ResolveAllySprite(shell.Population!, current.Story.Flags, row.Key, row.Key, party);
                entities.Add(Entity(row.Key, MapPoint(row.Value), sprite, entities.Count));
            }
            var world = projection.Assemble(binding.Player,
                Reference(leader.Deployment.Initialization?.AllyPartyMember ?? leader.ProcessingOrder));
            var story = current.Story.Copy(route.DefeatedProgram, callers: [], continuation: ProgramContinuation.DefeatedProgramFinished,
                outcomeReturn: new(route.BattleMap, leaderPosition, 3), clearCameraEntity: true, clearCameraTarget: true,
                textWindow: new ClosedTextWindow());
            story = ExplorationTextRunner.Initialize(world, story);
            current = ProgramRunner.Commit(current, new ActiveExploration(world), story, observations, "enemy-defeated-program-started");
            return ProgramRunner.Run(definition, current, observations, rules);
        }
        catch (BattleRuleException error) { return ProgramRunner.Failure(current, observations, error); }
    }

    internal static SessionResult Resume(ScenarioDefinition definition, SessionSnapshot current,
        List<SessionObservation> observations, SessionRules rules)
    {
        var pending = current.Story.DefeatedScene!;
        var world = current.Exploration!;
        var battle = pending.Battle.With(mainSeed: world.Party.MainSeed, thinkingSeed: world.Party.ThinkingSeed);
        if (pending.DebugVictory)
            battle = battle.With(actors: battle.Actors.Select(actor => pending.Deaths.Actors.Contains(actor.Actor)
                ? actor.With(clearPosition: true) : actor));
        current = ProgramRunner.Commit(current, new ActiveBattle(battle, null),
            current.Story.Copy(null, continuation: ProgramContinuation.FieldInput,
                defeatedScene: pending with { Battle = battle, CompletedWorld = world }), observations, "enemy-defeated-program-finished");
        if (pending.DebugVictory)
            return BattleOutcome.Begin(definition, ProgramRunner.Result(current, observations), rules);
        var committed = BattleActionCommitter.Publish(current, battle, pending.Actor, pending.Destination, [], observations,
            rules, defeatedHookHandled: true, sceneEnded: true, deaths: pending.Deaths.AppendSurvivors(battle));
        var result = BattleAdvancer.Advance(committed, observations, rules);
        return result.Failure is null ? BattleOutcome.Begin(definition, result, rules) : result;
    }

    internal static ExplorationState AfterDeath(ExplorationState world, EngineBattleState battle, BattleStartInput party)
    {
        var removed = battle.Actors.Where(a => !a.IsAlly && a.Position is null).Select(a => Reference(a.ProcessingOrder)).ToHashSet();
        return world.WithParty(party).WithEntities(world.AllEntities.Select(e => removed.Contains(e.Entity)
            ? e with { Visible = false } : e));
    }

}
