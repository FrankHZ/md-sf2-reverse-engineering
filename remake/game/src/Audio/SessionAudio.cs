using Godot;
using Sf2.Remake.GodotAdapter.Observation;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.GodotAdapter.Audio;

// One owner for the session, independent of exploration/battle view lifetimes.
internal sealed partial class SessionAudio : IDisposable
{
    private readonly IReadOnlyDictionary<string, ExplorationAudio> _assets;
    private readonly IReadOnlyDictionary<MapId, ExplorationMapVisual> _maps;
    private readonly ExplorationDefinition? _definition;
    private (MapId Map, int Area, bool Battle)? _context;
    private readonly AudioStreamPlayer _music;
    private readonly Node _owner;
    private readonly ObservationCapture? _capture;
    private readonly List<SoundVoice> _sounds = [];
    private readonly Action _musicFinished;
    private bool _disposed;
    private readonly List<string> _history = [];
    private readonly List<AudioPlaybackReceipt> _receipts = [];
    private string? _soundCue;
    private long _sequence;
    private long _revision;
    private long _observedSequence;
    private long? _waitToken;
    private (string Cue, long? Generation)? _returnAfterPromotion;
    private string? _battlefieldMusic;
    private int _sceneMusic;
    private bool _fading;
    internal bool SelectMapMusic { get; init; } = true;
    private double _fadeProgress;
    internal long? MusicGeneration { get; private set; }
    internal SessionAudio(Node owner, ExplorationDefinition definition) : this(owner,
        definition.Visuals?.Audio ?? new Dictionary<string, ExplorationAudio>())
    {
        _definition = definition;
        _maps = definition.Visuals?.Maps ?? new Dictionary<MapId, ExplorationMapVisual>();
        if (definition.Provenance is not null && _assets.Count == 0) Error = "private-audio-required";
    }

    internal SessionAudio(Node owner, IReadOnlyDictionary<string, ExplorationAudio> assets)
    {
        _assets = assets;
        _maps = new Dictionary<MapId, ExplorationMapVisual>();
        _music = new AudioStreamPlayer { Name = "SessionMusic", Bus = SessionAudioBuses.Music };
        _owner = owner;
        _capture = ObservationCapture.Find(owner);
        owner.AddChild(_music);
        _musicFinished = () =>
        {
            if (_music.Playing || _entrySuppressed || _entryMusicConsumed) return;
            MusicFinished = true; Completions++; Record("finished", _music, MusicCue!);
            if (_returnAfterPromotion is not { } previous) return;
            try
            {
                Play(previous.Cue, remember: false);
                MusicGeneration = previous.Generation;
            }
            catch (InvalidOperationException error) { Error = error.Message; }
        };
        _music.Finished += _musicFinished;
    }

    internal void SetPaused(bool paused)
    {
        _music.StreamPaused = paused;
        foreach (var voice in _sounds) voice.Player.StreamPaused = paused;
    }

    internal string? Error { get; private set; }
    internal int Starts { get; private set; }
    internal int Stops { get; private set; }
    internal int Completions { get; private set; }
    private (Guid, WaitToken)? _bonusCue;
    internal string? MusicCue { get; private set; }
    internal bool MusicFinished { get; private set; }
    internal bool MusicPlaying => _music.Playing;
    internal double MusicPosition => _music.GetPlaybackPosition();
    internal int? TimerB { get; private set; }

    internal object ObserveState() => new
    {
        error = Error, sequence = _sequence, revision = _revision, waitToken = _waitToken,
        musicCue = MusicCue, musicPlaying = _music.Playing, musicPaused = _music.StreamPaused, musicFinished = MusicFinished, musicGeneration = MusicGeneration,
        musicDeliverySkipped = _entryMusicConsumed, musicPosition = MusicPosition, timerB = TimerB, soundCue = _soundCue,
        soundPlaying = _sounds.Any(voice => voice.Player.Playing),
    };

