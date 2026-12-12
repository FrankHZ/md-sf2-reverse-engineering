using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

// Accepted modern clock: a step is one admitted common service, not a hardware interval.
internal static class ExplorationMusicRunner
{
    private static (Domain.Maps.MapId Map, int Area)? BoardContext(ActiveSessionState active, StoryState story) =>
        active is ActiveBattle { Battle.Definition.SourceMapRegion: { } region } &&
        story.EnteringBattle?.ResetAfterBonus is { } bonus ? (region.Map, bonus.BoardArea) : null;

    private static int Area(SessionSnapshot current) =>
        ExplorationViewContext.Require(current.Exploration!, current.Story.LogicalView).Area;

    // An external field input follows publication of the prior result: SessionAudio
    // has observed its final context before the input can start another program.
    // A changed context selects typed map music; a round trip to the old context may
    // leave explicit host music intact, so it cannot establish a default here.
    internal static SessionSnapshot AtFieldInput(ExplorationDefinition definition, SessionSnapshot current,
        List<SessionObservation> observations)
    {
        if (!current.CanWaitAtInput || current.Story.Music is not { HistoryBound: false } old) return current;
        int area = Area(current);
        var map = current.Exploration!.Map;
        if (old.Map == map && old.Area == area && !old.Battle) return current;
        if (definition.Visuals is not { } visuals || !visuals.Maps.TryGetValue(map, out var visual) ||
            area >= visual.Music.Count) throw new BattleRuleException("map-music-unavailable", "story.music", true);
        int command = visual.Music[area].Field;
        var selected = visuals.Audio.Where(pair => pair.Value.Command == command).ToArray();
        if (selected.Length != 1) throw new BattleRuleException("map-music-binding", "story.music", true);
        var music = new MusicProgress(current.ObservationSequence + 1, selected[0].Key, [], map, area, null);
        return ProgramRunner.Stop(ProgramRunner.Commit(current, current.Active,
            current.Story.Copy(current.Story.Cursor, current.Story.Wait, music: music), observations, "map-music-bound", music.Cue),
            current.StopReason);
    }

    internal static SessionSnapshot SelectFieldMusic(ExplorationDefinition definition, SessionSnapshot current,
        List<SessionObservation> observations)
    {
        if (definition.Visuals is not { } visuals || visuals.Audio.Count == 0) return current;
        var world = current.Exploration!;
        int area = Area(current);
        if (!visuals.Maps.TryGetValue(world.Map, out var map) || area >= map.Music.Count)
            throw new BattleRuleException("map-music-unavailable", "story.music", true);
        int command = map.Music[area].Field;
        if (command == 0) return current;
        var selected = visuals.Audio.Where(pair => pair.Value.Command == command).ToArray();
        if (selected.Length != 1) throw new BattleRuleException("map-music-binding", "story.music", true);
        var music = Request(definition, current, selected[0].Key, new(current.ObservationSequence + 1));
        return ProgramRunner.Commit(current, current.Active,
            current.Story.Copy(current.Story.Cursor, current.Story.Wait, music: music), observations,
            "field-map-music-selected", selected[0].Key);
    }

    internal static SessionSnapshot FinishMapInitialization(ExplorationDefinition definition, SessionSnapshot current,
        List<SessionObservation> observations)
    {
        var story = current.Story;
        if (story.Cursor is not null && story.Callers.Count > story.MapMusicReturnDepth!.Value) return current;
        if (story.Display!.Base != story.Display.Current)
        {
            // ExplorationLoop only requests map music on the automatic reveal branch.
            var selected = SelectFieldMusic(definition, current, observations);
            if (selected != current)
                return selected.WithStory(selected.Story.Copy(story.Cursor, clearMapMusicPending: true));
        }
        var context = ExplorationViewContext.Require(current.Exploration!, story.LogicalView);
        // Keep an unbound stack unbound at the destination. Field input must not
        // infer a default for a context whose existing playback was retained.
        var music = story.Music is { HistoryBound: false } unknown
            ? unknown with { Map = context.Map, Area = context.Area, Battle = false }
            : story.Music;
        current = ProgramRunner.Commit(current, current.Active, story.Copy(story.Cursor, music: music, clearMapMusicPending: true),
            observations, "field-map-music-retained");
        observations[^1] = observations[^1] with { RetainedFieldMusicContext = context };
        return current;
    }

