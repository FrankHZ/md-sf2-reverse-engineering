using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class ForcedPartyParticipationTests
{
    private const string FrayjaCaller = """
        [{"op":"force-party-participation","member":22},
         {"op":"call","target":{"program":"csub-4d078","instruction":0}}]
        """;

    private const string FrayjaNotification = """
        [{"op":"branch-removed-party-member","whenPresent":false,"target":{"program":"csub-4d078","instruction":4}},
         {"op":"close-text"},
         {"op":"show-text","text":2874,"mode":"single","speaker":null,"narration":true,"explicitWindows":true,"useRemovedPartyMember":true},
         {"op":"close-text"}, {"op":"return"}]
        """;

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void FrayjaCallerReturnsFromConditionalNotificationBeforeContinuing(bool alreadyActive)
    {
        using var helper = JsonDocument.Parse(FrayjaNotification);
        var notification = new StoryProgram("csub-4d078",
            helper.RootElement.EnumerateArray().Select(ExplorationContentReader.ReadInstruction), entitiesRunning: false);
        var session = Scene(alreadyActive ? [0, 1, 22] : [0, 1], [0],
            FrayjaCaller.Trim()[1..^1] + """
            ,{"op":"wait-ticks","ticks":1},
            {"op":"set-flag","flag":998,"value":true},{"op":"end"}
            """, notification: notification);
        var before = session.Current;
        Continue(session);
        if (alreadyActive)
        {
            Assert.Null(session.Current.Story.RemovedPartyMember);
            Assert.Equal(before.Story.Flags, session.Current.Story.Flags);
            Assert.Same(before.Story.PartyLists, session.Current.Story.PartyLists);
            Assert.Same(before.Exploration, session.Current.Exploration);
        }
        else
        {
            ExplorationTextWaitTests.DrainTextWork(session);
            var wait = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
            Assert.Equal(2874, wait.Text);
            Assert.Equal("Captain", wait.Projection);
            Assert.Equal(0, Assert.Single(wait.DisplayNames!).Member);
            Assert.Equal(0, session.Current.Story.RemovedPartyMember);
            Assert.Single(session.Current.Story.Callers);
            Assert.DoesNotContain(998, session.Current.Story.Flags);
            Accept(session, new CompleteTextReveal(wait.Token));
            Accept(session, new Acknowledge(wait.Token));
            Assert.IsType<TextCloseWait>(session.Current.Story.Wait);
            Assert.DoesNotContain(998, session.Current.Story.Flags);
            for (int i = 0; session.Current.Story.Wait is TextCloseWait && i < 20; i++)
                Accept(session, new AdvanceSimulation(session.Current.Story.Wait.Token));
            Assert.Equal(before.Story.Flags.Where(flag => flag != 32).Append(54).Order(), session.Current.Story.Flags.Order());
            Assert.Equal(new[] { 0, 1 }, session.Current.Story.PartyLists!.Active);
        }
        Assert.Empty(session.Current.Story.Callers);
        Assert.IsType<ClosedTextWindow>(session.Current.Story.TextWindow);
        Assert.DoesNotContain(998, session.Current.Story.Flags);
        Continue(session);
        Assert.Contains(998, session.Current.Story.Flags);
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Equal(before.Exploration!.Party.Actors, session.Current.Exploration!.Party.Actors);
        Assert.Same(before.Exploration.Party.RetainedEnemy143, session.Current.Exploration.Party.RetainedEnemy143);
        Assert.Equal(before.Exploration.AllEntities, session.Current.Exploration.AllEntities);
        Assert.Equal(before.Exploration.Aliases, session.Current.Exploration.Aliases);
    }

    [Theory]
    [InlineData(12, -1, 11)] // All alive: last by member ID, not recruitment order.
    [InlineData(12, 3, 3)]
    [InlineData(12, 11, 11)]
    [InlineData(12, 0, 0)] // Dead Bowie is eligible before fresh healing.
    [InlineData(3, -1, 2)] // A direct inactive call still replaces below capacity.
    [InlineData(2, 1, 1)]
    public void ForcedSceneReplacesBeforeHealingWithoutChangingResourcesOrSceneActors(int count, int dead, int removed)
    {
        var session = Scene(Enumerable.Range(0, count), dead < 0 ? [] : [dead], """
            {"op":"force-party-participation","member":22},
            {"op":"wait-ticks","ticks":1},
            {"op":"end"}
            """);
        var before = session.Current.Exploration!;
        Continue(session);
        var after = session.Current;
        Assert.Equal(removed, after.Story.RemovedPartyMember);
        Assert.DoesNotContain(32 + removed, after.Story.Flags);
        Assert.Contains(54, after.Story.Flags);
        Assert.Equal(Enumerable.Range(0, 30), after.Story.Flags.Where(flag => flag < 32));
        Assert.Equal(Enumerable.Range(0, count), after.Story.PartyLists!.Active);
        Assert.Contains(22, after.Story.PartyLists.Reserve); // Cache is pre-write.
        Assert.Same(before, after.Exploration);
        Assert.NotNull(after.Exploration!.Party.RetainedEnemy143);
        Continue(session);
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Equal(before.Party.Actors, session.Current.Exploration!.Party.Actors);
        Assert.Same(before.Party.RetainedEnemy143, session.Current.Exploration.Party.RetainedEnemy143);
        Assert.Equal(before.AllEntities, session.Current.Exploration.AllEntities);
        Assert.Equal(before.Aliases, session.Current.Exploration.Aliases);
        Assert.DoesNotContain(new ActorRef("ally-" + removed), session.Current.Exploration.Party.ActiveAllies!);
    }

    [Fact]
    public void FirstDeadWinsAndAlreadyActiveCallClearsResultWithoutRefreshingTheCache()
    {
        var session = Scene([0, 1, 2, 3], [1, 2], """
            {"op":"force-party-participation","member":22}, {"op":"wait-ticks","ticks":1},
            {"op":"force-party-participation","member":22}, {"op":"wait-ticks","ticks":1},
            {"op":"branch-removed-party-member","whenPresent":false,"target":{"program":"done","instruction":0}},
            {"op":"set-flag","flag":997,"value":true}, {"op":"end"}
            """);
        Continue(session);
        Assert.Equal(1, session.Current.Story.RemovedPartyMember);
        var cache = session.Current.Story.PartyLists;
        var world = session.Current.Exploration;
        Continue(session);
        Assert.Null(session.Current.Story.RemovedPartyMember);
        Assert.Same(cache, session.Current.Story.PartyLists);
        Assert.Same(world, session.Current.Exploration);
        Continue(session);
        Assert.Contains(998, session.Current.Story.Flags);
        Assert.DoesNotContain(997, session.Current.Story.Flags);
        Assert.True(session.Current.CanWaitAtInput);
    }

    [Fact]
    public void OrdinaryJoinBelowCapacityMakesForcedParticipationANoopAndKeepsJoinCache()
    {
        var session = Scene([0, 1], [], """
            {"op":"join-party","member":22}, {"op":"wait-ticks","ticks":1},
            {"op":"force-party-participation","member":22}, {"op":"wait-ticks","ticks":1}, {"op":"end"}
            """, joinedTarget: false);
        Continue(session);
        var cache = session.Current.Story.PartyLists;
        Assert.Equal(new[] { 0, 1 }, cache!.Active);
        Assert.Contains(54, session.Current.Story.Flags);
        Assert.Contains(22, session.Current.Story.Flags);
        Continue(session);
        Assert.Same(cache, session.Current.Story.PartyLists);
        Assert.Null(session.Current.Story.RemovedPartyMember);
        Assert.Contains(32, session.Current.Story.Flags);
        Assert.Contains(33, session.Current.Story.Flags);
        Continue(session);
        Assert.Equal(new[] { new ActorRef("ally-0"), new("ally-1"), new("ally-22") },
            session.Current.Exploration!.Party.ActiveAllies);
    }

    [Fact]
    public void OrdinaryCaravanDeploymentStillRequiresNonLeaderReliefAndRebuildsItsLists()
    {
        var layout = new MapPartyFlagLayout(30, 0, 32, 12);
        var flags = Enumerable.Range(0, 30).Concat(Enumerable.Range(32, 12)).ToArray();
        Assert.Throws<ArgumentException>(() => MapPartyMembership.Deploy(flags, layout, 22, 0));
        var deployed = MapPartyMembership.Deploy(flags, layout, 22, 5);
        Assert.Contains(0, deployed.Lists.Active);
        Assert.Contains(22, deployed.Lists.Active);
        Assert.Contains(5, deployed.Lists.Reserve);
        Assert.Equal(12, deployed.Lists.Active.Count);
    }

    [Theory]
    [InlineData(0)] [InlineData(1)]
    public void UnsupportedSmallPartyStopsAtTheInstructionWithoutPublishingReplacement(int count)
    {
        var session = Scene(Enumerable.Range(0, count), [], """
            {"op":"force-party-participation","member":22}, {"op":"end"}
            """);
        var before = session.Current;
        var result = Send(session, new AdvanceSimulation(before.Story.Wait!.Token, 1));
        Assert.Equal(SessionFailureKind.UnsupportedCapability, result.Failure!.Kind);
        Assert.Equal("forced-party-size", result.Failure.Code);
        Assert.Equal(before.Story.Flags, session.Current.Story.Flags);
        Assert.Same(before.Exploration, session.Current.Exploration);
    }

    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void TypedBranchAndRemovedNameUseTheActualTextDeliveryAndReturn(bool alreadyActive)
    {
        var session = Scene(alreadyActive ? [0, 1, 22] : [0, 1], [0], """
            {"op":"force-party-participation","member":22},
            {"op":"branch-removed-party-member","whenPresent":false,"target":{"program":"done","instruction":0}},
            {"op":"show-text","text":2874,"mode":"single","speaker":null,"narration":true,"explicitWindows":true,"useRemovedPartyMember":true},
            {"op":"close-text"}, {"op":"call","target":{"program":"done","instruction":0}}, {"op":"end"}
            """);
        Continue(session);
        if (!alreadyActive)
        {
            ExplorationTextWaitTests.DrainTextWork(session);
            var wait = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
            Assert.Equal("Captain", wait.Projection);
            var name = Assert.Single(wait.DisplayNames!);
            Assert.Equal(0, name.Member);
            Assert.Equal("Captain", name.CustomName);
            Assert.Null(session.Current.Story.ItemReceipt);
            Assert.DoesNotContain(998, session.Current.Story.Flags);
            Accept(session, new CompleteTextReveal(wait.Token));
            Accept(session, new Acknowledge(wait.Token));
            for (int i = 0; session.Current.Story.Wait is TextCloseWait && i < 20; i++)
                Accept(session, new AdvanceSimulation(session.Current.Story.Wait.Token));
        }
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Contains(998, session.Current.Story.Flags);
        Assert.Empty(session.Current.Story.Callers);
        Assert.IsType<ClosedTextWindow>(session.Current.Story.TextWindow);
    }

    [Fact]
    public void ThirteenActiveReplacementStillUsesOrdinarySortedFormationTrim()
    {
        var session = Scene(Enumerable.Range(0, 13), [], """
            {"op":"force-party-participation","member":22}, {"op":"wait-ticks","ticks":1}, {"op":"end"}
            """);
        Continue(session);
        Assert.Equal(12, session.Current.Story.RemovedPartyMember);
        Assert.Contains(54, session.Current.Story.Flags);
        var (template, _) = BattleSaveFixture.Create();
        var old = template.Encounters["battle01"];
        var rows = session.Definition.Encounters["opening"].Deployments
            .Concat(old.Deployments.Where(row => row.Faction == BattleFaction.Enemy)).ToArray();
        var encounter = new BattleDefinition(old.Encounter, old.Map, old.Width, old.Height, old.Terrain, rows, [],
            old.Rewards, new(old.Initialization!.Regions, BattleRegionProgram.None,
                Enumerable.Range(0, 12).Select(i => new MapPosition(i % 6 + 1, i / 6 + 1)),
                sourceCombatants: rows.ToDictionary(row => row.ProcessingOrder, row => row.Actor), enemyCount: 2), old.Outcome);
        var defaults = new BattleStartInput(old.Encounter, rows.Select(row => new BattleActorStartInput(row.Actor,
            row.Definition.MaxHp, row.Definition.MaxMp, null, null, null, 0, null)), 1, 2, 0);
        var definition = new ScenarioDefinition("forced-entry", [encounter], exploration: session.Definition.Exploration,
            encounterStarts: [defaults]);
        var before = session.Current.WithStory(session.Current.Story.Copy(null,
            enteringBattle: new(old.Encounter, null, null, null, null, null), continuation: ProgramContinuation.BeforeBattleFinished));
        var entered = BattleEntry.Continue(definition, before, [], RuleCompositions.Sf2());
        Assert.Equal(Enumerable.Range(0, 12), entered.Story.PartyLists!.Active);
        Assert.DoesNotContain(54, entered.Story.Flags);
        Assert.Contains(22, entered.Story.Flags);
        Assert.Null(entered.Battle.GetActor(new("ally-22")).Position);
        Assert.Equal(12, entered.Battle.Actors.Count(actor => actor.IsAlly && actor.Position is not null));
    }

    private static void Continue(GameSession session) =>
        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, 1));

    private static GameSession Scene(IEnumerable<int> active, int[] dead, string instructions, bool joinedTarget = true,
        StoryProgram? notification = null)
    {
        var (basis, saved) = OpeningFixture.Create();
        var source = basis.Exploration!;
        var prototype = basis.Encounters["opening"].Deployments[0];
        var rows = Enumerable.Range(0, 30).Select(id => prototype with
        {
            Definition = new(new("ally-" + id), prototype.Definition.ClassRule, 1, 20, 5, 8, 4, 6, false, 6, [],
                growth: prototype.Definition.Growth, sourceLoadout: prototype.Definition.SourceLoadout),
            ProcessingOrder = id, Initialization = prototype.Initialization! with { AllyPartyMember = id },
        }).ToArray();
        using var json = JsonDocument.Parse("[{\"op\":\"wait-ticks\",\"ticks\":1}," + instructions + "]");
        var program = new StoryProgram("force", json.RootElement.EnumerateArray().Select(ExplorationContentReader.ReadInstruction), entitiesRunning: false);
        var world = new ExplorationDefinition(source.Maps.Values,
            new[] { program, new("done", [new WriteFlag(998, true), new EndProgram()], entitiesRunning: false) }
                .Concat(notification is null ? [] : new[] { notification }),
            [new(2874, "{NAME}{W1}")], source.Provenance, source.PartyFlags, source.Visuals,
            memberNames: Enumerable.Range(0, 30).Select(id => "Member" + id),
            textTokens: [new KeyValuePair<int, IReadOnlyList<ExplorationTextToken>>(2874,
                [new(ExplorationTextTokenKind.MemberName, "{NAME}"), new(ExplorationTextTokenKind.Wait1, "{W1}")])],
            textFont: new(Enumerable.Repeat((byte)1, 256).ToArray(), Enumerable.Repeat((byte)6, 128).ToArray()));
        var definition = new ScenarioDefinition("forced-party", [basis.Encounters["opening"].WithDeployments(rows)], exploration: world);
        var (_, donor) = BattleSaveFixture.Create();
        var enemy = donor.Battle.Actors.First(actor => !actor.IsAlly);
        var retained = RetainedEnemySlot.Capture(donor.Battle.With(actors: [new(enemy.Deployment with { ProcessingOrder = 143 },
            enemy.Hp, enemy.Mp, null, enemy.Position, null, null, activationWord: enemy.ActivationWord)]), null);
        var seed = saved.Party;
        var party = new BattleStartInput(seed.Encounter, rows.Select(row => seed.Actors[0] with
            { Actor = row.Actor, Hp = dead.Contains(row.ProcessingOrder) ? (ushort)0 : (ushort)7 }),
            seed.MainSeed, seed.ThinkingSeed, seed.Gold, seed.NewBattle,
            active.Select(id => new ActorRef("ally-" + id)), seed.ItemCustody, seed.StoryFlags, seed.Visuals,
            [143], seed.DeathCredit, retained);
        var start = new ExplorationStartInput(saved.Map, saved.Player, saved.Position, saved.Facing, saved.Speed,
            Enumerable.Range(0, 30).Where(id => joinedTarget || id != 22).Concat(active.Select(id => id + 32)), party, new("force", 0),
            display: saved.Display, textSettings: saved.TextSettings)
            { Names = new Dictionary<string, string> { ["ally-0"] = "Captain" } };
        return Assert.IsType<SessionStarted>(GameSession.Start(definition, start, RuleCompositions.Sf2())).Session;
    }
}
