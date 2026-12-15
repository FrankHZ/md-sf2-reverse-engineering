using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Gameplay.Sf2;

namespace Sf2.Remake.Domain.Battles;

internal static class BattleTurnFlow
{
    internal static EngineBattleState Start(BattleDefinition definition, BattleStartInput start)
    {
        definition = ValidateStart(definition, start);
        var inputs = start.Actors.ToDictionary(actor => actor.Actor);
        definition.PrismLaser?.RequireDefinition(definition);
        // Deployment order owns turn/candidate order; the external input array is only keyed data.
        var actors = BattleInitializationRules.Deployments(definition, start).Select(deployment =>
        {
            if (RetainedEnemySlot.Skips(definition, start, deployment))
                return start.RetainedEnemy143!.Rebuild(deployment, freshPhysical: true);
            var input = inputs[deployment.Actor];
            ushort status = deployment.Faction == BattleFaction.Ally && (start.NewBattle?.RefreshCarriedParty != true ||
                BattleInitializationRules.Recoverable(deployment, input.Hp))
                ? BattleEquipment.RefreshCurse(deployment.Definition,
                    input.SourceLoadout ?? input.Progress?.SourceLoadout ?? deployment.Definition.SourceLoadout, input.Status)
                : input.Status;
            return new BattleActorState(deployment, input.Hp, input.Mp, input.Exp,
                input.Absent || deployment.Faction == BattleFaction.Ally && start.ActiveAllies is { } active && !active.Contains(deployment.Actor)
                    ? null : input.PositionOverride ?? deployment.Position, input.Kills, input.Defeats, status: status,
                progress: input.Progress, sourceLoadout: input.SourceLoadout, activationWord: input.ActivationWord ?? (definition.PrismLaser is null ? null : (ushort)0),
                initialized: input.Initialized ?? true, retainDeadPosition: input.RetainDeadPosition,
                useInitialStats: start.NewBattle is null);
        });
        var initial = new EngineBattleState(definition, actors, start.MainSeed, start.ThinkingSeed, 0, [], 0, start.Gold, start.NewBattle,
            regions: definition.Initialization is null ? null : new(new bool[16], 0), itemCustody: start.ItemCustody, visuals: start.Visuals, deathCredit: start.DeathCredit);
        if (start.NewBattle is not null) initial = BattleInitializationRules.Initialize(initial, start);
        if (definition.RequiresConversionVisuals && initial.Visuals is null)
        {
            // Conversion needs a complete alias table for battle restore, including reserves.
            var placed = initial.Actors.Where(a => a.Position is not null && a.Hp > 0).ToArray();
            var physical = placed.Select((actor, slot) => new BattleVisual(slot, actor.Actor, actor.Position!, 3)).ToArray();
            var aliases = initial.Actors.ToDictionary(a => a.Actor, a => Array.FindIndex(placed, p => p.Actor == a.Actor));
            initial = initial.With(visuals: new(aliases.ToDictionary(p => p.Key, p => p.Value < 0 ? 0 : p.Value), physical));
        }
        Require(initial.Actors.All(actor => MuddleRules.CanTurn(initial, actor, actor.Status)), "actor-status", "start.actors.status", true);
        return initial.Visuals is { } visuals ? initial.With(visuals: visuals.ProjectStart(initial.Actors)) : initial;
    }

    // Encounter policy is validated at Content admission and reusable session start, even for dead actors.
    internal static void ValidateDeployment(BattleDeploymentDefinition deployment)
    {
        if (deployment.SourceAllyControl)
        {
            Require(deployment.Faction == BattleFaction.Ally && deployment.Control == BattleControl.Player &&
                deployment.AiStrategy is { Value: "source-ally-physical" } && deployment.Initialization is not null,
                "source-ally-control", "placements.controlPolicy", true);
            return;
        }
        Require((deployment.Control == BattleControl.Player && deployment.AiStrategy is null) ||
            (deployment.Control == BattleControl.Automatic && deployment.AiStrategy is { } strategy &&
                !string.IsNullOrWhiteSpace(strategy.Value)), "control-ai", "placements.control/aiStrategy", true);
        Require((deployment.Faction == BattleFaction.Ally) == (deployment.Control == BattleControl.Player),
            "control-side", "placements.faction/control", true);
    }

