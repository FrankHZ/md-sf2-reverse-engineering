using System.Text.Json;
using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class NazcaProgramClosureTests
{
    // Finite procedural facts use authored positions, rectangles, palette words and prose.
    private const string Flicker = """{"op":"scene-palette-fade","banks":1,"offsets":[-1,0],"period":6}""";
    private const string Pause = """{"op":"wait-ticks","ticks":1}""";
    private const string End = """{"op":"end"}""";
    private const string Orb = """
        [{"op":"branch-flag","flag":999,"whenSet":true,"target":{"program":"orb","instruction":14}},
         {"op":"name-dialogue-item","item":113},
         {"op":"branch-flag","flag":836,"whenSet":true,"target":{"program":"orb","instruction":10}},
         {"op":"text-cursor","text":3373},
         {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true},
         {"op":"close-text"},{"op":"open-portrait","entity":"entity-128","flags":0},
         {"op":"text-cursor","text":3374},
         {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true},
         {"op":"jump","target":{"program":"orb","instruction":14}},
         {"op":"text-cursor","text":3375},
         {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true},
         {"op":"close-text"},{"op":"call","target":{"program":"departure","instruction":0},"activateEntities":true},
         {"op":"end"}]
        """;
    private const string DojoCycle = """
        {"op":"acceleration","x":0,"y":0},{"op":"speed","x":20,"y":20},
        {"op":"flags","field":"a","mask":3,"value":0},{"op":"flags","field":"a","mask":12,"value":0},
        {"op":"flags","field":"a","mask":128,"value":128},{"op":"animation-counter","counter":255},
        {"op":"face","facing":3},{"op":"refresh-sprite","source":"authored-dojo"},
        {"op":"move","x":0,"y":-1,"wait":false},{"op":"wait-timer","operand":8},
        {"op":"move","x":0,"y":0,"wait":false},{"op":"face","facing":0},
        {"op":"refresh-sprite","source":"authored-dojo"},{"op":"wait-timer","operand":8},
        {"op":"face","facing":1},{"op":"refresh-sprite","source":"authored-dojo"},
        {"op":"move","x":0,"y":1,"wait":false},{"op":"wait-timer","operand":8},
        {"op":"move","x":0,"y":0,"wait":false},{"op":"face","facing":0},
        {"op":"refresh-sprite","source":"authored-dojo"},{"op":"wait-timer","operand":8}
        """;

    private static void Program(JsonNode doc, string id, string instructions, bool running = false) =>
        doc["world"]!["programs"]!.AsArray().Add(JsonNode.Parse($$"""
            {"id":"{{id}}","entitiesRunning":{{running.ToString().ToLowerInvariant()}},"instructions":[{{instructions}}]}
            """));
    private static void Entry(JsonNode doc, string id) => doc["start"]!["program"] =
        JsonNode.Parse($$"""{"program":"{{id}}","instruction":0}""");
    private static string Call(string id) => $$"""{"op":"call","target":{"program":"{{id}}","instruction":0},"activateEntities":true}""";
    private static string Flag(int flag) => $$"""{"op":"set-flag","flag":{{flag}},"value":true}""";
    private static string Ticks(int ticks) => $$"""{"op":"wait-ticks","ticks":{{ticks}}}""";
    private static ushort[] Colors => Enumerable.Repeat((ushort)0x444, 16).ToArray();
    private static string Palette(bool returns) => JsonSerializer.Serialize(new
        { op = "special-palette", entity = "entity-128", colors = Enumerable.Repeat(0xEEE, 16), @return = returns });

    private static GameSession Scene(Action<JsonNode> configure, bool black = false) =>
        ExplorationTextWaitTests.StartFieldText("Authored{W1}", enabled: true, configure: doc =>
        {
            var world = doc["world"]!;
            foreach (var map in world["maps"]!.AsArray())
            {
                map!["events"] = new JsonArray(); map["battle"] = null; map["onLoad"] = null;
                map["basePalette"] = JsonNode.Parse("""{"color2":1092,"color3":1092}""");
            }
            world["programs"] = new JsonArray();
            world["texts"] = JsonSerializer.SerializeToNode(new[] { 3373, 3374, 3375 }
                .Select(id => new { id, text = "Authored{W1}" }));
            var sprites = world["presentation"]!["sprites"]!.AsArray();
            var player = sprites[0]!.DeepClone(); player["sprite"] = 0; sprites.Add(player);
            sprites.Add(JsonSerializer.SerializeToNode(new
            {
                sprite = 253, portrait = (int?)null, speech = 0,
                composite = new { width = 4, height = 3, indices = Convert.ToBase64String(new byte[12]),
                    colors = Colors, parts = Enumerable.Range(0, 18).Select(i =>
                        new { x = i % 9 * 2, y = i / 9 * 3, width = 2, height = 3, sourceX = i % 2 * 2, sourceY = 0 }) },
            }));
            foreach (var map in world["presentation"]!["maps"]!.AsArray())
                map!["scenePalette"] = JsonSerializer.SerializeToNode(new
                    { indices = Convert.ToBase64String(new byte[128 * 320]), colors = Colors });
            doc["start"]!["display"] = JsonSerializer.SerializeToNode(new
            {
                period = 6, @base = new { color2 = 1092, color3 = 1092 },
                current = new { color2 = black ? 0 : 1092, color3 = black ? 0 : 1092 },
                visibility = black ? "black" : "base-restored",
            });
            doc["start"]!["player"] = "entity-0";
            configure(doc);
            var admitted = Reader(doc).Read();
            Assert.True(admitted is ExplorationReadAccepted, admitted.ToString());
        });

    private static void Inventory(JsonNode doc, bool orb = true)
    {
        var battle = Document("battle-discard");
        battle.AsObject().Remove("weapons"); battle.AsObject().Remove("items");
        foreach (var actor in battle["actors"]!.AsArray()) actor!.AsObject().Remove("equipment");
        battle["actors"]![0]!["items"] = new JsonArray(orb ? 113 : 0, 61, 127, 127);
        battle["actors"]![1]!["items"] = new JsonArray(0, 127, 127, 127);
        var encounter = battle["encounters"]![0]!;
        encounter["initialization"] = JsonNode.Parse("""
            {"regionProgram":"none","regionPrograms":[],"regions":[],"enemyCount":1,
             "sourceCombatants":[{"slot":0,"actor":"champion"},{"slot":1,"actor":"receiver"},{"slot":154,"actor":"reserve"}]}
            """);
        for (int i = 0; i < 3; i++)
        {
            var init = JsonNode.Parse("""
                {"baseAiWord":null,"spawnMode":0,"primaryRegion":15,"secondaryRegion":15,
                 "filler":0,"commandset":0,"primaryOrder":0,"secondaryOrder":0}
                """)!;
            if (i < 2) init["allyPartyMember"] = i; else init["baseAiWord"] = 0;
            encounter["placements"]![i]!["initialization"] = init;
        }
        foreach (var actor in battle["start"]!["actors"]!.AsArray())
            actor!["initialization"] = JsonNode.Parse("""{"initialized":true,"activationWord":0}""");
        doc["battle"] = battle;
        doc["world"]!["partyFlags"] = JsonNode.Parse("""{"memberCount":30,"joinedStart":0,"activeStart":32,"capacity":12}""");
        doc["start"]!["flags"] = new JsonArray(0, 1, 32, 33);
    }

    [Fact]
    public void AfterFlickerAndMandatoryTailWaitForTheirOwnAcknowledgementsBeforeReturning()
    {
        var s = Scene(doc =>
        {
            Inventory(doc, orb: false);
            var target = doc["world"]!["maps"]!.AsArray().Single(m => m!["id"]!.GetValue<string>() == "yard-map")!;
            target["basePalette"] = JsonNode.Parse("""{"color2":1638,"color3":1638}""");
            target["onLoad"] = JsonNode.Parse("""{"program":"returned","instruction":0}""");
            Program(doc, "returned", $"{Flag(901)},{Pause},{End}");
            Program(doc, "after", $$"""
                {{Call("after-scene")}},{{Flag(900)}},
                {"op":"queue-warp","map":"yard-map","position":{"x":1,"y":1},"facing":0},
                {{Call("source-outcome-return")}},{{End}}
                """);
            Program(doc, "after-scene", $"{Flicker},{Call("receipt")},{{\"op\":\"end-map-script\"}}");
            Program(doc, "receipt", """{"op":"receive-mandatory-item","item":113},{"op":"end"}""");
            // Actual existing outcome tail with an authored return anchor. No added
            // scene-map/EndScene hides the map-bound palette's release requirement.
            Program(doc, "source-outcome-return", """
                {"op":"present","kind":"FadeOut","resource":"black","entity":null,"position":null},
                {"op":"battle-return-map"},
                {"op":"present","kind":"FadeIn","resource":"black","entity":null,"position":null},{"op":"end"}
                """);
            Entry(doc, "after");
        });
        var fade = Assert.IsType<ScenePaletteWait>(s.Current.Story.Wait);
        Assert.Equal(new[] { -1, 0 }, Assert.IsType<FadeScenePalette>(fade.Operation).Offsets);
        Accept(s, new AdvanceSimulation(fade.Token, 6));
        Assert.All(s.Current.Story.Display!.Scene!.Terrain, color => Assert.Equal(0x222, color));
        Assert.Equal(0, s.Current.Story.Display.Scene.ActorOffset);
        Accept(s, new AdvanceSimulation(fade.Token, 13));
        Assert.All(s.Current.Story.Display.Scene.Terrain, color => Assert.Equal(0x444, color));
        Assert.DoesNotContain(900, s.Current.Story.Flags);
        Accept(s, new CompletePresentation(fade.Token, PresentationCueKind.ScenePalette));
        var receipt = Assert.IsType<MandatoryItemWait>(s.Current.Story.Wait);
        Assert.True(receipt.Received); Assert.Equal(MandatoryItemPhase.Result, receipt.Phase);
        Assert.Contains((ushort)113, s.Current.Exploration!.Party.Actors.Single(a => a.Actor.Value == "champion").SourceLoadout!.Items);
        Assert.DoesNotContain(900, s.Current.Story.Flags); Assert.Equal(2, s.Current.Story.Callers.Count);
        Accept(s, new Acknowledge(receipt.Token));
        Assert.Contains(900, s.Current.Story.Flags);
        Drain(s);
        Assert.Equal("yard-map", s.Current.Exploration!.Map.Value);
        Assert.Contains(901, s.Current.Story.Flags);
        Assert.Null(s.Current.Story.Display!.Scene);
        Assert.Equal(0x666, s.Current.Story.Display.Base.Color2);
        Assert.True(s.Current.CanWaitAtInput); Move(s, ExplorationDirection.South);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void ExplicitCrewInitKeepsItsLocalBranchAndOnlyLaterVisitWritesTheSeenFlag(bool later, bool flagSet)
    {
        var s = Scene(doc =>
        {
            Inventory(doc);
            var map = doc["world"]!["maps"]![0]!;
            map["population"] = JsonNode.Parse("""{"allyCount":30,"nonAllyStart":128,"playerSprite":0,"followers":[]}""");
            map["entities"] = JsonSerializer.SerializeToNode(Enumerable.Range(1, 29).Select(i => new
            { id = "entity-" + i, position = new { x = 5 + i % 10, y = 5 + i / 10 }, facing = 0,
                speed = 96, visible = true, obstruction = false, sprite = i, actions = new[] { new { op = "idle" } } }));
            var visual = doc["world"]!["presentation"]!["sprites"]![0]!;
            for (int i = 1; i < 30; i++)
            {
                var member = visual.DeepClone(); member["sprite"] = i;
                doc["world"]!["presentation"]!["sprites"]!.AsArray().Add(member);
            }
            int flag = later ? 256 : 836;
            if (flagSet) doc["start"]!["flags"]!.AsArray().Add(flag);
            Program(doc, "init", $$"""
                {"op":"initialize-nazca-crew"},
                {"op":"branch-flag","flag":{{flag}},"whenSet":{{later.ToString().ToLowerInvariant()}},
                  "target":{"program":"init","instruction":{{(later ? 4 : 3)}} } },
                {{Call("visit")}},{{(later ? Flag(256) + "," : "")}}{{End}}
                """);
            Program(doc, "visit", $"{Pause},{Flag(901)},{{\"op\":\"end-map-script\"}}"); Entry(doc, "init");
        });
        bool entered = later ? !flagSet : flagSet;
        if (entered)
        {
            Assert.IsType<TickWait>(s.Current.Story.Wait); Assert.DoesNotContain(901, s.Current.Story.Flags);
            Assert.Equal(flagSet && later, s.Current.Story.Flags.Contains(256));
        }
        Drain(s);
        Assert.Equal(entered, s.Current.Story.Flags.Contains(901));
        Assert.Equal(later, s.Current.Story.Flags.Contains(256));
        Assert.Equal((short)0x5E80, s.Current.Exploration!.Entities[new("entity-2")].Motion.X);
        Move(s, ExplorationDirection.South);
    }

    [Theory]
    [InlineData("wrong-item")]
    [InlineData("wrong-tile")]
    [InlineData("wrong-facing")]
    [InlineData("unowned")]
    [InlineData("held999")]
    [InlineData("advice")]
    [InlineData("launch")]
    public void OrbUsesTheRealHeldItemCallerAndReturnsOnlyAfterItsSelectedWholeBranch(string scenario)
    {
        JsonNode? authored = null;
        _ = Scene(doc =>
        {
            Inventory(doc, scenario != "unowned");
            var world = doc["world"]!;
            world["maps"]![0]!["entities"]![0]!["id"] = "entity-128";
            world["presentation"]!["sprites"]![0]!["portrait"] = 7;
            world["maps"]![0]!["events"] = JsonNode.Parse("""
                [{"kind":"use-item","x":1,"y":1,"facing":1,"item":113,"requiredFlag":999,"requiredValue":false,
                  "program":{"program":"orb","instruction":0}}]
                """);
            Program(doc, "orb", Orb[1..^1]);
            Program(doc, "departure", $"{Pause},{Flag(900)},{{\"op\":\"end-map-script\"}}");
            Program(doc, "settle", End); Entry(doc, "settle");
            doc["start"]!["position"] = JsonNode.Parse(scenario == "wrong-tile" ? """{"x":1,"y":2}""" : """{"x":1,"y":1}""");
            doc["start"]!["facing"] = scenario == "wrong-facing" ? 3 : 1;
            if (scenario == "launch") doc["start"]!["flags"]!.AsArray().Add(836);
            if (scenario == "held999") doc["start"]!["flags"]!.AsArray().Add(999);
            authored = doc.DeepClone();
        });
        var read = Assert.IsType<ExplorationReadAccepted>(Reader(authored!).Read());
        // The authored reader deliberately has no quest-item capability field. Bind
        // this existing typed item capability, keeping every parsed event/program unchanged.
        var definition = new ScenarioDefinition("authored-orb", read.Definition.Encounters.Values, exploration: read.Definition.Exploration)
        { FieldPreparation = new(read.Definition.FieldPreparation!.Items.Values,
            new Dictionary<byte, FieldRecoveryEffect> { [113] = FieldRecoveryEffect.MapEvent, [61] = FieldRecoveryEffect.MapEvent }) };
        var s = Assert.IsType<SessionStarted>(GameSession.Start(definition, read.Start)).Session;
        var party = s.Current.Exploration!.Party;
        var result = Send(s, new FieldUseItem(new("champion"), scenario == "wrong-item" ? 1 : 0,
            scenario == "wrong-item" ? (ushort)61 : (ushort)113));
        if (scenario == "unowned") Assert.Equal("field-stale-item", result.Failure!.Code);
        else Assert.Null(result.Failure);
        var texts = new List<int>(); Drain(s, texts);
        Assert.Equal(scenario == "launch" ? new[] { 3375 } : scenario == "advice" ? [3373, 3374] : [], texts.Distinct());
        Assert.Equal(scenario == "launch", s.Current.Story.Flags.Contains(900));
        Assert.Equal(party.Actors, s.Current.Exploration!.Party.Actors);
        Assert.Null(s.Current.Story.EventCaller); Assert.Empty(s.Current.Story.Callers);
        Assert.IsType<ClosedTextWindow>(s.Current.Story.TextWindow); Assert.IsType<ClosedPortraitWindow>(s.Current.Story.PortraitWindow);
        Move(s, ExplorationDirection.South);
    }

    [Fact]
    public void FiveNamedSceneCallsRetainSpecialBankAcrossSceneMapsThenConsumeQueuedArrival()
    {
        var s = Voyage(); Ready(s);
        var actor = s.Current.Exploration!.Entities[new("entity-128")];
        var bank = s.Current.Story.Display!.Special!;
        long start = s.Current.Story.SimulationTick;
        for (int i = 0; i < 24; i++)
        {
            Assert.Equal(i + 1, s.Current.Exploration!.Entities[new("entity-128")].Motion.Layer);
            Assert.Equal(4, Assert.IsType<TickWait>(s.Current.Story.Wait).Remaining);
            Accept(s, new AdvanceSimulation(s.Current.Story.Wait!.Token, 4));
        }
        Assert.Equal(start + 96, s.Current.Story.SimulationTick);
        Assert.Equal("yard-map", s.Current.Exploration!.Map.Value);
        var retained = s.Current.Exploration.Entities[new("entity-128")];
        Assert.Equal((actor.Slot, actor.Sprite, actor.Position), (retained.Slot, retained.Sprite, retained.Position));
        Assert.Same(bank, s.Current.Story.Display!.Special);
        Accept(s, new AdvanceSimulation(s.Current.Story.Wait!.Token));
        Assert.False(s.Current.Story.Display!.Special!.Return);
        Drain(s);
        Assert.Equal("arrival", s.Current.Exploration!.Map.Value);
        Assert.Equal(new MapPosition(3, 2), s.Current.Exploration.PlayerEntity.Position);
        Assert.All(new[] { 902, 903, 904, 905, 999, 436, 440, 442, 443, 906 }, flag => Assert.Contains(flag, s.Current.Story.Flags));
        Assert.Null(s.Current.Story.Display!.Special); Assert.Null(s.Current.Story.ScriptWarp); Assert.Null(s.Current.Story.Warp);
        Move(s, ExplorationDirection.South);
    }

    private static GameSession Voyage() => Scene(doc =>
    {
        Program(doc, "entry", $$"""
            {"op":"scene-entities","population":{"allyCount":30,"nonAllyStart":128,"playerSprite":0,"followers":[]},
             "position":{"x":1,"y":1},"facing":0,"entities":[{"id":"entity-128","position":{"x":4,"y":4},
              "facing":0,"speed":96,"visible":true,"obstruction":false,"sprite":253}]},
            {{Call("one")}},{{Call("two")}},{{Call("three")}},{{Call("four")}},{{Call("five")}},
            {{Flag(999)}},{"op":"egress-map","map":"arrival"},{{Flag(436)}},{{Flag(440)}},{{Flag(442)}},{{Flag(443)}},{{End}}
            """, true);
        Program(doc, "one", Palette(true) + "," + string.Join(',', Enumerable.Repeat(
            """{"op":"adjust-special-layer","entity":"entity-128","delta":1},{"op":"wait-ticks","ticks":4}""", 24)) + "," + End, true);
        Program(doc, "two", $$"""
            {"op":"scene-map","map":"yard-map","camera":{"x":0,"y":0} },{{Pause}},{{Flag(902)}},{{End}}
            """, true);
        Program(doc, "three", Palette(false) + "," + string.Join(',', Enumerable.Repeat(
            """{"op":"adjust-special-layer","entity":"entity-128","delta":-1},{"op":"wait-ticks","ticks":2}""", 24)) + $",{Flag(903)},{End}", true);
        Program(doc, "four", $$"""
            {"op":"plane-autoscroll","axis":2,"value":-16,"relative":false},
            {"op":"entity-layer","entity":"entity-128","layer":24},{{Pause}},
            {"op":"plane-autoscroll","axis":2,"value":-8,"relative":false},{{Flag(904)}},{{End}}
            """, true);
        Program(doc, "five", string.Join(',', Enumerable.Repeat(
            """{"op":"plane-autoscroll","axis":2,"value":-1,"relative":true},{"op":"wait-ticks","ticks":4}""", 16)) + $$"""
            ,{{Flag(905)}},{"op":"queue-warp","map":"arrival","position":{"x":3,"y":2},"facing":1},{{End}}
            """, true);
        var world = doc["world"]!;
        var arrival = world["maps"]![0]!.DeepClone(); arrival["id"] = "arrival"; arrival["entities"] = new JsonArray();
        arrival["churchSavepoint"] = JsonNode.Parse("""{"map":"arrival","position":{"x":3,"y":2},"facing":1}""");
        arrival["onLoad"] = JsonNode.Parse("""{"program":"arrived","instruction":0}""");
        world["maps"]!.AsArray().Add(arrival);
        var visual = world["presentation"]!["maps"]![0]!.DeepClone(); visual["map"] = "arrival";
        world["presentation"]!["maps"]!.AsArray().Add(visual);
        Program(doc, "arrived", $"{Flag(906)},{Pause},{End}"); Entry(doc, "entry");
    }, black: true);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LateHeld999CallerKeepsItsReal443PredicateAndExplicitFutureFailure(bool late)
    {
        var s = Scene(doc =>
        {
            doc["start"]!["flags"] = late ? new JsonArray(999, 443) : new JsonArray(999);
            Program(doc, "late", $$"""
                {{Pause}},{"op":"branch-flag","flag":443,"whenSet":false,"target":{"program":"late","instruction":3} },
                {"op":"native-call","symbol":"nazca-future-zeon-entry","source":"authored-future"},{{End}}
                """); Entry(doc, "late");
        });
        var result = Send(s, new AdvanceSimulation(s.Current.Story.Wait!.Token));
        if (late) { Assert.Equal("program-opcode", result.Failure!.Code); Assert.False(s.Current.CanWaitAtInput); }
        else { Assert.Null(result.Failure); Assert.True(s.Current.CanWaitAtInput); Move(s, ExplorationDirection.South); }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DojoEntriesRunBothHalvesAndRepeatOnlyTheSharedTailWhileBlockedMovementRetries(bool prefix)
    {
        var s = Scene(doc =>
        {
            var npc = doc["world"]!["maps"]![0]!["entities"]![0]!;
            npc["position"] = JsonNode.Parse("""{"x":4,"y":4}"""); npc["obstruction"] = true;
            npc["actions"] = JsonNode.Parse($$"""
                [{{(prefix ? "{\"op\":\"wait-timer\",\"operand\":16}," : "")}}{{DojoCycle}},
                 {"op":"jump","instruction":{{(prefix ? 1 : 0)}}}]
                """);
            doc["world"]!["maps"]![0]!["entities"]!.AsArray().Add(JsonNode.Parse("""
                {"id":"blocker","position":{"x":4,"y":3},"facing":0,"speed":96,"visible":true,"obstruction":true,
                 "actions":[{"op":"wait","ticks":50},{"op":"destination","position":{"x":5,"y":3}},{"op":"idle"}]}
                """));
            Program(doc, "watch", $"{Ticks(600)},{End}", true); Entry(doc, "watch");
        });
        int blocked = 0, wraps = 0, last = -1; bool up = false, down = false;
        for (int i = 0; i < 300 && wraps < 2; i++)
        {
            Ready(s);
            var e = s.Current.Exploration!.Entities[new("ferryman")];
            if (e.Actions!.Actions[e.ActionCursor] is MoveEntityRelative { Y: -1 } && !e.Motion.IsMoving) blocked++;
            up |= e.Motion.Y < 4 * 384; down |= up && e.Motion.Y == 4 * 384;
            if (last > e.ActionCursor) wraps++;
            if (prefix && i > 25) Assert.NotEqual(0, e.ActionCursor);
            last = e.ActionCursor; Accept(s, new AdvanceSimulation(s.Current.Story.Wait!.Token));
        }
        Assert.True(blocked > 1); Assert.True(up); Assert.True(down); Assert.Equal(2, wraps);
    }

    [Fact]
    public void QueuedArrivalCanSaveRealBytesAndColdStartWithoutReplayingTheVoyage()
    {
        var parsed = Voyage().Definition.Exploration!;
        var (basis, input) = OpeningFixture.Create(joined: true);
        var visuals = parsed.Visuals! with { Audio = basis.Exploration!.Visuals!.Audio,
            Maps = parsed.Visuals.Maps.ToDictionary(p => p.Key, p => p.Value with { Music = [new(1, 1)] }) };
        var world = new ExplorationDefinition(parsed.Maps.Values.Append(basis.Exploration.Maps[input.Map]),
            parsed.Programs.Values, parsed.Texts, basis.Exploration.Provenance, basis.Exploration.PartyFlags, visuals,
            parsed.MemberNames, textTokens: parsed.TextTokens, textFont: parsed.TextFont);
        var definition = new ScenarioDefinition("authored-voyage-save", basis.Encounters.Values, exploration: world) { SaveRecipeRevision = 1 };
        var s = Assert.IsType<SessionStarted>(GameSession.Start(definition, new ExplorationStartInput(new("quay"), new("entity-0"),
            new(1, 1), 0, 96, input.Flags, input.Party, new("entry", 0),
            display: new(6, new(1092, 1092), new(0, 0), FullFadeVisibility.Black),
            textSettings: input.TextSettings, stepCounter: 27, egressMap: input.EgressMap), RuleCompositions.Sf2())).Session;
        Drain(s);
        var capture = s.CaptureFieldSnapshot(s.Current.SessionId, s.Current.Revision); Assert.Null(capture.Error);
        var record = new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!);
        var bytes = OpeningSaveJson.WriteRecord(record);
        var saved = Assert.IsType<FieldSnapshotRecord>(OpeningSaveJson.ReadRecord(bytes, 1));
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, saved, s.Rules)).Session;
        var again = cold.CaptureFieldSnapshot(cold.Current.SessionId, cold.Current.Revision); Assert.Null(again.Error);
        Assert.Equal(bytes, OpeningSaveJson.WriteRecord(record with { Data = again.Data! }));
        Assert.Contains(906, cold.Current.Story.Flags); Assert.Null(cold.Current.Story.Cursor);
        Move(cold, ExplorationDirection.South);
    }

    [Fact]
    public void FiniteAudioCommandsKeepTimerIdentityAndWaitBeforeRestoringPreviousMusic()
    {
        var s = Scene(doc =>
        {
            var audio = new JsonArray();
            foreach (var pair in new[] { (1, 194), (27, 196), (32, 204), (116, 204), (111, 204), (118, 204) })
            {
                byte[] pcm = [0, 0, 0, 0];
                var row = new JsonObject
                {
                    ["cue"] = "authored-" + pair.Item1, ["command"] = pair.Item1, ["timerB"] = pair.Item2,
                    ["sampleRate"] = 8000, ["channels"] = 1, ["sampleFrames"] = 2,
                    ["pcm16"] = Convert.ToBase64String(pcm),
                    ["sha256"] = Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pcm)),
                    ["loopBegin"] = null, ["loopEnd"] = null,
                };
                if (pair.Item1 == 27) row["modernEndStep"] = 3;
                audio.Add(row);
            }
            doc["world"]!["presentation"]!["audio"] = audio;
            foreach (var map in doc["world"]!["presentation"]!["maps"]!.AsArray())
                map!["music"] = JsonNode.Parse("""[{"field":1,"battle":1}]""");
            string Sound(int command) => $$"""{"op":"present","kind":"Sound","resource":"authored-{{command}}","entity":null,"position":null}""";
            Program(doc, "audio", $$"""
                {{Sound(27)}},{"op":"present","kind":"SoundWait","resource":null,"entity":null,"position":null},
                {"op":"present","kind":"PreviousMusic","resource":null,"entity":null,"position":null},
                {{Sound(116)}},{{Sound(111)}},{{Sound(118)}},{{Sound(32)}},{{Pause}},{{End}}
                """); Entry(doc, "audio");
        });
        var cue = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
        Assert.Equal("authored-27", cue.Cue.Resource);
        Accept(s, new CompletePresentation(cue.Token, cue.Cue.Kind));
        var music = s.Current.Story.Music!;
        Accept(s, new AdvanceSimulation(s.Current.Story.Wait!.Token, 6));
        Assert.IsType<MusicWait>(s.Current.Story.Wait); Assert.Equal("authored-27", s.Current.Story.Music!.Cue);
        Accept(s, new CompleteMusic(music.Generation, music.Cue));
        Assert.Equal("authored-1", s.Current.Story.Music!.Cue);
        cue = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
        Assert.Equal(PresentationCueKind.PreviousMusic, cue.Cue.Kind);
        Accept(s, new CompletePresentation(cue.Token, cue.Cue.Kind));
        foreach (int command in new[] { 116, 111, 118, 32 })
        {
            cue = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
            Assert.Equal(PresentationCueKind.Sound, cue.Cue.Kind); Assert.Equal("authored-" + command, cue.Cue.Resource);
            var resource = s.Definition.Exploration!.Visuals!.Audio[cue.Cue.Resource!];
            Assert.Equal(command, resource.Command); Assert.Equal(204, resource.TimerB);
            Accept(s, new CompletePresentation(cue.Token, cue.Cue.Kind));
        }
        Drain(s); Move(s, ExplorationDirection.South);
    }

    private static void Ready(GameSession s)
    {
        foreach (var e in s.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite).ToArray())
            Accept(s, new EntitySpriteReady(e.Slot, e.SpriteRequest));
    }
    private static void Drain(GameSession s, List<int>? texts = null)
    {
        for (int i = 0; !s.Current.CanWaitAtInput && i < 1600; i++)
        {
            Ready(s); if (s.Current.CanWaitAtInput) break;
            var wait = s.Current.Story.Wait!;
            if (wait is FieldTextWait text) texts?.Add(text.Text);
            Accept(s, wait switch
            {
                FieldTextWait { LogicalDone: false } => new AdvanceSimulation(wait.Token),
                FieldTextWait { Revealed: false } => new CompleteTextReveal(wait.Token),
                _ when s.Current.CanWaitForText => new Acknowledge(wait.Token),
                FullFadeWait { LogicalDone: true } fade => new CompletePresentation(fade.Token, fade.Kind),
                ScenePaletteWait { LogicalDone: true } => new CompletePresentation(wait.Token, PresentationCueKind.ScenePalette),
                PresentationWait present => new CompletePresentation(wait.Token, present.Cue.Kind),
                _ => new AdvanceSimulation(wait.Token),
            });
        }
        Assert.True(s.Current.CanWaitAtInput, s.Current.Story.Wait?.ToString());
    }
    private static void Move(GameSession s, ExplorationDirection direction)
    {
        var before = s.Current.Exploration!.PlayerEntity.Position;
        Accept(s, new Move(direction)); Drain(s);
        Assert.Equal(new MapPosition(before.X, before.Y + 1), s.Current.Exploration!.PlayerEntity.Position);
    }
}