    internal object ObservePlayback()
    {
        int musicBus = AudioServer.GetBusIndex(_music.Bus);
        return new
        {
            error = Error, sequence = _sequence, revision = _revision, waitToken = _waitToken,
            musicCue = MusicCue, musicPlaying = _music.Playing, musicPaused = _music.StreamPaused, musicFinished = MusicFinished, musicGeneration = MusicGeneration,
            musicDeliverySkipped = _entryMusicConsumed, musicPosition = MusicPosition, timerB = TimerB,
            musicBus = _music.Bus.ToString(), musicBusVolumeDb = AudioServer.GetBusVolumeDb(musicBus),
            musicBusMuted = AudioServer.IsBusMute(musicBus), musicVolumeDb = _music.VolumeDb, fading = _fading, fadeProgress = _fadeProgress,
            soundCue = _soundCue, soundPlaying = _sounds.Any(voice => voice.Player.Playing),
            soundPosition = _sounds.LastOrDefault()?.Player.GetPlaybackPosition() ?? 0,
            sounds = _sounds.Select(voice => new
            {
                cue = voice.Cue, command = _assets[voice.Cue].Command, slots = voice.Slots.ToString(), startSequence = voice.StartSequence,
                bus = voice.Player.Bus.ToString(), playing = voice.Player.Playing,
                position = voice.Player.GetPlaybackPosition(), volumeDb = voice.Player.VolumeDb,
            }).ToArray(),
            receipts = _receipts.ToArray(),
        };
    }

    private void Record(string operation, AudioStreamPlayer player, string? cue, int? command = null)
    {
        var asset = cue is null ? null : _assets[cue];
        _receipts.Add(new(++_sequence, operation, cue, command ?? asset!.Command, asset?.TimerB, asset?.PcmSha256,
            asset?.SampleRate, asset?.Channels, asset?.SampleFrames, asset?.LoopBegin, asset?.LoopEnd,
            player.Playing, player.GetPlaybackPosition(), Time.GetTicksUsec(), _revision, _waitToken,
            _sounds.FirstOrDefault(voice => voice.Player == player)?.RequestedTimerB));
        _capture?.AudioReceipt(_receipts[^1]);
        // Existing inspectors poll live state. Sequence makes a missed bounded window explicit.
        if (_receipts.Count > 64) _receipts.RemoveAt(0);
    }

    private void Stop(AudioStreamPlayer player, string? cue)
    {
        if (!player.Playing) return;
        player.Stop(); Stops++;
        if (cue is not null) Record("stopped", player, cue);
    }

    // The logical service clock is not a native PCM offset. An in-flight finite
    // cue with an advanced phase cannot be resumed with the available playback data.
    internal static bool CanRestoreFieldMusic(MusicProgress? music) =>
        music is not { HistoryBound: true, EndStep: not null, Step: > 0, ActualDone: false, DeliverySkipped: false };

    internal void Restore(SessionResult result, bool settledField)
    {
        var music = result.Snapshot.Story.Music;
        try
        {
            if (settledField && !CanRestoreFieldMusic(music))
            {
                Error = "restore-music-phase";
                return;
            }
            if (settledField && music is null)
            {
                Observe(result); // Bind the ordinary implicit map cue.
                return;
            }
            if (music is null) throw new InvalidOperationException("restore-music-required");
            // A delivered finite cue remains silent with its completed generation.
            if (settledField && music is { EndStep: not null } and ({ ActualDone: true } or { DeliverySkipped: true }))
            {
                var cue = _assets[music.Cue];
                if (cue.LoopBegin is not null) throw new InvalidOperationException("finite-music-required");
                MusicCue = music.Cue;
                TimerB = cue.TimerB;
                MusicFinished = true;
            }
            else Play(music.Cue, remember: false);
            _history.Clear(); _history.Add(music.Cue); _history.AddRange(music.Previous);
            _context = (music.Map, music.Area, music.Battle);
            BindMusic(music.Generation, music.Cue);
        }
        catch (Exception error) when (error is InvalidOperationException or ArgumentException)
        {
            Error = "restore-audio-unavailable";
            string context = music is null ? "saved music missing" :
                $"cue {music.Cue}, map {music.Map.Value}, area {music.Area}, generation {music.Generation}";
            GD.PushWarning($"{Error}: restore session music ({context}): {error.GetType().Name}: {error.Message}");
        }
    }

