using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Domain.Battles;

internal static class BattleContinuationRestore
{
    internal static EngineBattleState Build(BattleDefinition definition, BattleContinuationData data, EnemyTargeting? next = null)
    {
        Require(data.Encounter == definition.Encounter && data.Actors.Count == definition.Deployments.Count &&
            data.Actors.Select(a => a.Actor).Distinct().Count() == data.Actors.Count &&
            definition.Deployments.All(d => data.Actors.Any(a => a.Actor == d.Actor.Value)), "actors");
        Require(data.Queue.Count is > 0 and <= 64 && data.Cursor >= 0 && data.Cursor < data.Queue.Count && data.Round > 0 &&
            data.Queue.All(t => t.Actor is null || data.Actors.Any(a => a.Actor == t.Actor)) &&
            data.Queue.Take(data.Cursor + 1).All(t => t.Actor is not null), "queue");
        Require(data.Gold <= 9999999 && data.Options.Difficulty == 0 && !data.Options.AllyAutoBattle && !data.Options.OpponentControl &&
            Enum.IsDefined(data.Options.EnemyTargeting), "options");
        Require((definition.Initialization is null) == (data.Regions is null) &&
            (data.Regions is null || data.Regions.Flags.Count == 16), "regions");
        Require(data.DeathCredit?.Ally is not { } credit || definition.Deployments.Any(d => d.Actor == credit && d.Faction == BattleFaction.Ally), "death-credit");
        if (definition.Poison) Require(data.DeathCredit is not null, "death-credit-unknown");
        definition = definition.WithDeployments(definition.Deployments.Select(row =>
            row.ResolveClass(data.Actors.Single(a => a.Actor == row.Actor.Value).Progress?.ClassId)));
        var actors = definition.Deployments.Select(deployment => Actor(deployment,
            data.Actors.Single(a => a.Actor == deployment.Actor.Value), definition, data.Options.EnemyTargeting,
            (next ?? data.Options.EnemyTargeting) >= EnemyTargeting.UsaNormal)).ToArray();
        var occupied = actors.Where(a => a.Hp > 0 && a.Position is not null).Select(a => a.Position).ToArray();
        Require(occupied.Distinct().Count() == occupied.Length, "occupied");
        Require(actors.All(a => a.LastTarget is null || actors.Any(other => other.Actor == a.LastTarget)), "last-target");
        var policy = new NewBattleStartPolicy("battle-continuation", "", "", data.Options.Difficulty,
            false, true, true, data.Options.AllyAutoBattle, data.Options.OpponentControl, data.Options.MissingCandidateAllyWord)
            { Origin = BattleStartOrigin.NewGame, BeforeBattleRouted = true, EnemyTargeting = data.Options.EnemyTargeting };
        var visuals = Visuals(data.Visuals, actors, definition);
        var battle = new EngineBattleState(definition, actors, data.MainSeed, data.ThinkingSeed, data.Round,
            data.Queue.Select(t => new TurnOrderEntry<ActorRef>(t.Actor is null ? null : new ActorRef(t.Actor), t.AlteredAgility)),
            data.Cursor, data.Gold, policy, data.Regions is null ? null : new(data.Regions.Flags, data.Regions.Tested),
            itemCustody: new(data.Custody.OnceFlags, data.Custody.Deals, data.Custody.Depot.RequireStacks(), data.Custody.MithrilOrders),
            deathCredit: data.DeathCredit is null ? null : data.DeathCredit with { }, visuals: visuals);
        Require(actors.Where(actor => MuddleRules.Present(actor.Status) && actor.Hp > 0 && actor.Position is not null)
            .All(actor => SilenceRules.SupportedInBattle(actor.Status, definition.Poison) &&
                MuddleRules.CanTurn(battle, actor, actor.Status)),
            "muddle-control");
        return battle;
    }

