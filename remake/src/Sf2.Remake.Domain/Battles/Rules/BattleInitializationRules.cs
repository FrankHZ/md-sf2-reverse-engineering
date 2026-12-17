using Sf2.Remake.Domain.Gameplay.Sf2;

namespace Sf2.Remake.Domain.Battles;

internal static class BattleInitializationRules
{
    internal static void Validate(BattleDefinition definition, BattleStartInput start)
    {
        var policy = start.NewBattle;
        Require(policy is null || definition.Initialization is not null, "initialization-policy", "start.newBattle");
        if (definition.Initialization is not null)
        {
            BattleActivationRules.Validate(definition);
            BattleSpawnRules.Validate(definition, start);
            if (policy is null)
                foreach (var deployment in definition.Deployments)
                {
                    var input = start.Actors.Single(a => a.Actor == deployment.Actor);
                    Require(input.Initialized is not null && input.ActivationWord is not null &&
                        ((input.ActivationWord.Value >> 8) & 15) == deployment.Initialization!.SpawnMode,
                        "controlled-initialization", "start.actors.initialization");
                }
        }
        if (policy is null) return;
        Require(Enum.IsDefined(policy.Origin), "start-origin", "start.newBattle");
        Require(Enum.IsDefined(policy.EnemyTargeting) &&
            (policy.Origin == BattleStartOrigin.NewGame || policy.EnemyTargeting == EnemyTargeting.Normal),
            "enemy-targeting", "start.newBattle.enemyTargeting", true);
        if (policy.Origin == BattleStartOrigin.Controlled)
            Require(!string.IsNullOrWhiteSpace(policy.Declaration) && !string.IsNullOrWhiteSpace(policy.EvidenceOwner) &&
                !string.IsNullOrWhiteSpace(policy.BridgeBoundary), "controlled-provenance", "start.newBattle");
        else
            Require(!policy.SkipIntro && policy.BeforeBattleRouted && string.IsNullOrEmpty(policy.BridgeBoundary),
                "new-game-battle-route", "start.newBattle");
        Require((policy.SkipIntro || policy.BeforeBattleRouted) && (policy.RefreshCarriedParty ? policy.BeforeBattleRouted && !policy.AlreadyRefreshedAllies && !policy.RosterOnly :
                policy.AlreadyRefreshedAllies && policy.RosterOnly),
            "new-battle-policy", "start.newBattle", true);
        Require(policy.Difficulty == 0, "difficulty", "start.newBattle.difficulty", true);
        Require(!policy.AllyAutoBattle && !policy.OpponentControl,
            "control-mode", "start.newBattle.control", true);
        BattleActivationRules.Validate(definition);
        foreach (var deployment in definition.Deployments)
        {
            var source = deployment.Initialization;
            Require(source is not null, "missing-deployment-initialization", "placements.initialization");
            Require((deployment.Faction == BattleFaction.Enemy) == (source!.EnemyBaseAiWord is not null),
                "enemy-initialization", "placements.initialization");
            Require(deployment.Definition.SourceLoadout is { } loadout && loadout.Items.Count == 4 && loadout.Spells.Count == 4 &&
                loadout.Items.All(word => word <= 255), "source-loadout", "actors.loadout");
            Require(Enum.IsDefined(deployment.Definition.Mover), "movement-profile", "actors.mover", true);
            if (deployment.Faction == BattleFaction.Enemy)
            {
                _ = EnemyAttack(deployment.Definition.Attack, policy.EnemyTargeting);
                // Ordinary weapons have only the admitted ATT contribution. Other equipped
                // effects remain unsupported; placement Herb keeps its existing inert semantics.
                Require(deployment.Definition.SourceLoadout!.Items.All(word => BattleEquipment.OrdinaryItem(deployment.Definition, word, allowHerb: true)),
                    "enemy-equipment-refresh", "actors.loadout", true);
            }
        }
        foreach (var input in start.Actors)
        {
            var row = definition.Deployments.Single(d => d.Actor == input.Actor);
            if (RetainedEnemySlot.Skips(definition, start, row)) continue;
            bool ally = definition.Deployments.Any(row => row.Actor == input.Actor && row.Faction == BattleFaction.Ally);
            bool sleepingCasualty = ally && input.Hp == 0 && (input.Status & ~0xC0) == 0;
            bool muddledCarry = ally && MuddleRules.Present(input.Status) && SilenceRules.SupportedInBattle(input.Status);
            Require((input.Status & ~7) == 0 || sleepingCasualty || muddledCarry ||
                policy.RefreshCarriedParty && ally && SilenceRules.SupportedInBattle(input.Status),
                "new-battle-status-refresh", "start.actors.status", true);
            Require(input.PositionOverride is null, "initialization-placement-override", "start.actors.positionOverride", true);
        }
    }

    internal static bool Recoverable(BattleDeploymentDefinition row, ushort hp) =>
        hp > 0 || row.Initialization?.AllyPartyMember is 7 or 28;

    internal static IEnumerable<BattleDeploymentDefinition> Deployments(BattleDefinition definition, BattleStartInput start)
    {
        var formation = definition.Initialization?.AllyFormation;
        var active = start.ActiveAllies;
        if (active is null)
        {
            if (start.NewBattle is null || formation is null) return definition.Deployments;
            active = definition.Deployments.Where(row => row.Faction == BattleFaction.Ally).Select(row => row.Actor).ToArray();
        }
        Require(formation is not null && active.Count <= formation.Count, "ally-formation", "start.activeAllies", true);
        var inputs = start.Actors.ToDictionary(actor => actor.Actor);
        var positions = active.Where(actor => Recoverable(definition.Deployments.Single(row => row.Actor == actor), inputs[actor].Hp))
            .Select((actor, index) => (actor, position: formation![index])).ToDictionary(row => row.actor, row => row.position);
        return definition.Deployments.Select(deployment => positions.TryGetValue(deployment.Actor, out var position)
            ? deployment with { Position = position } : deployment);
    }

