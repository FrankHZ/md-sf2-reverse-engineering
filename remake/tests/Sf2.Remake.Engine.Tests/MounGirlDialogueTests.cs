using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class MounGirlDialogueTests
{
    // Finite pinned caller facts, paired with authored text and presentation below.
    private const string GirlPrograms = """
        [{"id":"byte-5d508","source":"disasm/data/maps/entries/map31/mapsetups/s2_entityevents_830.asm:byte_5D508",
         "instructions": [
          {"op":"text-cursor","text":2042},
          {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true},
          {"op":"jump","target":{"program":"return-5d50c","instruction":0}}],"entitiesRunning":false},
        {"id":"map31-33e-entityevent4","source":"disasm/data/maps/entries/map31/mapsetups/s2_entityevents_830.asm:Map31_33E_EntityEvent4",
         "instructions": [
          {"op":"text-cursor","text":2040},
          {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true},
          {"op":"prompt-yes-no","noTarget":{"program":"byte-5d508","instruction":0}},
          {"op":"text-cursor","text":2041},
          {"op":"show-text","mode":"single","speaker":null,"waitForAcknowledgement":false,"explicitWindows":true},
          {"op":"jump","target":{"program":"return-5d50c","instruction":0}}],"entitiesRunning":false},
        {"id":"return-5d50c","source":"disasm/data/maps/entries/map31/mapsetups/s2_entityevents_830.asm:return_5D50C",
         "instructions": [
          {"op":"end"}],"entitiesRunning":false}]
        """;
    private static readonly EntityRef Girl = new("entity-132");

    [Theory]
    [InlineData(1, false, false)]
    [InlineData(0, true, true)]
    [InlineData(2, false, true)]
    [InlineData(1, true, true)]
    public void OrdinaryGirlInteractionAnswersAndReturnsWithoutQuestOrInventoryChanges(
        int answer, bool portrait, bool flagsSet)
    {
        var s = StartGirl(portrait, flagsSet);
        var before = s.Current;
        // Repeat through the actual caller: this conversation has no once-only latch.
        for (int visit = 0; visit < 2; visit++)
        {
            Accept(s, new Interact(Girl));
            Drain(s, () => s.Current.Story.Wait is FieldTextWait { Text: 2040 });
            var context = Assert.IsType<EntityEventContext>(s.Current.Story.EventCaller);
            Assert.Equal(Girl, context.Entity); Assert.Equal(1, context.Flags);
            Assert.Equal(3, s.Current.Exploration!.Entities[Girl].Motion.Facing);
            Assert.False(s.Current.Story.EntityServices);
            var texts = new List<int>();
            Drain(s, () => s.Current.Story.Wait is ChoiceWait, texts);
            Assert.Equal(new[] { 2040 }, texts.Distinct());
            var choice = Assert.IsType<ChoiceWait>(s.Current.Story.Wait);
            Assert.Null(choice.ResultFlag);
            Assert.Equal("byte-5d508", choice.NoTarget!.Value.Program);
            var frozen = s.Current;
            Assert.NotNull(Send(s, new Move(ExplorationDirection.South)).Failure);
            Assert.Same(frozen, s.Current);
            Accept(s, new ChoiceHeldInput(choice.Token, true));
            Accept(s, new AdvanceSimulation(choice.Token, 5));
            Assert.Equal(ChoicePhase.Release, Assert.IsType<ChoiceWait>(s.Current.Story.Wait).Work!.Phase);
            frozen = s.Current;
            Assert.NotNull(Send(s, new ChooseDialogue(choice.Token, true)).Failure);
            Assert.Same(frozen, s.Current);
            Accept(s, new ChoiceHeldInput(choice.Token, false));
            // Cancel is conditioned semantic input, not evidence of physical controller B.
            Accept(s, answer == 2 ? new PollChoice(choice.Token, ChoiceInput.Cancel)
                : new ChooseDialogue(choice.Token, answer == 1));
            Assert.Equal(ChoicePhase.Closing, Assert.IsType<ChoiceWait>(s.Current.Story.Wait).Work!.Phase);
            Accept(s, new AdvanceSimulation(choice.Token, 5));
            Assert.Equal(ChoicePhase.ReturnDelay, Assert.IsType<ChoiceWait>(s.Current.Story.Wait).Work!.Phase);
            Assert.Equal(before.Story.Flags, s.Current.Story.Flags);
            Accept(s, new AdvanceSimulation(choice.Token, 9));
            Assert.IsType<ChoiceWait>(s.Current.Story.Wait);
            Accept(s, new AdvanceSimulation(choice.Token));
            Assert.Equal(answer == 1 ? 2041 : 2042, Assert.IsType<FieldTextWait>(s.Current.Story.Wait).Text);
            Drain(s, texts: texts);
            Assert.Equal(new[] { 2040, answer == 1 ? 2041 : 2042 }, texts.Distinct());
            Assert.Equal(before.Story.Flags, s.Current.Story.Flags);
            Assert.Equal(before.Exploration!.Party.Actors, s.Current.Exploration!.Party.Actors);
            Assert.Equal(before.Exploration.Aliases, s.Current.Exploration.Aliases);
            Assert.Equal(3, s.Current.Exploration.Entities[Girl].Motion.Facing); // flags1 never restores facing
            Assert.Equal(before.Exploration.Entities[Girl].Position, s.Current.Exploration.Entities[Girl].Position);
            Assert.IsType<ClosedTextWindow>(s.Current.Story.TextWindow);
            Assert.IsType<ClosedPortraitWindow>(s.Current.Story.PortraitWindow);
            Assert.True(s.Current.Story.EntityServices);
            Assert.Empty(s.Current.Story.Callers); Assert.Null(s.Current.Story.EventCaller);
        }
        Accept(s, new Move(ExplorationDirection.South));
    }

    [Theory]
    [InlineData(false, true)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(true, false)]
    public void ExistingDirectPromptConsumersKeepTextOrCloseBeforeEitherReply(bool closeBeforeReply, bool yes)
    {
        var s = StartGirl(false, false, closeBeforeReply);
        Accept(s, new Interact(Girl));
        Drain(s, () => s.Current.Story.Wait is ChoiceWait);
        var choice = Assert.IsType<ChoiceWait>(s.Current.Story.Wait);
        Assert.Equal(closeBeforeReply ? "declined" : "byte-5d508", choice.NoTarget!.Value.Program);
        Accept(s, new ChoiceHeldInput(choice.Token, false));
        Accept(s, new AdvanceSimulation(choice.Token, 5));
        Accept(s, new ChooseDialogue(choice.Token, yes));
        Drain(s, () => s.Current.Story.Wait is not ChoiceWait);
        if (closeBeforeReply)
        {
            Assert.IsType<TextCloseWait>(s.Current.Story.Wait);
            Drain(s, () => s.Current.Story.Wait is FieldTextWait);
            Assert.False(s.Current.Story.LogicalText!.Open);
        }
        else Assert.True(s.Current.Story.LogicalText!.Open);
        Assert.Equal(yes ? 2041 : 2042, Assert.IsType<FieldTextWait>(s.Current.Story.Wait).Text);
        Drain(s);
        Assert.Empty(s.Current.Story.Flags);
        Assert.Null(s.Current.Story.EventCaller);
        Accept(s, new Move(ExplorationDirection.South));
    }

    private static void Drain(GameSession s, Func<bool>? ready = null, List<int>? texts = null)
    {
        ready ??= () => s.Current.CanWaitAtInput;
        for (int i = 0; !ready() && i < 1000; i++)
        {
            var wait = s.Current.Story.Wait!;
            if (wait is FieldTextWait text) texts?.Add(text.Text);
            SessionCommand command = wait switch
            {
                FieldTextWait { LogicalDone: false } => new AdvanceSimulation(wait.Token),
                FieldTextWait { Revealed: false } => new CompleteTextReveal(wait.Token),
                W1TextWait { Revealed: false } => new CompleteTextReveal(wait.Token),
                _ when s.Current.CanWaitForText => new Acknowledge(wait.Token),
                _ => new AdvanceSimulation(wait.Token)
            };
            Accept(s, command);
        }
        Assert.True(ready(), s.Current.Story.Wait?.ToString());
    }

    private static GameSession StartGirl(bool portrait, bool flagsSet, bool? closeBeforeReply = null) =>
        ExplorationTextWaitTests.StartFieldText("A", interaction: true, startEvent: false, configure: doc =>
        {
            var world = doc["world"]!;
            world["programs"] = JsonNode.Parse(GirlPrograms);
            if (closeBeforeReply == true)
            {
                // Existing clsTxt/tst/bne contract: close on both outcomes before the next text.
                var body = world["programs"]![1]!["instructions"]!.AsArray();
                body[2]!["noTarget"]!["program"] = "declined";
                body.Insert(3, JsonNode.Parse("""{"op":"close-text"}"""));
                world["programs"]!.AsArray().Add(JsonNode.Parse("""
                    {"id":"declined","entitiesRunning":false,"instructions":[{"op":"close-text"},
                     {"op":"jump","target":{"program":"byte-5d508","instruction":0}}]}
                    """));
            }
            foreach (int id in new[] { 2040, 2041, 2042 })
                world["texts"]!.AsArray().Add(new JsonObject { ["id"] = id, ["text"] = id == 2040 ? "A" : "B{W1}" });
            var map = world["maps"]![0]!.DeepClone(); world["maps"] = new JsonArray(map);
            world["presentation"]!["maps"] = new JsonArray(world["presentation"]!["maps"]![0]!.DeepClone());
            var girl = map["entities"]![0]!; girl["id"] = Girl.Value; girl["facing"] = 0;
            girl["position"] = JsonNode.Parse("""{"x":20,"y":24}""");
            var callback = map["events"]![0]!.DeepClone(); map["events"] = new JsonArray(callback);
            callback["entity"] = Girl.Value; callback["entityFlags"] = 1;
            callback["program"] = JsonNode.Parse("""{"program":"map31-33e-entityevent4","instruction":0}""");
            world["presentation"]!["sprites"]![0]!["portrait"] = portrait ? JsonValue.Create(7) : null;
            doc["start"]!["position"] = JsonNode.Parse("""{"x":20,"y":25}""");
            doc["start"]!["facing"] = 1;
            doc["start"]!["flags"] = flagsSet ? new JsonArray(89, 834, 835) : new JsonArray();
        });
}
