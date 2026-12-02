using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class NazcaCrew
{
    internal static readonly EntityActionProgram Idle = new([new IdleEntityAction()]);

    internal static ExplorationState Initialize(ExplorationState world, IReadOnlyList<int> flags,
        MapPartyFlagLayout? membership, ProgramLocation source)
    {
        if (membership is not { MemberCount: 30, JoinedStart: 0 } ||
            world.Population is not { AllyCount: 30, NonAllyStart: 128, Followers.Count: 0 } ||
            world.AllEntities.Any(entity => entity.Follower is not null))
            throw new BattleRuleException("nazca-crew-population", "program.entities", true);
        // The source walks physical records 1..29, not a filtered active-party list.
        var entities = world.AllEntities.ToDictionary(entity => entity.Slot);
        for (int member = 1; member < 30; member++)
        {
            var reference = SceneEntities.Reference(member);
            if (!world.TryResolveEntity(reference, out var entity) || entity.Entity != reference || entity.Slot != member)
                throw new BattleRuleException("nazca-crew-member", "program.entities", true);
            if (flags.Contains(member)) continue;
            entities[member] = entity with
            {
                Motion = entity.Motion with { X = 0x5E80, Y = 0x5E80, XDestination = 0x5E80, YDestination = 0x5E80, Facing = 3 },
                Actions = Idle, ActionSource = new ProgramEntityActions(source), ActionCursor = 0, WaitingForMotion = false,
            };
        }
        // No visibility, sprite, alias, membership or resource change. A later living
        // unjoined Zynk can be repositioned by the caller without needing to unhide him.
        return world.WithEntities(entities.Values.OrderBy(entity => entity.Slot));
    }
}
