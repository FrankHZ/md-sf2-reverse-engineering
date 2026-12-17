using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Persistence;

internal static class OpeningSave
{
    internal static SaveCompatibility FieldCompatibility(ScenarioDefinition definition, SessionRules rules)
    {
        var source = definition.Exploration?.Provenance;
        if (definition.SaveRecipeRevision is not { } revision || source is null || rules.Identity != "sf2")
            throw new BattleRuleException("save-profile-unavailable", "save.profile", true);
        string profile = source.Composition is null ? SaveCompatibility.LegacyProfile : SaveCompatibility.ComposedProfile;
        return new(profile, definition.Package, definition.Exploration!.GameplayRevision, rules.Identity, 1, revision,
            source.Repository, source.Commit, source.RomSha256) { Composition = source.Composition };
    }

    internal static void RequireCompatibility(SaveCompatibility actual, SaveCompatibility expected, string mismatch,
        string mismatchField = "save.compatibility")
    {
        if (actual == expected) return;
        if (actual.Composition != expected.Composition)
            throw new BattleRuleException("save-composition-mismatch", "save.compatibility.composition");
        if (actual.RecipeRevision >= 1 && actual.RecipeRevision < expected.RecipeRevision &&
            actual == (expected with { RecipeRevision = actual.RecipeRevision }))
            throw new BattleRuleException("save-version", "save.compatibility", true);
        throw new BattleRuleException(mismatch, mismatchField);
    }

    private static void RequireLanding(ExplorationState world)
    {
        var player = world.PlayerEntity;
        if (world.Quake != 0 || world.TravelMode != FieldTravelMode.Walking ||
            player.Motion.X % 384 != 0 || player.Motion.Y % 384 != 0 ||
            !world.Definition.Traversal.IsWithinActiveArea(player.Position) ||
            FieldLayout.Word(world, player.Motion, player.Position.X, player.Position.Y) is not < 0xC000)
            throw new BattleRuleException("save-player-unsettled", "save.boundary");
        if (player.Motion.Layer is not (0 or 2)) throw new BattleRuleException("save-player-layer", "save.boundary");
    }

    internal static SessionResult ObserveMusic(ScenarioDefinition definition, SessionSnapshot current, ObserveFieldMusic observed)
    {
        try
        {
            if (!SettledFieldSnapshot.HasStableControl(current))
                throw new BattleRuleException("save-busy", "save.boundary");
            var world = current.Exploration!;
            RequireLanding(world);
            int area = ExplorationViewContext.Require(world, current.Story.LogicalView).Area;
            var visuals = definition.Exploration!.Visuals;
            if (observed.Map != world.Map || observed.Area != area || observed.Music.Previous.Count > 9 || visuals is null ||
                !observed.Music.Previous.Prepend(observed.Music.Cue).All(cue => visuals.Audio.TryGetValue(cue, out var audio) && audio.Command < 65))
                throw new BattleRuleException("save-music-observation", "music");
            var old = current.Story.Music;
            if (old is { HistoryBound: true, Battle: false } && old.Map == world.Map && old.Area == area &&
                (old.Cue != observed.Music.Cue || !observed.Music.Previous.Take(old.Previous.Count).SequenceEqual(old.Previous)))
                throw new BattleRuleException("save-music-disagreement", "music");
            if (old is { HistoryBound: true, Battle: false } && old.Map == world.Map && old.Area == area &&
                old.Previous.SequenceEqual(observed.Music.Previous))
                return new(current, [], current.StopReason);
            var previous = Array.AsReadOnly(observed.Music.Previous.ToArray());
            var music = old is { HistoryBound: true, Battle: false } && old.Map == world.Map && old.Area == area
                ? old with { Previous = previous }
                : new MusicProgress(current.ObservationSequence + 1, observed.Music.Cue, previous, world.Map, area, null);
            // Recording native history never resets an already known live clock/completion state.
            // Fresh playback at step zero belongs exclusively to reconstruction.
            var snapshot = new SessionSnapshot(current.SessionId, current.Revision + 1, current.ObservationSequence + 1,
                current.Active, current.Story.Copy(null, music: music), current.StopReason);
            return new(snapshot, [new(snapshot.ObservationSequence, snapshot.Revision, "field-music-observed")], current.StopReason);
        }
        catch (BattleRuleException error)
        { return new(current, [], current.StopReason, new(SessionFailureKind.IllegalCommand, error.Code, error.Field, error.Code)); }
    }

    internal static OpeningSaveData CaptureNewGame(ScenarioDefinition definition, SessionSnapshot current, SessionRules rules)
    {
        var world = current.Exploration!;
        var story = current.Story;
        var player = world.PlayerEntity;
        if (current.Revision != 0 || story.Continuation != ProgramContinuation.MapLoaded ||
            story.Cursor != world.Definition.OnLoad || player.Motion.Layer != 0 || story.Raft is not null)
            throw new BattleRuleException("new-game-initial-boundary", "newGame");
        var carry = FieldPartySnapshot.Capture(definition, world.Party);
        if (!carry.MithrilOrders.IsEmpty || world.Party.ItemCustody!.Depot.Count != 0 ||
            story.StepCounter is null || story.EgressMap is null || story.TextSettings is null)
            throw new BattleRuleException("save-progress-unknown", "save.party");
        var music = Music(definition, current);
        return new(FieldCompatibility(definition, rules), OpeningSaveData.NewGameRecipe, world.Map.Value, player.Position.X, player.Position.Y,
            player.Motion.Facing, carry.Encounter, carry.Allies, carry.ActiveAllies,
            carry.MainSeed, carry.ThinkingSeed, carry.Gold, carry.OnceFlags, carry.Deals,
            Array.AsReadOnly(story.Flags.ToArray()), story.StepCounter.Value, story.EgressMap.Value, story.TextCursor,
            story.TextSettings with { }, story.Display!.Period, music, carry.Difficulty,
            carry.AllyAutoBattle, carry.OpponentControl)
        {
            EnemyTargeting = carry.EnemyTargeting,
            Names = new System.Collections.ObjectModel.ReadOnlyDictionary<string, string>(story.Names.ToDictionary(pair => pair.Key, pair => pair.Value))
        };
    }

    internal static SavedMusic Music(ScenarioDefinition definition, SessionSnapshot current)
    {
        var world = current.Exploration!;
        int area = ExplorationViewContext.Require(world, current.Story.LogicalView).Area;
        if (current.Story.Music is { HistoryBound: true, Battle: false } music && music.Map == world.Map && music.Area == area)
            return new(music.Cue, Array.AsReadOnly(music.Previous.ToArray()));
        if (current.Story.Music is { HistoryBound: false } unknown && unknown.Map == world.Map && unknown.Area == area && !unknown.Battle)
            throw new BattleRuleException("save-music-history-unknown", "save.music");
        // No explicit cue in this context: the host uses the admitted map music. Its older context
        // history is not live history and is not carried into the savepoint's new playback generation.
        var visuals = definition.Exploration!.Visuals;
        if (visuals is null || !visuals.Maps.TryGetValue(world.Map, out var map) || area >= map.Music.Count)
            throw new BattleRuleException("save-music-unknown", "save.music");
        var cues = visuals.Audio.Where(pair => pair.Value.Command == map.Music[area].Field).ToArray();
        if (cues.Length != 1) throw new BattleRuleException("save-music-unknown", "save.music");
        return new(cues[0].Key, Array.AsReadOnly(Array.Empty<string>()));
    }
}
