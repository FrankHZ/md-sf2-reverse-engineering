using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Domain.Battles;

// Only combatant143 has a cross-encounter lifetime in the admitted campaign.
// The definition is immutable; the finite actor value is captured at a mode boundary.
public sealed record SavedRetainedEnemySlot(string Encounter, byte? EnemyDefinition, SavedBattleActor Actor, bool Cleared);
internal sealed record RetainedEnemyBinding(string Encounter, byte? EnemyDefinition, bool Cleared, SavedBattleActor Entry)
{
    internal static bool Admits(BattleDefinition battle, BattleDeploymentDefinition row) =>
        battle.Encounter == "battle-32" && row is { Faction: BattleFaction.Enemy, ProcessingOrder: 143, RetainedEnemy: { } source } &&
        !string.IsNullOrWhiteSpace(source.Encounter) && source.EnemyDefinition == row.SourceEnemy;
}
public sealed record RetainedEnemySlot(string Encounter, BattleDeploymentDefinition Deployment, SavedBattleActor Actor, bool Cleared = false)
{
    internal SavedRetainedEnemySlot Save(EnemyTargeting next)
    {
        bool modern = next >= EnemyTargeting.UsaNormal;
        Require(modern || Actor.SuperBase != true, "origin");
        return new(Encounter, Deployment.SourceEnemy, Actor with { SuperBase = modern ? Actor.SuperBase ?? false : null }, Cleared);
    }

    internal static RetainedEnemySlot Restore(SavedRetainedEnemySlot saved, IReadOnlyDictionary<string, BattleDefinition> encounters)
    {
        Require(encounters.TryGetValue(saved.Encounter, out var source), "source-encounter");
        var row = source!.Deployments.SingleOrDefault(d => !IsAlly(d) && d.ProcessingOrder == 143);
        Require(row is not null, "source-slot");
        if (row!.SourceEnemy != saved.EnemyDefinition)
            row = saved.EnemyDefinition is { } enemy ? row.Replacements?.GetValueOrDefault(enemy) : null;
        Require(row is not null && row.SourceEnemy == saved.EnemyDefinition && row.Actor.Value == saved.Actor.Actor, "source-definition");
        var value = new RetainedEnemySlot(saved.Encounter, row!, saved.Actor with { SuperBase = saved.Actor.SuperBase ?? false }, saved.Cleared);
        value.Validate();
        return value;
    }

    internal static RetainedEnemySlot? Capture(EngineBattleState battle, RetainedEnemySlot? prior)
    {
        var actor = battle.Actors.SingleOrDefault(a => !a.IsAlly && a.ProcessingOrder == 143);
        if (actor is null) return prior?.Clear();
        bool retained = prior is not null && actor.Deployment.RetainedEnemy is not null;
        var state = BattleContinuationValues.CaptureActor(actor, saveOrigin: true);
        return new(retained ? prior!.Encounter : battle.Definition.Encounter,
            retained ? prior!.Deployment : actor.Deployment, state,
            retained && prior!.Cleared && !actor.Initialized && actor.Hp == 0 && actor.Position is null && actor.ActivationWord == 0);
    }

    internal RetainedEnemySlot Clear() => this with
    {
        Cleared = true,
        Actor = Actor with { Hp = 0, Position = null, ActivationWord = 0, Initialized = false },
    };

    internal void Validate()
    {
        Require(!IsAlly(Deployment) && Deployment.ProcessingOrder == 143 && Deployment.Initialization is not null &&
            Actor.Actor == Deployment.Actor.Value && Actor.Progress is null && Actor.ActivationWord is not null,
            "actor");
        BattleContinuationRestore.ValidateValues(Cleared ? Actor with { Initialized = true } : Actor, Deployment.Definition);
        Require(!Cleared || Actor is { Hp: 0, Position: null, ActivationWord: 0, Initialized: false }, "cleared-state");
        Require(Actor.Initialized || Actor is { Hp: 0, Position: null }, "inactive-state");
        BattleContinuationRestore.RequireEnemyAttack(Deployment, Actor, Cleared,
            Actor.SuperBase == true ? EnemyTargeting.Super : EnemyTargeting.Normal);
        Require(Actor.Position is null || Actor.Position is { X: >= 0 and < 48, Y: >= 0 and < 48 }, "position");
        Require(Actor.PrimaryOrder is not null && Actor.SecondaryOrder is not null, "orders");
    }