    // Used by the real Content admission and again by the reusable public session start boundary.
    internal static BattleDefinition ValidateStart(BattleDefinition definition, BattleStartInput start)
    {
        Require(start.StoryFlags.All(flag => flag is >= 0 and <= 65535), "story-flag", "start.storyFlags");
        Require(start.Encounter == definition.Encounter, "missing-encounter", "start.encounter");
        if (definition.Encounter == "battle-32" && start.NewBattle is not null && start.StoryFlags.Contains(23))
        {
            Require(start.RetainedEnemy143 is not null, "retained-enemy-missing", "start.retainedEnemy143");
            definition = start.RetainedEnemy143!.Bind(definition);
            var carried = start.RetainedEnemy143.Start();
            Require(start.Actors.Any(a => a.Actor == carried.Actor && BattleContinuationValues.SameCarried(a, carried)),
                "retained-enemy-input", "start.retainedEnemy143");
        }
        Require(definition.Deployments.All(row => row.RetainedEnemy is null ||
            RetainedEnemySlot.Skips(definition, start, row) && RetainedEnemyBinding.Admits(definition, row)),
            "retained-enemy-context", "start.retainedEnemy143");
        Require(definition.ItemDrops is null || start.ItemCustody is not null,
            "drop-custody-unknown", "start.itemCustody", true);
        Require(start.Gold is null or <= 9999999, "numeric-range", "start.gold");
        if (start.NewBattle is null) Require(start.Gold is not null, "missing-accounting", "start.gold");
        var inputs = new Dictionary<ActorRef, BattleActorStartInput>();
        foreach (var input in start.Actors)
        {
            if (input is null) throw new BattleRuleException("missing-start-actor", "start.actors");
            Require(inputs.TryAdd(input.Actor, input), "duplicate-start-actor", "start.actors.actor");
            Require(definition.Deployments.Any(d => d.Actor == input.Actor), "missing-actor", "start.actors.actor");
        }
        Require(definition.Deployments.All(d => inputs.ContainsKey(d.Actor)), "missing-start-actor", "start.actors");
        if (definition.Deployments.Any(row => inputs[row.Actor].Progress?.ClassId is { } id && id != row.Definition.Growth?.ClassId))
            definition = definition.WithDeployments(definition.Deployments.Select(row => row.ResolveClass(inputs[row.Actor].Progress?.ClassId)));
        if (start.ActiveAllies is { } activeAllies)
        {
            Require(start.NewBattle is not null, "active-party-initialization", "start.activeAllies");
            Require(activeAllies.Distinct().Count() == activeAllies.Count && activeAllies.All(actor =>
                definition.Deployments.Any(row => row.Actor == actor && row.Faction == BattleFaction.Ally)), "active-party", "start.activeAllies");
        }
        if (definition.Poison)
        {
            Require(start.DeathCredit is not null, "poison-death-context", "start.firstAlly", true);
            Require(start.DeathCredit!.Ally is not { } first || definition.Deployments.Any(d => d.Actor == first && d.Faction == BattleFaction.Ally),
                "death-first-ally-context", "start.firstAlly", true);
            Require(start.Actors.All(a => SilenceRules.SupportedInBattle(a.Status)), "poison-status", "start.actors.status", true);
        }
        Sf2.Remake.Domain.Gameplay.Sf2.HealingTargetRules.ValidateAura(definition);
        BattleInitializationRules.Validate(definition, start);
        var occupied = new HashSet<MapPosition>();
        int allies = 0, enemies = 0, turns = 0;
        foreach (var deployment in BattleInitializationRules.Deployments(definition, start))
        {
            ValidateDeployment(deployment);
            var input = inputs[deployment.Actor]; var actor = deployment.Definition;
            bool retainedEnemy = RetainedEnemySlot.Skips(definition, start, deployment);
            Require(input.Initialized != false || retainedEnemy || deployment.Faction == BattleFaction.Enemy &&
                deployment.Initialization?.SpawnMode is 2 or 3 && input.Hp == 0 && input.PositionOverride is null,
                "dormant-start-state", "start.actors.initialization");
            var loadout = input.SourceLoadout ?? input.Progress?.SourceLoadout ?? actor.SourceLoadout;
            bool hasMuddle = (input.Status & MuddleRules.Mask) != 0;
            bool supportedStatus = hasMuddle
                ? SilenceRules.SupportedInBattle(input.Status, definition.Poison || start.NewBattle is not null)
                : SilenceRules.Supported(input.Status, definition.Poison);
            if (actor.Equipment is not null)
            {
                BattleEquipment.ValidateLoadout(actor, loadout);
                bool playerEquipment = deployment.Faction == BattleFaction.Ally && deployment.Control == BattleControl.Player &&
                    Sf2ClassRules.SourceClass(actor.ClassRule) is not null;
                bool fixedEnemyEquipment = deployment.Faction == BattleFaction.Enemy && !actor.Equipment.AllowChanges;
                Require((playerEquipment || fixedEnemyEquipment) && (supportedStatus || !actor.Equipment.AllowChanges && start.NewBattle is not null) && actor.Physical is not null,
                    "equipment-actor", "start.actors", true);
            }
            Require(definition.ItemDrops is null || loadout is not null,
                "drop-inventory-unknown", "start.actors.sourceLoadout", true);
            if (loadout is not null)
                Require(loadout.Items.Count == 4 && loadout.Spells.Count == 4 && loadout.Items.All(word => word <= 511),
                    "source-loadout", "start.actors.sourceLoadout");
            if (input.Progress is { } progress)
                Require(actor.Growth is not null && progress.Level >= actor.Level && progress.Level <= 99 &&
                    progress.MaxHp is > 0 and <= 200 && progress.MaxMp <= 200 && progress.BaseAttack <= 200 && progress.Defense <= 200 && progress.Agility <= 100 &&
                    progress.ValidGrowthItemStats,
                    "actor-progress", "start.actors.progress");
            Require(input.Hp <= (input.Progress?.MaxHp ?? actor.MaxHp) && input.Mp <= (input.Progress?.MaxMp ?? actor.MaxMp) && (input.Exp is null || input.Exp <= (start.NewBattle is null ? 99 : 200)) &&
                (input.Kills is null or <= 9999) && (input.Defeats is null or <= 9999), "numeric-range", "start.actors.resources");
            Require(hasMuddle
                    ? supportedStatus && (start.NewBattle is null || deployment.Faction == BattleFaction.Ally || retainedEnemy)
                    : supportedStatus || start.NewBattle is not null ||
                        definition.Initialization?.RegionProgram == BattleRegionProgram.Authored,
                "actor-status", "start.actors.status", true);
            if (start.NewBattle is null) Require(input.Exp is not null && input.Kills is not null && input.Defeats is not null,
                "missing-accounting", "start.actors");
            if (input.Absent || deployment.Faction == BattleFaction.Ally && start.ActiveAllies is { } active && !active.Contains(deployment.Actor)) continue;
            if (deployment.SourceAllyControl)
                Require(input.ActivationWord is not null, "missing-activation-word", "start.actors.activationWord", true);
            if (input.Absent) continue;
            var position = input.PositionOverride ?? deployment.Position;
            Require(definition.Contains(position), "start-placement-bounds", "start.actors.positionOverride");
            if (deployment.Initialization?.SpawnMode is 2 or 3 &&
                (start.NewBattle is not null || input.Initialized == false)) continue;
            var tile = definition.Terrain[position.Y * 48 + position.X];
            bool stationaryEnemy = deployment.Faction == BattleFaction.Enemy && actor.Move == 0 && position == deployment.Position;
            Require(stationaryEnemy || BattleTerrainRules.MovementCost(tile, actor.Mover) > 0, "blocked-placement", "start.actors.positionOverride");
            if (input.Hp == 0 && (retainedEnemy || !(start.NewBattle is not null && (deployment.Faction == BattleFaction.Enemy ||
                deployment.Initialization?.AllyPartyMember is 7 or 28))))
            {
                Require(actor.Physical?.Leader != true, "leader-defeat-program", "start.actors", true);
                continue;
            }
            Require(occupied.Add(position), "occupied-placement", "start.actors");
            if (deployment.Faction == BattleFaction.Ally) allies++; else enemies++;
            turns += actor.ExtraRoundAction ? 2 : 1;
        }
        Require(allies > 0 && enemies > 0, "battle-outcome", "start.actors", true);
        Require(turns <= 64, "turn-buffer-capacity", "start.actors");
        return definition;
    }