    internal Sf2.Remake.Application.Runtime.Persistence.ObserveFieldMusic? ObserveFieldHistory()
    {
        var fieldCue = _returnAfterPromotion?.Cue ?? MusicCue;
        if (Error is not null || _context is not { Battle: false } context || fieldCue is null ||
            _history.Count == 0 || _history[0] != fieldCue) return null;
        return new(context.Map, context.Area, new(fieldCue, Array.AsReadOnly(_history.Skip(1).Take(9).ToArray())));
    }

    internal Sf2.Remake.Application.Runtime.Persistence.ObserveBattleMusic? ObserveBattleHistory()
    {
        if (Error is not null || _context is not { Battle: true } context || MusicCue is null ||
            _entrySuppressed || _entryMusicConsumed || _fading || _battlefieldMusic is not null ||
            (!_music.Playing && !_music.StreamPaused) || MusicFinished || _assets[MusicCue].LoopBegin is null ||
            _assets[MusicCue].ModernEndStep is not null || _history.Count == 0 || _history[0] != MusicCue) return null;
        return new(context.Map, context.Area, new(MusicCue, Array.AsReadOnly(_history.Skip(1).Take(9).ToArray())));
    }

    internal void Observe(SessionResult result, bool entrySkipDelivery = false)
    {
        _capture?.BindSession(result.Snapshot.SessionId);
        _revision = result.Snapshot.Revision;
        _waitToken = result.Snapshot.BattleScene?.Token.Value ?? result.Snapshot.Story.Wait?.Token.Value;
        if (Error is not null || result.Failure is not null || _assets.Count == 0) return;
        try
        {
            var current = result.Snapshot;
            if (entrySkipDelivery || current.Story.EntrySkip is not null) BeginEntrySuppression();
            string? requestedDefault = null;
            foreach (var observation in result.Observations.Where(row => row.Sequence > _observedSequence))
            {
                if (observation.Kind == "field-map-music-selected")
                {
                    requestedDefault = observation.Detail;
                    _context = null;
                }
                else if (observation.RetainedFieldMusicContext is { } retained)
                {
                    requestedDefault = null;
                    _context = (retained.Map, retained.Area, false);
                }
                if (_entrySuppressed) continue;
                if (observation.Kind == "door-opened") Play(92);
                else if (observation.Kind == "warp-started") Play(89);
                else if (observation.Kind == "church-promoted") PlayPromotion();
            }
            _observedSequence = current.ObservationSequence;
            if (!SelectMapMusic) return;
            if (current.Exploration is { } world)
            {
                if (current.Story.MapMusicPending) return;
                var selected = ExplorationViewContext.Resolve(world, current.Story.LogicalView);
                if (selected.Error is { } error) throw new InvalidOperationException(error);
                int area = selected.Area;
                var context = (selected.Map, area, current.Story.SelectsBattleMusic);
                if (_context == context) return;
                if (requestedDefault is null && !context.Item3 &&
                    current.Story.Music is { HistoryBound: true, Battle: false } carried &&
                    carried.Map == selected.Map && carried.Area == area && carried.Cue == MusicCue)
                {
                    // Adopt the new view without issuing a playback command, even after finishing.
                    _context = context;
                    return;
                }
                if (!_maps.TryGetValue(world.Map, out var visual) || area >= visual.Music.Count)
                    throw new InvalidOperationException("map-music-unavailable");
                var selection = visual.Music[area];
                Play(context.Item3 ? selection.Battle : selection.Field);
                if (current.Story.Music is { EndStep: not null } music && music.Cue == requestedDefault && MusicCue == music.Cue)
                    BindMusic(music.Generation, music.Cue);
                _context = context;
            }
            else if (current.Active is ActiveBattle battle)
            {
                var bindings = _definition!.Maps.Values.Where(map =>
                    map.Battles.Any(route => route.Encounter == battle.Battle.Definition.Encounter)).ToArray();
                if (bindings.Length != 1 || !_maps.TryGetValue(bindings[0].Map, out var visual))
                    throw new InvalidOperationException("battle-music-map-binding");
                var map = bindings[0].Map;
                // Skipping the introduction can leave the audio context on the previous field map.
                var region = battle.Battle.Definition.SourceMapRegion;
                int area = _context is { } previous && previous.Map == map ? previous.Area :
                    visual.Music.Count == 1 ? 0 :
                    region?.Map == map && bindings[0].Traversal.SelectActiveArea(region.Origin) is { } selected
                        ? selected.OneBasedRecordOrdinal - 1 : throw new InvalidOperationException("battle-music-area-binding");
                if (area < 0 || area >= visual.Music.Count) throw new InvalidOperationException("battle-music-area-binding");
                var context = (map, area, true);
                if (_context != context)
                {
                    Play(visual.Music[area].Battle);
                    _context = context;
                }
                if (current.Story.ReturningFromBonus && current.Story.Wait is PresentationWait
                    { Cue: { Kind: PresentationCueKind.Sound, Resource: { } cue } } request &&
                    current.Story.Music is { } requested && requested.Generation == request.Token.Value &&
                    requested.Cue == cue && _bonusCue != (current.SessionId, request.Token))
                {
                    Play(cue); BindMusic(requested.Generation, cue); _bonusCue = (current.SessionId, request.Token);
                }
            }
        }
        catch (InvalidOperationException error) { Error = error.Message; }
    }