    private static BattleActorState Actor(BattleDeploymentDefinition deployment, SavedBattleActor saved,
        BattleDefinition battle, EnemyTargeting active, bool saveOrigin)
    {
        bool clearedCarry = RetainedEnemyBinding.Admits(battle, deployment) && deployment.RetainedEnemy!.Cleared;
        Require(!clearedCarry || saved is { Hp: 0, Position: null, ActivationWord: 0, Initialized: false }, "retained-cleared-state");
        ValidateValues(clearedCarry ? saved with { Initialized = true } : saved, deployment.Definition);
        Require(InBoard(saved.DeploymentPosition, battle) && (deployment.Faction == BattleFaction.Enemy
            ? saved.DeploymentPosition == deployment.Position
            : saved.DeploymentPosition == deployment.Position || battle.Initialization?.AllyFormation?.Contains(saved.DeploymentPosition) == true), "deployment");
        Require(saved.Position is null || InBoard(saved.Position, battle), "position");
        Require(saved.Initialized || clearedCarry || deployment.Faction == BattleFaction.Enemy && deployment.Initialization?.SpawnMode is 2 or 3 &&
            saved.Hp == 0 && saved.Position is null, "initialization");
        ushort applied = saved.LastRefreshCounters ?? saved.Status;
        Require(deployment.Faction == BattleFaction.Ally || (saved.Status & BattleStatCounters.Attack) == 0, "attack-status");
        var loadout = BattleContinuationValues.Loadout(saved.Loadout);
        bool slot = deployment.Faction == BattleFaction.Enemy && deployment.ProcessingOrder == 143;
        Require(saved.SuperBase.HasValue == (slot && saveOrigin), "origin");
        if (deployment.Faction == BattleFaction.Ally)
        {
            Require(saved.Status == BattleEquipment.RefreshCurse(deployment.Definition, saved.Loadout, saved.Status), "curse-status");
            Require(saved.Attack == BattleEquipment.Attack(deployment.Definition, saved.Progress, saved.Loadout, applied), "attack");
        }
        else if (clearedCarry)
        {
            // Bind already validated the original deployment before clearing its spawn mode.
            var entry = deployment.RetainedEnemy!.Entry;
            Require(saved.Attack == entry.Attack && (saved.SuperBase ?? false) == (entry.SuperBase ?? false) &&
                BattleContinuationValues.SameLoadout(saved.Loadout, entry.Loadout), "retained-cleared-state");
        }
        else
        {
            var choice = active;
            if (slot && deployment.RetainedEnemy?.Entry is { } entry)
            {
                // Only a successful appearance or respawn can replace the retained base.
                bool canReset = deployment.Initialization!.SpawnMode switch
                {
                    2 => !entry.Initialized && saved.Initialized,
                    3 => (saved.ActivationWord & 0xF01) == 0x301,
                    _ => false,
                };
                bool super = saved.SuperBase == true;
                Require(super == (entry.SuperBase ?? false) || canReset && super == (active == EnemyTargeting.Super), "retained-origin");
                if (!entry.Initialized && saved.Initialized)
                    Require(canReset && super == (active == EnemyTargeting.Super), "retained-reset");
                choice = super ? EnemyTargeting.Super : EnemyTargeting.Normal;
            }
            RequireEnemyAttack(deployment, saved, false, choice);
        }
        if (deployment.Initialization is not null || deployment.SourceAllyControl)
            Require(saved.ActivationWord is not null, "activation-unknown");
        if (deployment.Faction == BattleFaction.Ally)
            Require(saved.Exp is not null && saved.Kills is not null && saved.Defeats is not null, "accounting-unknown");
        if (deployment.AiStrategy?.Value is "source-orders" or "source-ally-physical" ||
            deployment.Initialization?.PrimaryOrder is not null)
            Require(saved.PrimaryOrder is not null && saved.SecondaryOrder is not null, "orders-unknown");
        if (deployment.AiStrategy?.Value == "source-orders")
        {
            Require(saved.AiMemory == 0 || (saved.AiMemory & 15) is 3 or 4 && saved.AiMemory >> 4 < 4, "ai-memory");
            foreach (byte? order in new[] { saved.PrimaryOrder, saved.SecondaryOrder })
                Require(order == 255 || order is { } value && battle.Initialization is { } init &&
                    ((value & 64) != 0 ? init.ReadMoveOrderPoint(value & 15) is not null : init.SourceCombatants.ContainsKey(value)), "ai-order");
        }
        // Constructor fallback is harmless only if absence was also absent in the immutable definition.
        Require(saved.PrimaryOrder is not null || deployment.Initialization?.PrimaryOrder is null, "orders");
        Require(saved.SecondaryOrder is not null || deployment.Initialization?.SecondaryOrder is null, "orders");
        return new(deployment with { Position = saved.DeploymentPosition }, saved.Hp, saved.Mp, saved.Exp, saved.Position,
            saved.Kills, saved.Defeats, saved.LastTarget is null ? null : new ActorRef(saved.LastTarget), saved.Attack,
            saved.Status, saved.ActivationWord, saved.AiMemory, BattleContinuationValues.Progress(saved.Progress),
            loadout, retainDeadPosition: true,
            primaryOrder: saved.PrimaryOrder, secondaryOrder: saved.SecondaryOrder, facing: saved.Facing, initialized: saved.Initialized,
            appliedStatBits: saved.LastRefreshCounters is { } bits ? (ushort)(bits | (saved.Status & 1)) : null,
            superBase: saved.SuperBase == true);
    }

