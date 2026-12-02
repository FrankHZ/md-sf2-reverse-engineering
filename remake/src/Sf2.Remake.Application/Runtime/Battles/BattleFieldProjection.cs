using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Battles;

// Read-only combat projection shared by the entry and defeated-program owners.
// Each caller retains its own completion/resource contract.
internal sealed record BattleFieldProjection(ExplorationState Shell, List<ExplorationEntity> Entities,
    MapPosition LeaderPosition)
{
    internal static BattleFieldProjection Build(ScenarioDefinition definition, SessionSnapshot current,
        ExplorationMapDefinition map, FieldPlayerBinding binding, MapPosition origin, string context)
    {
        var battle = current.Battle;
        var leader = battle.Definition.Outcome is { } outcome
            ? battle.Actors.SingleOrDefault(a => a.Actor == outcome.Leader) : null;
        if (leader is not { IsAlly: true, Hp: > 0, Position: not null })
            throw new BattleRuleException(context + "-leader", "battle.outcome.leader", true);
        var party = new BattleStartInput(battle.Definition.Encounter,
            battle.Actors.Where(a => a.IsAlly).Select(a => new BattleActorStartInput(a.Actor, a.Hp, a.Mp,
                a.Exp, a.Kills, a.Defeats, a.Status, null, a.Progress, a.SourceLoadout, a.ActivationWord, a.Initialized))
                .Concat(binding.RetainedAllies ?? []), battle.MainSeed, battle.ThinkingSeed, battle.Gold,
            battle.StartPolicy, itemCustody: battle.ItemCustody,
            retainedEnemy143: RetainedEnemySlot.Capture(battle, binding.RetainedEnemy143));
        MapPosition MapPoint(MapPosition p) => new(p.X + origin.X, p.Y + origin.Y);
        var leaderPosition = MapPoint(leader.Position);
        var shell = MapTransfer.Build(map, binding.Player, leaderPosition, 3, binding.Speed, party,
            current.Story.Flags, sourcePlacement: true);
        var field = definition.ScenesFor(battle.Definition)?.FieldDeath;
        var entities = new List<ExplorationEntity>();
        foreach (var actor in battle.Actors.Where(a => a.Position is not null))
        {
            int sourceSlot = actor.IsAlly ? actor.Deployment.Initialization?.AllyPartyMember ?? actor.ProcessingOrder : actor.ProcessingOrder;
            if ((actor.IsAlly ? sourceSlot is < 0 or >= 30 : sourceSlot is < 128 or >= 160) ||
                entities.Any(e => e.Entity == Reference(sourceSlot)))
                throw new BattleRuleException(context + "-source-slot", "battle.actors", true);
            int sprite;
            if (actor.IsAlly) sprite = SceneEntities.ResolveAllySprite(shell.Population!, current.Story.Flags, sourceSlot, sourceSlot, party);
            else if (field is null || !field.EnemySprites.TryGetValue(actor.Actor, out sprite))
                throw new BattleRuleException(context + "-field-sprite", "battleScenes.fieldDeath", true);
            entities.Add(Entity(sourceSlot, MapPoint(actor.Position!), sprite, entities.Count));
        }
        return new(shell, entities, leaderPosition);
    }

    internal ExplorationState Assemble(EntityRef playerReference, EntityRef leaderReference)
    {
        var player = Entities.Single(e => e.Entity == leaderReference);
        var aliases = Enumerable.Range(0, 64).ToDictionary(i => Reference(i < 32 ? i : i + 96), _ => player.Slot);
        foreach (var entity in Entities) aliases[entity.Entity] = entity.Slot;
        aliases[playerReference] = player.Slot;
        return new ExplorationState(Shell.Definition, Shell.Layout, playerReference, Entities, Shell.Party,
            aliases: aliases, population: Shell.Population);
    }

    internal static EntityRef Reference(int slot) => new("entity-" + slot.ToString(System.Globalization.CultureInfo.InvariantCulture));
    internal static ExplorationEntity Entity(int sourceSlot, MapPosition point, int sprite, int physicalSlot) =>
        new(Reference(sourceSlot), EntityMotionState.At(point, 3, 32) with { FlagsA = 0xE0 }, true, Slot: physicalSlot, Sprite: sprite);
}
