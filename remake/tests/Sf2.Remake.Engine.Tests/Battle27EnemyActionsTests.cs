using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime.Persistence;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle27EnemyActionsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EntryDialogueBorrowsActorsAndResumesCombatOnce(bool skip)
    {
        var (definition, before) = EntryContext();
        List<SessionObservation> observations = [];
        var staged = BattleEntry.Continue(definition, before, observations, RuleCompositions.Sf2());
        Assert.Same(before.Battle, staged.Story.EntryScene!.Battle);
        Assert.Equal(before.Battle.GetActor(new("dummy-a")).Position!.X + 10,
            staged.Exploration!.Entities[new("entity-128")].Position.X);
        Assert.False(staged.HasOrdinaryFieldTime);
        Assert.False(staged.HasBattleControl);
        Assert.NotNull(SettledFieldSnapshot.Capture(definition, staged, RuleCompositions.Sf2(),
            staged.SessionId, staged.Revision).Error);
        var refused = ExplorationDispatcher.Submit(definition, staged, new Move(Sf2.Remake.Domain.Maps.ExplorationDirection.East), RuleCompositions.Sf2());
        Assert.NotNull(refused.Failure);
        var result = ProgramRunner.Run(definition, staged, observations);
        List<int> texts = [];
        if (skip) result = BattleEntrySkip.Submit(definition, result.Snapshot, new SkipBattleEntry(), RuleCompositions.Sf2());
        for (int i = 0; i < 100 && result.Snapshot.Story.EntryScene is not null; i++)
        {
            var current = result.Snapshot;
            if (current.Story.Wait is DialogueWait text) texts.Add(text.Text);
            var next = skip ? BattleEntrySkip.Submit(definition, current, new AdvanceBattleEntrySkip(), RuleCompositions.Sf2()) :
                ExplorationDispatcher.Submit(definition, current, current.Story.Wait is DialogueWait wait
                    ? new Acknowledge(wait.Token) : new AdvanceSimulation(current.Story.Wait?.Token), RuleCompositions.Sf2());
            Assert.Null(next.Failure);
            observations.AddRange(next.Observations);
            result = next;
        }
        Assert.Null(result.Snapshot.Story.EntryScene);
        Assert.Equal(before.Story.LogicalView, result.Snapshot.Story.LogicalView);
        Assert.True(result.Snapshot.HasBattleControl);
        Assert.Equal(before.Battle.Actors, result.Snapshot.Battle.Actors);
        Assert.Same(before.Battle.ItemCustody, result.Snapshot.Battle.ItemCustody);
        Assert.Equal(before.Battle.Queue, result.Snapshot.Battle.Queue);
        Assert.Equal(before.Battle.Cursor, result.Snapshot.Battle.Cursor);
        Assert.Equal(before.Battle.Round, result.Snapshot.Battle.Round);
        Assert.Single(observations, row => row.Kind == "battle-start-program-staged");
        Assert.Single(observations, row => row.Kind == "battle-start-program-resumed");
        if (!skip) Assert.Equal(new[] { 0, 1, 2 }, texts);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EmptyOrSeenIntroKeepsTheExistingBattlePath(bool seen)
    {
        var (definition, before) = EntryContext(empty: !seen, seen: seen);
        var current = BattleEntry.Continue(definition, before, [], RuleCompositions.Sf2());
        Assert.Null(current.Story.EntryScene);
        Assert.Same(before.Active, current.Active);
        var result = ProgramRunner.Run(definition, current, []);
        Assert.Null(result.Failure);
        Assert.True(result.Snapshot.HasBattleControl);
        Assert.Equal(before.Battle.Actors, result.Snapshot.Battle.Actors);
    }

    [Fact]
    public void EntryStagingRejectsResourcesBeforeTheyCanPublish()
    {
        var (definition, before) = EntryContext(unsafeInstruction: true);
        var staged = BattleEntry.Continue(definition, before, [], RuleCompositions.Sf2());
        var result = ProgramRunner.Run(definition, staged, []);
        Assert.Equal("entry-program-instruction", result.Failure?.Code);
        Assert.Same(before.Battle, result.Snapshot.Story.EntryScene!.Battle);
    }

    private static (ScenarioDefinition, SessionSnapshot) EntryContext(bool empty = false, bool seen = false, bool unsafeInstruction = false)
    {
        var (old, before) = BattleEndPositionTests.DefeatedContext(change: battle => battle.With(
            actors: battle.Actors.Select(actor => actor.Actor == new ActorRef("dummy-a") ? actor.With(hp: 20) : actor)));
        StoryInstruction[] body = empty ? [new EndProgram()] : unsafeInstruction ? [new ResetPartyBattleStats(), new EndProgram()] :
            [new SetTextCursor(0), new ShowText(TextDisplayMode.Single, null), new ShowText(TextDisplayMode.Single, null),
             new ShowText(TextDisplayMode.Single, null), new EndProgram()];
        var world = new ExplorationDefinition(old.Exploration!.Maps.Values, [new("entry", body)],
            new Dictionary<int, string> { [0] = "First.", [1] = "Second.", [2] = "Third." });
        var definition = new ScenarioDefinition("entry-projection", old.Encounters.Values, exploration: world, battleScenes: old.BattleScenes);
        var route = before.Story.EnteringBattle! with { StartProgram = new("entry", 0) };
        var story = before.Story.Copy(null, enteringBattle: route, continuation: ProgramContinuation.BattleLoadFinished,
            clearDefeatedScene: true, flags: seen ? [455] : []);
        return (definition, new(before.SessionId, before.Revision, before.ObservationSequence, before.Active, story, before.StopReason));
    }

    private static readonly ActorRef Caster = EnemySpellDecisionTests.Mage;
    private static readonly ActorRef Target = EnemySpellDecisionTests.Scout;
    private static readonly BattleActionRef Flame = new(BattleActionKind.AttackSpell, new("flame", 1));

    private static EngineBattleState Battle() => EnemySpellDecisionTests.Battle(document =>
    {
        var spell = document["spells"]![0]!;
        spell["id"] = "flame";
        spell["mpCost"] = 0;
        spell["maximumRange"] = 1;
        spell["effect"]!["power"] = 16;
        var actor = document["actors"]![1]!;
        actor["spells"]![0]!["id"] = "flame";
        actor["maxMp"] = 0;
        document["start"]!["actors"]![1]!["mp"] = 0;
        document["encounters"]![0]!["placements"]![1]!["x"] = 3;
    });

    [Theory]
    [InlineData(0u, false)]
    [InlineData(0x10000000u, true)]
    [InlineData(0x80000000u, false)]
    [InlineData(0xC0000000u, true)]
    public void ZeroMpFlameUsesOrdinarySpellVersusPhysicalChoice(uint seed, bool cast)
    {
        var battle = Battle().With(mainSeed: seed);
        var chosen = EnemySpellDecisionTests.Decide(battle, Caster);
        Assert.Equal(cast, chosen.ChosenAction == Flame);
        Assert.Equal(Target, chosen.Target);
        Assert.Single(chosen.Effects, effect => effect.Kind == "rng-ai-attack-category");
        Assert.Contains(chosen.Effects, effect => effect.Kind == "ai-spell-candidate");
        Assert.Contains(chosen.Effects, effect => effect.Kind == "ai-candidate");
        Assert.Equal(0, chosen.Battle.GetActor(Caster).Mp);
    }

    [Theory]
    [InlineData((ushort)0)]
    [InlineData((ushort)0x300)]
    public void FlameDamagesWhileSilencedWithoutMonsterConversionOrPayment(ushort status)
    {
        var battle = Battle();
        battle = battle.With(actors: battle.Actors.Select(actor => actor.Actor == Caster
            ? actor.With(status: status) : actor));
        var action = BattleActionRules.Prepare(new Sf2AttackSpellAction(), battle, Caster,
            battle.GetActor(Caster).Position!, Flame, Target, new Sf2BattleProgressionRule());
        Assert.Null(action.Silenced);
        Assert.False(action.AttackSpell!.IsMonsterBreath);
        Assert.Equal((ushort)16, action.AttackSpell.CriticalRange);
        Assert.True(Assert.Single(action.Reactions).Amount > 0);
        Assert.DoesNotContain(action.ConstructionEffects, effect => effect.Kind == "rng-kiwi-conversion");
        Assert.Equal(0, action.Prepared.GetActor(Caster).Mp);
        Assert.Equal(status, action.Prepared.GetActor(Caster).Status);

        var snapshot = new SessionSnapshot(Guid.NewGuid(), 0, 0, new ActiveBattle(battle, null),
            new StoryState(), SessionStopReason.PlayerInput);
        var result = BattleSceneContinuation.Begin(snapshot, action, []);
        var scene = result.Snapshot.BattleScene!;
        result = BattleSceneContinuation.Submit(result.Snapshot, new CompletePresentation(scene.Token, scene.CompletionKind));
        Assert.Null(result.Failure);
        Assert.Equal(BattleScenePhase.ActionMessage, result.Snapshot.BattleScene!.Phase);
        result = BattleSceneContinuation.Submit(result.Snapshot, new Acknowledge(result.Snapshot.BattleScene.Token));
        Assert.Null(result.Failure);
        Assert.Equal(BattleScenePhase.SpellCost, result.Snapshot.BattleScene!.Phase);
        Assert.Equal(0, result.Snapshot.Battle.GetActor(Caster).Mp);
        scene = result.Snapshot.BattleScene;
        result = BattleSceneContinuation.Submit(result.Snapshot, new CompletePresentation(scene.Token, scene.CompletionKind));
        Assert.Null(result.Failure);
        Assert.Equal(BattleScenePhase.ActionAnimation, result.Snapshot.BattleScene!.Phase);
    }

    [Fact]
    public void FlameDoesNotExpandRangeRankCostOrConfusedAllySpellAdmission()
    {
        var battle = Battle();
        var rule = new Sf2AttackSpellAction();
        Assert.Equal("target-range", Assert.Throws<BattleRuleException>(() =>
            rule.RequireTarget(battle, Caster, new(4, 2), Flame, Target)).Code);
        var spell = battle.Definition.AttackSpells[Flame.Spell!.Value];
        Assert.Throws<BattleRuleException>(() => (spell with { Spell = new("flame", 3) }).RequireSupported(true));
        Assert.Throws<BattleRuleException>(() => (spell with { MpCost = 1 }).RequireSupported(true));
        Assert.False(EnemySpellDecision.AllyAttackFamily(spell.Spell));
        var caster = battle.GetActor(Caster);
        Assert.True(BattleEquipment.OrdinaryAiLoadout(caster.Definition,
            new([127, 127, 127, 127], [17, 63, 63, 63]), true, true));
        Assert.False(BattleEquipment.OrdinaryAiLoadout(caster.Definition,
            new([127, 127, 127, 127], [81, 63, 63, 63]), true, true));
    }

    [Fact]
    public void PoisonProwessUsesTheSharedStatusStrikeAndOneInSixteenCounter()
    {
        var original = Battle();
        var old = original.GetActor(Caster);
        var profile = old.Definition.Physical! with { Critical = PhysicalCriticalRule.PoisonWithFrequentCounter };
        var definition = new BattleActorDefinition(Caster, old.Definition.ClassRule, old.Level, 100, 0,
            old.Attack, old.Defense, old.Agility, false, old.Move, old.Spells, profile,
            old.Definition.Mover, old.SourceLoadout);
        var deployment = old.Deployment with { Definition = definition };
        var encounter = original.Definition.WithDeployments(original.Definition.Deployments.Select(
            row => row.Actor == Caster ? deployment : row));
        var actors = original.Actors.Select(actor => actor.Actor == Caster
            ? new BattleActorState(deployment, 100, 0, old.Exp, old.Position, old.Kills, old.Defeats,
                activationWord: old.ActivationWord) : actor).ToArray();
        var battle = new EngineBattleState(encounter, actors, original.MainSeed, original.ThinkingSeed,
            original.Round, original.Queue, original.Cursor, original.Gold, regions: original.Regions);
        int poisoned = 0, countered = 0;
        for (uint index = 0; index < 64; index++)
        {
            var sample = battle.With(mainSeed: index * 0x04000000u + 0x1234);
            var strike = Sf2PhysicalAction.Prepare(sample, Caster, old.Position!, Target, new Sf2BattleProgressionRule());
            if (strike.Reactions.Any(reaction => reaction.InflictedPoison is not null)) poisoned++;
            var incoming = Sf2PhysicalAction.Prepare(sample, Target, sample.GetActor(Target).Position!, Caster,
                new Sf2BattleProgressionRule());
            Assert.Contains(incoming.ConstructionEffects, effect => effect.Kind == "rng-counter" &&
                effect.Target == Caster && effect.RandomRange == 16);
            if (incoming.Reactions.Any(reaction => reaction.Action == "physical-counter")) countered++;
        }
        Assert.True(poisoned > 0);
        Assert.True(countered > 0);
    }
}
