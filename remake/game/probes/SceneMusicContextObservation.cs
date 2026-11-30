using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.GodotAdapter.Audio;
using Sf2.Remake.GodotAdapter.Exploration;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Maps;

namespace Sf2.Remake.GodotAdapter.Probes;

// One bounded actual-adapter observation over public authored silence. Completion
// commands come from ExplorationPresentation and native AudioStreamPlayer.Finished.
public partial class SceneMusicContextObservation : Control
{
    private readonly List<object> _samples = [];

    public override async void _Ready()
    {
        try
        {
            await Observe(false);
            GetTree().Call("report_audio_lifetime", "first-disposed");
            await Observe(true);
            GetTree().Call("report_audio_lifetime", "second-disposed-before-quit");
            if (OS.GetEnvironment("SF2_AUDIO_DRAIN_EXIT") == "1")
            {
                // Diagnostic contrast only: observe deferred deletion, never delay product exit.
                ulong deadline = Time.GetTicksMsec() + 2000;
                while (!GetTree().Call("audio_released").AsBool() && Time.GetTicksMsec() < deadline)
                    await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                Check(GetTree().Call("audio_released").AsBool(), "disposed scene audio released");
                GetTree().Call("report_audio_lifetime", "released-before-quit");
            }
            var report = new { passed = true, driver = AudioServer.GetDriverName(), samples = _samples };
            System.IO.File.WriteAllText(OS.GetEnvironment("SF2_SCENE_MUSIC_OUTPUT"), JsonSerializer.Serialize(report));
            GD.Print("SCENE-MUSIC ", JsonSerializer.Serialize(report));
            GetTree().Quit();
        }
        catch (Exception error)
        {
            GD.Print("SCENE-MUSIC-SAMPLES ", JsonSerializer.Serialize(_samples));
            GD.PushError(error.ToString());
            GetTree().Quit(1);
        }
    }