    internal static MusicProgress? Request(ExplorationDefinition definition, SessionSnapshot current, string? cue, WaitToken token)
    {
        if (current.Story.Wait is MusicWait)
            throw new BattleRuleException("music-helper-interference", "program.music", true);
        if (cue is null || definition.Visuals is not { } visuals || !visuals.Audio.TryGetValue(cue, out var audio) || audio.Command >= 65)
            return current.Story.Music;
        var board = BoardContext(current.Active, current.Story);
        var selectedMap = board?.Map ?? current.Exploration!.Map;
        int area = board?.Area ?? Area(current);
        var old = current.Story.Music;
        bool battle = current.Story.SelectsBattleMusic;
        if (old is { HistoryBound: true } && old.Map == selectedMap && old.Area == area && old.Battle == battle)
        {
            if (old.Cue == cue) return old;
            return new(token.Value, cue, Array.AsReadOnly(new[] { old.Cue }.Concat(old.Previous).Take(9).ToArray()),
                old.Map, area, audio.ModernEndStep, Battle: battle);
        }
        if (old is not null)
            // Several context changes can occur before the host observes a result. Do not
            // infer that its map selection replaced the player, or revive an older stack.
            // This request establishes only the current cue; a later replacement can bind
            // finite progress and a known previous cue again.
            return new(token.Value, cue, Array.AsReadOnly(System.Array.Empty<string>()),
                selectedMap, area, null, Battle: battle);
        // The ordinary map music selection is typed content, also consumed by SessionAudio.
        string? previous = null;
        if (!current.Story.MapMusicPending && definition.Visuals!.Maps.TryGetValue(selectedMap, out var map) && area < map.Music.Count)
        {
            int command = current.Story.SelectsBattleMusic ? map.Music[area].Battle : map.Music[area].Field;
            previous = definition.Visuals.Audio.FirstOrDefault(pair => pair.Value.Command == command).Key;
        }
        return new(token.Value, cue, Array.AsReadOnly(previous is null || previous == cue ? [] : new[] { previous }),
            selectedMap, area, audio.ModernEndStep, Battle: battle);
    }

    internal static StoryState CarrySceneMusic(SessionSnapshot current, ExplorationState destination, StoryState bound)
    {
        if (bound.EnteringBattle is not null ||
            bound.Music is not { HistoryBound: true, Battle: false } music ||
            music.Map != current.Exploration!.Map || music.Area != Area(current))
            return bound;

        var context = ExplorationViewContext.Require(destination, bound.LogicalView);
        return bound.Copy(bound.Cursor, bound.Wait, music: music with { Map = context.Map, Area = context.Area });
    }

    // Ordinary changes can replace music at the adapter. Only music explicitly rebound
    // to the new context can carry its previous stack and completion state.
    internal static StoryState InvalidateContext(ActiveSessionState active, StoryState story)
    {
        if (story.Music is not { HistoryBound: true } music) return story;
        if (BoardContext(active, story) is { } board && music.Battle && music.Map == board.Map && music.Area == board.Area)
            return story;
        bool carry = story.MapMusicPending && story.Wait is not MusicWait;
        // Bonus selection keeps the party in ActiveExploration until board initialization,
        // but the farewell has already retired the field view and its entities.
        if (active is ActiveExploration exploration && story.EnteringBattle?.ResetAfterBonus is null &&
            music.Battle == story.SelectsBattleMusic &&
            (music.Map == exploration.World.Map || carry))
        {
            int area = ExplorationViewContext.Require(exploration.World, story.LogicalView).Area;
            if (music.Map == exploration.World.Map && music.Area == area) return story;
            if (carry) return story.Copy(story.Cursor, story.Wait, music: music with { Map = exploration.World.Map, Area = area });
        }
        if (story.Wait is MusicWait)
            throw new BattleRuleException("music-context-replaced", "story.music", true);
        return story.Copy(story.Cursor, story.Wait,
            music: music with { HistoryBound = false, EndStep = null, ActualDone = false, PreviousEligible = false });
    }

