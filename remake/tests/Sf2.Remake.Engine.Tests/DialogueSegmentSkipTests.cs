using System.Text.Json;
using System.Text.Json.Nodes;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class DialogueSegmentSkipTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void OutcomeReadingStopsBeforeReturnAndKeepsCombatAccounting(bool win, bool autoWin)
    {
        GameSession ReachOutcome()
        {
            var session = Start("progression-outcome-" + (win ? "victory" : "defeat"));
            Accept(session, new Interact(new("ferryman")));
            ToBoundary(session, s => s.HasBattleControl);
            Assert.False(DialogueSegmentSkip.Eligible(session.Current));
            if (autoWin) Accept(session, new DebugWinBattle());
            else
            {
                SessionResult action;
                if (win)
                {
                    Accept(session, new Confirm());
                    Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
                    Accept(session, new SelectTarget(new("enemy")));
                    action = Accept(session, new Confirm());
                }
                else action = Stay(session);
                var scene = Assert.IsType<BattleSceneState>(session.Current.BattleScene);
                Assert.NotNull(Send(session, new SkipDialogueSegment(scene.Token)).Failure);
                FinishBattleScenes(session, action);
            }
            return session;
        }

        var normal = ReachOutcome();
        var skipped = ReachOutcome();
        Assert.NotNull(skipped.Current.Story.EnteringBattle);
        Assert.Equal(win ? ProgramContinuation.VictoryProgramFinished : ProgramContinuation.DefeatProgramFinished,
            skipped.Current.Story.Continuation);
        Begin(skipped);
        var passage = FinishSkip(skipped);
        Assert.Single(passage, o => o.Kind == "dialogue-skip-stopped" && o.Detail == "outcome-return");
        Assert.Single(passage, o => o.Kind == (win ? "battle-completed-set" : "defeat-recovered"));
        Assert.Equal(ProgramContinuation.OutcomeMapLoaded, skipped.Current.Story.Continuation);
        ToBoundary(normal, s => s.CanWaitAtInput);
        ToBoundary(skipped, s => s.CanWaitAtInput);
        Equivalent(normal.Current, skipped.Current);
        Assert.Equal(JsonSerializer.Serialize(normal.Current.Exploration!.Party.Actors),
            JsonSerializer.Serialize(skipped.Current.Exploration!.Party.Actors));
        Assert.Equal(JsonSerializer.Serialize(normal.Current.Exploration.Party.ItemCustody),
            JsonSerializer.Serialize(skipped.Current.Exploration.Party.ItemCustody));
    }

    [Fact]
    public void BeforeBattleShopDisarmsEntryAndOnlyFreshInputSkipsTheNextReading()
    {
        var basis = Assert.IsType<ExplorationReadAccepted>(Reader(Document("harbor-arrival")).Read());
        var content = basis.Definition.Exploration!;
        var before = new StoryProgram("before-battle", [new ShowText(TextDisplayMode.Single, null, TextId: 100),
            new OpenShop(ShopServiceTests.Terms), new ShowText(TextDisplayMode.Single, null, TextId: 101), new EndProgram()]);
        var world = new ExplorationDefinition(content.Maps.Values,
            content.Programs.Values.Where(p => p.Id != before.Id).Append(before), content.Texts);
        var definition = new ScenarioDefinition("before-battle-shop", basis.Definition.Encounters.Values, exploration: world);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition, new ExplorationStartInput(
            new("yard-map"), basis.Start.Player, basis.Start.Position, basis.Start.Facing, basis.Start.Speed,
            [13], basis.Start.Party))).Session;
        var gold = session.Current.Exploration!.Party.Gold;
        Accept(session, new SkipBattleEntry());
        var result = Accept(session, new AdvanceBattleEntrySkip());
        var shop = Assert.IsType<ShopWait>(result.Snapshot.Story.Wait);
        Assert.Null(result.Snapshot.Story.EntrySkip);
        Assert.False(BattleEntrySkip.Eligible(session.Current));
        Assert.NotNull(Send(session, new SkipBattleEntry()).Failure);
        Accept(session, new BackShop(shop.Token));
        Assert.Equal(gold, session.Current.Exploration!.Party.Gold);
        Assert.Equal(101, Assert.IsType<DialogueWait>(session.Current.Story.Wait).Text);
        Assert.Null(session.Current.Story.EntrySkip);
        Accept(session, new SkipBattleEntry());
    }

    [Fact]
    public void DefeatedActorStagingYieldsBeforeTheVictoryRootReads()
    {
        var (original, before) = BattleEndPositionTests.DefeatedContext();
        var world = new ExplorationDefinition(original.Exploration!.Maps.Values,
            [new("defeated", [new ShowText(TextDisplayMode.Single, null, TextId: 1), new WriteFlag(179, true), new EndProgram()]),
             new("after", [new ShowText(TextDisplayMode.Single, null, TextId: 2), new EndProgram()])],
            new Dictionary<int, string> { [1] = "Before the defeated actor leaves.", [2] = "After victory." });
        var definition = new ScenarioDefinition("staging", original.Encounters.Values, exploration: world,
            battleScenes: original.BattleScenes);
        var rules = Sf2.Remake.Application.Gameplay.RuleCompositions.Sf2();
        // The controlled victory path also plays required defeated-actor staging.
        before = before.WithStory(before.Story.Copy(null, defeatedScene: before.Story.DefeatedScene! with { DebugVictory = true }));
        var staged = BattleDefeatedProgram.Begin(definition, new(before, [], before.StopReason), rules);
        Assert.Null(staged.Failure);
        var text = Assert.IsType<DialogueWait>(staged.Snapshot.Story.Wait);
        var request = DialogueSegmentSkip.Submit(definition, staged.Snapshot, new SkipDialogueSegment(text.Token), rules);
        Assert.Null(request.Failure);
        var result = DialogueSegmentSkip.Submit(definition, request.Snapshot, new AdvanceDialogueSegmentSkip(), rules);
        Assert.Null(result.Failure);
        Assert.Single(result.Observations, o => o.Kind == "enemy-defeated-program-finished");
        Assert.Single(result.Observations, o => o.Kind == "outcome-program-started");
        Assert.Single(result.Observations, o => o.Kind == "dialogue-skip-stopped" && o.Detail == "defeated-program-finished");
        Assert.Equal(2, Assert.IsType<DialogueWait>(result.Snapshot.Story.Wait).Text);
        Assert.Contains(179, result.Snapshot.Story.Flags);
        Assert.Null(result.Snapshot.Story.SegmentSkip);
        Assert.True(DialogueSegmentSkip.Eligible(result.Snapshot));
    }

    [Fact]
    public void RegionStoryFinishesItsNestedProgramAndYieldsBeforeAppearanceDelivery()
    {
        GameSession Open() => BattleRegionProgramTests.Start([
            new CallProgram(new("child", 0)), new WaitProgramTicks(3),
            new PresentCue(PresentationCueKind.CameraWait), new WriteFlag(400, true),
            new CallProgram(new("child", 0)), new EndProgram()]).Session;
        var normal = Open();
        var skipped = Open();
        Begin(skipped);
        Accept(skipped, new AdvanceDialogueSegmentSkip());
        var camera = Assert.IsType<PresentationWait>(skipped.Current.Story.Wait);
        var held = skipped.Current;
        Accept(skipped, new AdvanceDialogueSegmentSkip());
        Assert.Same(held, skipped.Current);
        Assert.DoesNotContain(400, held.Story.Flags);
        Accept(skipped, new CompletePresentation(camera.Token, camera.Cue.Kind));
        var tail = FinishSkip(skipped);
        Assert.Single(tail, o => o.Kind == "dialogue-skip-stopped" && o.Detail == "round-program-finished");
        ToBoundary(normal, s => s.BattleRound?.Program == false);
        Assert.Equal(normal.Current.Story.Flags, skipped.Current.Story.Flags);
        Assert.Contains(400, skipped.Current.Story.Flags);
        Assert.Equal(normal.Current.Battle.MainSeed, skipped.Current.Battle.MainSeed);
        Assert.Equal(normal.Current.Story.SimulationTick, skipped.Current.Story.SimulationTick);
        Assert.Equal(normal.Current.BattleRound!.Actor, skipped.Current.BattleRound!.Actor);
        Assert.NotNull(Send(skipped, new SkipDialogueSegment(skipped.Current.BattleRound.Token)).Failure);
    }

    [Fact]
    public void AuthoredBoundaryLeavesTheNextReadingForFreshInput()
    {
        var session = Start("harbor-arrival", document =>
        {
            var body = document["world"]!["programs"]![0]!["instructions"]!.AsArray();
            body.Insert(2, Parse("""{"op":"segment-boundary"}"""));
            body.Insert(3, Parse("""{"op":"text-cursor","text":100}"""));
            body.Insert(4, body[1]!.DeepClone());
        });
        Accept(session, new Interact(new("ferryman")));
        var first = session.Current.Story.Wait!.Token;
        Begin(session);
        var passage = FinishSkip(session);
        Assert.Contains(passage, row => row.Kind == "dialogue-skip-stopped" && row.Detail == "segment-boundary");
        Assert.NotEqual(first, Assert.IsType<DialogueWait>(session.Current.Story.Wait).Token);
        Assert.Null(session.Current.Story.SegmentSkip);
        Begin(session);
        FinishSkip(session);
        Assert.IsType<ChoiceWait>(session.Current.Story.Wait);
        Assert.DoesNotContain(10, session.Current.Story.Flags);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TalkRunsNestedWorkThroughChoiceAndRequiresAnotherRequestAfterSelection(bool yes)
    {
        GameSession Open()
        {
            var session = Start("harbor-arrival", document =>
            {
                var programs = document["world"]!["programs"]!.AsArray();
                programs[0]!["instructions"]!.AsArray().Insert(2, Parse("""
                    {"op":"call","target":{"program":"asides","instruction":0}}
                    """));
                programs.Add(Parse("""
                    {"id":"asides","instructions":[
                       {"op":"text-cursor","text":100},{"op":"show-text","mode":"single","speaker":null},
                       {"op":"set-flag","flag":137,"value":true},{"op":"wait-ticks","ticks":3},{"op":"end"}
                    ]}
                    """));
            });
            Accept(session, new Interact(new("ferryman")));
            return session;
        }
        var normal = Open();
        var skipped = Open();
        ToBoundary(normal, current => current.Story.Wait is ChoiceWait);
        Begin(skipped);
        var fast = FinishSkip(skipped);

        var reached = Assert.IsType<ChoiceWait>(skipped.Current.Story.Wait);
        Assert.DoesNotContain(10, skipped.Current.Story.Flags);
        Assert.Contains(137, skipped.Current.Story.Flags);
        Assert.Single(fast, row => row.Kind == "program-instruction" && row.Detail == nameof(WriteFlag));
        Assert.Equal(2, fast.Count(row => row.Kind == "text-acknowledgement-skipped"));
        Assert.Contains(fast, row => row.Kind == "dialogue-skip-stopped" && row.Detail == "decision");
        Equivalent(normal.Current, skipped.Current);
        Assert.NotNull(Send(skipped, new SkipDialogueSegment(reached.Token)).Failure);
        Accept(skipped, new ChooseDialogue(reached.Token, yes));
        Accept(normal, new ChooseDialogue(normal.Current.Story.Wait!.Token, yes));
        Assert.Null(skipped.Current.Story.SegmentSkip);
        Equivalent(normal.Current, skipped.Current);
    }

    [Theory]
    [InlineData("A{W1}B{D2}{W2}C", 1)]
    [InlineData("A{W2}B{D3}{W1}C", 2)]
    public void BoundWaitsPreserveAcceptingServiceAndRng(string text, int speed)
    {
        GameSession Open() => ExplorationTextWaitTests.StartFieldText(text, speed, enabled: true,
            npcRandom: true, second: "D{W1}");
        var normal = Open();
        var skipped = Open();
        ToBoundary(normal, current => current.CanWaitAtInput);
        Begin(skipped);
        var fast = FinishSkip(skipped);
        Assert.True(skipped.Current.CanWaitAtInput);
        Assert.Contains(fast, row => row.Kind == "text-delivery-skipped");
        Assert.Contains(fast, row => row.Kind == "text-w2-accepted");
        Assert.Contains(fast, row => row.Kind == "text-w1-accepted");
        Equivalent(normal.Current, skipped.Current);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MapAdmissionRetiresRequestBeforeDestinationInitAndKeepsDeliveryReal(bool queued)
    {
        GameSession Open() => ExplorationTextWaitTests.StartFieldText("Board{W1}", configure: document =>
        {
            var world = document["world"]!;
            var maps = world["maps"]!.AsArray();
            var stage = maps[0]!.DeepClone();
            stage["id"] = "stage";
            stage["events"] = new JsonArray();
            maps.Add(stage);
            var destination = maps[0]!.DeepClone();
            destination["id"] = "destination";
            destination["events"] = new JsonArray();
            destination["onLoad"] = Parse("""{"program":"voyage","instruction":0}""");
            maps.Add(destination);
            var projections = world["presentation"]!["maps"]!.AsArray();
            foreach (string mapId in new[] { "stage", "destination" })
            {
                var projection = projections[0]!.DeepClone();
                projection["map"] = mapId;
                projections.Add(projection);
            }
            document["start"]!["display"] = Parse("""
                {"period":1,"base":{"color2":546,"color3":1092},"current":{"color2":546,"color3":1092},"visibility":"base-restored"}
                """);
            foreach (var map in maps) map!["basePalette"] = Parse("""{"color2":546,"color3":1092}""");
            var programs = world["programs"]!.AsArray();
            var instructions = programs[0]!["instructions"]!.AsArray();
            instructions.RemoveAt(instructions.Count - 1);
            foreach (var instruction in Parse("""
                [{"op":"present","kind":"FadeOut","resource":"black","entity":null,"position":null},
                 {"op":"scene-map","map":"stage","camera":{"x":0,"y":0}},
                 {"op":"present","kind":"FadeIn","resource":"black","entity":null,"position":null,"fullBlack":{"period":2}},
                 {"op":"set-flag","flag":149,"value":true}]
                """).AsArray()) instructions.Add(instruction!.DeepClone());
            instructions.Add(Parse(queued
                ? """{"op":"queue-warp","map":"destination","position":{"x":1,"y":1},"facing":1}"""
                : """{"op":"transfer","map":"destination","position":{"x":1,"y":1},"facing":1,"loadMode":"rebuild"}"""));
            instructions.Add(Parse("""{"op":"end"}"""));
            programs.Add(Parse("""
                {"id":"voyage","instructions":[{"op":"text-cursor","text":101},
                  {"op":"show-text","mode":"single","speaker":"ferryman","explicitWindows":true},
                  {"op":"close-text"},{"op":"set-flag","flag":150,"value":true},{"op":"end"}]}
                """));
        });
        var normal = Open();
        var skipped = Open();
        ToBoundary(normal, current => current.Story.Wait is FieldTextWait { Text: 101 });
        Begin(skipped);
        var fast = FinishSkip(skipped);
        if (queued) ToBoundary(skipped, current => current.Story.Wait is FieldTextWait { Text: 101 });
        Assert.Equal("destination", skipped.Current.Exploration!.Map.Value);
        var reading = Assert.IsType<FieldTextWait>(skipped.Current.Story.Wait);
        Assert.Equal(101, reading.Text);
        Assert.False(reading.Revealed);
        Assert.Contains(149, skipped.Current.Story.Flags);
        Assert.DoesNotContain(150, skipped.Current.Story.Flags);
        Assert.True(fast.FindIndex(row => row.Detail == "LoadSceneMap") <
            fast.FindIndex(row => row.Kind == "dialogue-skip-stopped" &&
                row.Detail == (queued ? "warp-admission" : "map-admission")));
        if (!queued) Assert.Single(fast, row => row.Kind == "map-transferred");
        Assert.Contains(fast, row => row.Kind == "presentation-completed");
        Equivalent(normal.Current, skipped.Current);

        ToBoundary(normal, current => current.CanWaitAtInput);
        Begin(skipped);
        FinishSkip(skipped);
        Assert.Contains(150, skipped.Current.Story.Flags);
        Assert.True(skipped.Current.CanWaitAtInput);
        Equivalent(normal.Current, skipped.Current);

        long tick = normal.Current.Story.SimulationTick;
        Accept(normal, new WaitAtInput());
        Accept(skipped, new WaitAtInput());
        Assert.Equal(tick + 1, normal.Current.Story.SimulationTick);
        Equivalent(normal.Current, skipped.Current);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void InvalidFlashStopsAtTheReachedCueAfterOneFlagWrite(bool skip)
    {
        var session = Start("harbor-arrival", document =>
        {
            var body = document["world"]!["programs"]![0]!["instructions"]!.AsArray();
            body.Insert(2, Parse("""{"op":"set-flag","flag":171,"value":true}"""));
            body.Insert(3, Parse("""
                {"op":"present","kind":"FlashWhite","resource":"white-pulses","durationTicks":7,"entity":null,"position":null}
                """));
        });
        Accept(session, new Interact(new("ferryman")));
        var reading = Assert.IsType<DialogueWait>(session.Current.Story.Wait);
        long tick = session.Current.Story.SimulationTick;
        if (skip) Begin(session);
        var result = Send(session, skip ? new AdvanceDialogueSegmentSkip() : new Acknowledge(reading.Token));

        Assert.Equal("flash-pulse-binding", result.Failure?.Code);
        Assert.Equal(SessionStopReason.Unsupported, session.Current.StopReason);
        Assert.Equal(3, session.Current.Story.Cursor!.Value.Instruction);
        Assert.Equal(tick, session.Current.Story.SimulationTick);
        Assert.Contains(171, session.Current.Story.Flags);
        Assert.Single(result.Observations, row => row.Detail == nameof(WriteFlag));
        Assert.Null(session.Current.Story.Wait);
        Assert.Null(session.Current.Story.SegmentSkip);
    }

    [Fact]
    public void FaultKeepsCommittedPrefixAndStopsRequest()
    {
        var session = Story(new WriteFlag(171, true), new UnsupportedInstruction("unknown", "test"));
        Begin(session);
        var result = Send(session, new AdvanceDialogueSegmentSkip());
        Assert.Equal("program-opcode", result.Failure?.Code);
        Assert.Equal(SessionStopReason.Unsupported, session.Current.StopReason);
        Assert.Contains(171, session.Current.Story.Flags);
        Assert.Null(session.Current.Story.SegmentSkip);
        Assert.Single(result.Observations, row => row.Kind == "dialogue-skip-stopped");
    }

    [Fact]
    public void MapInitUnlockingBattleStopsFieldSkipBeforeBeforeBattleDialogue()
    {
        var session = Start("harbor-arrival", document =>
        {
            var start = document["start"]!;
            start.AsObject().Remove("program");
            start["map"] = "yard-map";
            start["flags"] = new JsonArray();
            var world = document["world"]!;
            world["maps"]![1]!["onLoad"] = Parse("""{"program":"init-unlocks-battle","instruction":0}""");
            world["programs"]!.AsArray().Add(Parse("""
                {"id":"init-unlocks-battle","instructions":[
                   {"op":"text-cursor","text":100},{"op":"show-text","mode":"single","speaker":null},
                   {"op":"set-flag","flag":13,"value":true},{"op":"end"}
                ]}
                """));
        });
        Assert.Equal(ProgramContinuation.MapLoaded, session.Current.Story.Continuation);
        Assert.DoesNotContain(13, session.Current.Story.Flags);
        Begin(session);
        var result = Accept(session, new AdvanceDialogueSegmentSkip());
        var events = result.Observations.ToList();
        int stopped = events.FindIndex(row => row.Kind == "dialogue-skip-stopped" && row.Detail == "battle-admission");
        int selected = events.FindIndex(row => row.Kind == "battle-selected");
        Assert.True(stopped >= 0 && selected > stopped);
        Assert.Single(events, row => row.Kind == "text-acknowledgement-skipped");
        Assert.DoesNotContain(events, row => row.Kind is "battle-initialized" or "battle-loaded");
        Assert.Contains(13, session.Current.Story.Flags);
        Assert.Null(session.Current.Story.SegmentSkip);
        Assert.Equal(ProgramContinuation.BeforeBattleFinished, session.Current.Story.Continuation);
        Assert.Equal(101, Assert.IsType<DialogueWait>(session.Current.Story.Wait).Text);
        Assert.NotNull(Send(session, new AdvanceDialogueSegmentSkip()).Failure);
        Accept(session, new SkipBattleEntry());
        Assert.NotNull(session.Current.Story.EntrySkip);
    }

    [Fact]
    public void EntryDialogueNeedsTheIndependentBattleSkipRequest()
    {
        var session = Start("harbor-arrival", document =>
        {
            var acceptance = document["world"]!["programs"]![1]!["instructions"]!.AsArray();
            acceptance.Insert(0, Parse("""{"op":"text-cursor","text":100}"""));
            acceptance.Insert(1, Parse("""{"op":"show-text","mode":"single","speaker":null}"""));
        });
        Accept(session, new Interact(new("ferryman")));
        OrdinaryStep(session);
        var choice = Assert.IsType<ChoiceWait>(session.Current.Story.Wait);
        Accept(session, new ChooseDialogue(choice.Token, true));
        Begin(session);
        var fast = FinishSkip(session);
        Assert.Contains(fast, row => row.Kind == "dialogue-skip-stopped" && row.Detail == "map-admission");
        ToBoundary(session, current => current.Story.Wait is DialogueWait && BattleEntrySkip.Eligible(current));
        var intro = session.Current;
        Assert.False(DialogueSegmentSkip.Eligible(intro));
        Assert.NotNull(Send(session, new AdvanceDialogueSegmentSkip()).Failure);
        Assert.Same(intro, session.Current);
        Accept(session, new SkipBattleEntry());
        Assert.NotNull(session.Current.Story.EntrySkip);
    }

    [Fact]
    public void ConfirmedQuestItemUseCanSkipItsStoryOnceAndStopsAtTheQuestion()
    {
        const byte item = 112;
        var member = FieldInventoryTests.Giver;
        var basis = FieldInventoryTests.Session(carried: actor => actor.Actor == member
            ? actor with { SourceLoadout = new([item, 127, 127, 127], []) } : actor);
        var visited = basis.Current.Exploration!;
        var position = visited.PlayerEntity.Position;
        var map = new ExplorationMapDefinition(visited.Map, visited.Layout, visited.Definition.Traversal, [],
            [new(ExplorationEventKind.UseItem, position.X, position.Y, null, new("quest", 0), Item: item)]);
        var quest = new StoryProgram("quest", [new ShowText(TextDisplayMode.Single, null, TextId: 100),
            new RemovePartyItem(item), new ChooseYesNo(171), new EndProgram()]);
        var world = new ExplorationDefinition([map], [quest], basis.Definition.Exploration!.Texts);
        var definition = new ScenarioDefinition("quest-item", basis.Definition.Encounters.Values, exploration: world)
        {
            FieldPreparation = new([.. basis.Definition.FieldPreparation!.Items.Values, new(item, "Panel", false, true)],
                new Dictionary<byte, FieldRecoveryEffect> { [item] = FieldRecoveryEffect.MapEvent }),
        };
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition,
            new ExplorationStartInput(map.Map, visited.Player, position, 1, 32, [], visited.Party))).Session;
        Assert.False(DialogueSegmentSkip.Eligible(session.Current));
        Accept(session, new FieldUseItem(member, 0, item));
        Assert.IsType<ItemEventContext>(session.Current.Story.EventCaller);
        Begin(session);
        var passage = FinishSkip(session);
        Assert.Single(passage, o => o.Detail == nameof(RemovePartyItem));
        Assert.IsType<ChoiceWait>(session.Current.Story.Wait);
        Assert.DoesNotContain(171, session.Current.Story.Flags);
        Assert.DoesNotContain((ushort)item, session.Current.Exploration!.Party.Actors.Single(a => a.Actor == member).SourceLoadout!.Items);
        Assert.Null(session.Current.Story.SegmentSkip);
    }

    [Fact]
    public void ShopTakesControlWithoutPayment()
    {
        var session = Story(new OpenShop(ShopServiceTests.Terms), new WriteFlag(170, true), new EndProgram());
        uint? gold = session.Current.Exploration!.Party.Gold;
        Begin(session);
        FinishSkip(session);
        Assert.IsType<ShopWait>(session.Current.Story.Wait);
        Assert.Equal(gold, session.Current.Exploration!.Party.Gold);
        Assert.DoesNotContain(170, session.Current.Story.Flags);
        Assert.Null(session.Current.Story.SegmentSkip);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SearchOnlySkipsScriptedDescription(bool chest)
    {
        var words = new ushort[WorkingMapLayout.WordCount];
        var faced = new MapPosition(2, 1);
        if (chest) words[1 * 64 + 2] = 0x1800;
        var map = new ExplorationMapDefinition(new("search-plot"), new(words), new([new(0, 0, 63, 63)]), [], [],
            search: new(chest ? [new(faced, 160, null, 7)] : [], [],
                [new(faced, false, [100], new("search-body", 0))], 0xD801, 0xD802));
        var session = OpenMap(map, new("search-body",
            [new SetTextCursor(100), new ShowText(TextDisplayMode.Single, null), new WriteFlag(161, true), new EndProgram()]));
        Accept(session, new Search());
        if (chest)
        {
            var receipt = Assert.IsType<FieldSearchWait>(session.Current.Story.Wait);
            Assert.False(DialogueSegmentSkip.Eligible(session.Current));
            Assert.NotNull(Send(session, new SkipDialogueSegment(receipt.Token)).Failure);
            Assert.Equal((uint)7, session.Current.Exploration!.Party.Gold);
            Accept(session, new Acknowledge(receipt.Token));
            Assert.Contains(160, session.Current.Story.Flags);
            Assert.DoesNotContain(161, session.Current.Story.Flags);
        }
        else
        {
            Begin(session);
            FinishSkip(session);
            Assert.Contains(161, session.Current.Story.Flags);
        }
        Assert.True(session.Current.CanWaitAtInput);
    }

    [Fact]
    public void ZoneSkipRetainsArrivalServiceAndOneTimeEffects()
    {
        var words = new ushort[WorkingMapLayout.WordCount];
        words[1 * 64 + 2] = 0x1400;
        var map = new ExplorationMapDefinition(new("zone-plot"), new(words), new([new(0, 0, 63, 63)]), [],
            [new(ExplorationEventKind.SourceZone, 2, 1, null, new("zone", 0), RequiredMarker: 0x1400,
                SourceInit: new([new SetEntitySpeed(64, 64), new IdleEntityAction()]))]);
        var body = new StoryProgram("zone",
            [new SetTextCursor(100), new ShowText(TextDisplayMode.Single, null), new WriteFlag(169, true), new EndProgram()]);
        GameSession Open()
        {
            var session = OpenMap(map, body);
            Accept(session, new Move(ExplorationDirection.East));
            ToBoundary(session, current => current.Story.Wait is DialogueWait);
            return session;
        }
        var normal = Open();
        var skipped = Open();
        ToBoundary(normal, current => current.CanWaitAtInput);
        Begin(skipped);
        var events = FinishSkip(skipped);
        Assert.Single(events, row => row.Kind == "zone-finished");
        Assert.Contains(169, skipped.Current.Story.Flags);
        Equivalent(normal.Current, skipped.Current);
    }

    [Fact]
    public void StaleInputAndCancelDoNotAdvanceAndCycleStopsAtBudget()
    {
        var session = Story(new WaitProgramTicks(1), new JumpProgram(new("script", 2)));
        var state = session.Current;
        Assert.NotNull(Send(session, new SkipDialogueSegment(new(state.Story.Wait!.Token.Value + 1))).Failure);
        Assert.Same(state, session.Current);
        Begin(session);
        Accept(session, new CancelDialogueSegmentSkip());
        Assert.Equal(state.Story.Wait, session.Current.Story.Wait);
        Assert.Null(session.Current.Story.SegmentSkip);
        Begin(session);
        var fast = FinishSkip(session, batches: BattleEntrySkip.RequestOperations / BattleEntrySkip.BatchOperations + 2);
        Assert.Contains(fast, row => row.Kind == "dialogue-skip-stopped" && row.Detail == "operation-budget");
        Assert.IsType<TickWait>(session.Current.Story.Wait);
    }

    private static GameSession Story(params StoryInstruction[] tail)
    {
        var basis = Assert.IsType<ExplorationReadAccepted>(Reader(Document("harbor-arrival")).Read());
        var map = basis.Definition.Exploration!.Maps[new("quay")];
        var world = new ExplorationDefinition([map],
            [new("script", [new SetTextCursor(100), new ShowText(TextDisplayMode.Single, null), .. tail])],
            basis.Definition.Exploration.Texts);
        var definition = new ScenarioDefinition("segment-skip", basis.Definition.Encounters.Values, exploration: world);
        return Assert.IsType<SessionStarted>(GameSession.Start(definition, new ExplorationStartInput(map.Map,
            basis.Start.Player, basis.Start.Position, basis.Start.Facing, basis.Start.Speed, [], basis.Start.Party,
            entryProgram: new ProgramLocation("script", 0)))).Session;
    }

    private static JsonNode Parse(string text) => JsonNode.Parse(text)!;

    private static GameSession OpenMap(ExplorationMapDefinition map, StoryProgram program)
    {
        var basis = Assert.IsType<ExplorationReadAccepted>(Reader(Document("harbor-arrival")).Read());
        var world = new ExplorationDefinition([map], [program], basis.Definition.Exploration!.Texts);
        var definition = new ScenarioDefinition("skip-entry", basis.Definition.Encounters.Values, exploration: world);
        return Assert.IsType<SessionStarted>(GameSession.Start(definition,
            new ExplorationStartInput(map.Map, new("player"), new(1, 1), 0, 32, [], basis.Start.Party))).Session;
    }

    private static void Begin(GameSession session)
    {
        Assert.True(DialogueSegmentSkip.Eligible(session.Current));
        Accept(session, new SkipDialogueSegment(session.Current.Story.Wait!.Token));
    }

    private static List<SessionObservation> FinishSkip(GameSession session, int batches = 100)
    {
        List<SessionObservation> observations = [];
        for (int step = 0; step < batches && session.Current.Story.SegmentSkip is not null; step++)
        {
            var result = DialogueSegmentSkip.RequiresDelivery(session.Current)
                ? OrdinaryStep(session)
                : Accept(session, new AdvanceDialogueSegmentSkip());
            if (batches < 200 || result.Observations.Any(row => row.Kind == "dialogue-skip-stopped"))
                observations.AddRange(result.Observations);
        }
        Assert.Null(session.Current.Story.SegmentSkip);
        return observations;
    }

    private static void ToBoundary(GameSession session, Func<SessionSnapshot, bool> matched)
    {
        for (int steps = 0; steps < 2500 && !matched(session.Current); steps++) OrdinaryStep(session);
        Assert.True(matched(session.Current), $"Boundary not reached: {session.Current.Story.Wait}");
    }

    private static SessionResult OrdinaryStep(GameSession session)
    {
        var current = session.Current;
        SessionCommand command = current.Story.Wait switch
        {
            _ when current.NeedsFieldWindowService => new AdvanceSimulation(current.Story.Wait!.Token),
            DialogueWait wait => new Acknowledge(wait.Token),
            W1TextWait { Revealed: false } wait => new CompleteTextReveal(wait.Token),
            FieldTextWait { LogicalDone: true, Revealed: false } wait => new CompleteTextReveal(wait.Token),
            W1TextWait or FieldTextWait { LogicalDone: true } => new Acknowledge(current.Story.Wait!.Token),
            PresentationWait wait => new CompletePresentation(wait.Token, wait.Cue.Kind),
            FullFadeWait { LogicalDone: true, ActualDone: false } wait => new CompletePresentation(wait.Token, wait.Kind),
            _ => new AdvanceSimulation(current.Story.Wait?.Token),
        };
        return Accept(session, command);
    }

    private static void Equivalent(SessionSnapshot normal, SessionSnapshot skipped)
    {
        var left = normal.Story;
        var right = skipped.Story;
        Assert.Equal(normal.StopReason, skipped.StopReason);
        Assert.Equal(left.Flags, right.Flags);
        Assert.Equal(left.SimulationTick, right.SimulationTick);
        Assert.Equal(left.Cursor, right.Cursor);
        Assert.Equal(left.Callers, right.Callers);
        Assert.Equal(left.RandomSeedCopy, right.RandomSeedCopy);
        Assert.Equal(left.TextWindow, right.TextWindow);
        Assert.Equal(left.LogicalView, right.LogicalView);
        Assert.Equal(left.LogicalText, right.LogicalText);
        Assert.Equal(left.Music?.Cue, right.Music?.Cue);
        Assert.Equal(normal.Exploration!.Map, skipped.Exploration!.Map);
        Assert.Equal(normal.Exploration!.PlayerEntity.Motion, skipped.Exploration!.PlayerEntity.Motion);
        Assert.Equal(normal.Exploration.AllEntities.Select(actor => (actor.Entity, actor.Motion, actor.Visible)),
            skipped.Exploration.AllEntities.Select(actor => (actor.Entity, actor.Motion, actor.Visible)));
        for (int y = 0; y < 64; y++)
            for (int x = 0; x < 64; x++)
                Assert.Equal(normal.Exploration.Layout[x, y], skipped.Exploration.Layout[x, y]);
        Assert.Equal(normal.Exploration.Party.Actors.Select(actor => (actor.Actor, actor.Hp, actor.Mp, actor.Exp)),
            skipped.Exploration.Party.Actors.Select(actor => (actor.Actor, actor.Hp, actor.Mp, actor.Exp)));
        Assert.Equal(normal.Exploration.Party.ActiveAllies, skipped.Exploration.Party.ActiveAllies);
        Assert.Equal(normal.Exploration.Party.MainSeed, skipped.Exploration.Party.MainSeed);
        Assert.Equal(normal.Exploration.Party.ThinkingSeed, skipped.Exploration.Party.ThinkingSeed);
        Assert.Equal(normal.Exploration.Party.Gold, skipped.Exploration.Party.Gold);
    }
}