    internal BattleDefinition Bind(BattleDefinition target)
    {
        Validate();
        Require(target.Encounter == "battle-32", "target");
        var current = target.Deployments.SingleOrDefault(d => !IsAlly(d) && d.ProcessingOrder == 143);
        Require(current is not null && current.Actor == Deployment.Actor, "target-slot");
        var initialization = Deployment.Initialization!;
        if (Cleared) initialization = initialization with { PrimaryRegion = 15, SecondaryRegion = 15, SpawnMode = 0 };
        var carried = Deployment with { Position = current!.Position, Initialization = initialization,
            RetainedEnemy = new(Encounter, Deployment.SourceEnemy, Cleared, Actor) };
        return target.WithDeployments(target.Deployments.Select(d => d.Actor == carried.Actor ? carried : d));
    }

    internal BattleActorStartInput Start() => new(Deployment.Actor, Actor.Hp, Actor.Mp, Actor.Exp, Actor.Kills, Actor.Defeats,
        Actor.Status, Actor.Position, Actor.Progress, Actor.Loadout, Actor.ActivationWord, Actor.Initialized,
        Absent: Actor.Position is null, RetainDeadPosition: Actor.Position is not null);

    internal BattleActorState Rebuild(BattleDeploymentDefinition deployment, bool freshPhysical = false)
    {
        Validate();
        return new(deployment, Actor.Hp, Actor.Mp, Actor.Exp, Actor.Position, Actor.Kills, Actor.Defeats,
            Actor.LastTarget is { } target ? new ActorRef(target) : null, Actor.Attack, Actor.Status, Actor.ActivationWord,
            Actor.AiMemory, Actor.Progress, Actor.Loadout, retainDeadPosition: true, Actor.PrimaryOrder, Actor.SecondaryOrder,
            freshPhysical ? (byte)3 : Actor.Facing, Actor.Initialized,
            Actor.LastRefreshCounters is { } bits ? (ushort)(bits | (Actor.Status & 1)) : null, superBase: Actor.SuperBase == true);
    }

    internal static bool Skips(BattleDefinition battle, BattleStartInput start, BattleDeploymentDefinition row) =>
        battle.Encounter == "battle-32" && start.NewBattle is not null && start.StoryFlags.Contains(23) &&
        !IsAlly(row) && row.ProcessingOrder == 143;
    internal static bool Same(RetainedEnemySlot? left, RetainedEnemySlot? right) =>
        left is null || right is null ? left == right : left.Encounter == right.Encounter && left.Cleared == right.Cleared &&
        left.Deployment.SourceEnemy == right.Deployment.SourceEnemy && left.Actor with { Loadout = right.Actor.Loadout } == right.Actor &&
        BattleContinuationValues.SameLoadout(left.Actor.Loadout, right.Actor.Loadout);
    internal static bool SameSaved(SavedRetainedEnemySlot? left, SavedRetainedEnemySlot? right) =>
        left is null || right is null ? left == right : left with { Actor = right.Actor } == right &&
        left.Actor with { Loadout = right.Actor.Loadout } == right.Actor &&
        BattleContinuationValues.SameLoadout(left.Actor.Loadout, right.Actor.Loadout);
    internal static bool Converted(RetainedEnemySlot? slot, IReadOnlyList<int> flags) =>
        slot is { Encounter: "battle-32", Deployment.SourceEnemy: 99, Actor.Hp: 0, Actor.Position: null, Cleared: false } &&
        flags.Contains(23) && flags.Contains(386);
    private static bool IsAlly(BattleDeploymentDefinition row) => row.Faction == BattleFaction.Ally;
    private static void Require(bool condition, string code)
    { if (!condition) throw new BattleRuleException("retained-enemy-" + code, "party.retainedEnemy143"); }
}
