using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Persistence;

internal static class OpeningRestore
{
    internal static SessionResult Build(ScenarioDefinition definition, OpeningSaveData data, SessionRules rules)
    {
        Require(data.Recipe == OpeningSaveData.NewGameRecipe, "save-version");
        OpeningSave.RequireCompatibility(data.Compatibility, OpeningSave.FieldCompatibility(definition, rules), "save-incompatible");
        Require(data.Depot is { Count: 0 }, "save-initial-boundary");
        var carry = new FieldPartySnapshot(data.Encounter, data.Allies, data.ActiveAllies, data.MainSeed,
            data.ThinkingSeed, data.Gold, data.OnceFlags, data.Deals, new SavedDepot.Current(new([])), data.Difficulty,
            data.AllyAutoBattle, data.OpponentControl) { EnemyTargeting = data.EnemyTargeting };
        var party = carry.Rebuild(definition, data.Flags, data.Names);
        var visuals = definition.Exploration!.Visuals;
        Require(data.Music is { Previous.Count: 0, Cue: not null } && visuals is not null &&
            visuals.Audio.TryGetValue(data.Music.Cue, out var audio) && audio.Command < 65, "save-music-resource");
        var start = InitialStart(definition, data, party);
        _ = rules.Bind(definition.Encounters.Values, party.Actors);
        return ExplorationDispatcher.Start(definition, start, rules);
    }

    private static ExplorationStartInput InitialStart(ScenarioDefinition definition, OpeningSaveData data, BattleStartInput party)
    {
        if (data.Map != "map-3" || data.X != 56 || data.Y != 3 || data.Facing != 3 ||
            !data.Flags.Order().SequenceEqual(new[] { 0, 32, 80 }) || data.Gold != 0 || data.OnceFlags.Count != 0 || data.Deals.Count != 0 ||
            data.StepCounter != 0 || data.EgressMap is not ("map-0" or "map-3") || data.TextCursor != 0 || data.FadePeriod != 3 ||
            data.TextSettings != new ExplorationTextSettings(2, 0, 0) || data.Difficulty != 0 || data.AllyAutoBattle || data.OpponentControl ||
            !data.ActiveAllies.SequenceEqual(new[] { "ally-0" }) ||
            data.Allies.Any(ally => ally.Hp != ally.MaxHp || ally.Mp != ally.MaxMp || ally.Exp != 0 || ally.Kills != 0 ||
                ally.Defeats != 0 || ally.Status != 0 || ally.Absent) || data.Music.Previous.Count != 0)
            throw new BattleRuleException("save-initial-boundary", "save");
        var map = definition.Exploration!.Maps[new("map-3")];
        int area = map.Traversal.SelectActiveArea(new(56, 3))!.OneBasedRecordOrdinal - 1;
        if (definition.Exploration.Visuals!.Audio[data.Music.Cue].Command != definition.Exploration.Visuals.Maps[map.Map].Music[area].Field)
            throw new BattleRuleException("save-initial-music", "save");
        var palette = map.BasePalette!;
        return new(new("map-3"), new("entity-0"), new(56, 3), 3, 32, data.Flags, party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored), textSettings: data.TextSettings,
            stepCounter: 0, egressMap: new(data.EgressMap)) { Names = data.Names };
    }

    private static void Require(bool valid, string code)
    { if (!valid) throw new BattleRuleException(code, "save"); }
}