    private static void Require(bool condition, string code, string field, bool unsupported = false)
    { if (!condition) throw new BattleRuleException(code, field, unsupported); }

    internal static EngineBattleState GenerateRound(EngineBattleState battle) => GenerateRound(battle, out _);

    internal static EngineBattleState GenerateRound(EngineBattleState battle, out TurnOrderResult<ActorRef> generated)
    {
        if (battle.Definition.Initialization is not null) battle = BattleActivationRules.BeforeRound(battle);
        return GenerateQueue(battle, out generated);
    }

    internal static EngineBattleState GenerateQueue(EngineBattleState battle, out TurnOrderResult<ActorRef> generated)
    {
        generated = TurnOrderRules.Generate(battle.Actors.Select(a =>
            new TurnOrderCandidate<ActorRef>(a.Actor, a.ProcessingOrder, a.Position is not null, a.Hp, a.Agility, a.ExtraRoundAction)),
            (ushort)(battle.MainSeed >> 16));
        return battle.With(mainSeed: ((uint)generated.NextSeed << 16) | (battle.MainSeed & 0xFFFF),
            round: checked(battle.Round + 1), queue: generated.Slots, cursor: 0);
    }

    // An absent actor marks the source sentinel; negative AGI entries behind it do not run.
    internal static bool AtRoundEnd(EngineBattleState battle) =>
        AtRoundEnd(battle, battle.Cursor);

    internal static bool AtRoundEnd(EngineBattleState battle, int slot) =>
        slot >= battle.Queue.Count || battle.Queue[slot].Actor is null;

    internal static BattleActorState QueuedActor(EngineBattleState battle) =>
        battle.GetActor(battle.Queue[battle.Cursor].Actor!.Value);

    internal static EngineBattleState ConsumeEntry(EngineBattleState battle) =>
        battle.With(cursor: checked(battle.Cursor + 1));
}
