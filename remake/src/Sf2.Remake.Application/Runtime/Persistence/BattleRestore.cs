using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Application.Runtime.Battles;
using static Sf2.Remake.Domain.Battles.BattleContinuationRestore;

namespace Sf2.Remake.Application.Runtime.Persistence;

internal static class BattleRestore
{
    internal static SessionResult Build(ScenarioDefinition definition, BattleSaveData data, SessionRules rules)
    {
        OpeningSave.RequireCompatibility(data.Compatibility, OpeningSave.FieldCompatibility(definition, rules),
            "save-battle-incompatible", "save.battle");
        var active = data.Battle.Options.EnemyTargeting;
        var next = data.Story.Player.NextEnemyTargeting;
        Require(Enum.IsDefined(active) && Enum.IsDefined(next) &&
            (active < EnemyTargeting.UsaNormal || next >= EnemyTargeting.UsaNormal), "options");
        Require(BattleInitializationRules.SupportsEnemyAttack(definition.Encounters.Values, active) &&
            BattleInitializationRules.SupportsEnemyAttack(definition.Encounters.Values, next), "enemy-attack-domain");
        bool saveOrigin = next >= EnemyTargeting.UsaNormal;
        Require(data.Story.Player.RetainedEnemy143 is not { } carry ||
            carry.Actor.SuperBase.HasValue == saveOrigin, "retained-origin");
        var retained = data.Story.Player.RetainedEnemy143 is { } savedCarry
            ? RetainedEnemySlot.Restore(savedCarry, definition.Encounters) : null;
        Require(data.BattleRecipeRevision == (retained is not null ? 3 : data.EnemyDefinitions is null ? 1 : 2), "recipe-version");
        Require(definition.Encounters.TryGetValue(data.Battle.Encounter, out var encounter), "encounter");
        if (data.EnemyDefinitions is { } ids)
        {
            var route = BattleSaveStory.Route(definition, data);
            Require(route.RepeatUpgradeLevel.HasValue && route.CompletedFlag is { } flag && data.Story.Flags.Contains(flag) &&
                encounter!.Deployments.Where(row => row.Faction == BattleFaction.Enemy).All(row => row.Replacements is not null), "repeat-enemy-encounter");
            encounter = RepeatEnemySelection.Bind(encounter!, ids);
        }
        if (definition.PrivateDefinitions is not null)
        {
            // Historical encounters stored part of the party in the field-player binding.
            // Restore the saved partition. The story validator checks the full union and active membership.
            var actors = data.Battle.Actors.Select(actor => actor.Actor).ToHashSet(StringComparer.Ordinal);
            encounter = encounter!.WithDeployments(encounter.Deployments.Where(row =>
                row.Faction == BattleFaction.Enemy || actors.Contains(row.Actor.Value)));
        }
        if (encounter!.Encounter == "battle-32" && data.Story.Flags.Contains(23))
        {
            Require(retained is not null, "retained-enemy-missing");
            encounter = retained!.Bind(encounter);
        }
        var slot = encounter.Deployments.SingleOrDefault(d => d.Faction == BattleFaction.Enemy && d.ProcessingOrder == 143);
        if (slot is null) Require(retained is null or { Cleared: true }, "retained-absent");
        else if (slot.RetainedEnemy is null && (saveOrigin || retained is not null))
        {
            Require(retained is not null && retained.Encounter == encounter.Encounter &&
                retained.Deployment.SourceEnemy == slot.SourceEnemy && retained.Deployment.Actor == slot.Actor &&
                !retained.Cleared && retained.Actor.Initialized == (slot.Initialization!.SpawnMode < 2) &&
                retained.Actor.SuperBase == (retained.Actor.Initialized && active == EnemyTargeting.Super), "retained-entry");
        }
        var roster = BattleSaveStory.AllyDefinitions(definition);
        BattleActorProgress? RestoreClass(ActorRef actor, BattleActorProgress? progress)
        {
            if (!roster.TryGetValue(actor, out var row) || row.Definition.Growth is not { } growth) return progress;
            Require((definition.PrivateDefinitions is null || progress is not null) && (!data.HasClassTerms || progress?.ClassId is not null), "class");
            if (progress is null || progress.ClassId.HasValue) return progress;
            return progress with { ClassId = growth.ClassId };
        }
        var player = data.Story.Player;
        var custody = data.Battle.Custody;
        data = data with
        {
            Battle = data.Battle with
            {
                Custody = custody with { Depot = DepotRestore.Admit(definition, custody.Depot) },
                Actors = data.Battle.Actors.Select(a =>
                    a with { Progress = RestoreClass(new(a.Actor), a.Progress) }).ToArray(),
            },
            Story = data.Story with { Player = player with { RetainedAllies = player.RetainedAllies.Select(a =>
                a with { Progress = RestoreClass(a.Actor, a.Progress) }).ToArray() } },
        };
        var battle = BattleContinuationRestore.Build(encounter!, data.Battle, next);
        var map = BattleMapLayout.Select(definition, encounter!);
        if (data.LayoutWords is { } words)
        {
            Require(map is not null && words.Count == WorkingMapLayout.WordCount, "layout");
            BattleMapLayout.RequireArea(encounter!, map!);
            battle = battle.With(layout: new WorkingMapLayout(words));
        }
        else battle = BattleMapLayout.Install(battle, map, data.Story.Flags);
        var story = BattleSaveStory.Build(definition, data, battle);
        BattleSaveStory.RequireMembership(definition, story, battle);
        _ = rules.Bind([battle.Definition]);
        var actor = BattleTurnFlow.QueuedActor(battle);
        Require(actor.Hp > 0 && actor.Position is not null && actor.Control == BattleControl.Player, "actor-unavailable");
        var selection = new BattleSelection(actor.Actor, BattleMovement.Preview(battle, actor.Actor, actor.Position!), BattleSelectionStage.Movement);
        var snapshot = new SessionSnapshot(Guid.NewGuid(), 0, 0, new ActiveBattle(battle, selection), story, SessionStopReason.PlayerInput);
        BattleSave.RequireStable(snapshot, rules);
        Require(BattleContinuationValues.Same(data.Battle, BattleContinuationValues.Capture(battle, next)) &&
            BattleSaveStory.Same(data.Story, BattleSaveStory.Capture(story)), "reconstruction-mismatch");
        return new(snapshot, [], SessionStopReason.PlayerInput);
    }
}
