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

public sealed class MandatoryItemReceiptTests
{
    private static readonly ActorRef First = new("champion"), Second = new("receiver");
    private static MandatoryItemWait Wait(GameSession s) => Assert.IsType<MandatoryItemWait>(s.Current.Story.Wait);
    private static ushort[] Pack(GameSession s, ActorRef actor) => FieldInventory.Loadout(s.QueryPartyDetails()!.Members
        .Single(row => row.Carried.Actor == actor)).Items.ToArray();
    private static void Member(GameSession s, ActorRef actor) => Accept(s, new SelectMandatoryItemMember(Wait(s).Token, actor));
    private static void Drop(GameSession s, int slot)
    {
        var wait = Wait(s);
        Accept(s, new SelectMandatoryItemSlot(wait.Token, slot, Pack(s, wait.Member!.Value)[slot]));
        Assert.Equal(MandatoryItemPhase.Confirm, Wait(s).Phase);
        Accept(s, new AnswerMandatoryItem(Wait(s).Token, true));
    }

    // The complete instruction and party binding enter through the actual authored reader.
    private static GameSession StartReceipt(ushort[]? first = null, ushort[]? second = null,
        bool cursed = false, bool deadReserve = false, bool reverse = false, bool ordinary = false,
        bool secondJoined = true)
    {
        var doc = Document("harbor-arrival");
        var battle = Document("battle-discard");
        battle["actors"]![0]!["items"] = JsonSerializerArray((first ?? [0, 61, 113, 0]).Select(word => (ushort)(word & ~128)).ToArray());
        battle["actors"]![1]!["items"] = JsonSerializerArray(second ?? [0, 0, 0, 0]);
        battle.AsObject().Remove("weapons");
        battle.AsObject().Remove("items");
        foreach (var actor in battle["actors"]!.AsArray()) actor!.AsObject().Remove("equipment");
        battle["start"]!["actors"]![1]!["hp"] = deadReserve ? 0 : 100;
        var encounter = battle["encounters"]![0]!;
        encounter["initialization"] = JsonNode.Parse("""
            {"regionProgram":"none","regionPrograms":[],"regions":[],"enemyCount":1,
             "sourceCombatants":[{"slot":0,"actor":"champion"},{"slot":1,"actor":"receiver"},{"slot":154,"actor":"reserve"}]}
            """);
        for (int i = 0; i < 2; i++)
            encounter["placements"]![i]!["initialization"] = JsonNode.Parse($$"""
                {"allyPartyMember":{{i}},"baseAiWord":null,"spawnMode":0,"primaryRegion":15,
                 "secondaryRegion":15,"filler":0,"commandset":0,"primaryOrder":0,"secondaryOrder":0}
                """);
        encounter["placements"]![2]!["initialization"] = JsonNode.Parse("""
            {"baseAiWord":0,"spawnMode":0,"primaryRegion":15,"secondaryRegion":15,
             "filler":0,"commandset":0,"primaryOrder":0,"secondaryOrder":0}
            """);
        foreach (var actor in battle["start"]!["actors"]!.AsArray())
            actor!["initialization"] = JsonNode.Parse("""{"initialized":true,"activationWord":0}""");
        if (reverse)
        {
            var starts = battle["start"]!["actors"]!.AsArray();
            var firstRow = starts[0]!.DeepClone(); starts[0] = starts[1]!.DeepClone(); starts[1] = firstRow;
        }
        doc["battle"] = battle;
        var map = doc["world"]!["maps"]![0]!.DeepClone();
        map["events"] = new JsonArray(); map["entities"] = new JsonArray();
        doc["world"]!["maps"] = new JsonArray(map);
        doc["world"]!["partyFlags"] = JsonNode.Parse("""
            {"memberCount":2,"joinedStart":0,"activeStart":32,"capacity":1}
            """);
        doc["world"]!["programs"] = JsonNode.Parse("""
            [{"id":"caller","instructions":[{"op":"call","target":{"program":"gift","instruction":0}},
                {"op":"set-flag","flag":901,"value":true},{"op":"end"}]},
             {"id":"gift","instructions":[{"op":"receive-mandatory-item","item":113},
                {"op":"set-flag","flag":900,"value":true},{"op":"return"}]},
             {"id":"full","instructions":[{"op":"return"}]}]
            """);
        if (ordinary)
            doc["world"]!["programs"]![1]!["instructions"]![0] = JsonNode.Parse("""
                {"op":"try-add-party-item","item":113,"fullTarget":{"program":"full","instruction":0}}
                """);
        doc["start"]!["flags"] = secondJoined ? new JsonArray(0, 1, 32) : new JsonArray(0, 32);
        doc["start"]!["program"] = JsonNode.Parse("""{"program":"caller","instruction":0}""");
        SessionStartOutcome result;
        if (cursed)
        {
            // Connected authored JSON deliberately excludes equipment. This separate rule fixture
            // supplies legal equipment through the existing typed boundary, retaining the parsed program.
            var read = Assert.IsType<ExplorationReadAccepted>(Reader(doc).Read());
            var equipped = read.Definition.Encounters.Values.Select(enc => enc.WithDeployments(enc.Deployments.Select(row =>
                row.Actor == First ? row with { Definition = row.Definition.WithEquipment(new(20,
                    [new(61, "Cursed blade", 1, 10, 1, 2, Cursed: true)])) } : row)));
            var definition = new ScenarioDefinition("mandatory-curse-rule", equipped, exploration: read.Definition.Exploration)
                { FieldPreparation = read.Definition.FieldPreparation };
            var input = read.Start;
            var party = FieldInventory.Replace(input.Party, input.Party.Actors.Where(row => row.Actor == First)
                .Select(row => FieldInventory.WithLoadout(row, new BattleSourceLoadout(first!, [63, 63, 63, 63]))));
            result = GameSession.Start(definition, new ExplorationStartInput(input.Map, input.Player, input.Position,
                input.Facing, input.Speed, input.Flags, party, input.EntryProgram));
        }
        else result = GameSession.Start(Reader(doc));
        Assert.True(result is SessionStarted, result.ToString());
        return ((SessionStarted)result).Session;
    }

