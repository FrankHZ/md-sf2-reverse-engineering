using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class FollowerMotion
{
    // Retained-population arrivals rebase the live physical chain at the new entrance.
    // A parked slot can still hold a dormant link, and a listed slot can be scene-owned.
    internal static ExplorationState Arrive(ExplorationState world, MapPosition position, byte facing)
    {
        int playerSlot = world.PlayerEntity.Slot;
        var party = new HashSet<int> { playerSlot };
        bool added;
        do
        {
            added = false;
            foreach (var entity in world.AllEntities)
                if (world.CurrentEntities.Contains(entity.Slot) &&
                    ArrivalLeader(entity) is { } leader && party.Contains(leader))
                    added |= party.Add(entity.Slot);
        } while (added);
        return world.WithEntities(world.AllEntities.Select(entity => party.Contains(entity.Slot) ? Rebase(entity) : entity));

        ExplorationEntity Rebase(ExplorationEntity entity)
        {
            bool isPlayer = entity.Slot == playerSlot;
            var motion = entity.Motion with
            {
                X = (short)(position.X * 384), Y = (short)(position.Y * 384),
                XDestination = (short)(position.X * 384), YDestination = (short)(position.Y * 384),
                XVelocity = 0, YVelocity = 0, XTravel = 0, YTravel = 0, WaitTimer = 0,
                Facing = isPlayer ? facing : entity.Motion.Facing,
            };
            // Vehicle landing installs a continuing action program. Rebase its motion
            // without restarting the program or discarding its current wait/jump phase.
            if (!isPlayer && entity.Actions is not null) return entity with { Motion = motion };
            return entity with { Motion = motion, Actions = null, ActionSource = null, ActionCursor = 0, WaitingForMotion = false };
        }
    }

    private static int? ArrivalLeader(ExplorationEntity entity) => entity switch
    {
        { Actions: null, Follower: { } follow } => follow.LeaderSlot,
        // Only the vehicle formation producer owns these loops. A scene can run
        // FollowPhysical temporarily without joining the party's arrival chain.
        { Actions: not null, ActionSource: CaravanFollowerActions source } =>
            CaravanPrograms.Formation(source.Order, source.Overworld).Leader,
        _ => null,
    };

    // AddFollower installs a copy of eas_Follower1 with a physical leader slot and pixel offsets.
    internal static ExplorationEntity Install(ExplorationEntity entity, int leaderSlot, int x, int y, bool waitForDestination = true) => entity with
    {
        Follower = new(leaderSlot, x, y, waitForDestination), Actions = null, ActionSource = null, ActionCursor = 0, WaitingForMotion = false,
        Motion = entity.Motion with { XSpeed = 32, YSpeed = 32, XAcceleration = 0, YAcceleration = 0,
            FlagsA = (byte)((entity.Motion.FlagsA & 0x10) | 0x60), WaitTimer = 0 },
    };

    internal static ExplorationEntity Tick(ExplorationEntity entity, IReadOnlyDictionary<int, ExplorationEntity> slots,
        ExplorationState world, bool inBattle = false)
    {
        if (entity.Follower is not { } follow || entity.Actions is not null || (follow.WaitForDestination && entity.Motion.IsMoving)) return entity;
        var target = slots[follow.LeaderSlot];
        // Older settled visits can still link to a slot parked by Hide.
        if (!target.Visible && target.Motion.X >= 0x7000) return entity;
        var leader = target.Motion;
        return entity with { Motion = EntityMotion.Follow(entity.Motion, leader, follow.OffsetX, follow.OffsetY,
            (x, y) => FieldLayout.Word(world, leader, x, y, inBattle) is < 0xC000) };
    }
}