    private string Select(int command) => ExplorationAudio.SelectCue(_assets, command, TimerB);

    // Optional presentation groups must resolve in the upcoming scene's music
    // context, even while Initialize still has the battlefield timer. Assets
    // have already passed content/media admission; this does not catch its errors.
    internal bool CanSelectSceneEffects(int music, params int[] commands)
    {
        try
        {
            int timer = _assets[ExplorationAudio.SelectCue(_assets, music, TimerB)].TimerB;
            foreach (int command in commands) ExplorationAudio.SelectCue(_assets, command, timer);
            return true;
        }
        catch (InvalidOperationException error) when
            (error.Message is "audio-command-unavailable" or "audio-command-ambiguous")
        { return false; }
    }


    internal void Play(int command)
    {
        if (command != 0) Play(Select(command));
    }

    internal void PlayPromotion()
    {
        // Older packages can complete a rite without a recorded cue.
        var cues = _assets.Where(pair => pair.Value.Command == 25).ToArray();
        if (cues.Length == 0) return;
        if (cues.Length != 1 || cues[0].Value.LoopBegin is not null || MusicCue is null)
            throw new InvalidOperationException("promotion-music-binding");
        var previous = _returnAfterPromotion ?? (MusicCue, MusicGeneration);
        Play(cues[0].Key, remember: false);
        _returnAfterPromotion = previous;
    }

    internal void PlayEffect(int command) => PlayEffect(command, SessionAudioBuses.SystemEffects);

    internal void PlayBattleEffect(int command) => PlayEffect(command, SessionAudioBuses.BattleEffects);

    private void PlayEffect(int command, string bus)
    {
        if (Error is not null || _assets.Count == 0 || command == 0) return;
        try { Play(Select(command), soundBus: bus); }
        catch (InvalidOperationException error) { Error = error.Message; }
    }

    private int ResolveSourceEffect(string resource)
    {
        // Mounted SFX recordings carry a timer suffix while source programs can use the command name.
        var commands = _assets.Where(pair => pair.Value.Command >= 65 &&
                pair.Key == $"{resource}_TIMER_{pair.Value.TimerB:X2}")
            .Select(pair => pair.Value.Command).Distinct().Take(2).ToArray();
        return commands.Length switch
        {
            1 => commands[0],
            0 => throw new InvalidOperationException("audio-content-unavailable"),
            _ => throw new InvalidOperationException("audio-command-ambiguous"),
        };
    }