    private static JsonArray JsonSerializerArray(ushort[] words) => new(words.Select(word => (JsonNode?)JsonValue.Create(word)).ToArray());

    [Theory]
    [InlineData(false, false, 0)]
    [InlineData(true, false, 0)]
    [InlineData(false, true, 1)]
    [InlineData(true, true, 1)]
    public void InitialCapacityUsesJoinedOrderIncludingDeadReserve(bool reverse, bool firstFull, int recipient)
    {
        var s = StartReceipt(first: firstFull ? [0, 0, 0, 0] : [0, 127, 127, 127],
            second: [0, 127, 127, 127], deadReserve: true, reverse: reverse);
        Assert.True(Wait(s).Received);
        Assert.Equal(recipient, s.Current.Story.ItemReceipt!.Member);
        Assert.Equal((ushort)113, Pack(s, recipient == 0 ? First : Second)[1]);
        Assert.Equal((ushort)0, s.Current.Exploration!.Party.Actors.Single(row => row.Actor == Second).Hp);
        Assert.DoesNotContain(33, s.Current.Story.Flags);
        Assert.False(s.Current.CanWaitAtInput);
        Assert.DoesNotContain(900, s.Current.Story.Flags);
        Accept(s, new Acknowledge(Wait(s).Token));
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Contains(900, s.Current.Story.Flags); Assert.Contains(901, s.Current.Story.Flags);
        Assert.Empty(s.Current.Story.Callers);
    }

    [Fact]
    public void UnjoinedCapacityAndOrdinaryFullPackDoNotBecomeMandatoryReceipts()
    {
        var forced = StartReceipt(second: [127, 127, 127, 127], secondJoined: false);
        Assert.Equal(MandatoryItemPhase.Member, Wait(forced).Phase);
        Assert.NotNull(Send(forced, new SelectMandatoryItemMember(Wait(forced).Token, Second)).Failure);
        var ordinary = StartReceipt(ordinary: true);
        Assert.True(ordinary.Current.CanWaitAtInput);
        Assert.DoesNotContain(900, ordinary.Current.Story.Flags); Assert.Contains(901, ordinary.Current.Story.Flags);
        Assert.Null(ordinary.Current.Story.ItemReceipt);
    }