    internal static void RequireEnemyAttack(BattleDeploymentDefinition deployment, SavedBattleActor saved,
        bool cleared, EnemyTargeting choice)
    {
        bool originMatches = saved.SuperBase is null || saved.SuperBase == (choice == EnemyTargeting.Super);
        if (saved.Initialized || cleared)
        {
            byte expected = BattleInitializationRules.EquippedEnemyAttack(deployment.Definition, saved.Loadout, choice);
            Require(originMatches && (saved.Attack == expected || cleared && saved.SuperBase != true &&
                ConstructorAttack(deployment, saved)), "attack");
        }
        else Require(DormantAttack(deployment, saved, choice, originMatches), "attack");
    }

    private static bool ConstructorAttack(BattleDeploymentDefinition deployment, SavedBattleActor saved)
    {
        var definition = deployment.Definition;
        if (saved.Attack == BattleEquipment.Attack(definition, saved.Progress, saved.Loadout)) return true;
        return deployment.Initialization?.SpawnMode is 2 or 3 && saved.Loadout is { } loadout &&
            loadout.Items.All(item => item == 127) && loadout.Spells.All(spell => spell == 63) &&
            saved.Attack == BattleEquipment.Attack(definition, null, definition.SourceLoadout);
    }

    private static bool DormantAttack(BattleDeploymentDefinition deployment, SavedBattleActor saved,
        EnemyTargeting choice, bool originMatches)
    {
        if (deployment.Faction != BattleFaction.Enemy || saved.Initialized ||
            deployment.Initialization is not { SpawnMode: 2 or 3 } source || saved.Progress is not null ||
            saved.Loadout is not { } loadout || deployment.Definition.SourceLoadout is not { } baseline)
            return false;
        var definition = deployment.Definition;
        ushort mode = (ushort)(source.SpawnMode << 8);
        // Fresh slots retain constructor ATT. No carried pack means the constructor used
        // placement gear before Initialize replaced the inventory with empty slots.
        bool fresh = saved.ActivationWord is { } word && (word == mode || word == (mode | 1) || word == (mode | 3)) &&
            saved.Status == 0 && saved.LastRefreshCounters is null && saved.Mp == definition.MaxMp &&
            saved.AiMemory == 0 && saved.LastTarget is null && saved.Facing == 3 &&
            saved.PrimaryOrder == source.PrimaryOrder && saved.SecondaryOrder == source.SecondaryOrder;
        if (fresh && saved.SuperBase != true && ConstructorAttack(deployment, saved)) return true;
        // A literal3 enemy can die and fail its next occupied reset. Its live book and
        // unconsumed placement items survive, together with the initialized ATT operand.
        if (source.SpawnMode != 3 || saved.ActivationWord is not { } active || (active & 0xF01) != (mode | 1) ||
            !loadout.Spells.SequenceEqual(baseline.Spells)) return false;
        var remaining = baseline.Items.Where(item => item != 127).ToList();
        foreach (ushort item in loadout.Items.Where(item => item != 127))
        {
            int index = remaining.IndexOf(item);
            if (index < 0) return false;
            remaining.RemoveRange(0, index + 1);
        }
        return originMatches && saved.Attack == BattleInitializationRules.EquippedEnemyAttack(definition, loadout, choice);
    }

