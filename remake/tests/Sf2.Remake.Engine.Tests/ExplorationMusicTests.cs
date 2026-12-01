using System.Text.Json;
using System.Text.Json.Nodes;
using System.Security.Cryptography;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.ExplorationTextWaitTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class ExplorationMusicTests
{
    [Theory]
    [InlineData(505, 3)]
    [InlineData(504, 3)]
    [InlineData(503, 3)]
    [InlineData(502, 3)]
    [InlineData(501, 6)]
    [InlineData(0, 507)]
    public void HelperArmsThenSamplesAndCompletesWholeGroups(int elapsed, int expected)
    {
        var session = StartMusic(elapsed);
        var before = session.Current;
        var music = before.Story.Music!;
        Assert.Equal(elapsed, music.Step);
        var wait = Assert.IsType<MusicWait>(before.Story.Wait);
        var first = Accept(session, new AdvanceSimulation(wait.Token));
        var armed = Assert.IsType<MusicWait>(session.Current.Story.Wait);
        Assert.True(armed.Armed);
        Assert.False(armed.Cleared);
        Assert.Single(first.Observations, o => o.Kind == "music-wait-armed");
        var rest = Accept(session, new AdvanceSimulation(wait.Token, 600));
        var done = Assert.IsType<MusicWait>(session.Current.Story.Wait);
        Assert.True(done.LogicalDone);
        Assert.Equal(expected, done.Elapsed);
        Assert.Equal(expected, session.Current.Story.SimulationTick - before.Story.SimulationTick);
        Assert.True(session.Current.Story.Music!.PreviousEligible);
        Assert.Single(rest.Observations, o => o.Kind == "music-previous-eligible");
        var stopped = session.Current;
        foreach (var command in new SessionCommand[] { new AdvanceSimulation(wait.Token), new WaitForText(wait.Token),
            new WaitAtInput(), new Acknowledge(wait.Token), new CompletePresentation(wait.Token, PresentationCueKind.SoundWait) })
        {
            Assert.NotNull(Send(session, command).Failure);
            Assert.Same(stopped, session.Current);
        }
        Accept(session, new CompleteMusic(music.Generation, music.Cue));
        Assert.Equal(PresentationCueKind.PreviousMusic, Assert.IsType<PresentationWait>(session.Current.Story.Wait).Cue.Kind);
        Assert.Equal(stopped.Story.SimulationTick, session.Current.Story.SimulationTick);
        Assert.Equal(stopped.Exploration!.Party.MainSeed, session.Current.Exploration!.Party.MainSeed);
        Assert.Equal("town", session.Current.Story.Music!.Cue);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EarlyActualCompletionAndBatchingRetainLiveServiceOrder(bool enabled)
    {
        var session = StartMusic(501, enabled: enabled);
        var current = session.Current;
        var entry = current.WithStory(current.Story.Copy(current.Story.Cursor, current.Story.Wait, randomSeedCopy: 0xA9,
            portraitWindow: new OpenPortraitWindow(7, 0, new(Blink: 1, Mouth: 0, Registered: true, Movement: 4, Moving: false))));
        var music = entry.Story.Music!;
        var receipt = Apply(entry, new CompleteMusic(music.Generation, music.Cue));
        Assert.Equal(entry.Story.SimulationTick, receipt.Snapshot.Story.SimulationTick);
        var result = Apply(receipt.Snapshot, new AdvanceSimulation(entry.Story.Wait!.Token, 600));
        var early = result.Snapshot;
        var late = entry;
        for (int i = 0; i < 6; i++) late = Apply(late, new AdvanceSimulation(late.Story.Wait!.Token)).Snapshot;
        late = Apply(late, new CompleteMusic(music.Generation, music.Cue)).Snapshot;
        Assert.Equal(early.Story.SimulationTick, late.Story.SimulationTick);
        Assert.Equal(early.Exploration!.Party.MainSeed, late.Exploration!.Party.MainSeed);
        Assert.Equal(JsonSerializer.Serialize(early.Exploration.AllEntities), JsonSerializer.Serialize(late.Exploration.AllEntities));
        Assert.Equal(early.Story.PortraitWindow, late.Story.PortraitWindow);
        Assert.Equal((byte)0xA9, early.Story.RandomSeedCopy);
        Assert.IsType<OpenPortraitWindow>(early.Story.PortraitWindow);
        Assert.Equal("music-wait-armed", result.Observations[0].Kind);
        Assert.Equal("music-helper-service", result.Observations[1].Kind);
        Assert.Equal("rng-portrait-blink", result.Observations[2].Kind);
        Assert.Equal("rng-portrait-mouth", result.Observations[3].Kind);
        SessionResult Apply(SessionSnapshot snapshot, SessionCommand command)
        {
            var result = ExplorationDispatcher.Submit(session.Definition, snapshot, command);
            Assert.Null(result.Failure);
            return result;
        }
    }

    [Theory]
    [InlineData("A{NAME;1}B", 0, 6, "N", false, 19, 505)]
    [InlineData("AB{N}CD{N}EF{N}G", 3, 16, "Other", true, 18, 7)]
    [InlineData("{NAME;1} AB", 1, 8, "Long name", true, 19, 505)]
    public void RawTextProgressAndDeliveryReachPlainInputAndCompleteReturn(string text, int speed, int width,
        string name, bool enabled, int command, int end)
    {
        var session = StartMusic(0, text, speed, width, name, enabled, command, end);
        var entry = session.Current;
        var music = entry.Story.Music!;
        DrainTextWork(session);
        Assert.Equal(Math.Min(end, session.Current.Story.SimulationTick - entry.Story.SimulationTick), session.Current.Story.Music!.Step);
        var logicalEnd = session.Current;
        Accept(session, new CompleteTextReveal(logicalEnd.Story.Wait!.Token));
        Assert.Equal(logicalEnd.Story.SimulationTick, session.Current.Story.SimulationTick);
        Assert.IsType<MusicWait>(session.Current.Story.Wait);
        Assert.NotNull(Send(session, new WaitForText(session.Current.Story.Wait!.Token)).Failure);
        Accept(session, new CompleteMusic(music.Generation, music.Cue));
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, 600));
        var previous = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Accept(session, new CompletePresentation(previous.Token, previous.Cue.Kind));
        var input = Assert.IsType<DialogueWait>(session.Current.Story.Wait);
        Assert.True(session.Current.CanWaitForText);
        var ready = session.Current;
        Accept(session, new WaitForText(input.Token));
        Assert.Equal(ready.Story.SimulationTick + 1, session.Current.Story.SimulationTick);
        Assert.Equal(ready.Story.RandomSeedCopy, session.Current.Story.RandomSeedCopy);
        var polled = session.Current;
        Accept(session, new Acknowledge(input.Token));
        Assert.Equal(polled.Story.SimulationTick, session.Current.Story.SimulationTick);
        for (int i = 0; session.Current.Story.Wait is not null && i < 100; i++)
            Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        Assert.True(session.Current.CanWaitAtInput);
        Assert.IsType<ClosedTextWindow>(session.Current.Story.TextWindow);
        Assert.False(session.Current.Story.LogicalText!.Open);
        Assert.True(session.Current.Story.SimulationTick >= polled.Story.SimulationTick + 10);
    }

    [Fact]
    public void RecruitmentConfirmPreservesScriptEffectsAndLeavesPlainAcknowledgementPending()
    {
        var natural = FinishRecruitment(false);
        var confirmed = FinishRecruitment(true);
        Assert.Equal(natural.Story.SimulationTick, confirmed.Story.SimulationTick);
        Assert.Equal(natural.Story.LogicalView, confirmed.Story.LogicalView);
        Assert.Equal(natural.Exploration!.Party.MainSeed, confirmed.Exploration!.Party.MainSeed);
        Assert.Equal(natural.Exploration.Entities[new("ferryman")].Motion,
            confirmed.Exploration.Entities[new("ferryman")].Motion);

        static SessionSnapshot FinishRecruitment(bool confirm)
        {
            var session = StartMusic(0, "Companion joined.", enabled: true, edit: doc =>
            {
                var world = doc["world"]!;
                world["partyFlags"] = JsonNode.Parse("""{"memberCount":2,"joinedStart":10,"activeStart":20,"capacity":2}""");
                doc["start"]!["flags"] = new JsonArray(10, 20);
                var instructions = world["programs"]![0]!["instructions"]!.AsArray();
                instructions.Insert(2, JsonNode.Parse("""{"op":"join-party","member":1}"""));
                instructions.Insert(3, JsonNode.Parse("""{"op":"try-add-actor-item","actor":"medic-a","item":5}"""));
                instructions.Insert(instructions.Count - 1, JsonNode.Parse("""{"op":"face","entity":"ferryman","facing":3}"""));
                instructions.Insert(instructions.Count - 1, JsonNode.Parse("""{"op":"camera-entity","entity":"traveler"}"""));
                instructions.Insert(instructions.Count - 1, JsonNode.Parse("""{"op":"set-flag","flag":906,"value":true}"""));
            });
            DrainTextWork(session);
            Accept(session, new CompleteTextReveal(session.Current.Story.Wait!.Token));
            var wait = Assert.IsType<MusicWait>(session.Current.Story.Wait);
            var music = session.Current.Story.Music!;
            Assert.Equal(new[] { 0, 1 }, session.Current.Story.PartyLists!.Joined);
            Assert.Single(session.Current.Exploration!.Party.Actors.First().SourceLoadout!.Items, item => item == 5);
            Assert.NotNull(Send(session, new CompleteJoinMusicWait(wait.Token)).Failure);
            Accept(session, new AdvanceSimulation(wait.Token, 600));
            Assert.NotNull(Send(session, new CompleteJoinMusicWait(new(wait.Token.Value + 1))).Failure);
            var completion = Accept(session, confirm ? new CompleteJoinMusicWait(wait.Token) : new CompleteMusic(music.Generation, music.Cue));
            Assert.Single(completion.Observations, e => e.Kind == (confirm ? "music-delivery-skipped" : "music-actual-completed"));
            Assert.Single(completion.Observations, e => e.Kind == "music-wait-returned");
            var previous = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
            Assert.Equal(PresentationCueKind.PreviousMusic, previous.Cue.Kind);
            Assert.Equal("town", session.Current.Story.Music!.Cue);
            Accept(session, new CompletePresentation(previous.Token, previous.Cue.Kind));
            var input = Assert.IsType<DialogueWait>(session.Current.Story.Wait);
            Assert.True(session.Current.CanWaitForText);
            Assert.DoesNotContain(906, session.Current.Story.Flags);
            Assert.NotNull(Send(session, new CompleteJoinMusicWait(wait.Token)).Failure);
            Assert.Same(input, session.Current.Story.Wait);
            Assert.NotNull(Send(session, new Acknowledge(wait.Token)).Failure);

            Accept(session, new Acknowledge(input.Token));
            for (int step = 0; step < 60 && session.Current.Story.Wait is { } remaining; step++)
                Accept(session, new AdvanceSimulation(remaining.Token));
            Assert.True(session.Current.CanWaitAtInput);
            Assert.Contains(906, session.Current.Story.Flags);
            Assert.IsType<ClosedTextWindow>(session.Current.Story.TextWindow);
            Assert.Equal(session.Current.Exploration!.PlayerEntity.Slot, session.Current.Story.LogicalView!.TargetSlot);
            Assert.Equal(3, session.Current.Exploration.Entities[new("ferryman")].Motion.Facing);
            Assert.Equal(new[] { 0, 1 }, session.Current.Story.PartyLists!.Joined);
            Assert.Single(session.Current.Exploration.Party.Actors.First().SourceLoadout!.Items, item => item == 5);
            return session.Current;
        }
    }

    [Theory]
    [InlineData(18, true)]
    [InlineData(19, false)]
    [InlineData(27, true)]
    public void FiniteMusicWithoutRecruitmentReturnStillRequiresNaturalCompletion(int command, bool restoresMusic)
    {
        var session = StartMusic(0, "Wait complete.", command: command, end: 5, edit: doc =>
        {
            if (!restoresMusic) doc["world"]!["programs"]![0]!["instructions"]!.AsArray().RemoveAt(5);
        });
        DrainTextWork(session);
        Accept(session, new CompleteTextReveal(session.Current.Story.Wait!.Token));
        var wait = Assert.IsType<MusicWait>(session.Current.Story.Wait);
        Accept(session, new AdvanceSimulation(wait.Token, 600));
        var done = session.Current;
        Assert.NotNull(Send(session, new CompleteJoinMusicWait(wait.Token)).Failure);
        Assert.Same(done, session.Current);
        var music = done.Story.Music!;
        Accept(session, new CompleteMusic(music.Generation, music.Cue));
        if (restoresMusic) Assert.Equal(PresentationCueKind.PreviousMusic, Assert.IsType<PresentationWait>(session.Current.Story.Wait).Cue.Kind);
        else Assert.IsType<DialogueWait>(session.Current.Story.Wait);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DirectPreviousAfterFixedWaitRestoresTheSameHistoryWithOrWithoutDelivery(bool early)
    {
        var session = StartMusic(0, "Reward.", command: 27, end: 168, edit: doc =>
        {
            var instructions = doc["world"]!["programs"]![0]!["instructions"]!.AsArray();
            instructions[4] = JsonNode.Parse("""{"op":"wait-ticks","ticks":100}""");
        });

        var finite = session.Current.Story.Music!;
        Assert.Equal(new[] { "town" }, finite.Previous);
        if (early) Accept(session, new CompleteMusic(finite.Generation, finite.Cue));
        DrainTextWork(session);
        Accept(session, new CompleteTextReveal(session.Current.Story.Wait!.Token));
        var fixedWait = Assert.IsType<TickWait>(session.Current.Story.Wait);
        Assert.Equal(100, fixedWait.Remaining);
        long before = session.Current.Story.SimulationTick;
        Accept(session, new AdvanceSimulation(fixedWait.Token, 99));
        var music = session.Current.Story.Music!;
        Assert.True(music.Step < music.EndStep);
        Assert.False(music.PreviousEligible);
        Assert.Equal(early, music.ActualDone);

        Accept(session, new AdvanceSimulation(fixedWait.Token));
        var previous = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Assert.Equal(PresentationCueKind.PreviousMusic, previous.Cue.Kind);
        var restored = session.Current.Story.Music!;
        Assert.Equal("town", restored.Cue);
        Assert.Equal(previous.Token.Value, restored.Generation);
        Assert.Empty(restored.Previous);
        Assert.Equal(before + 100, session.Current.Story.SimulationTick);

        var stale = Send(session, new CompleteMusic(finite.Generation, finite.Cue));
        Assert.Equal("stale-or-wrong-music", stale.Failure!.Code);
        Assert.Same(restored, session.Current.Story.Music);
        Accept(session, new CompletePresentation(previous.Token, previous.Cue.Kind));
        Assert.IsType<DialogueWait>(session.Current.Story.Wait);
    }

    [Fact]
    public void DirectPreviousPopsNestedFiniteHistoryAndRejectsAnEmptyStack()
    {
        var session = StartMusic(0, edit: doc =>
        {
            var audio = doc["world"]!["presentation"]!["audio"]!.AsArray();
            var reward = audio[1]!.DeepClone();
            reward["cue"] = "reward";
            reward["command"] = 27;
            reward["modernEndStep"] = 168;
            audio.Add(reward);
            doc["world"]!["programs"]![0]!["instructions"] = new JsonArray(
                Cue("Sound", "town"), Cue("Sound", "join"), Cue("Sound", "reward"),
                Cue("PreviousMusic"), Cue("PreviousMusic"), Cue("PreviousMusic"),
                JsonNode.Parse("""{"op":"end"}"""));
        });

        var rewardGeneration = session.Current.Story.Music!.Generation;
        var reward = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Assert.Equal(new[] { "join", "town" }, session.Current.Story.Music!.Previous);
        Accept(session, new CompletePresentation(reward.Token, reward.Cue.Kind));
        var first = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        var resumed = session.Current.Story.Music!;
        Assert.Equal("join", resumed.Cue);
        Assert.Equal(505, resumed.EndStep);
        Assert.Equal(new[] { "town" }, resumed.Previous);
        Assert.Equal(first.Token.Value, resumed.Generation);
        Assert.NotEqual(rewardGeneration, resumed.Generation);
        Assert.Equal("stale-or-wrong-music", Send(session, new CompleteMusic(rewardGeneration, "reward")).Failure!.Code);

        Accept(session, new CompletePresentation(first.Token, first.Cue.Kind));
        var second = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Assert.Equal("town", session.Current.Story.Music!.Cue);
        Assert.Empty(session.Current.Story.Music.Previous);
        Assert.Equal("music-previous-unavailable", Send(session, new CompletePresentation(second.Token, second.Cue.Kind)).Failure!.Code);
    }

    [Fact]
    public void GenerationsRejectStaleDuplicateAndInterferingCompletions()
    {
        var session = StartMusic(0);
        var music = session.Current.Story.Music!;
        var snapshot = session.Current;
        Assert.NotNull(Send(session, new CompleteMusic(music.Generation - 1, music.Cue)).Failure);
        Assert.NotNull(Send(session, new CompleteMusic(music.Generation, "town")).Failure);
        Assert.Same(snapshot, session.Current);
        Accept(session, new CompleteMusic(music.Generation, music.Cue));
        Assert.IsType<MusicWait>(session.Current.Story.Wait);
        var received = session.Current;
        Assert.NotNull(Send(session, new CompleteMusic(music.Generation, music.Cue)).Failure);
        Assert.Same(received, session.Current);
        var error = Assert.Throws<Sf2.Remake.Domain.Battles.BattleRuleException>(() =>
            ExplorationMusicRunner.Request(session.Definition.Exploration!, session.Current, "town", new(991)));
        Assert.Equal("music-helper-interference", error.Code);
    }

    [Fact]
    public void DuplicateCurrentCuePreservesProgressAndPriorReplacementStartsNewGeneration()
    {
        var session = StartMusic(0, "ABC");
        DrainTextWork(session);
        var requested = session.Current.Story.Music!;
        Accept(session, new CompleteMusic(requested.Generation, requested.Cue));
        var current = session.Current;
        var music = current.Story.Music!;
        Assert.True(music.Step > 0);
        Assert.True(music.ActualDone);
        var same = ExplorationMusicRunner.Request(session.Definition.Exploration!, current, music.Cue, new(998));
        Assert.Same(music, same);
        var other = ExplorationMusicRunner.Request(session.Definition.Exploration!, current, "town", new(999))!;
        Assert.Equal(999, other.Generation);
        Assert.Null(other.EndStep);
        var replaced = current.WithStory(current.Story.Copy(current.Story.Cursor, current.Story.Wait, music: other));
        var restarted = ExplorationMusicRunner.Request(session.Definition.Exploration!, replaced, "join", new(1000))!;
        Assert.Equal(0, restarted.Step);
        Assert.Equal(1000, restarted.Generation);
        Assert.False(restarted.ActualDone);
        var reject = ExplorationDispatcher.Submit(session.Definition,
            replaced.WithStory(replaced.Story.Copy(replaced.Story.Cursor, replaced.Story.Wait, music: restarted)),
            new CompleteMusic(music.Generation, music.Cue));
        Assert.Equal("stale-or-wrong-music", reject.Failure!.Code);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OrdinaryPreviousRestoresHistoryBeforeDuplicateAndFiniteRequest(bool looping)
    {
        var session = StartMusic(0, edit: doc =>
        {
            var audio = doc["world"]!["presentation"]!["audio"]!.AsArray();
            var ordinary = audio[0]!.DeepClone();
            ordinary["cue"] = "ordinary"; ordinary["command"] = 9;
            if (looping) { ordinary["loopBegin"] = 0; ordinary["loopEnd"] = 2; }
            audio.Add(ordinary);
            var instructions = doc["world"]!["programs"]![0]!["instructions"]!.AsArray();
            instructions.Insert(1, Cue("Sound", "ordinary"));
            instructions.Insert(2, Cue("PreviousMusic"));
            instructions.Insert(3, Cue("Sound", "town"));
        });
        var previous = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Assert.Equal(PresentationCueKind.PreviousMusic, previous.Cue.Kind);
        var restored = session.Current.Story.Music!;
        Assert.Equal("town", restored.Cue);
        Assert.Empty(restored.Previous);
        Assert.Equal(previous.Token.Value, restored.Generation);
        Assert.Null(restored.EndStep);
        long tick = session.Current.Story.SimulationTick;
        Accept(session, new CompletePresentation(previous.Token, previous.Cue.Kind));
        var duplicate = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Assert.Equal("town", duplicate.Cue.Resource);
        Assert.Same(restored, session.Current.Story.Music);
        Accept(session, new CompletePresentation(duplicate.Token, duplicate.Cue.Kind));
        var sound = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        var finite = session.Current.Story.Music!;
        Assert.Equal("join", finite.Cue);
        Assert.Equal(new[] { "town" }, finite.Previous);
        Assert.Equal(0, finite.Step);
        Accept(session, new CompletePresentation(sound.Token, sound.Cue.Kind));
        Accept(session, new CompleteMusic(finite.Generation, finite.Cue));
        Assert.IsType<MusicWait>(session.Current.Story.Wait);
        Assert.Equal(tick, session.Current.Story.SimulationTick);
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, 600));
        Assert.Equal(tick + 507, session.Current.Story.SimulationTick);
        Assert.Equal("town", session.Current.Story.Music!.Cue);
        Assert.Empty(session.Current.Story.Music!.Previous);
        Assert.Equal(PresentationCueKind.PreviousMusic, Assert.IsType<PresentationWait>(session.Current.Story.Wait).Cue.Kind);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void ContextRoundTripInvalidatesHistoryUntilANewRequest(bool areaOnly, bool requestAgain)
    {
        var session = StartMusic(0, edit: doc =>
        {
            var world = doc["world"]!;
            var audio = world["presentation"]!["audio"]!.AsArray();
            var ordinary = audio[0]!.DeepClone();
            ordinary["cue"] = "ordinary"; ordinary["command"] = 9;
            ordinary["loopBegin"] = 0; ordinary["loopEnd"] = 2; audio.Add(ordinary);
            string origin = world["maps"]![0]!["id"]!.GetValue<string>();
            string target = areaOnly ? origin : world["maps"]![1]!["id"]!.GetValue<string>();
            foreach (var map in world["maps"]!.AsArray()) { map!["onLoad"] = null; map["battle"] = null; }
            if (areaOnly)
            {
                var areas = world["maps"]![0]!["areas"]!.AsArray();
                var second = areas[0]!.DeepClone(); second["minX"] = 16;
                areas[0]!["maxX"] = 15; areas.Add(second);
            }
            foreach (var visual in world["presentation"]!["maps"]!.AsArray())
                visual!["music"] = JsonNode.Parse("""[{"field":8,"battle":8},{"field":8,"battle":8}]""");
            JsonNode Transfer(string map, int x) => JsonSerializer.SerializeToNode(new
                { op = "transfer", map, position = new { x, y = 1 }, facing = 1, loadMode = "rebuild" })!;
            var instructions = new JsonArray(Cue("Sound", "town"), Cue("Sound", "ordinary"),
                JsonNode.Parse("""{"op":"wait-ticks","ticks":1}"""),
                Transfer(target, areaOnly ? 20 : 1), Transfer(origin, 1));
            if (requestAgain) { instructions.Add(Cue("Sound", "town")); instructions.Add(Cue("Sound", "join")); }
            else instructions.Add(Cue("PreviousMusic"));
            instructions.Add(JsonNode.Parse("""{"op":"end"}"""));
            world["programs"]![0]!["instructions"] = instructions;
        });
        var result = Send(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        Assert.Equal(2, result.Observations.Count(o => o.Kind == "map-transferred"));
        if (!requestAgain)
        {
            Assert.Equal("music-context-replaced", result.Failure!.Code);
            Assert.False(session.Current.Story.Music!.HistoryBound);
            return;
        }
        Assert.Null(result.Failure);
        var reset = session.Current.Story.Music!;
        Assert.True(reset.HistoryBound);
        Assert.Equal("town", reset.Cue);
        Assert.Empty(reset.Previous);
        Assert.Null(reset.EndStep);
        var establish = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Accept(session, new CompletePresentation(establish.Token, establish.Cue.Kind));
        var music = session.Current.Story.Music!;
        Assert.True(music.HistoryBound);
        Assert.Equal("join", music.Cue);
        Assert.Equal(new[] { "town" }, music.Previous);
        Assert.Equal(0, music.Step);
        var sound = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Accept(session, new CompletePresentation(sound.Token, sound.Cue.Kind));
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Same(music, session.Current.Story.Music);
    }

    [Fact]
    public void BattleReturnRestoresAreaMusicEvenWhenMapAndAreaAreUnchanged()
    {
        var session = StartMusic(0, edit: doc =>
        {
            foreach (var map in doc["world"]!["maps"]!.AsArray()) map!["onLoad"] = null;
            foreach (var visual in doc["world"]!["presentation"]!["maps"]!.AsArray())
                visual!["music"] = JsonNode.Parse("""[{"field":8,"battle":8}]""");
            doc["world"]!["programs"]![0]!["instructions"] = new JsonArray(
                Cue("Sound", "town"), Cue("Sound", "join"),
                JsonNode.Parse("""{"op":"wait-ticks","ticks":1}"""),
                JsonNode.Parse("""{"op":"battle-return-map"}"""),
                JsonNode.Parse("""{"op":"wait-ticks","ticks":1}"""),
                JsonNode.Parse("""{"op":"end"}"""));
        });
        var before = session.Current;
        var field = before.Exploration!;
        var current = before.WithStory(before.Story.Copy(before.Story.Cursor, before.Story.Wait,
            outcomeReturn: new(field.Map, field.PlayerEntity.Position, 1)));
        var result = ExplorationDispatcher.Submit(session.Definition, current,
            new AdvanceSimulation(current.Story.Wait!.Token));
        Assert.Null(result.Failure);
        Assert.Equal(field.Map, result.Snapshot.Exploration!.Map);
        Assert.Equal("town", result.Snapshot.Story.Music!.Cue);
        Assert.Equal("join", result.Snapshot.Story.Music.Previous[0]);
        Assert.Single(result.Observations, row => row.Kind == "field-map-music-selected" && row.Detail == "town");
    }

    [Fact]
    public void OutcomeFieldMusicBindsTheFirstFiniteJoinAfterBattleHistoryWasInvalidated()
    {
        var session = StartMusic(0, edit: doc =>
        {
            foreach (var visual in doc["world"]!["presentation"]!["maps"]!.AsArray())
                visual!["music"] = JsonNode.Parse("""[{"field":8,"battle":8}]""");
        });
        var before = session.Current;
        var unbound = before.WithStory(before.Story.Copy(null,
            music: before.Story.Music! with { HistoryBound = false, EndStep = null }));
        var current = ExplorationMusicRunner.SelectFieldMusic(session.Definition.Exploration!, unbound, []);
        var join = ExplorationMusicRunner.Request(session.Definition.Exploration!, current, "join",
            new(current.ObservationSequence + 1));
        Assert.True(join!.HistoryBound);
        Assert.Equal(505, join.EndStep);
        Assert.Equal(new[] { "town" }, join.Previous);
    }

    private static GameSession StartMusic(int ticks, string? text = null, int speed = 2, int width = 6,
        string name = "Name", bool enabled = false, int command = 19, int end = 505, Action<JsonNode>? edit = null)
    {
        var session = StartFieldText(text ?? "A", speed: speed, width: width, name: name, enabled: enabled, npcRandom: true, configure: doc =>
        {
            byte[] pcm = [0, 0, 0, 0];
            object Audio(string cue, int id, int? step) => new { cue, command = id, timerB = 192, sampleRate = 8000,
                channels = 1, sampleFrames = 2, pcm16 = Convert.ToBase64String(pcm), sha256 = Convert.ToHexString(SHA256.HashData(pcm)),
                loopBegin = (int?)null, loopEnd = (int?)null, modernEndStep = step };
            var town = JsonSerializer.SerializeToNode(Audio("town", 8, null))!;
            town.AsObject().Remove("modernEndStep");
            doc["world"]!["presentation"]!["audio"] = new JsonArray(town, JsonSerializer.SerializeToNode(Audio("join", command, end)));
            var instructions = new JsonArray(Cue("Sound", "town"), Cue("Sound", "join"));
            if (ticks > 0) instructions.Add(JsonNode.Parse($$"""{"op":"wait-ticks","ticks":{{ticks}}}"""));
            if (text is not null)
            {
                instructions.Add(JsonNode.Parse("""{"op":"text-cursor","text":100}"""));
                instructions.Add(JsonNode.Parse("""{"op":"show-text","mode":"single","speaker":null,"explicitWindows":true,"waitForAcknowledgement":false}"""));
            }
            instructions.Add(Cue("SoundWait")); instructions.Add(Cue("PreviousMusic"));
            instructions.Add(JsonNode.Parse("""{"op":"wait-text-input"}"""));
            instructions.Add(JsonNode.Parse("""{"op":"close-text"}"""));
            instructions.Add(JsonNode.Parse("""{"op":"wait-ticks","ticks":10}"""));
            instructions.Add(JsonNode.Parse("""{"op":"end"}"""));
            doc["world"]!["programs"]![0]!["instructions"] = instructions;
            edit?.Invoke(doc);
        });
        for (int i = 0; i < 2; i++)
        {
            var sound = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
            Assert.NotNull(Send(session, new AdvanceSimulation(sound.Token)).Failure);
            Accept(session, new CompletePresentation(sound.Token, sound.Cue.Kind));
        }
        if (ticks > 0) Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, ticks));
        return session;
    }

    private static JsonNode Cue(string kind, string? resource = null) => JsonSerializer.SerializeToNode(new
        { op = "present", kind, resource, entity = (string?)null, position = (object?)null })!;
}
