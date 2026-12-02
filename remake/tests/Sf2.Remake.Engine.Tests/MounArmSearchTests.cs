using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class MounArmSearchTests
{
    // Finite emitted facts from pinned Map31_DescFunc1; content and presentation below are authored.
    private const string ArmSearchPrograms = """
        [{"id":"byte-5d5fe","source":"disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm:byte_5D5FE",
         "instructions": [
          {"op":"text-cursor","text":2020},
          {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true,"nameMember":0},
          {"op":"text-cursor","text":2023},
          {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true,"nameMember":0},
          {"op":"jump","target":{"program":"loc-5d606","instruction":0}}],"entitiesRunning":false},
        {"id":"byte-5d608","source":"disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm:byte_5D608",
         "instructions": [
          {"op":"text-cursor","text":2023},
          {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true,"nameMember":0},
          {"op":"jump","target":{"program":"return-5d60c","instruction":0}}],"entitiesRunning":false},
        {"id":"loc-5d606","source":"disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm:loc_5D606",
         "instructions": [
          {"op":"jump","target":{"program":"return-5d60c","instruction":0}}],"entitiesRunning":true},
        {"id":"map31-descfunc1","source":"disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm:Map31_DescFunc1",
         "instructions": [
          {"op":"branch-flag","flag":834,"whenSet":false,"target":{"program":"return-5d60c","instruction":0}},
          {"op":"branch-flag","flag":835,"whenSet":true,"target":{"program":"return-5d60c","instruction":0}},
          {"op":"text-cursor","text":2017},
          {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true,"nameMember":0},
          {"op":"text-cursor","text":2018},
          {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true,"nameMember":0},
          {"op":"prompt-yes-no","noTarget":{"program":"byte-5d608","instruction":0}},
          {"op":"try-add-party-item","item":117,"fullTarget":{"program":"byte-5d5fe","instruction":0}},
          {"op":"present","kind":"Sound","resource":"MUSIC_ITEM","entity":null,"position":null},
          {"op":"show-text","text":213,"mode":"single","speaker":null,"useItemReceipt":true,"waitForAcknowledgement":false,"explicitWindows":true},
          {"op":"present","kind":"SoundWait","resource":null,"entity":null,"position":null},
          {"op":"present","kind":"PreviousMusic","resource":null,"entity":null,"position":null},
          {"op":"wait-text-input"},
          {"op":"wait-text-input"},
          {"op":"close-text"},
          {"op":"set-flag","flag":835,"value":true},
          {"op":"move-off-map","entity":"entity-137"},
          {"op":"jump","target":{"program":"loc-5d606","instruction":0}}],"entitiesRunning":false},
        {"id":"return-5d60c","source":"disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm:return_5D60C",
         "instructions": [
          {"op":"end"}],"entitiesRunning":false},
        {"id":"search-map31-descfunc1","source":"disasm/data/maps/entries/map31/mapsetups/s4_descriptions.asm:Map31_DescFunc1","entitiesRunning":false,
         "instructions": [
          {"op":"call","target":{"program":"map31-descfunc1","instruction":0}},
          {"op":"close-portrait"},
          {"op":"close-text"},
          {"op":"end"}]}]
        """;
    private static readonly ActorRef First = new("champion"), Second = new("receiver");
    private static readonly EntityRef Arm = new("entity-137");
    private static ushort[] Pack(GameSession s, ActorRef actor) => FieldInventory.Loadout(s.QueryPartyDetails()!.Members
        .Single(row => row.Carried.Actor == actor)).Items.ToArray();

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, false, false)]
    [InlineData(true, true, true)]
    public void SearchHonorsMenuAndIndependentRevealAwardFlags(bool menu, bool revealed, bool awarded)
    {
        var s = StartArm(revealed: revealed, awarded: awarded);
        var before = s.Current;
        Accept(s, new Search(menu));
        Drain(s);
        Assert.Equal(before.Story.Flags, s.Current.Story.Flags);
        Assert.Equal(before.Exploration!.Party.Actors, s.Current.Exploration!.Party.Actors);
        Assert.Equal(before.Exploration.Entities[Arm], s.Current.Exploration.Entities[Arm]);
        Assert.Null(s.Current.Story.ItemReceipt);
        Assert.Null(s.Current.Story.EventCaller);
        Accept(s, new Move(ExplorationDirection.South));
    }

    [Fact]
    public void RefusingReturnsControlWithoutChangingArmInventoryOrFlags()
    {
        var s = StartArm(); var before = s.Current;
        var texts = Ask(s, false);
        Drain(s, texts: texts);
        Assert.Equal(new[] { 2017, 2018, 2023 }, texts.Distinct());
        Assert.Equal(before.Story.Flags, s.Current.Story.Flags);
        Assert.Equal(before.Exploration!.Party.Actors, s.Current.Exploration!.Party.Actors);
        Assert.Equal(before.Exploration.Entities[Arm], s.Current.Exploration.Entities[Arm]);
        Assert.Null(s.Current.Story.ItemReceipt);
        Assert.Empty(s.Current.Story.Callers);
        Accept(s, new Move(ExplorationDirection.South));
    }

    [Theory]
    [InlineData(false, true, 0)]
    [InlineData(true, true, 1)]
    [InlineData(true, false, -1)]
    public void FirstJoinedSpaceIncludesDeadReserveButNotUnjoinedSpace(bool firstFull, bool secondJoined, int recipient)
    {
        var s = StartArm(firstFull: firstFull, secondJoined: secondJoined);
        var before = s.Current.Exploration!;
        var texts = Ask(s, true);
        if (recipient < 0)
        {
            Drain(s, texts: texts);
            Assert.Equal(new[] { 2017, 2018, 2020, 2023 }, texts.Distinct());
            Assert.Equal(before.Party.Actors, s.Current.Exploration!.Party.Actors);
            Assert.Equal(before.Entities[Arm], s.Current.Exploration.Entities[Arm]);
            Assert.DoesNotContain(835, s.Current.Story.Flags);
            Assert.Null(s.Current.Story.ItemReceipt);
            return;
        }
        FinishAward(s, before, recipient, texts);
        Assert.Equal((ushort)0, s.Current.Exploration!.Party.Actors.Single(row => row.Actor == Second).Hp);
        Assert.DoesNotContain(33, s.Current.Story.Flags);
    }

    [Fact]
    public void FullPacksReturnWithoutForcedDiscardAndLegalDropAllowsRetry()
    {
        var s = StartArm(firstFull: true, secondFull: true);
        var before = s.Current;
        var texts = Ask(s, true); Drain(s, texts: texts);
        Assert.Equal(new[] { 2017, 2018, 2020, 2023 }, texts.Distinct());
        Assert.Equal(before.Story.Flags, s.Current.Story.Flags);
        Assert.Equal(before.Exploration!.Party.Actors, s.Current.Exploration!.Party.Actors);
        Assert.Equal(before.Exploration.Entities[Arm], s.Current.Exploration.Entities[Arm]);
        Assert.Null(s.Current.Story.ItemReceipt);
        Accept(s, new FieldDrop(First, 0, 0));
        Assert.Equal(new ushort[] { 0, 0, 0, 127 }, Pack(s, First));
        texts = Ask(s, true);
        FinishAward(s, before.Exploration, 0, texts);
    }

    private static void FinishAward(GameSession s, ExplorationState before, int recipient, List<int> texts)
    {
        Drain(s, () => s.Current.Story.Wait is FieldTextWait { Text: 213 }, texts);
        Assert.Equal(new StoryItemReceipt(recipient, 117), s.Current.Story.ItemReceipt);
        Assert.Contains((ushort)117, Pack(s, recipient == 0 ? First : Second));
        Assert.Equal("MUSIC_ITEM", s.Current.Story.Music!.Cue);
        Assert.DoesNotContain(835, s.Current.Story.Flags);
        Assert.Equal(before.Entities[Arm], s.Current.Exploration!.Entities[Arm]);
        Drain(s, () => s.Current.Story.Wait is MusicWait, texts);
        Assert.DoesNotContain(835, s.Current.Story.Flags);
        Drain(s, () => s.Current.Story.Music!.Cue == "town", texts);
        Assert.DoesNotContain(835, s.Current.Story.Flags);
        int inputs = 0;
        while (!s.Current.CanWaitAtInput)
        {
            Assert.DoesNotContain(835, s.Current.Story.Flags);
            if (s.Current.CanWaitForText) inputs++;
            Step(s, texts);
        }
        Assert.Equal(2, inputs);
        Assert.Contains(835, s.Current.Story.Flags);
        var after = s.Current.Exploration!;
        var original = before.Entities[Arm]; var moved = after.Entities[Arm];
        Assert.Equal(original with { Motion = original.Motion with
            { X = 0x7000, Y = 0x7000, XDestination = 0x7000, YDestination = 0x7000 } }, moved);
        Assert.Equal(before.Aliases, after.Aliases);
        Assert.Equal(before.CurrentEntities, after.CurrentEntities);
        Assert.Equal(before.AllEntities.Count, after.AllEntities.Count);
        Assert.True(moved.Visible);
        Assert.IsType<ClosedTextWindow>(s.Current.Story.TextWindow);
        Assert.Empty(s.Current.Story.Callers); Assert.Null(s.Current.Story.EventCaller);
        var pack = Pack(s, recipient == 0 ? First : Second);
        Accept(s, new Search(true)); Drain(s);
        Assert.Equal(pack, Pack(s, recipient == 0 ? First : Second));
        Accept(s, new Move(ExplorationDirection.South));
    }

    private static List<int> Ask(GameSession s, bool yes)
    {
        Accept(s, new Search(true));
        Assert.IsType<AreaDescriptionContext>(s.Current.Story.EventCaller);
        var texts = new List<int>();
        Drain(s, () => s.Current.Story.Wait is ChoiceWait, texts);
        var wait = Assert.IsType<ChoiceWait>(s.Current.Story.Wait);
        Accept(s, new ChoiceHeldInput(wait.Token, false));
        Accept(s, new AdvanceSimulation(wait.Token, 5));
        Accept(s, new ChooseDialogue(wait.Token, yes));
        return texts;
    }

    private static void Drain(GameSession s, Func<bool>? ready = null, List<int>? texts = null)
    {
        ready ??= () => s.Current.CanWaitAtInput;
        for (int i = 0; !ready() && i < 1000; i++) Step(s, texts);
        Assert.True(ready(), s.Current.Story.Wait?.ToString());
    }

    private static void Step(GameSession s, List<int>? texts)
    {
        var wait = s.Current.Story.Wait!;
        Assert.IsNotType<MandatoryItemWait>(wait);
        if (wait is FieldTextWait text) texts?.Add(text.Text);
        SessionCommand command = wait switch
        {
            FieldTextWait { LogicalDone: false } => new AdvanceSimulation(wait.Token),
            FieldTextWait { Revealed: false } => new CompleteTextReveal(wait.Token),
            W1TextWait { Revealed: false } => new CompleteTextReveal(wait.Token),
            MusicWait { LogicalDone: true } => new CompleteJoinMusicWait(wait.Token),
            PresentationWait present => new CompletePresentation(wait.Token, present.Cue.Kind),
            _ when s.Current.CanWaitForText => new Acknowledge(wait.Token),
            _ => new AdvanceSimulation(wait.Token)
        };
        Accept(s, command);
    }

    private static GameSession StartArm(bool firstFull = false, bool secondFull = false,
        bool secondJoined = true, bool revealed = true, bool awarded = false) =>
        ExplorationTextWaitTests.StartFieldText("A{W1}", interaction: true, startEvent: false, configure: doc =>
        {
            var battle = Document("battle-discard");
            battle["actors"]![0]!["items"] = firstFull ? new JsonArray(0, 0, 0, 0) : new JsonArray(0, 127, 127, 127);
            battle["actors"]![1]!["items"] = secondFull ? new JsonArray(0, 0, 0, 0) : new JsonArray(0, 127, 127, 127);
            battle.AsObject().Remove("weapons"); battle.AsObject().Remove("items");
            foreach (var actor in battle["actors"]!.AsArray()) actor!.AsObject().Remove("equipment");
            battle["start"]!["actors"]![1]!["hp"] = 0;
            var encounter = battle["encounters"]![0]!;
            encounter["initialization"] = JsonNode.Parse("""
                {"regionProgram":"none","regionPrograms":[],"regions":[],"enemyCount":1,
                 "sourceCombatants":[{"slot":0,"actor":"champion"},{"slot":1,"actor":"receiver"},{"slot":154,"actor":"reserve"}]}
                """);
            for (int i = 0; i < 3; i++)
            {
                var initialization = JsonNode.Parse("""
                    {"baseAiWord":0,"spawnMode":0,"primaryRegion":15,"secondaryRegion":15,
                     "filler":0,"commandset":0,"primaryOrder":0,"secondaryOrder":0}
                    """)!;
                if (i < 2) { initialization["allyPartyMember"] = i; initialization["baseAiWord"] = null; }
                encounter["placements"]![i]!["initialization"] = initialization;
                battle["start"]!["actors"]![i]!["initialization"] = JsonNode.Parse("""{"initialized":true,"activationWord":0}""");
            }
            var starts = battle["start"]!["actors"]!.AsArray();
            var first = starts[0]!.DeepClone(); starts[0] = starts[1]!.DeepClone(); starts[1] = first;
            doc["battle"] = battle;
            var world = doc["world"]!;
            world["partyFlags"] = JsonNode.Parse("""{"memberCount":2,"joinedStart":0,"activeStart":32,"capacity":1}""");
            world["programs"] = JsonNode.Parse(ArmSearchPrograms);
            foreach (int id in new[] { 213, 403, 404, 405, 408, 409, 410, 412, 423, 427, 2017, 2018, 2020, 2023 })
                world["texts"]!.AsArray().Add(new JsonObject { ["id"] = id, ["text"] = id == 213 ? "A" : "A{W1}" });
            var map = world["maps"]![0]!.DeepClone();
            world["maps"] = new JsonArray(map);
            world["presentation"]!["maps"] = new JsonArray(world["presentation"]!["maps"]![0]!.DeepClone());
            map["events"] = new JsonArray();
            map["entities"] = JsonNode.Parse("""[{"id":"entity-137","position":{"x":8,"y":3},"facing":2,"speed":32,"sprite":30,"visible":true,"obstruction":true}]""");
            map["population"] = JsonNode.Parse("""{"allyCount":1,"nonAllyStart":137,"playerSprite":30,"followers":[]}""");
            map["search"] = JsonNode.Parse("""
                {"chests":[],"otherItems":[],"closedChest":55297,"openChest":55298,
                 "descriptions":[{"position":{"x":8,"y":3},"menuOnly":true,
                   "program":{"program":"search-map31-descfunc1","instruction":0}}]}
                """);
            doc["start"]!["player"] = "entity-0";
            doc["start"]!["position"] = JsonNode.Parse("""{"x":8,"y":4}""");
            doc["start"]!["facing"] = 1;
            var flags = new JsonArray(0, 32);
            if (secondJoined) flags.Add(1); if (revealed) flags.Add(834); if (awarded) flags.Add(835);
            doc["start"]!["flags"] = flags;
            byte[] pcm = [0, 0, 0, 0];
            JsonNode Audio(string cue, int command) => JsonSerializer.SerializeToNode(new { cue, command, timerB = 192,
                sampleRate = 8000, channels = 1, sampleFrames = 2, pcm16 = Convert.ToBase64String(pcm),
                sha256 = Convert.ToHexString(SHA256.HashData(pcm)), loopBegin = (int?)null, loopEnd = (int?)null })!;
            var item = Audio("MUSIC_ITEM", 20); item["modernEndStep"] = 30;
            world["presentation"]!["audio"] = new JsonArray(Audio("town", 8), item);
            foreach (var visual in world["presentation"]!["maps"]!.AsArray())
                visual!["music"] = JsonNode.Parse("""[{"field":8,"battle":8}]""");
        });
}
