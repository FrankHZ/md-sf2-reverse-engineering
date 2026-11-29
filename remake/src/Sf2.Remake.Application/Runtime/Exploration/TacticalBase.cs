using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class TacticalBase
{
    internal static ExplorationState Initialize(ExplorationState world, IReadOnlyList<int> flags,
        MapPartyFlagLayout membership, InitializeTacticalBase instruction, long request)
    {
        var party = MapPartyMembership.Rebuild(flags, membership);
        var active = party.Active.Where(member => member != 0).ToArray();
        if (active.Length > instruction.ActivePositions.Count || world.Population is null ||
            world.AllEntities.Any(entity => entity.Follower is not null))
            throw new BattleRuleException("tactical-base-population", "program.entities", true);
        var entities = world.AllEntities.ToDictionary(entity => entity.Slot);
        for (int member = 1; member < membership.MemberCount; member++)
        {
            var reference = SceneEntities.Reference(member);
            if (!world.TryResolveEntity(reference, out var entity) || entity.Entity != reference)
                throw new BattleRuleException("tactical-base-member", "program.entities", true);
            if (!party.Joined.Contains(member))
            {
                entities[entity.Slot] = entity with { Visible = false, Actions = null, ActionSource = null, ActionCursor = 0,
                    Motion = entity.Motion with { X = 0x5E80, Y = 0x5E80, XDestination = 0x5E80, YDestination = 0x5E80, Facing = 3 },
                    WaitingForMotion = false };
                continue;
            }
            var actor = world.Party.Actors.FirstOrDefault(actor => actor.Actor.Value == $"ally-{member}")
                ?? throw new BattleRuleException("tactical-base-party-member", "program.entities", true);
            int sprite = actor.Hp == 0 ? instruction.DeadSprite
                : SceneEntities.ResolveAllySprite(world.Population, flags, member, member, world.Party);
            int seat = Array.IndexOf(active, member);
            if (seat >= 0)
            {
                var position = instruction.ActivePositions[seat];
                short x = checked((short)(position.X * 384)), y = checked((short)(position.Y * 384));
                entity = entity with { Motion = entity.Motion with { X = x, Y = y,
                    XDestination = x, YDestination = y, Facing = 3 },
                    Actions = null, ActionSource = null, ActionCursor = 0, WaitingForMotion = false };
            }
            entities[entity.Slot] = entity with { Sprite = sprite, SpriteRequest = Math.Max(request, checked(entity.SpriteRequest + 1)),
                WaitingForSprite = true };
        }
        return world.WithEntities(entities.Values.OrderBy(entity => entity.Slot));
    }
}