    internal void Play(string resource, bool remember = true, string soundBus = SessionAudioBuses.SystemEffects)
    {
        if (_disposed) throw new InvalidOperationException("audio-owner-disposed");
        int command = _assets.TryGetValue(resource, out var exact) ? exact.Command : ResolveSourceEffect(resource);
        bool music = command < 65;
        if (!music) resource = Select(command);
        var audio = _assets[resource];
        if (_entrySuppressed) { SuppressEntryCue(resource, remember); return; }
        bool repeatedMusic = music && remember && MusicCue == resource;
        // A finished finite cue stays finished. A looping cue can be delivered again
        // when a completed adapter fade has left its player stopped.
        if (repeatedMusic && (audio.LoopBegin is null || _fadeProgress < 1 || _music.Playing || _music.StreamPaused)) return;
        SoundVoice? voice = null;
        if (!music)
        {
            var slots = SoundSlots(audio.Command);
            // Whole-clip approximation: replace covered groups, but let a partially
            // overlapping clip finish alongside the new cue. Cosmetic tails never block input.
            foreach (var active in _sounds.Where(active => active.Player.Playing &&
                (active.Slots & slots) == active.Slots).ToArray())
            {
                // Leave already-ended voices alive for their actual queued Finished callback.
                Stop(active.Player, active.Cue);
                Release(active);
            }
            var effect = new AudioStreamPlayer { Name = "SessionSound", Bus = soundBus };
            _owner.AddChild(effect);
            voice = new SoundVoice(effect, resource, slots, TimerB);
            var startedVoice = voice;
            voice.Finished = () =>
            {
                Completions++; Record("finished", effect, resource);
                Release(startedVoice);
            };
            effect.Finished += voice.Finished;
            _sounds.Add(voice);
        }
        var player = voice?.Player ?? _music;
        if (music)
        {
            _returnAfterPromotion = null;
            if (_fading) StopSharedEffects();
            _fading = false; _fadeProgress = 0;
            Stop(player, MusicCue);
        }
        var previous = player.Stream; player.Stream = null; previous?.Dispose();
        player.Stream = new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = audio.SampleRate,
            Stereo = audio.Channels == 2, Data = audio.CopyPcm(),
            LoopMode = audio.LoopBegin is null ? AudioStreamWav.LoopModeEnum.Disabled : AudioStreamWav.LoopModeEnum.Forward,
            LoopBegin = audio.LoopBegin ?? 0, LoopEnd = audio.LoopEnd ?? 0,
        };
        if (music)
        {
            if (!repeatedMusic) MusicGeneration = null;
            MusicCue = resource; MusicFinished = false; _entryMusicConsumed = false; TimerB = audio.TimerB;
            if (remember && !repeatedMusic)
            {
                _history.Insert(0, resource);
                if (_history.Count > 10) _history.RemoveAt(10);
            }
        }
        else _soundCue = resource;
        player.VolumeDb = _fading && voice?.Slots == Slots.PsgNoise ? (float)(-60 * _fadeProgress) : 0;
        player.Play();
        if (!player.Playing) throw new InvalidOperationException("audio-stream-did-not-start");
        Starts++;
        Record("started", player, resource);
        if (voice is not null) voice.StartSequence = _sequence;
    }

    internal bool FiniteMusicFinished()
    {
        if (MusicCue is null || _assets[MusicCue].LoopBegin is not null)
            throw new InvalidOperationException("finite-music-required");
        return MusicFinished;
    }

    internal void BindMusic(long generation, string cue)
    {
        if (MusicCue != cue || MusicGeneration is { } old && old != generation)
            throw new InvalidOperationException("music-generation-mismatch");
        MusicGeneration = generation;
    }

    internal bool FiniteMusicFinished(long generation, string cue)
    {
        if (MusicGeneration != generation || MusicCue != cue)
            throw new InvalidOperationException("music-generation-replaced");
        return FiniteMusicFinished();
    }

    internal void PlayPrevious()
    {
        if (_history.Count < 2) throw new InvalidOperationException("previous-music-unavailable");
        _history.RemoveAt(0);
        // Original $FB submits the prior command; no saved sample offset is restored.
        Play(_history[0], remember: false);
    }

    internal void FadeOut(double progress)
    {
        if (!_fading) return;
        _fadeProgress = Math.Max(_fadeProgress, Math.Clamp(progress, 0, 1));
        float volume = (float)(-60 * _fadeProgress);
        _music.VolumeDb = Math.Min(_music.VolumeDb, volume);
        foreach (var voice in _sounds.Where(voice => voice.Slots == Slots.PsgNoise && voice.Player.Playing))
            voice.Player.VolumeDb = Math.Min(voice.Player.VolumeDb, volume);
        if (_fadeProgress < 1) return;
        Stop(_music, MusicCue);
        StopSharedEffects();
        _fading = false;
    }

    private void StopSharedEffects()
    {
        // The admitted shared PSG effects end with StopMusic; extra type-2 voices survive.
        // Already-ended players retain their queued natural Finished callback.
        foreach (var voice in _sounds.Where(voice => voice.Player.Playing &&
            (voice.Slots & (Slots.PsgTone3 | Slots.PsgNoise)) != 0).ToArray())
        {
            Stop(voice.Player, voice.Cue);
            Release(voice);
        }
    }

    internal void BeginBattleScene(int music)
    {
        _battlefieldMusic = MusicCue;
        _sceneMusic = music;
        BeginSceneEnd();
    }
    internal void CutMusic()
    {
        if (_disposed) throw new InvalidOperationException("audio-owner-disposed");
        Record("cut-command", _music, MusicCue, 254);
        Stop(_music, MusicCue);
        StopSharedEffects();
        _fading = false;
        _fadeProgress = 0;
    }

    internal void BeginSceneEnd()
    {
        if (_disposed) throw new InvalidOperationException("audio-owner-disposed");
        if (!_fading) _fadeProgress = 0;
        _fading = true;
        Record("fade-command", _music, _music.Playing ? MusicCue : null, 253);
    }
    internal void StartBattleSceneMusic() { if (_assets.Count > 0) Play(_sceneMusic); }
    internal void RestoreBattlefieldMusic()
    {
        if (_battlefieldMusic is { } cue) Play(cue);
        _battlefieldMusic = null;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _fading = false;
        _music.Finished -= _musicFinished;
        foreach (var voice in _sounds.ToArray()) Release(voice);
        ReleasePlayer(_music);
    }

    private void Release(SoundVoice voice)
    {
        voice.Player.Finished -= voice.Finished;
        _sounds.Remove(voice);
        ReleasePlayer(voice.Player);
    }

    private static void ReleasePlayer(AudioStreamPlayer player)
    {
        player.Stop();
        var stream = player.Stream; player.Stream = null; stream?.Dispose();
        player.QueueFree();
    }

    [Flags]
    private enum Slots { Ym4 = 1, Ym5 = 2, Ym6 = 4, PsgTone3 = 8, PsgNoise = 16 }

    // Pinned SF2DISASM c834c652, sounddriver.asm Load_SFX and the H2 sound inventory's
    // activeSlots for the admitted commands. These are cheap whole-clip replacement groups,
    // not hardware output masks or a claim of acoustic independence.
    private static Slots SoundSlots(int command) => command switch
    {
        65 or 88 or 94 or 97 or 106 or 109 or 111 or 119 => Slots.Ym5,
        66 or 67 or 69 or 70 or 71 or 72 or 73 or 74 or 75 or 76 or 79 or 99 or 100 or 101 or 102 or 104 or 120 => Slots.PsgTone3,
        77 or 112 => Slots.Ym4,
        81 or 82 or 83 or 84 or 116 or 117 or 118 => Slots.Ym6,
        87 or 114 or 115 => Slots.PsgTone3 | Slots.PsgNoise,
        89 or 110 => Slots.PsgNoise,
        78 or 92 or 93 or 96 or 108 or 113 => Slots.Ym4 | Slots.Ym5,
        _ => throw new InvalidOperationException("sfx-slots-unavailable"),
    };

    private sealed class SoundVoice(AudioStreamPlayer player, string cue, Slots slots, int? requestedTimerB)
    {
        internal AudioStreamPlayer Player { get; } = player;
        internal string Cue { get; } = cue;
        internal int? RequestedTimerB { get; } = requestedTimerB;
        internal Slots Slots { get; } = slots;
        internal long StartSequence { get; set; }
        internal Action Finished { get; set; } = null!;
    }
}

internal sealed record AudioPlaybackReceipt(long Sequence, string Operation, string? Cue, int Command,
    int? TimerB, string? PcmSha256, int? SampleRate, int? Channels, int? SampleFrames, int? LoopBegin,
    int? LoopEnd, bool Playing, double PlaybackPosition, ulong Microseconds, long Revision, long? WaitToken, int? RequestedTimerB);
