using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class DefeatedQueueRemovalTests
{
    private static readonly ActorRef Leader = new("leader"), Gate = new("enemy"), Survivor = new("survivor");
    private static readonly EntityRef GateEntity = new("entity-128");

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void LethalAttackCreditsTheRemainingBatchAndRetainsActionRewards(bool completed)
    {
        var session = Enter(completed, doc => doc["world"]!["programs"]![5]!["instructions"]!.AsArray()
            .Insert(0, JsonNode.Parse("""{"op":"remove-pending-death","sourceSlot":129}""")));
        var before = session.Current.Battle;
        Accept(session, new Confirm());
        Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
        Accept(session, new SelectTarget(Gate));
        var facts = Accept(session, new Confirm()).Observations.ToList();
        while (session.Current.BattleScene is { Phase: not BattleScenePhase.FieldSpin })
            facts.AddRange(Accept(session, SceneCommand(session.Current)).Observations);
        if (!completed)
        {
            var hook = session.Current.Story.DefeatedScene!;
            Assert.IsType<TickWait>(session.Current.Story.Wait);
            Assert.Empty(hook.Deaths.Actors); // 129 was absent; the living sweep has yet to run.
            Assert.Equal(0, hook.Battle.GetActor(Gate).Hp);
            Assert.Equal(before.GetActor(Gate).Position, hook.Battle.GetActor(Gate).Position);
            Assert.NotEqual(128, session.Current.Exploration!.Aliases[GateEntity]);
            facts.AddRange(Tick(session).Observations);
        }
        var field = session.Current;
        Assert.Equal(BattleScenePhase.FieldSpin, field.BattleScene!.Phase);
        ActorRef[] expected = completed ? [Gate, Survivor] : [Survivor];
        Assert.Equal(expected, field.BattleScene.DeadActors);
        Assert.Equal(Leader, field.Battle.FirstAlly);
        Assert.Equal(20, field.Battle.GetActor(Survivor).Hp);
        while (session.Current.BattleScene is { Phase: not BattleScenePhase.FieldSettle })
            facts.AddRange(Accept(session, SceneCommand(session.Current)).Observations);
        var cleaned = session.Current.Battle;
        Assert.Null(cleaned.GetActor(Survivor).Position);
        Assert.Equal(completed ? null : before.GetActor(Gate).Position, cleaned.GetActor(Gate).Position);
        Assert.Equal(0, cleaned.GetActor(Gate).Hp);
        Assert.Equal(expected, facts.Where(e => e.Kind == "death-cleanup").Select(e => e.Actor!.Value));
        Assert.Equal((ushort)expected.Length, cleaned.GetActor(Leader).Kills);
        Assert.Equal(before.Gold + 11, cleaned.Gold);
        foreach (string kind in new[] { "exp", "rng-item-drop", "item-received", "drop-once-set", "field-death-started" })
            Assert.Single(facts, e => e.Kind == kind);
        Assert.Equal(new byte[] { 24 }, cleaned.ItemCustody!.OnceFlags);
        facts.AddRange(Accept(session, SceneCommand(session.Current)).Observations);
        Assert.Single(facts, e => e.Kind == "battle-outcome");
        if (completed)
        {
            Assert.Single(facts, e => e.Kind == "enemy-defeated-program-skipped");
            Assert.DoesNotContain(facts, e => e.Kind == "enemy-defeated-program-started");
        }
        else AssertAfterHide(session, before.GetActor(Gate).Position!);
        Walk(session);
        var party = session.Current.Exploration!.Party;
        Assert.Equal(cleaned.Gold, party.Gold);
        Assert.Same(cleaned.ItemCustody, party.ItemCustody);
        Assert.Equal((ushort)expected.Length, party.Actors.Single(a => a.Actor == Leader).Kills);
    }

    [Fact]
    public void RemovingTheOnlyDeathContinuesDirectlyWithTheSceneReturnPosition()
    {
        var session = Enter(change: doc =>
        {
            doc["world"]!["maps"]![1]!["battle"]!["outcome"]!["deathPositions"] = JsonNode.Parse("""
                [{"slot":0,"position":{"x":2,"y":2}},{"slot":128,"position":{"x":4,"y":2}}]
                """);
            doc["world"]!["programs"]![5]!["instructions"] = JsonNode.Parse("""
                [{"op":"remove-pending-death","sourceSlot":128},{"op":"end-map-script"}]
                """);
        });
        Accept(session, new Confirm());
        Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
        Accept(session, new SelectTarget(Gate));
        var result = FinishBattleScenes(session, Accept(session, new Confirm()));
        Assert.DoesNotContain(result.Observations, e => e.Kind is "field-death-started" or "kills");
        Assert.Single(result.Observations, e => e.Kind == "enemy-defeated-program-finished");
        Assert.Equal(ProgramContinuation.VictoryProgramFinished, session.Current.Story.Continuation);
        var entity = session.Current.Exploration!.Entities[GateEntity];
        Assert.True(entity.Visible);
        Assert.Equal(new MapPosition(4, 2), entity.Position);
        Tick(session);
        Assert.False(session.Current.Exploration.Aliases.ContainsKey(GateEntity));
        Walk(session);
    }

    [Fact]
    public void DebugVictoryPreservesOnlyTheSelectedActorWithoutActionWork()
    {
        var session = Enter();
        var before = session.Current.Battle;
        var facts = Accept(session, new DebugWinBattle()).Observations.ToList();
        var pending = session.Current.Story.DefeatedScene!;
        Assert.Equal(0, pending.Battle.GetActor(Gate).Hp);
        Assert.Equal(new[] { Survivor }, pending.Deaths.Actors);
        facts.AddRange(Tick(session).Observations);
        var party = session.Current.Exploration!.Party;
        Assert.Equal(before.MainSeed, party.MainSeed);
        Assert.Equal(before.ThinkingSeed, party.ThinkingSeed);
        Assert.Equal(before.Gold, party.Gold);
        Assert.Same(before.ItemCustody, party.ItemCustody);
        var ally = party.Actors.Single(a => a.Actor == Leader);
        Assert.Equal(before.GetActor(Leader).Exp, ally.Exp);
        Assert.Equal(before.GetActor(Leader).Kills, ally.Kills);
        Assert.DoesNotContain(facts, e => e.Kind is "exp" or "kills" or "field-death-started" or "item-received");
        AssertAfterHide(session, before.GetActor(Gate).Position!);
        Walk(session);
    }

    private static void AssertAfterHide(GameSession session, MapPosition at)
    {
        Assert.Equal(ProgramContinuation.VictoryProgramFinished, session.Current.Story.Continuation);
        var world = session.Current.Exploration!;
        Assert.True(world.TryResolveEntity(GateEntity, out var retained));
        Assert.True(retained.Visible);
        Assert.Equal(at, retained.Position);
        Assert.False(world.Entities[new("entity-129")].Visible);
        Tick(session);
        world = session.Current.Exploration!;
        Assert.False(world.AllEntities.Single(e => e.Slot == retained.Slot).Visible);
        Assert.False(world.Aliases.ContainsKey(GateEntity));
    }

    private static SessionCommand SceneCommand(SessionSnapshot current) => current.BattleScene!.RequiresAcknowledgement
        ? new Acknowledge(current.BattleScene.Token) : new CompletePresentation(current.BattleScene.Token, current.BattleScene.CompletionKind);

    private static SessionResult Tick(GameSession session) =>
        Accept(session, new AdvanceSimulation(Assert.IsType<TickWait>(session.Current.Story.Wait).Token));

    private static void Walk(GameSession session)
    {
        Settle(session);
        Assert.Equal(SessionStopReason.PlayerInput, session.Current.StopReason);
        var position = session.Current.Exploration!.PlayerEntity.Position;
        // The western square in the drop fixture triggers the encounter retry.
        Accept(session, new Move(ExplorationDirection.South));
        Settle(session);
        Assert.Equal(new MapPosition(position.X, position.Y + 1), session.Current.Exploration!.PlayerEntity.Position);
    }

    private static void Settle(GameSession session)
    {
        for (int i = 0; i < 2000 && session.Current.Mode == SessionMode.Exploration && session.Current.Story.Wait is { } wait; i++)
            Accept(session, wait switch
            {
                DialogueWait => new Acknowledge(wait.Token),
                FullFadeWait { LogicalDone: true } fade => new CompletePresentation(wait.Token, fade.Kind),
                _ => new AdvanceSimulation(wait.Token),
            });
    }

    internal static GameSession Enter(bool completed = false, Action<JsonNode>? change = null)
    {
        // The drop fixture is the authored leader-cleanup encounter with a root action receipt.
        var doc = Document("battle-drops");
        doc["start"]!["player"] = "entity-0";
        var arena = doc["world"]!["maps"]![1]!;
        arena["population"] = JsonNode.Parse("""{"allyCount":30,"nonAllyStart":128,"playerSprite":0,"followers":[]}""");
        arena["battle"]!["completedFlag"] = 501;
        arena["battle"]!["outcome"]!["defeatedScene"] = true;
        var placements = doc["battle"]!["encounters"]![0]!["placements"]!;
        placements[2]!["processingOrder"] = 128;
        placements[3]!["processingOrder"] = 129;
        var programs = doc["world"]!["programs"]!;
        if (completed) programs[2]!["instructions"]!.AsArray().Insert(0,
            JsonNode.Parse("""{"op":"set-flag","flag":501,"value":true}"""));
        programs[5]!["instructions"] = JsonNode.Parse("""
            [{"op":"remove-pending-death","sourceSlot":128},{"op":"wait-ticks","ticks":1},{"op":"end"}]
            """);
        var after = programs[3]!["instructions"]!.AsArray();
        after.Insert(0, JsonNode.Parse("""{"op":"wait-ticks","ticks":1}"""));
        after.Insert(1, JsonNode.Parse("""{"op":"hide","entity":"entity-128","removeAliases":true}"""));
        after.Insert(2, JsonNode.Parse("""{"op":"wait-ticks","ticks":1}"""));
        change?.Invoke(doc);
        var read = Assert.IsType<ExplorationReadAccepted>(Reader(doc).Read());
        var def = read.Definition;
        // The authored format has no field-sprite table. Supply just those presentation identities.
        var scene = new BattleSceneDefinition("arena-battle", "background", "ground", new Dictionary<string, ExplorationRaster>(),
            new Dictionary<BattleClassRule, BattleSceneActorVisual>(), new Dictionary<ActorRef, BattleSceneActorVisual>(),
            new Dictionary<int, string>(), [], FieldDeath: new(new Dictionary<int, int>(),
                new Dictionary<ActorRef, int> { [Gate] = 30, [Survivor] = 31 }, []));
        var definition = new ScenarioDefinition(def.Package, def.Encounters.Values, exploration: def.Exploration,
            battleScenes: scene, encounterStarts: def.EncounterStarts.Values);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition, read.Start)).Session;
        Accept(session, new Interact(new("ferryman")));
        Settle(session);
        Assert.True(session.Current.HasBattleControl);
        return session;
    }
}