    [Fact]
    public void NoBackAndUnrelatedCommandsKeepTheSameServiceAndInventory()
    {
        var s = StartReceipt(); var original = s.Current.Exploration!.Party;
        Member(s, First);
        Accept(s, new SelectMandatoryItemSlot(Wait(s).Token, 0, 0));
        Accept(s, new AnswerMandatoryItem(Wait(s).Token, false));
        Accept(s, new BackMandatoryItem(Wait(s).Token));
        Assert.Equal(MandatoryItemPhase.Member, Wait(s).Phase);
        Assert.Same(original, s.Current.Exploration!.Party);
        var before = s.Current;
        foreach (var command in new SessionCommand[] { new Acknowledge(Wait(s).Token), new AdvanceSimulation(Wait(s).Token),
            new Move(ExplorationDirection.East), new SkipDialogueSegment(Wait(s).Token), new FieldDrop(First, 0, 0),
            new ChooseCaravan(Wait(s).Token, CaravanAction.Item) })
        { Assert.NotNull(Send(s, command).Failure); Assert.Same(before, s.Current); }
        Assert.True(DialogueSegmentSkip.IsDecision(Wait(s)));
        Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
        Assert.Equal("field-preparation-unavailable", FieldInventory.Query(s.Definition, before, First).Error);
        Assert.Equal("field-preparation-unavailable", FieldInventory.Query(s.Definition, before, First, FieldItemCaller.Caravan).Error);
        Assert.Equal("field-preparation-unavailable", FieldInventory.Query(s.Definition, before, First, (FieldItemCaller)999).Error);
        var ordinary = StartReceipt(ordinary: true);
        Assert.Equal("field-preparation-unavailable", MandatoryItemQuery.Query(ordinary.Definition, ordinary.Current, First).Error);
    }

    [Theory]
    [InlineData(113, false, "discard-unsellable")]
    [InlineData(189, true, "equipped-curse")]
    public void RefusedItemsDoNotChangePacksOrCustody(ushort word, bool cursed, string error)
    {
        var s = StartReceipt(first: [word, 0, 0, 0], cursed: cursed);
        Member(s, First); var before = s.Current;
        Assert.Equal(error, Send(s, new SelectMandatoryItemSlot(Wait(s).Token, 0, word)).Failure!.Code);
        Assert.Same(before, s.Current);
    }

    [Fact]
    public void UnequippedCurseCanEnterDealsButSpaceDoesNotCompleteTheReward()
    {
        var s = StartReceipt(first: [61, 0, 0, 0], cursed: true);
        Member(s, First); Drop(s, 0);
        Assert.False(Wait(s).Received);
        Assert.Equal((byte)15, s.Current.Exploration!.Party.ItemCustody!.Deals[61]);
        Assert.Equal(new ushort[] { 0, 0, 0, 127 }, Pack(s, First));
        Accept(s, new Acknowledge(Wait(s).Token));
        Assert.Equal(MandatoryItemPhase.Member, Wait(s).Phase);
        Assert.Null(s.Current.Story.ItemReceipt); Assert.DoesNotContain(900, s.Current.Story.Flags);
    }

    [Fact]
    public void RareOnlyCanEmptyEveryPackAndStillWaitWithoutGranting()
    {
        var s = StartReceipt(first: [61, 61, 61, 61], second: [61, 61, 61, 61]);
        foreach (var actor in new[] { First, Second })
            for (int i = 0; i < 4; i++)
            { Member(s, actor); Drop(s, 0); Accept(s, new Acknowledge(Wait(s).Token)); }
        foreach (var actor in new[] { First, Second }) Assert.Equal(new ushort[] { 127, 127, 127, 127 }, Pack(s, actor));
        Assert.Equal((byte)15, s.Current.Exploration!.Party.ItemCustody!.Deals[61]);
        Member(s, Second);
        Assert.Empty(MandatoryItemQuery.Query(s.Definition, s.Current, Second).Items);
        Assert.NotNull(Send(s, new SelectMandatoryItemSlot(Wait(s).Token, 0, 127)).Failure);
        Accept(s, new BackMandatoryItem(Wait(s).Token));
        Assert.False(Wait(s).Received); Assert.Null(s.Current.Story.ItemReceipt);
        Assert.DoesNotContain(900, s.Current.Story.Flags); Assert.False(s.Current.CanWaitAtInput);
    }

    [Fact]
    public void RareLoopThenOtherHolderReceivesOnce()
    {
        var s = StartReceipt(first: [61, 0, 0, 0], second: [0, 61, 0, 0]);
        Member(s, First); Drop(s, 0); Accept(s, new Acknowledge(Wait(s).Token));
        Member(s, Second);
        var stale = s.Current;
        Assert.Equal("field-stale-item", Send(s, new SelectMandatoryItemSlot(Wait(s).Token, 2, 61)).Failure!.Code);
        Drop(s, 2);
        Assert.Equal(new ushort[] { 0, 0, 0, 127 }, Pack(s, First));
        Assert.Equal(new ushort[] { 0, 61, 0, 113 }, Pack(s, Second));
        Assert.Equal(1, s.Current.Story.ItemReceipt!.Member);
        var received = s.Current;
        Assert.Equal("stale-input", s.Submit(new(stale.SessionId, stale.Revision, null,
            new AnswerMandatoryItem(Wait(s).Token, true))).Failure!.Code);
        Assert.NotNull(Send(s, new AnswerMandatoryItem(Wait(s).Token, true)).Failure);
        Assert.NotNull(Send(s, new Acknowledge(new WaitToken(Wait(s).Token.Value - 1))).Failure);
        Assert.Same(received, s.Current);
        var ack = new Acknowledge(Wait(s).Token); Accept(s, ack);
        var settled = s.Current;
        Assert.True(settled.CanWaitAtInput); Assert.NotNull(Send(s, ack).Failure); Assert.Same(settled, s.Current);
    }

