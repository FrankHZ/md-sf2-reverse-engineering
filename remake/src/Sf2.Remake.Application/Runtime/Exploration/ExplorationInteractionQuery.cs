using Sf2.Remake.Application.Content.Scenarios;

namespace Sf2.Remake.Application.Runtime.Exploration;

// The same candidate and event predicate serves the hint and the committing command.
internal static class ExplorationInteractionQuery
{
    internal static EntityRef? Query(SessionSnapshot current, ScenarioDefinition definition) => Query(current, definition, out _);

    internal static EntityRef? Query(SessionSnapshot current, ScenarioDefinition definition, out bool isCaravan)
    {
        isCaravan = false;
        if (!current.CanWaitAtInput || current.Exploration is not { } world || world.Definition.InputProgram is not null)
            return null;
        if (definition.Exploration?.Programs.ContainsKey(CaravanPrograms.Service) == true && CaravanRuntime.ServiceTarget(current) is { } caravan)
        { isCaravan = true; return caravan; }
        var events = LiveEvents(definition, current);
        foreach (var entity in world.AllEntities.OrderBy(entity => entity.Slot))
            if (entity.Entity != world.Player && InReach(current, entity.Entity) && FindEvent(events, current.Story.Flags, entity.Entity)?.Program is not null)
                return entity.Entity;
        return null;
    }

    internal static bool InReach(SessionSnapshot current, EntityRef target)
    {
        var world = current.Exploration!;
        if (target == world.Player || !world.Entities.TryGetValue(target, out var entity) || !entity.Visible || world.CurrentEntities.Contains(entity.Slot)) return false;
        var player = world.PlayerEntity;
        var offset = (player.Motion.Facing & 3) switch { 0 => (384, 0), 1 => (0, -384), 2 => (-384, 0), _ => (0, 384) };
        int x = player.Motion.X, y = player.Motion.Y;
        // GetActivatedEntity skips any consecutive desk/counter blocks, then scans
        // physical entities within one tile (strictly), excluding slots in the current exploration list.
        for (int cell = 0; cell < 64; cell++)
        {
            x += offset.Item1; y += offset.Item2;
            if (x < 0 || y < 0 || x >= 64 * 384 || y >= 64 * 384) return false;
            if ((world.Layout[x / 384, y / 384] & 0x3C00) != 0x2800)
                return Math.Abs(entity.Motion.X - x) + Math.Abs(entity.Motion.Y - y) < 384;
        }
        return false;
    }

    internal static ExplorationEvent? Event(ScenarioDefinition definition, SessionSnapshot current, EntityRef target) =>
        FindEvent(LiveEvents(definition, current), current.Story.Flags, target);

    private static IReadOnlyList<ExplorationEvent> LiveEvents(ScenarioDefinition definition, SessionSnapshot current)
    {
        // The live setup picks the entity callback. Physical actors and the working
        // map still belong to the loaded visit and to explicit scene commands.
        var loaded = current.Exploration!.Definition;
        var source = definition.Exploration!.Maps[loaded.Map];
        var selected = source.SelectedSetup(current.Story.Flags);
        if (selected is null || selected == loaded.Body.Setup) return loaded.Events;
        if (selected == source.Body.Setup) return source.Events;
        // Some admitted maps name future setups whose tables have yet to be admitted.
        return source.Setups.TryGetValue(selected, out var setup) ? setup.Events : loaded.Events;
    }

    private static ExplorationEvent? FindEvent(IReadOnlyList<ExplorationEvent> events,
        IReadOnlyList<int> flags, EntityRef target) =>
        events.FirstOrDefault(entry => entry.Kind == ExplorationEventKind.Interact &&
            (entry.Entity is null || entry.Entity == target) && (entry.RequiredFlag is null ||
                flags.Contains(entry.RequiredFlag.Value) == entry.RequiredFlagValue));
}
