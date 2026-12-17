using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.TestSupport;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class NewGameSetupTests
{
    [Fact]
    public void BattleAndHealingMessagesUseStableActorNamesWithoutChangingDefinitions()
    {
        var session = EngineTestContent.Start();
        var battle = session.Current.Battle;
        var id = new ActorRef("medic-a");
        var story = new StoryState(names: new Dictionary<string, string> { [id.Value] = "Nova" });
        var action = new Sf2HealingRule().Prepare(battle, id, battle.GetActor(id).Position!, new("mend", 1), id, new Sf2BattleProgressionRule());
        var cursor = HealingSceneCursor.Create(action, null, story);
        Assert.StartsWith("Nova cast", cursor.ActionText);
        Assert.StartsWith("Nova recovered", cursor.RecoveryText);
        Assert.Equal("Nova", CharacterNames.Battle(story, battle.GetActor(id), null));
        Assert.Equal("Medic A", CharacterNames.Battle(session.Current.Story, battle.GetActor(id), null));
        Assert.Equal("medic-a", battle.GetActor(id).Definition.Actor.Value);
    }

    [Theory]
    [InlineData("")] [InlineData("A")] [InlineData("Abc123!")] [InlineData(" ,.-!?#")] [InlineData("O'Neal ")]
    public void EditorAcceptsSourceAlphabetAndPreservesSpaces(string name) => Assert.Null(NewGameName.Error(name));

    [Theory]
    [InlineData("12345678", "name-too-long")] [InlineData("é", "name-character")]
    [InlineData("中", "name-character")] [InlineData("A\nB", "name-character")] [InlineData("{NAME}", "name-character")]
    public void UnsupportedNamesRejectBeforeContentRead(string name, string error)
    {
        Assert.Equal(error, NewGameName.Error(name));
        Assert.Equal(error, GameSession.PrepareNewGame(new UnreadableSource(), new(name), RuleCompositions.Sf2()).Failure!.Code);
    }

    [Theory]
    [InlineData(true)] [InlineData(false)]
    public void NamesAreDetachedSharedStateAndSurviveOrdinarySaveWithoutRenamingContent(bool memberNames)
    {
        var (definition, start) = OpeningFixture.Create();
        definition = WithNames(definition, memberNames);
        var names = new Dictionary<string, string> { ["ally-0"] = "Nova 7" };
        var input = new ExplorationStartInput(start.Map, start.Player, start.Position, start.Facing, start.Speed,
            start.Flags, start.Party, display: start.Display, textSettings: start.TextSettings,
            stepCounter: start.StepCounter, egressMap: start.EgressMap) { Names = names };
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition, input)).Session;
        names["ally-0"] = "Changed";
        Assert.Equal("Nova 7", CharacterNames.Member(definition, session.Current.Story, 0));
        Assert.Equal(memberNames ? "Sarah" : "Ally 1", CharacterNames.Member(definition, session.Current.Story, 1));
        if (memberNames) Assert.Equal("Bowie", definition.Exploration!.MemberNames[0]);
        else Assert.Empty(definition.Exploration!.MemberNames);
        Assert.Equal("Nova 7", session.Current.Story.Copy(null).Names["ally-0"]);
        var capture = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision);
        Assert.Null(capture.Error);
        var continued = Assert.IsType<SessionStarted>(GameSession.RestoreField(definition, capture.Data!, session.Rules)).Session;
        Assert.Equal("Nova 7", CharacterNames.Member(definition, continued.Current.Story, 0));
        Assert.Equal("Nova 7", CharacterNames.Member(definition, capture.Data!.Names, 0));
        Assert.NotSame(session.Current.Story.Names, continued.Current.Story.Names);
        Assert.Equal(session.Current.Exploration!.Party.MainSeed, continued.Current.Exploration!.Party.MainSeed);
        Assert.Equal(session.Current.Exploration.Party.Actors[0].Hp, continued.Current.Exploration.Party.Actors[0].Hp);
        Assert.Equal("ally-0", continued.QueryPartyDetails()!.Members[0].Carried.Actor.Value);
    }

    [Theory]
    [InlineData("map-0")]
    [InlineData("map-3")]
    public void InitialRecipeRunsRealOnloadWhileOrdinaryBusySaveStillRejects(string egress)
    {
        var (definition, data) = InitialFixture();
        data = data with { EgressMap = egress };
        var first = Restored(definition, data);
        var second = Restored(definition, data);
        Assert.IsType<TickWait>(first.Current.Story.Wait);
        Assert.Equal(egress, first.Current.Story.EgressMap!.Value);
        Assert.Equal("field-snapshot-busy", first.QueryFieldSnapshot().Error);
        Assert.DoesNotContain(999, first.Current.Story.Flags);
        Assert.Equal("Nova", CharacterNames.Member(definition, first.Current.Story, 0));
        Assert.Equal(data.MainSeed, first.Current.Exploration!.Party.MainSeed);
        Assert.Equal(data.ThinkingSeed, first.Current.Exploration.Party.ThinkingSeed);
        Assert.NotEqual(first.Current.SessionId, second.Current.SessionId);
        for (int i = 0; i < 30 && !first.Current.CanWaitAtInput; i++)
            EngineTestContent.Accept(first, new AdvanceSimulation(first.Current.Story.Wait?.Token));
        Assert.Contains(999, first.Current.Story.Flags);
        Assert.DoesNotContain(1, first.Current.Story.Flags);
        Assert.Single(first.Current.Exploration.Party.ActiveAllies!);
        Assert.Equal("Nova", first.Current.Story.Names["ally-0"]);
        Assert.Equal(0u, first.Current.Exploration.Party.Gold);
        Assert.IsType<TickWait>(second.Current.Story.Wait);
    }

    [Theory]
    [InlineData(0)] [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(4)] [InlineData(5)] [InlineData(6)]
    public void InitialRecipeRejectsProgressOrUnsupportedOptions(int kind)
    {
        var (definition, data) = InitialFixture();
        data = kind switch
        {
            0 => data with { Flags = [0, 32, 80, 603] },
            1 => data with { Gold = 1 },
            2 => data with { Difficulty = 1 },
            3 => data with { TextCursor = 1 },
            4 => data with { X = 55 },
            6 => data with { Depot = [0] },
            _ => data with { Recipe = "map3-opening" },
        };
        var refused = Assert.IsType<SessionStartFailed>(GameSession.RestoreNewGame(definition, data, RuleCompositions.Sf2()));
        Assert.Equal(kind == 5 ? "save-version" : "save-initial-boundary", refused.Failure.Code);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN")]
    public void NamedProductCandidateUsesPostGrowthSeedsAndFreshContinueReplaysOnlyOpeningSetup()
    {
        string Input(string key) => PrivateInputFactAttribute.RequireInput(key);
        var prepared = GameSession.PrepareNewGame(new OpeningNewGameReader(Input("SF2_PRIVATE_EXPLORATION_CONTENT"),
            Input("SF2_PRIVATE_BATTLE01_DATA"), Input("SF2_PRIVATE_BATTLE01_SCENE"), Input("SF2_PRIVATE_BATTLE01_TERRAIN"),
            Input("SF2_PRIVATE_STATIC_DATA"), Input("SF2_PRIVATE_ENEMY_DATA"), Input("SF2_PRIVATE_ENEMY_GOLD"), 0, uint.MaxValue),
            new("Nova7"), RuleCompositions.ForGame());
        Assert.Null(prepared.Failure);
        var initial = prepared.Save!;
        Assert.Equal("new-game", initial.Recipe);
        Assert.Equal("map-3", initial.EgressMap);
        Assert.Equal(new[] { 0, 32, 80 }, initial.Flags);
        Assert.Equal("Nova7", initial.Names["ally-0"]);
        var candidate = prepared.Started!.Session;
        var continued = Restored(candidate.Definition, initial);
        Assert.Equal(candidate.Current.Story.Cursor, continued.Current.Story.Cursor);
        Assert.Equal(candidate.Current.Story.Flags, continued.Current.Story.Flags);
        Assert.Equal(candidate.Current.Exploration!.Party.MainSeed, continued.Current.Exploration!.Party.MainSeed);
        Assert.Equal(candidate.Current.Exploration.Party.ThinkingSeed, continued.Current.Exploration.Party.ThinkingSeed);
        foreach (var actor in candidate.Current.Exploration.Party.Actors)
        {
            var restored = continued.Current.Exploration.Party.Actors.Single(row => row.Actor == actor.Actor);
            Assert.Equal(actor.Hp, restored.Hp); Assert.Equal(actor.Mp, restored.Mp);
            Assert.Equal(actor.Progress! with { Spells = restored.Progress!.Spells, SourceLoadout = restored.SourceLoadout }, restored.Progress);
            Assert.Equal(actor.Progress.Spells, restored.Progress.Spells);
            Assert.Equal(actor.SourceLoadout!.Items, restored.SourceLoadout!.Items);
            Assert.Equal(actor.SourceLoadout.Spells, restored.SourceLoadout.Spells);
        }
        Assert.DoesNotContain(603, continued.Current.Story.Flags);
        Assert.Equal("Nova7", CharacterNames.Member(candidate.Definition, continued.Current.Story, 0));
    }

    private static GameSession Restored(ScenarioDefinition definition, OpeningSaveData data) =>
        Assert.IsType<SessionStarted>(GameSession.RestoreNewGame(definition, data, RuleCompositions.Sf2())).Session;

    private static ScenarioDefinition WithNames(ScenarioDefinition basis, bool memberNames)
    {
        var world = basis.Exploration!;
        return new ScenarioDefinition(basis.Package, basis.Encounters.Values, exploration:
            new(world.Maps.Values, world.Programs.Values, provenance: world.Provenance, partyFlags: world.PartyFlags,
                visuals: world.Visuals, memberNames: memberNames ? ["Bowie", "Sarah"] : []))
            { SaveRecipeRevision = basis.SaveRecipeRevision };
    }

    [Fact]
    public void ChoiceIsValidatedBeforeContentAndAnOpeningWaitCannotChangeIt()
    {
        Assert.Equal(EnemyTargeting.UsaNormal, new NewGameOptions().EnemyTargeting);
        foreach (var invalid in new[] { EnemyTargeting.Normal, EnemyTargeting.Focused, (EnemyTargeting)6 })
            Assert.Equal("enemy-targeting", GameSession.PrepareNewGame(new UnreadableSource(),
                new("Nova", invalid), RuleCompositions.Sf2()).Failure!.Code);
        var (world, start) = OpeningFixture.Create();
        var preselected = OpeningFixture.At(start, start.Map, start.Position, start.Facing,
            party: start.Party.WithEnemyTargeting(EnemyTargeting.Focused));
        Assert.Equal("new-game-initial-boundary", GameSession.PrepareNewGame(
            new FixedOpeningSource(new(world, preselected)), new(), RuleCompositions.Sf2()).Failure!.Code);
        var (definition, data) = InitialFixture();
        var busy = Restored(definition, data with { EnemyTargeting = EnemyTargeting.Focused });
        var before = busy.Current;
        Assert.Equal(EnemyTargeting.Focused, busy.QueryEnemyTargeting().NextBattle);
        Assert.False(busy.QueryEnemyTargeting().Allowed);
        Assert.Equal("enemy-targeting-busy", EngineTestContent.Send(busy, new SetEnemyTargeting(EnemyTargeting.UsaNormal)).Failure!.Code);
        Assert.Same(before, busy.Current);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SuperRejectsOverflowBeforeNewGameApplyAndRestore(bool repeat)
    {
        var (basis, start) = OpeningFixture.Create();
        var row = BattleSaveFixture.Create().Current.Battle.Actors.First(a => !a.IsAlly).Deployment;
        var high = row with { Definition = new(row.Actor, BattleClassRule.Ordinary, 1, 10, 0, 164, 1, 1, false, 2, []) };
        var source = repeat ? row with { Replacements = new Dictionary<byte, BattleDeploymentDefinition> { [5] = high } } : high;
        var encounter = basis.Encounters["opening"];
        var definition = new ScenarioDefinition(basis.Package,
            [encounter.WithDeployments([.. encounter.Deployments, source])], exploration: basis.Exploration)
            { SaveRecipeRevision = basis.SaveRecipeRevision };
        var rules = RuleCompositions.Sf2();
        var prepared = GameSession.PrepareNewGame(new FixedOpeningSource(new(definition, start)),
            new("Nova", EnemyTargeting.Super), rules);
        Assert.Equal("enemy-attack-domain", prepared.Failure!.Code);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(definition, start, rules)).Session;
        var before = session.Current;
        Assert.Equal("enemy-attack-domain", EngineTestContent.Send(session, new SetEnemyTargeting(EnemyTargeting.Super)).Failure!.Code);
        Assert.Same(before, session.Current);
        EngineTestContent.Accept(session, new SetEnemyTargeting(EnemyTargeting.Ouch));
        var saved = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision).Data!.Snapshot;
        var bad = saved with { Party = saved.Party with { EnemyTargeting = EnemyTargeting.Super } };
        Assert.Equal("enemy-attack-domain", Assert.IsType<SessionStartFailed>(
            GameSession.RestoreField(definition, new(bad), rules)).Failure.Code);
    }

    internal static (ScenarioDefinition, OpeningSaveData) InitialFixture()
    {
        var (basis, start) = OpeningFixture.Create();
        var world = basis.Exploration!;
        var sample = world.Maps[start.Map];
        var map = new ExplorationMapDefinition(sample.Map, sample.Layout, sample.Traversal, sample.Entities, sample.Events,
            onLoad: new("opening-load", 0), population: sample.Population, basePalette: sample.BasePalette, viewAreas: sample.ViewAreas)
            { ChurchSavepoint = sample.ChurchSavepoint };
        var definition = new ScenarioDefinition(basis.Package, basis.Encounters.Values, exploration:
            new([map], [new("opening-load", [new WaitProgramTicks(4), new WriteFlag(999, true), new EndProgram()])],
                provenance: world.Provenance, partyFlags: world.PartyFlags, visuals: world.Visuals, memberNames: ["Bowie", "Sarah"]))
            { SaveRecipeRevision = basis.SaveRecipeRevision };
        var party = start.Party.WithResources(start.Party.Actors.Select(actor => actor with
        {
            Hp = actor.Progress!.MaxHp, Mp = actor.Progress.MaxMp, Exp = 0, Kills = 0, Defeats = 0, Status = 0,
        }), 0);
        party = new(party.Encounter, party.Actors, party.MainSeed, party.ThinkingSeed, 0, party.NewBattle, party.ActiveAllies,
            new([], new Dictionary<byte, byte>()));
        var input = new ExplorationStartInput(start.Map, start.Player, start.Position, start.Facing, start.Speed,
            start.Flags, party, display: start.Display, textSettings: start.TextSettings, stepCounter: 0, egressMap: new("map-3"));
        var prepared = GameSession.PrepareNewGame(new FixedOpeningSource(new(definition, input)), new("Nova"), RuleCompositions.Sf2());
        Assert.Null(prepared.Failure);
        Assert.IsType<TickWait>(prepared.Started!.Session.Current.Story.Wait);
        Assert.Equal(EnemyTargeting.UsaNormal, prepared.Started.Session.QueryEnemyTargeting().NextBattle);
        return (definition, Assert.IsType<OpeningSaveData>(prepared.Save));
    }

    private sealed class FixedOpeningSource(ExplorationReadAccepted admitted) : IScenarioSource
    { public ScenarioReadResult Read() => admitted; }

    private sealed class UnreadableSource : IScenarioSource
    { public ScenarioReadResult Read() => throw new InvalidOperationException("Invalid name must reject before content read."); }
}