    [Fact]
    public void TheSameHolderUsesTheFirstCompactedSpaceAfterEarlierRareRemoval()
    {
        var s = StartReceipt(first: [61, 0, 0, 0]);
        Member(s, First); Drop(s, 0); Accept(s, new Acknowledge(Wait(s).Token));
        Member(s, First); Drop(s, 1);
        Assert.Equal(new ushort[] { 0, 0, 113, 127 }, Pack(s, First));
        Assert.Equal(0, s.Current.Story.ItemReceipt!.Member);
        Assert.True(Wait(s).Received);
    }

    [Fact]
    public void ProtectedOnlyInventoriesKeepWaitingAfterRefusalsAndBack()
    {
        var s = StartReceipt(first: [113, 113, 113, 113], second: [113, 113, 113, 113]);
        var party = s.Current.Exploration!.Party;
        foreach (var actor in new[] { First, Second })
        {
            Member(s, actor);
            Assert.Equal("discard-unsellable", Send(s, new SelectMandatoryItemSlot(Wait(s).Token, 3, 113)).Failure!.Code);
            Accept(s, new BackMandatoryItem(Wait(s).Token));
        }
        Assert.Same(party, s.Current.Exploration!.Party);
        Assert.False(Wait(s).Received); Assert.False(s.Current.CanWaitAtInput);
        Assert.DoesNotContain(900, s.Current.Story.Flags);
    }

    [Fact]
    public void CompletedServiceUsesTheExistingSettledSaveCodec()
    {
        var (basis, input) = OpeningFixture.Create(joined: true);
        var template = basis.Exploration!.Maps[input.Map];
        var map = new ExplorationMapDefinition(input.Map, template.Layout, template.Traversal, [], [],
            basePalette: template.BasePalette, viewAreas: template.ViewAreas) { ChurchSavepoint = template.ChurchSavepoint };
        var world = new ExplorationDefinition([map], StartReceipt().Definition.Exploration!.Programs.Values,
            provenance: basis.Exploration.Provenance, partyFlags: basis.Exploration.PartyFlags, visuals: basis.Exploration.Visuals);
        var definition = new ScenarioDefinition("mandatory-settled", basis.Encounters.Values, exploration: world)
        { SaveRecipeRevision = 1, FieldPreparation = new([new(0, "Herb", false, false), new(61, "Rare", true, false), new(113, "Reward", true, true)]) };
        var party = FieldInventory.Replace(input.Party, input.Party.Actors.Select(actor =>
            FieldInventory.WithLoadout(actor, new BattleSourceLoadout([61, 0, 0, 0], [63, 63, 63, 63]))));
        var start = new ExplorationStartInput(input.Map, input.Player, input.Position, input.Facing, input.Speed,
            input.Flags, party, new("caller", 0), display: input.Display, textSettings: input.TextSettings,
            stepCounter: input.StepCounter, egressMap: input.EgressMap);
        var s = Assert.IsType<SessionStarted>(GameSession.Start(definition, start, RuleCompositions.Sf2())).Session;
        var recipient = new ActorRef("ally-1");
        Member(s, recipient); Drop(s, 0); Accept(s, new Acknowledge(Wait(s).Token));
        Member(s, recipient); Drop(s, 0); Accept(s, new Acknowledge(Wait(s).Token));
        var settled = s.Current;
        var capture = s.CaptureFieldSnapshot(settled.SessionId, settled.Revision);
        Assert.Null(capture.Error);
        var record = new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!);
        var saved = Assert.IsType<FieldSnapshotRecord>(OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(record), 1));
        var restored = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(s.Definition, saved, s.Rules)).Session;
        Assert.Equal(Pack(s, recipient), Pack(restored, recipient));
        Assert.Equal(s.Current.Story.ItemReceipt, restored.Current.Story.ItemReceipt);
        Assert.Equal(s.Current.Exploration!.Party.ItemCustody!.Deals, restored.Current.Exploration!.Party.ItemCustody!.Deals);
        Assert.Contains(900, restored.Current.Story.Flags); Assert.Contains(901, restored.Current.Story.Flags);
        Assert.True(restored.Current.CanWaitAtInput);
    }
}