    internal static MusicWait Begin(SessionSnapshot current, WaitToken token)
    {
        ExplorationTextRunner.ValidateContext(current);
        var music = current.Story.Music;
        if (music?.EndStep is null || music.Previous.Count == 0)
            throw new BattleRuleException("field-music-progress-unbound", "program.presentation", true);
        ValidateContext(current, music);
        return new(token, music.Generation);
    }

    private static void ValidateContext(SessionSnapshot current, MusicProgress music)
    {
        var board = BoardContext(current.Active, current.Story);
        if (!music.HistoryBound || music.Map != (board?.Map ?? current.Exploration!.Map) || music.Area != (board?.Area ?? Area(current)) ||
            music.Battle != (current.Story.SelectsBattleMusic))
            throw new BattleRuleException("music-context-replaced", "story.music", true);
    }

    internal static SessionSnapshot BeforeService(SessionSnapshot current, List<SessionObservation> observations)
    {
        if (current.Story.TextSettings is null || current.Story.Music is not { EndStep: { } end } music) return current;
        ValidateContext(current, music);
        music = music with { Step = Math.Min(end, music.Step + 1) };
        ProgramWait? wait = current.Story.Wait;
        string kind = "music-step";
        if (wait is MusicWait helper)
        {
            if (helper.Generation != music.Generation || helper.LogicalDone)
                throw new BattleRuleException("music-helper-interference", "story.music", true);
            bool cleared = helper.Cleared || helper.Armed && music.Step == end;
            int elapsed = helper.Elapsed + 1;
            if (!helper.Armed) kind = "music-wait-armed";
            else if (cleared && !helper.Cleared) kind = "music-previous-eligible";
            wait = helper with { Armed = true, Cleared = cleared, Elapsed = elapsed,
                LogicalDone = cleared && elapsed % 3 == 0 };
            music = music with { PreviousEligible = cleared };
        }
        return ProgramRunner.Commit(current, current.Active, current.Story.Copy(current.Story.Cursor, wait, music: music),
            observations, kind, music.Cue);
    }

    internal static SessionSnapshot Finish(SessionSnapshot current, List<SessionObservation> observations) =>
        current.Story.Wait is MusicWait { LogicalDone: true } wait &&
            current.Story.Music is { } music && (music.ActualDone || music.DeliverySkipped) && music.Generation == wait.Generation
        ? ProgramRunner.Commit(current, current.Active,
            current.Story.Copy(current.Story.Cursor is { } cursor ? ProgramRunner.Next(cursor) : null),
            observations, "music-wait-returned", music.Cue) : current;

    internal static MusicProgress Previous(ExplorationDefinition definition, SessionSnapshot current, WaitToken token)
    {
        var music = current.Story.Music;
        // Direct $FB consumes the live history. SoundWait holds the program at its own cursor
        // until both completion gates pass, before a subsequent PreviousMusic can run.
        if (music is null || music.Previous.Count == 0)
            throw new BattleRuleException("music-previous-unavailable", "program.music", true);
        ValidateContext(current, music);
        string cue = music.Previous[0];
        return new(token.Value, cue, Array.AsReadOnly(music.Previous.Skip(1).ToArray()), music.Map, music.Area,
            definition.Visuals!.Audio[cue].ModernEndStep, Battle: music.Battle);
    }
}
