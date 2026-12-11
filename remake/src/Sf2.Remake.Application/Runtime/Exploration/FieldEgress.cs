using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay.Sf2;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class FieldEgress
{
    private const string GransealSetup = "ms-map3-flag506";
    private static readonly FieldReturnAnchor GransealChurch = new(new("map-3"), new(32, 13), 1);
    private static readonly FieldReturnAnchor GalamChurch = new(new("map-16"), new(27, 7), 1);

    internal static StoryState? RecordAtChurch(ScenarioDefinition definition, ExplorationState field, StoryState story)
    {
        // These settled visits have no Church caller.
        if (field.Map.Value is "map-43" or "map-19" or "map-20" or "map-21" or "map-40" or "map-57" or "map-60" or "map-58") return null;
        var map = definition.Exploration!.Maps[field.Map];
        var point = map.ChurchSavepoint;
        if (field.Map == GransealChurch.Map && map.Setup?.FlagAlternatives.Any(row => row.Setup.Value == GransealSetup) == true)
        {
            // The source refuge also serves earlier battle returns. Only this visit changes Record.
            if (story.Flags.Contains(640) || map.SelectedSetup(story.Flags) is not { Value: GransealSetup } selected ||
                !map.Setups.ContainsKey(selected)) return story;
            if (point != GransealChurch) return null;
        }
        if (field.Map == GalamChurch.Map && point != GalamChurch) return null;
        if (point is null) return story;
        return story.Copy(story.Cursor, story.Wait, flags: story.Flags.Append(399).Distinct().Order().ToArray(),
            egressMap: point.Map);
    }

    internal static (FieldEgressDefinition Capability, FieldReturnAnchor Anchor) RequireRoute(
        ScenarioDefinition definition, SessionSnapshot current)
    {
        var world = current.Exploration!;
        var capability = definition.FieldPreparation!.Egress;
        if (capability is null || !capability.Maps.Contains(world.Map) ||
            world.TravelMode is not (FieldTravelMode.Walking or FieldTravelMode.Raft or FieldTravelMode.Caravan))
            throw new BattleRuleException("field-egress-context", "field.egress", true);
        var flags = current.Story.Flags;
        FieldReturnAnchor anchor;
        if (!flags.Contains(399))
            anchor = new(GransealChurch.Map, new(56, 3), 3);
        else if (current.Story.EgressMap is { } live)
            anchor = Sf2OutcomeReturnPolicy.FindEgress(definition, live) ?? new(live, new(1, 1), 1);
        else
            throw new BattleRuleException("egress-map", "story.egressMap", true);

        // MainLoop applies SwitchMap after GetSavepointForMap, keeping the requested pose.
        var map = anchor.Map.Value switch
        {
            "map-3" when flags.Contains(640) => new MapId("map-4"),
            "map-71" when flags.Contains(530) => new MapId("map-78"),
            "map-58" when flags.Contains(999) => new MapId("map-59"),
            _ => anchor.Map,
        };
        if (!definition.Exploration!.Maps.ContainsKey(map))
            throw new BattleRuleException("egress-map", "story.egressMap", true);
        return (capability, anchor with { Map = map });
    }

    internal static (ActiveExploration Active, StoryState Story) PrepareReturn(
        ScenarioDefinition definition, ExplorationState world, StoryState story, MapId destination)
    {
        // None of the three SwitchMap substitutions changes the selected raft-reset row.
        if (story.Flags.Contains(399) && story.Flags.Contains(64))
        {
            var berth = Sf2OutcomeReturnPolicy.ResetRaft(destination);
            if (!definition.Exploration!.Maps.ContainsKey(berth.Map))
                throw new BattleRuleException("field-egress-raft-berth", "story.raft", true);
            story = story.Copy(story.Cursor, raft: berth);
        }
        return (new ActiveExploration(world.WithTravelMode(FieldTravelMode.Walking)), story);
    }

    internal static SessionResult Begin(ScenarioDefinition definition, SessionSnapshot current, ActorRef caster,
        BattleStartInput paid, SessionRules rules)
    {
        var world = current.Exploration!;
        var (capability, anchor) = RequireRoute(definition, current);
        var warp = new ExplorationEvent(ExplorationEventKind.Warp, null, null, null, null,
            anchor.Map, anchor.Position, anchor.Facing);
        // Validate the recovered walking destination and its berth before publishing payment.
        var recovered = OutcomeReturnRules.Heal(rules.OutcomeReturn, definition, paid, all: false, sourceEntry: true);
        var (landing, preview) = PrepareReturn(definition, world.WithParty(recovered), current.Story, anchor.Map);
        MapTransfer.Validate(definition, current.WithStory(preview), landing.World, warp, rules);
        if (!definition.Exploration!.Programs.ContainsKey(capability.Program.Program))
            throw new BattleRuleException("field-egress-program", "field.egress", true);
        List<SessionObservation> observations = [];
        var story = current.Story.Copy(capability.Program, callers: [],
            scriptWarp: new(anchor.Map, anchor.Position, anchor.Facing, MapLoadMode.Rebuild),
            continuation: ProgramContinuation.FieldInput);
        current = ProgramRunner.Commit(current, new ActiveExploration(world.WithParty(paid)), story,
            observations, "field-egress-paid", caster.Value);
        return ProgramRunner.Run(definition, current, observations, rules);
    }
}

// The field escape alone clears the vehicle register before its queued rebuild.
internal sealed record PrepareFieldEgressWarp : StoryInstruction;