    private async Task Observe(bool offArea)
    {
        var path = ProjectSettings.GlobalizePath("res://../content/authored/scene-music-context.json");
        var document = JsonNode.Parse(System.IO.File.ReadAllText(path))!;
        if (offArea) document["world"]!["maps"]![1]!["areas"]![0]!["minY"] = 4;
        var outcome = GameSession.Start(AuthoredScenarioPackageReader.FromDocumentBytes(Encoding.UTF8.GetBytes(document.ToJsonString())));
        Check(outcome is SessionStarted, outcome.ToString()!);
        var started = (SessionStarted)outcome;
        var session = started.Session;
        using var audio = new SessionAudio(this, session.Definition.Exploration!);
        using var presentation = new ExplorationPresentation(this, session.Definition.Exploration!,
            new InputSettings { FormatVersion = 1 }, () => throw new InvalidOperationException("unexpected-battle"), audio, new());
        audio.Observe(started.Result);
        GetTree().Call("observe_audio", "initial", offArea, this);
        Check(audio.MusicCue == "area-a", "initial field cue");
        ulong deadline = Time.GetTicksMsec() + 10000;
        bool sceneObserved = false, finiteObserved = false, nativeCompletion = false;
        while (Time.GetTicksMsec() < deadline)
        {
            var current = session.Current;
            if (current.Exploration!.Map.Value == "yard-map" && !sceneObserved)
            {
                var context = ExplorationViewContext.Resolve(current.Exploration, current.Story.LogicalView);
                Check(context.Error is null && context.Area == 1, "scene context B");
                Check((current.Exploration.Definition.Traversal.SelectActiveArea(current.Exploration.PlayerEntity.Position) is null) == offArea,
                    "retained player variation");
                Check(audio.MusicCue == "area-b" && audio.MusicPlaying, "actual scene B map playback");
                Sample("scene-selected");
                sceneObserved = true;
            }
            foreach (var completion in presentation.Update(GetProcessDeltaTime(), current))
            {
                if (completion is CompleteMusic)
                {
                    Check(audio.MusicFinished && audio.Completions == 1, "actual finite Finished callback");
                    nativeCompletion = true;
                    Sample("native-finite-completion");
                    int starts = audio.Starts;
                    var generation = audio.MusicGeneration;
                    audio.Play("finite");
                    Check(audio.MusicFinished && !audio.MusicPlaying && audio.Starts == starts &&
                        audio.Completions == 1 && audio.MusicGeneration == generation, "completed finite repeat stays silent");
                    Sample("completed-finite-repeated");
                }
                Submit(completion);
            }
            Check(presentation.Error is null && audio.Error is null, presentation.Error ?? audio.Error ?? "adapter");
            current = session.Current;
            if (current.Story.Music is { Cue: "finite" } music && !finiteObserved)
            {
                Check(music.Area == 1 && music.Previous.SequenceEqual(new[] { "area-b" }), "logical B history");
                Check(audio.MusicCue == music.Cue && audio.MusicGeneration == music.Generation && audio.MusicPlaying,
                    "actual finite generation binding");
                Sample("finite-started");
                finiteObserved = true;
            }
            if (current.Story.Music is { Cue: "area-b" } previous && current.Story.Wait is TickWait)
            {
                Check(sceneObserved && finiteObserved && nativeCompletion, "all native stages reached");
                Check(audio.MusicCue == "area-b" && audio.MusicPlaying && audio.Completions == 1, "actual previous restart");
                Sample("previous-restarted");
                if (!offArea) await ObserveLoopRequests(previous.Generation);
                return;
            }
            if (current.Story.Wait is TickWait || current.Story.Wait is MusicWait { LogicalDone: false })
                Submit(new AdvanceSimulation(current.Story.Wait.Token));
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
        throw new InvalidOperationException("scene-music-observation-timeout");

        async Task ObserveLoopRequests(long generation)
        {
            var player = GetNode<AudioStreamPlayer>("SessionMusic");
            ulong playbackDeadline = Time.GetTicksMsec() + 2000;
            double position = audio.MusicPosition;
            while ((position is < 0.02 or > 0.07) && Time.GetTicksMsec() < playbackDeadline)
            {
                await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                position = audio.MusicPosition;
            }
            Check(position is >= 0.02 and <= 0.07, "actual looping playback advanced");
            ulong stream = player.Stream!.GetInstanceId();
            int starts = audio.Starts;
            audio.BindMusic(generation, "area-b");
            var history = audio.ObserveFieldHistory()!.Music;
            audio.Play("area-b");
            Check(audio.MusicPlaying && audio.Starts == starts && player.Stream.GetInstanceId() == stream &&
                audio.MusicPosition >= position, "already playing repeat keeps the stream and position");
            Sample("loop-repeated-playing");

            audio.BeginSceneEnd();
            audio.FadeOut(0.5);
            audio.Play("area-b");
            Check(audio.MusicPlaying && audio.Starts == starts && player.VolumeDb == -30, "repeat preserves active fade");
            audio.FadeOut(1);
            Check(!audio.MusicPlaying && !audio.MusicFinished, "completed fade stops without a finite completion");
            Sample("loop-faded");
            audio.Play("area-b");
            var restarted = audio.ObserveFieldHistory()!.Music;
            Check(audio.MusicPlaying && audio.Starts == starts + 1 && player.VolumeDb == 0 &&
                player.Stream.GetInstanceId() != stream && audio.MusicGeneration == generation &&
                restarted.Cue == history.Cue && restarted.Previous.SequenceEqual(history.Previous), "faded repeat restores playback and preserves the binding");
            Sample("loop-repeated-after-fade");

            audio.BeginSceneEnd();
            audio.FadeOut(1);
            audio.CutMusic();
            audio.Play("area-b");
            Check(!audio.MusicPlaying && audio.Starts == starts + 1 && audio.Completions == 1, "cut remains silent on a duplicate request");
            Sample("loop-cut");
        }

        void Submit(SessionCommand command)
        {
            var current = session.Current;
            var result = session.Submit(new(current.SessionId, current.Revision, current.Selection?.Actor, command));
            Check(result.Failure is null, result.Failure?.ToString() ?? "session");
            audio.Observe(result);
        }

        void Sample(string stage)
        {
            GetTree().Call("observe_audio", stage, offArea, this);
            var current = session.Current;
            _samples.Add(new { offArea, stage, current.Revision,
                context = ExplorationViewContext.Resolve(current.Exploration!, current.Story.LogicalView),
                player = current.Exploration!.PlayerEntity.Position, scroll = current.Story.LogicalView!.Area.AutoscrollAX,
                music = current.Story.Music, wait = current.Story.Wait?.GetType().Name,
                audio = audio.ObservePlayback() });
        }
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
}
