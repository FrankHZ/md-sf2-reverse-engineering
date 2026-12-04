using System.Reflection;
using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.GodotAdapter;
using Sf2.Remake.GodotAdapter.Entry;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Persistence;

public partial class BonusBattleTerminalControl : Node
{
    private const BindingFlags Private = BindingFlags.NonPublic | BindingFlags.Instance;
    private Dictionary<string, (long Modified, byte[] Bytes)>? _white;
    private string _profile = "";
    private string _boundary = "";
    private sealed record SelectedWorld(ExplorationReadAccepted World) : IScenarioSource
    { public ScenarioReadResult Read() => World; }

    public void Prepare(Node node)
    {
        var host = (GameRoot)node;
        var selection = (StartupSelection)typeof(GameRoot).GetField("_startup", Private)!.GetValue(host)!;
        var run = System.Environment.GetEnvironmentVariable("SF2_BONUS_RUN");
        var root = selection["SF2_SAVE_ROOT"];
        var name = selection["SF2_SAVE_NAMESPACE"];
        if (run is null || root != Path.Combine(run, "profile") || name != "bonus_visit" || Directory.Exists(root))
            throw new ArgumentException("Select a fresh disposable bonus observation profile.");
        _profile = Path.Combine(root, name);
        var read = new OpeningNewGameReader(selection["SF2_PRIVATE_EXPLORATION_CONTENT"], selection["SF2_PRIVATE_BATTLE01_DATA"],
            selection["SF2_PRIVATE_BATTLE01_SCENE"], selection["SF2_PRIVATE_BATTLE01_TERRAIN"], selection["SF2_PRIVATE_STATIC_DATA"],
            selection["SF2_PRIVATE_ENEMY_DATA"], selection["SF2_PRIVATE_ENEMY_GOLD"], 123, 456,
            selection["SF2_PRIVATE_BATTLE_SCENE_CONTENT"]).Read();
        if (read is not ExplorationReadAccepted world) throw new InvalidOperationException(read.ToString());
        var rules = RuleCompositions.ForGame();
        var initial = GameSession.PrepareNewGame(new SelectedWorld(world), new("Saved"), rules);
        if (initial.Save is null) throw new InvalidOperationException(initial.Failure?.Code);
        _boundary = selection.StorageBoundary;
        var slots = new LocalSaveStore(root, name, _boundary, record => SaveRecordRestore.Restore(world.Definition, record, rules)
            is SessionStartFailed failed ? failed.Failure.Code : null);
        for (int i = 0; i < 2; i++)
            if (slots.Write(1, slots.Read(1), initial.Save) is { Success: false } failure)
                throw new InvalidOperationException(failure.Error);
        var preferences = new SettingsStore(root, name, selection.StorageBoundary);
        if (preferences.Write(preferences.Load(), false) is { } settingsError) throw new InvalidOperationException(settingsError);
        var seed = Directory.EnumerateFiles(_profile, "slot1.json", SearchOption.AllDirectories).Single();
        var absent = Path.Combine(run, "absent-output.json");
        var before = Files();
        foreach (var output in new string?[] { null, Path.ChangeExtension(seed, ".bak"), absent })
            if (GameRoot.ResolveCompletionRecord(seed, output, selection, inspect: false) != CompletionResult.NoDestination)
                throw new InvalidOperationException("explicit file accepted a completion record");
        // A separate startup capture without a numbered root exercises the white-crossing
        // storage decision. The mounted host keeps its explicit captured selection.
        StartupSelection unconfigured;
        try
        {
            System.Environment.SetEnvironmentVariable("SF2_SAVE_ROOT", null);
            unconfigured = new();
        }
        finally { System.Environment.SetEnvironmentVariable("SF2_SAVE_ROOT", root); }
        if (GameRoot.ResolveCompletionRecord(null, null, unconfigured, inspect: false) != CompletionResult.NoDestination ||
            File.Exists(absent) || !SameFiles(before, Files()))
            throw new InvalidOperationException("explicit file mode wrote a record");
        var map = world.Definition.Exploration!.Maps[new("map-20")];
        var party = world.Start.Party;
        var actors = party.Actors.Select(a => a.Actor.Value == "ally-0" ? a with { Hp = 70, Mp = 20,
            Progress = a.Progress! with { MaxHp = 100, MaxMp = 20, Agility = 100 } } : a);
        var live = new BattleStartInput(party.Encounter, actors, 0x12345678, 0x9abcdef0, 61, party.NewBattle,
            party.ActiveAllies, party.ItemCustody);
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(19, 53), 1, 32, [0, 32, 80, 543], live,
            entryProgram: new("witchend", 0), display: new(3, map.BasePalette!, new(0, 0), FullFadeVisibility.Black),
            textSettings: new(2, 0, 0), egressMap: new("map-56")) { Names = new Dictionary<string, string> { ["ally-0"] = "Nova" } };
        if (GameSession.Start(world.Definition, start, rules) is not SessionStarted started)
            throw new InvalidOperationException("farewell start");
        var session = started.Session;
        var result = started.Result;
        for (int count = 0; count < 500 && session.Current.Story.Ending is not { Phase: EndingPhase.BlackDraw }; count++)
        {
            var state = session.Current;
            var token = state.Story.Wait!.Token;
            SessionCommand command = state.Story.Wait switch
            {
                EndingServiceWait when state.Story.Ending!.AwaitDraw => new SubmitEndingDraw(token, state.Story.Ending.Phase),
                EndingServiceWait when state.Story.Ending!.Phase == EndingPhase.Completion =>
                    new DeliverEndingCompletion(token, GameRoot.ResolveCompletionRecord(null, null, selection, inspect: false)),
                FieldTextWait { Revealed: false } => new CompleteTextReveal(token),
                FieldTextWait when state.CanWaitForText => new Acknowledge(token),
                PresentationWait cue => new CompletePresentation(token, cue.Cue.Kind),
                _ => new AdvanceSimulation(token, 600),
            };
            result = session.Submit(new(state.SessionId, state.Revision, null, command));
            if (result.Failure is { } error) throw new InvalidOperationException(error.Code);
            if (command is DeliverEndingCompletion { Result: CompletionResult.Confirmed }) _white = Files();
        }
        if (session.Current.Story.Ending?.Phase != EndingPhase.BlackDraw || _white is null)
            throw new InvalidOperationException("final black draw unavailable");
        var mount = (Task)typeof(GameRoot).GetMethod("MountSession", Private)!.Invoke(host,
            [new SessionStarted(session, result), null, false, false, null, null])!;
        mount.GetAwaiter().GetResult();
    }

    private Dictionary<string, (long, byte[])> Files() => Directory.GetFiles(_profile, "*", SearchOption.AllDirectories)
        .ToDictionary(path => Path.GetRelativePath(_profile, path), path => (File.GetLastWriteTimeUtc(path).Ticks, File.ReadAllBytes(path)));

    private static bool SameFiles(Dictionary<string, (long, byte[])> before, Dictionary<string, (long, byte[])> now) =>
        before.Count == now.Count && before.All(pair => now.TryGetValue(pair.Key, out var item) &&
            item.Item1 == pair.Value.Item1 && item.Item2.SequenceEqual(pair.Value.Item2));

    public string CheckProfile()
    {
        var now = Files();
        if (_white is null || !SameFiles(_white, now) ||
            new EndingCompletionStore(Path.GetDirectoryName(_profile)!, Path.GetFileName(_profile), _boundary).Read() != CompletionResult.Confirmed ||
            new LocalSaveStore(Path.GetDirectoryName(_profile)!, Path.GetFileName(_profile), _boundary, _ => null).Read(1) is not { Primary.Slot: 1, Backup.Slot: 1 })
            throw new InvalidOperationException("numbered profile changed after white draw");
        return string.Join(", ", now.Keys.Order());
    }
}
