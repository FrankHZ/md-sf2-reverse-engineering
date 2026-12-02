using System.Text.Json;
using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Gameplay.Sf2;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class NazcaCrewTests
{
    // These finite procedure outputs are paired with authored positions, graphics and prose.
    private const string CrewInstructions = """[{"op":"initialize-nazca-crew"},{"op":"end"}]""";
    private const string TalkInstructions = """
        [{"op":"random-text-cursor","first":3756,"count":4},
         {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true},
         {"op":"end"}]
        """;
    private static EntityRef Member(int member) => new("entity-" + member);

    private static GameSession StartCrew(bool later = false, bool dead = false, bool active = true,
        bool initialize = true, bool zynk = false, uint seed = 0, bool defaultTalk = true,
        Action<JsonNode>? configure = null) =>
        ExplorationTextWaitTests.StartFieldText("A", interaction: true, startEvent: false, configure: doc =>
        {
            var world = doc["world"]!;
            var battle = doc["battle"]!;
            var actors = battle["actors"]!.AsArray();
            var starts = battle["start"]!["actors"]!.AsArray();
            var placements = battle["encounters"]![0]!["placements"]!.AsArray();
            for (int i = 0; i < 2; i++)
            { actors[i]!["id"] = "ally-" + i; starts[i]!["actor"] = "ally-" + i; placements[i]!["actor"] = "ally-" + i; }
            var extra = actors[1]!.DeepClone(); extra["id"] = "ally-26"; actors.Add(extra);
            extra = starts[1]!.DeepClone(); extra["actor"] = "ally-26"; starts.Add(extra);
            extra = placements[1]!.DeepClone(); extra["actor"] = "ally-26"; extra["x"] = 5;
            extra["processingOrder"] = 26; placements.Add(extra);
            foreach (var row in placements)
            {
                string id = row!["actor"]!.GetValue<string>();
                bool ally = id.StartsWith("ally-", StringComparison.Ordinal);
                row["initialization"] = JsonNode.Parse("""
                    {"baseAiWord":null,"spawnMode":0,"primaryRegion":15,"secondaryRegion":15,
                     "filler":0,"commandset":0,"primaryOrder":0,"secondaryOrder":0}
                    """);
                if (ally) row["initialization"]!["allyPartyMember"] = int.Parse(id.AsSpan(5));
                else row["initialization"]!["baseAiWord"] = 0;
            }
            battle["encounters"]![0]!["initialization"] = JsonNode.Parse("""
                {"regionProgram":"none","regionPrograms":[],"regions":[],"enemyCount":1,
                 "sourceCombatants":[{"slot":0,"actor":"ally-0"},{"slot":1,"actor":"ally-1"},
                  {"slot":26,"actor":"ally-26"},{"slot":129,"actor":"dummy-a"}]}
                """);
            foreach (var actor in starts) actor!["initialization"] = JsonNode.Parse("""{"initialized":true,"activationWord":0}""");
            starts[1]!["hp"] = dead ? 0 : 9; starts[3]!["hp"] = dead ? 0 : 9;
            battle["start"]!["mainSeed"] = seed << 16;
            world["partyFlags"] = JsonNode.Parse("""{"memberCount":30,"joinedStart":0,"activeStart":32,"capacity":12}""");
            world["memberNames"] = JsonSerializer.SerializeToNode(Enumerable.Repeat("Crew", 30));
            world["texts"] = JsonSerializer.SerializeToNode(new[] { 1, 3524, 3554, 3756, 3757, 3758, 3759 }
                .Select(id => new { id, text = "Authored line{W1}" }));
            world["programs"] = JsonNode.Parse($$$"""
                [{"id":"init","entitiesRunning":false,"instructions":{{{CrewInstructions}}}},
                 {"id":"talk","entitiesRunning":false,"instructions":{{{TalkInstructions}}}},
                 {"id":"quote","entitiesRunning":false,"instructions":[
                  {"op":"branch-alive","actor":"ally-1","whenAlive":true,"target":{"program":"quote","instruction":3}},
                  {"op":"show-text","mode":"single","speaker":null,"useEventSpeaker":true,"text":1,"explicitWindows":true,"displayMemberName":1},
                  {"op":"end"},
                  {"op":"branch-flag","flag":33,"whenSet":false,"target":{"program":"quote","instruction":6}},
                  {"op":"show-text","mode":"single","speaker":null,"useEventSpeaker":true,"text":3524,"explicitWindows":true,"displayMemberName":1},
                  {"op":"end"},
                  {"op":"show-text","mode":"single","speaker":null,"useEventSpeaker":true,"text":3554,"explicitWindows":true,"displayMemberName":1},
                  {"op":"end"}]}]
                """);
            var init = world["programs"]![0]!["instructions"]!.AsArray();
            if (!initialize) init.RemoveAt(0);
            if (zynk)
            {
                init.Insert(init.Count - 1, JsonNode.Parse("""{"op":"branch-alive","actor":"ally-26","whenAlive":false,"target":{"program":"init","instruction":3}}"""));
                init.Insert(init.Count - 1, JsonNode.Parse("""{"op":"position","entity":"entity-26","position":{"x":4,"y":2},"facing":0}"""));
            }
            var map = world["maps"]![0]!.DeepClone(); world["maps"] = new JsonArray(map);
            map["battle"] = null; map["onLoad"] = null;
            map["basePalette"] = JsonNode.Parse("""{"color2":1092,"color3":1092}""");
            map["population"] = JsonNode.Parse("""{"allyCount":30,"nonAllyStart":128,"playerSprite":0,"followers":[]}""");
            map["entities"] = JsonSerializer.SerializeToNode(Enumerable.Range(1, 31).Select(n => new
            {
                id = "entity-" + (n < 30 ? n : n + 98), sprite = n < 30 ? n : n == 30 ? 209 : 62,
                position = new { x = n == 1 ? 2 : 5 + n % 10, y = n == 1 ? 1 : 5 + n / 10 },
                facing = 1, speed = 96, visible = true, obstruction = true,
                actions = new[] { new { op = "idle" } },
            }));
            map["events"] = JsonNode.Parse($$"""
                [{"kind":"interact","entity":"entity-1","entityFlags":0,
                  "program":{"program":"{{(defaultTalk ? "talk" : "quote")}}","instruction":0},"requiredFlag":null,"requiredValue":true}]
                """);
            map["setup"] = JsonNode.Parse("""{"default":"first","variants":[{"flag":999,"setup":"later"}]}""");
            map["setups"] = new JsonArray(new JsonObject
            {
                ["id"] = "later", ["entities"] = map["entities"]!.DeepClone(), ["events"] = map["events"]!.DeepClone(),
                ["onLoad"] = null, ["input"] = null, ["population"] = map["population"]!.DeepClone(),
            });
            world["presentation"]!["maps"] = new JsonArray(world["presentation"]!["maps"]![0]!.DeepClone());
            var visual = world["presentation"]!["sprites"]![0]!.DeepClone(); visual["portrait"] = null;
            world["presentation"]!["sprites"] = new JsonArray(Enumerable.Range(0, 30).Concat([209, 62]).Select(n =>
            { var row = visual.DeepClone(); row["sprite"] = n; return row; }).ToArray());
            doc["start"]!["player"] = "entity-0";
            doc["start"]!["flags"] = new JsonArray(new[] { 0, 1, 32, 34, 76, 836 }.Concat(active ? [33] : [])
                .Concat(later ? [999] : []).Select(n => (JsonNode?)JsonValue.Create(n)).ToArray());
            doc["start"]!["program"] = JsonNode.Parse("""{"program":"init","instruction":0}""");
            doc["start"]!["display"] = JsonNode.Parse("""
                {"period":3,"base":{"color2":1092,"color3":1092},"current":{"color2":1092,"color3":1092},"visibility":"base-restored"}
                """);
            configure?.Invoke(doc);
        });

    [Theory]
    [InlineData(false, false, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, true)]
    public void FixedCrewPreservesJoinedPositionsSpritesAndAliasesRegardlessOfActiveOrHp(bool later, bool dead, bool active)
    {
        var s = StartCrew(later, dead, active);
        var world = s.Current.Exploration!;
        Assert.Equal(later ? "later" : "first", world.Definition.Body.Setup!.Value);
        Assert.Equal(new MapPosition(2, 1), world.Entities[Member(1)].Position);
        Assert.Equal(1, world.Entities[Member(1)].Sprite);
        Assert.Equal(dead ? 0 : 9, world.Party.Actors.Single(a => a.Actor.Value == "ally-1").Hp);
        Assert.Contains(34, s.Current.Story.Flags); Assert.DoesNotContain(2, s.Current.Story.Flags);
        for (int n = 2; n <= 29; n++)
        {
            var e = world.Entities[Member(n)]; Assert.Equal(n, e.Slot); Assert.Equal(n, world.Aliases[Member(n)]);
            Assert.True(e.Visible); Assert.True(e.IsScriptIdle); Assert.Equal(n, e.Sprite);
            Assert.Equal((short)0x5E80, e.Motion.X); Assert.Equal(e.Motion.X, e.Motion.XDestination);
            Assert.Equal((short)0x5E80, e.Motion.Y); Assert.Equal(e.Motion.Y, e.Motion.YDestination); Assert.Equal(3, e.Motion.Facing);
        }
        Assert.Equal(32, world.AllEntities.Count); Assert.Equal(30, world.Aliases[Member(128)]); Assert.Equal(31, world.Aliases[Member(129)]);
        Assert.Equal(new[] { 0 }, world.CurrentEntities); Assert.All(world.AllEntities, e => Assert.Null(e.Follower));
        Move(s, ExplorationDirection.South);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BareSetupRebuildDoesNotRunTheCrewInitializer(bool later)
    {
        var s = StartCrew(later, configure: doc => doc["world"]!["programs"]![0]!["instructions"] = JsonNode.Parse("""
            [{"op":"initialize-nazca-crew"},{"op":"setup-entities","position":{"x":1,"y":1},"facing":0},{"op":"end"}]
            """));
        Drain(s);
        Assert.NotEqual(0x5E80, s.Current.Exploration!.Entities[Member(2)].Motion.X);
        Assert.All(s.Current.Exploration.AllEntities, e => Assert.Null(e.Follower));
        Assert.IsType<InitialEntityActions>(s.Current.Exploration.Entities[Member(2)].ActionSource);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheLaterLivingUnjoinedPositionRemainsVisibleButDeadAllySkipsIt(bool dead)
    {
        var s = StartCrew(dead: dead, zynk: true);
        Assert.DoesNotContain(26, s.Current.Story.Flags); Assert.Contains(76, s.Current.Story.Flags);
        var actor = s.Current.Exploration!.Entities[Member(26)];
        Assert.Equal(dead ? new MapPosition(63, 63) : new MapPosition(4, 2), actor.Position);
        Assert.True(actor.Visible); Assert.True(actor.IsScriptIdle); Assert.Null(actor.Follower);
    }

    [Theory]
    [InlineData(0u, 3756, 7u)]
    [InlineData(1260u, 3757, 16387u)]
    [InlineData(2521u, 3758, 32780u)]
    [InlineData(3781u, 3759, 49160u)]
    public void DefaultTalkDrawsOnceBeforeNormalTextAndAcknowledgement(uint seed, int expected, uint after)
    {
        var s = StartCrew(later: true, seed: seed);
        Accept(s, new Interact(Member(1)));
        Assert.Equal(expected, Assert.IsType<FieldTextWait>(s.Current.Story.Wait).Text);
        Assert.Equal(after << 16, s.Current.Exploration!.Party.MainSeed);
        var observed = new List<int>(); Drain(s, observed);
        Assert.Equal(new[] { expected }, observed.Distinct());
        Assert.Equal(expected + 1, s.Current.Story.TextCursor);
        var settled = s.Current;
        Assert.NotNull(Send(s, new Acknowledge(new(-1))).Failure); Assert.Same(settled, s.Current);
        Assert.IsType<ClosedTextWindow>(settled.Story.TextWindow); Assert.Null(settled.Story.EntityEvent);
        Assert.Empty(settled.Story.Callers); Assert.True(settled.Story.EntityServices);
        Move(s, ExplorationDirection.South);
    }

    [Theory]
    [InlineData(false, true, 3524)]
    [InlineData(false, false, 3554)]
    [InlineData(true, false, 1)]
    public void FirstVisitUsesExistingAliveAndDeployedQuoteSelection(bool dead, bool active, int expected)
    {
        var s = StartCrew(dead: dead, active: active, defaultTalk: false);
        Accept(s, new Interact(Member(1)));
        Assert.Equal(expected, Assert.IsType<FieldTextWait>(s.Current.Story.Wait).Text);
        Drain(s); Assert.True(s.Current.CanWaitAtInput);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StableVisitColdRestoreKeepsTheInstalledIdleWithoutReplayingInitialization(bool later)
    {
        // Authored JSON supplies the actual parsed world/programs. The existing opening
        // fixture supplies the admitted persistent party/provenance absent from authored starts.
        var parsed = StartCrew(later).Definition.Exploration!;
        var (basis, input) = OpeningFixture.Create(joined: true);
        var visuals = parsed.Visuals! with { Audio = basis.Exploration!.Visuals!.Audio,
            Maps = parsed.Visuals.Maps.ToDictionary(pair => pair.Key, pair => pair.Value with { Music = [new(1, 1)] }) };
        var world = new ExplorationDefinition(parsed.Maps.Values.Append(basis.Exploration!.Maps[input.Map]), parsed.Programs.Values, parsed.Texts,
            basis.Exploration!.Provenance, parsed.PartyFlags, visuals, parsed.MemberNames,
            textTokens: parsed.TextTokens, textFont: parsed.TextFont);
        var definition = new ScenarioDefinition("nazca-crew-save", basis.Encounters.Values, exploration: world) { SaveRecipeRevision = 1 };
        var s = Assert.IsType<SessionStarted>(GameSession.Start(definition, new ExplorationStartInput(new("quay"), Member(0),
            new(1, 1), 0, 96, input.Flags.Concat(later ? [999] : []).ToArray(), input.Party, new("init", 0),
            display: new(3, new(1092, 1092), new(1092, 1092), FullFadeVisibility.BaseRestored),
            textSettings: input.TextSettings, stepCounter: 27, egressMap: input.EgressMap), RuleCompositions.Sf2())).Session;
        var capture = s.CaptureFieldSnapshot(s.Current.SessionId, s.Current.Revision); Assert.Null(capture.Error);
        var record = new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!);
        var bytes = OpeningSaveJson.WriteRecord(record);
        var saved = Assert.IsType<FieldSnapshotRecord>(OpeningSaveJson.ReadRecord(bytes, 1));
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, saved, s.Rules)).Session;
        Assert.True(cold.Current.Exploration!.Entities[Member(2)].IsScriptIdle);
        Assert.Equal(s.Current.Exploration!.Aliases, cold.Current.Exploration.Aliases);
        var recapture = cold.CaptureFieldSnapshot(cold.Current.SessionId, cold.Current.Revision); Assert.Null(recapture.Error);
        Assert.Equal(bytes, OpeningSaveJson.WriteRecord(record with { Data = recapture.Data! }));
        Accept(cold, new Interact(Member(1))); Drain(cold); Move(cold, ExplorationDirection.South);
    }

    private static void Move(GameSession s, ExplorationDirection direction)
    {
        var before = s.Current.Exploration!.PlayerEntity.Position;
        Accept(s, new Move(direction)); Drain(s);
        Assert.Equal(new MapPosition(before.X, before.Y + 1), s.Current.Exploration!.PlayerEntity.Position);
    }

    private static void Drain(GameSession s, List<int>? texts = null)
    {
        for (int i = 0; !s.Current.CanWaitAtInput && i < 1000; i++)
        {
            foreach (var entity in s.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite).ToArray())
                Accept(s, new EntitySpriteReady(entity.Slot, entity.SpriteRequest));
            if (s.Current.CanWaitAtInput) break;
            var wait = s.Current.Story.Wait!;
            if (wait is FieldTextWait text) texts?.Add(text.Text);
            Accept(s, wait switch
            {
                FieldTextWait { LogicalDone: false } => new AdvanceSimulation(wait.Token),
                FieldTextWait { Revealed: false } => new CompleteTextReveal(wait.Token),
                _ when s.Current.CanWaitForText => new Acknowledge(wait.Token),
                _ => new AdvanceSimulation(wait.Token),
            });
        }
        Assert.True(s.Current.CanWaitAtInput, s.Current.Story.Wait?.ToString());
    }
}