    internal static void ValidateValues(SavedBattleActor saved, BattleActorDefinition definition)
    {
        Require(BattleStatCounters.ValidSavedOperand(saved.Status, saved.LastRefreshCounters) &&
            (saved.LastRefreshCounters is null || saved.Initialized), "stat-counters");
        var progress = saved.Progress;
        Require(saved.Facing <= 3 && saved.Hp <= (progress?.MaxHp ?? definition.MaxHp) &&
            saved.Mp <= (progress?.MaxMp ?? definition.MaxMp) && saved.Exp is null or <= 200 &&
            saved.Kills is null or <= 9999 && saved.Defeats is null or <= 9999 && SilenceRules.SupportedInBattle(saved.Status), "actor-range");
        if (progress is not null)
            Require(definition.Growth is not null && progress.Level is >= 1 and <= 99 && progress.MaxHp is > 0 and <= 200 &&
                progress.MaxMp <= 200 && progress.BaseAttack <= 200 && progress.Defense <= 200 && progress.Agility <= 100 &&
                progress.ValidGrowthItemStats, "progress");
        Require(saved.Loadout is not null || definition.SourceLoadout is null && progress?.SourceLoadout is null, "loadout-unknown");
        if (saved.Loadout is { } loadout)
        {
            Require(loadout.Items.Count == 4 && loadout.Spells.Count == 4 && loadout.Items.All(w => w <= 511), "loadout");
            Require(progress?.SourceLoadout is null || progress.SourceLoadout.Items.SequenceEqual(loadout.Items) &&
                progress.SourceLoadout.Spells.SequenceEqual(loadout.Spells), "progress-loadout");
            if (definition.Equipment is not null) BattleEquipment.ValidateLoadout(definition, loadout);
            if (progress is not null)
            {
                var spells = new List<SpellRef>();
                foreach (byte packed in loadout.Spells.Where(p => p != 63))
                {
                    Require(definition.Growth!.CanKnow(packed, progress.Level), "learned-spell");
                    for (int rank = 0; rank <= packed >> 6; rank++)
                    {
                        Require(definition.Growth.SpellDefinitions.ContainsKey((byte)((packed & 63) | rank << 6)), "spell-resource");
                        spells.Add(definition.Growth.SpellDefinitions[(byte)((packed & 63) | rank << 6)]);
                    }
                }
                Require(spells.SequenceEqual(progress.Spells), "progress-spells");
            }
            Require(loadout.Spells.Where(p => p != 63).Select(p => p & 63).Distinct().Count() == loadout.Spells.Count(p => p != 63), "spell-duplicates");
        }
        // Difficulty can raise a fixed enemy ATT above 200; byte is the actual live range.
    }

    private static BattleVisualState? Visuals(SavedBattleVisuals? saved, IReadOnlyList<BattleActorState> actors, BattleDefinition definition)
    {
        if (saved is null) return null;
        Require(saved.Records.Count <= 49 && saved.Records.Select(v => v.Slot).Distinct().Count() == saved.Records.Count &&
            saved.Records.All(v => v.Slot is >= 0 and < 49 && v.Facing <= 3 && InBoard(v.Position, definition) && actors.Any(a => a.Actor == v.Appearance)) &&
            saved.Aliases.All(p => actors.Any(a => a.Actor.Value == p.Key) && saved.Records.Any(v => v.Slot == p.Value)), "visuals");
        return new(saved.Aliases.ToDictionary(p => new ActorRef(p.Key), p => p.Value), saved.Records.Select(v => v with { }));
    }

    private static bool InBoard(MapPosition position, BattleDefinition definition) =>
        position.X >= 0 && position.Y >= 0 && definition.Contains(position);
    internal static void Require(bool valid, string code)
    { if (!valid) throw new BattleRuleException("save-battle-" + code, "save.battle"); }
}