    internal static BattleActorState RecoverAlly(BattleActorState actor)
    {
        if (!actor.IsAlly || !Recoverable(actor.Deployment, actor.Hp)) return actor;
        return actor.With(hp: actor.MaxHp, mp: actor.MaxMp, status: (ushort)(actor.Status & 7),
            attack: BattleEquipment.Attack(actor.Definition, actor.Progress is null ? null : actor.Progress with { CurrentStats = null },
                actor.SourceLoadout, 0), refreshStats: true);
    }

    internal static EngineBattleState Initialize(EngineBattleState before, BattleStartInput start)
    {
        var policy = before.StartPolicy!;
        var actors = before.Actors.Select(actor =>
        {
            if (RetainedEnemySlot.Skips(before.Definition, start, actor.Deployment)) return actor;
            if (!actor.IsAlly && actor.Deployment.Initialization!.SpawnMode >= 2)
            {
                // Fresh hidden slots skip InitializeEnemyStats, including its inventory copy.
                var carried = start.Actors.Single(input => input.Actor == actor.Actor).SourceLoadout;
                return actor.With(hp: 0, initialized: false, clearPosition: true,
                    sourceLoadout: carried ?? new([127, 127, 127, 127], [63, 63, 63, 63]),
                    activationWord: (ushort)(actor.Deployment.Initialization.SpawnMode << 8));
            }
            if (policy.RefreshCarriedParty && actor.IsAlly)
            {
                var refreshed = RecoverAlly(actor);
                return refreshed.With(clearPosition: !Recoverable(actor.Deployment, actor.Hp) ||
                    start.ActiveAllies is { } active && !active.Contains(actor.Actor),
                    position: actor.Deployment.Position);
            }
            bool heal = !actor.IsAlly || Recoverable(actor.Deployment, actor.Hp);
            bool placed = !actor.IsAlly || (heal && (start.ActiveAllies is null || start.ActiveAllies.Contains(actor.Actor)));
            var progress = actor.Progress;
            if (heal && progress?.CurrentStats is not null) progress = progress with { CurrentStats = null };
            // A recovered ally rebuilds ATT from the same cleared status as DEF and AGI.
            return new BattleActorState(actor.Deployment,
                heal ? actor.MaxHp : actor.Hp, heal ? actor.MaxMp : actor.Mp, actor.Exp, placed ? actor.Deployment.Position : null,
                actor.Kills, actor.Defeats, attack: actor.IsAlly ? (heal ? null : actor.Attack) : EquippedEnemyAttack(
                    actor.Definition, actor.SourceLoadout, policy.EnemyTargeting),
                superBase: !actor.IsAlly && actor.ProcessingOrder == 143 && policy.EnemyTargeting == EnemyTargeting.Super,
                status: actor.IsAlly && heal ? (ushort)(actor.Status & 7) : actor.Status,
                activationWord: actor.IsAlly ? actor.ActivationWord : InitialActivationWord(actor.Deployment.Initialization!), progress: progress, sourceLoadout: actor.SourceLoadout);
        });
        return before.With(actors: actors, regions: new(new bool[16], 0));
    }

    // A second pass reads the byte already truncated by the first pass.
    internal static byte EnemyAttack(byte sourceAttack, EnemyTargeting choice)
    {
        int adjusted = AdjustedAttack(sourceAttack, choice);
        Require(adjusted <= byte.MaxValue, "enemy-attack-domain", "actors.attack", true);
        return (byte)adjusted;
    }

    private static int AdjustedAttack(byte sourceAttack, EnemyTargeting choice)
    {
        int first = sourceAttack + sourceAttack / 4;
        return choice == EnemyTargeting.Super ? first + first / 4 : first;
    }

    internal static byte EquippedEnemyAttack(BattleActorDefinition definition, BattleSourceLoadout? loadout,
        EnemyTargeting choice)
    {
        byte attack = EnemyAttack(definition.Attack, choice);
        return definition.Equipment is null ? attack : BattleEquipment.EffectiveAttack(attack, 0, definition, loadout);
    }

    internal static bool SupportsEnemyAttack(IEnumerable<BattleDefinition> encounters, EnemyTargeting choice)
    {
        if (choice != EnemyTargeting.Super) return true;
        foreach (var enemy in encounters.SelectMany(e => e.Deployments).Where(d => d.Faction == BattleFaction.Enemy))
        {
            if (AdjustedAttack(enemy.Definition.Attack, choice) > byte.MaxValue ||
                enemy.Replacements?.Values.Any(r => AdjustedAttack(r.Definition.Attack, choice) > byte.MaxValue) == true)
                return false;
        }
        return true;
    }

    internal static ushort InitialActivationWord(BattleDeploymentInitialization source) =>
        (ushort)((source.EnemyBaseAiWord!.Value & 0xF000) | ((source.SpawnMode & 15) << 8) | source.Filler);
    private static void Require(bool condition, string code, string field, bool unsupported = false)
    { if (!condition) throw new BattleRuleException(code, field, unsupported); }
}
