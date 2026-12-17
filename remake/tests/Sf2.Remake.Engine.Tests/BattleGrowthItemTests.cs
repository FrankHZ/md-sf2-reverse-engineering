using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class BattleGrowthItemTests
{
    private static readonly ActorRef Hero = new("ally-0");

    [Fact]
    public void MovedHolderCanCancelThenSpendOnePimentoAndCarryTheNewGridThroughBothSaves()
    {
        var session = StartWith(12, GrowthItemEffect.Move);
        var initial = session.Current.Battle;
        var far = new MapPosition(13, 5);
        Assert.DoesNotContain(far, BattleMovement.Destinations(initial, Hero));
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.East)));
        FinishMovement(session, Accept(session, new Confirm()));
        var choice = BattleChoices.Query(session.Current, RuleCompositions.Sf2(), null, false).Items[1];
        Assert.True(choice.Enabled, choice.Reason?.Code);
        Assert.Equal(Hero, Assert.Single(choice.Targets).Actor);
        var facts = ItemDescriptionQuery.Read(session.Definition, session.Current, 12, initial.GetActor(Hero).Definition);
        Assert.Equal(GrowthItemEffect.Move, facts.BattleGrowth);
        Assert.Null(facts.Recovery);
        Assert.Null(facts.FieldUse);
        Accept(session, new SelectItem(1));
        Assert.Equal("invalid-growth-target", Send(session, new SelectTarget(new("enemy"))).Failure!.Code);
        Accept(session, new SelectTarget(Hero));
        var area = session.QueryBattleActionFootprint(Hero)!;
        Assert.Equal(new BattleFootprintUnit(Hero, new(5, 5)), Assert.Single(area.Recipients));
        Assert.Equal(new MapPosition(5, 5), Assert.Single(area.Reach));
        FinishMovement(session, Accept(session, new Cancel()));
        var canceled = session.Current.Battle;
        Assert.Equal(initial.MainSeed, canceled.MainSeed);
        Assert.Equal(initial.Cursor, canceled.Cursor);
        Assert.Equal(initial.GetActor(Hero).Progress, canceled.GetActor(Hero).Progress);
        Assert.Equal(initial.GetActor(Hero).Position, canceled.GetActor(Hero).Position);
        Assert.Equal(initial.GetActor(Hero).SourceLoadout!.Items, canceled.GetActor(Hero).SourceLoadout!.Items);
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.East)));
        Accept(session, new Confirm());

        var commit = Use(session);
        Assert.Equal(new MapPosition(5, 5), commit.Snapshot.Battle.GetActor(Hero).Position);
        Assert.Equal(0x04B6ABCDu, commit.Snapshot.Battle.MainSeed);
        Assert.Single(commit.Observations, e => e.Kind == "item-consumed" && e.After == 1);
        Assert.NotNull(Send(session, new Confirm()).Failure);
        var next = FinishBattleScenes(session, commit).Snapshot;
        Assert.Equal(BattleSelectionStage.Movement, next.Selection!.Stage);
        Assert.Equal(39, next.Battle.GetActor(Hero).Exp!.Value);
        Assert.Equal(8, next.Battle.GetActor(Hero).Move);
        Assert.Contains(far, BattleMovement.Destinations(next.Battle, Hero));
        var cold = Continue(session.Definition, next).Current;
        Assert.Equal(next.Battle.MainSeed, cold.Battle.MainSeed);
        Assert.Contains(far, BattleMovement.Destinations(cold.Battle, Hero));
        Assert.Equal(new ushort[] { 115, 0, 127, 127 }, cold.Battle.GetActor(Hero).SourceLoadout!.Items);

        var returned = BattleSaveReturnTests.End(session.Definition, cold, BattleOutcomeKind.Retreat);
        var saved = SettledFieldSnapshotTests.Capture(session.Definition, returned);
        var wire = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(
            1, 1, DateTimeOffset.UnixEpoch, new(saved))), 1);
        var field = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition, wire, RuleCompositions.Sf2())).Session;
        var carried = field.Current.Exploration!.Party.Actors.Single(a => a.Actor == Hero);
        Assert.Equal(8, carried.Progress!.BaseMove!.Value);
        Assert.Equal(39, carried.Exp!.Value);
        Assert.Equal(new ushort[] { 0, 127, 127, 127 }, carried.SourceLoadout!.Items);
    }

    [Theory]
    [InlineData(9, GrowthItemEffect.Attack, 14, 18, 4)]
    [InlineData(10, GrowthItemEffect.Defense, 198, 200, 4)]
    [InlineData(11, GrowthItemEffect.Agility, 99, 100, 4)]
    [InlineData(12, GrowthItemEffect.Move, 8, 9, 1)]
    [InlineData(12, GrowthItemEffect.Move, 9, 9, 0)]
    [InlineData(12, GrowthItemEffect.Move, 10, 12, 2)]
    [InlineData(13, GrowthItemEffect.Hp, 199, 200, 4)]
    [InlineData(14, GrowthItemEffect.Mp, 8, 12, 4)]
    [InlineData(14, GrowthItemEffect.Mp, 0, 0, 0)]
    [InlineData(15, GrowthItemEffect.Level, 40, 40, 0)]
    [InlineData(15, GrowthItemEffect.Level, 99, 99, 0, 12)]
    public void BattleUsesRawGainThenAwardsFromZeroEvenOnFailure(byte id, GrowthItemEffect effect,
        byte basis, byte expected, int message, byte sourceClass = 0)
    {
        var session = StartWith(id, effect, basis, sourceClass: sourceClass);
        Accept(session, new Confirm());
        var commit = Use(session);
        var paid = commit.Snapshot.Battle.GetActor(Hero);
        Assert.Equal(expected, effect switch
        {
            GrowthItemEffect.Attack => paid.Attack,
            GrowthItemEffect.Defense => paid.Defense,
            GrowthItemEffect.Agility => paid.Agility,
            GrowthItemEffect.Move => paid.BaseMove,
            GrowthItemEffect.Hp => paid.MaxHp,
            GrowthItemEffect.Mp => paid.MaxMp,
            _ => paid.Level,
        });
        Assert.Equal(7, paid.Hp);
        Assert.Equal(basis == 0 ? 0 : 2, paid.Mp);
        Assert.Null(paid.Progress!.CurrentStats);
        Assert.Equal(new ushort[] { 115, 0, 127, 127 }, paid.SourceLoadout!.Items);
        var scene = commit.Snapshot.BattleScene!;
        bool failed = basis == 0 || id == 15;
        Assert.Equal(failed ? "Ineffective" : "Growth", scene.ReactionKind);
        Assert.Equal(message, scene.Amount);
        Assert.Equal(1, scene.RewardAmount);
        Assert.Equal(id == 12 ? 0x04B6ABCDu : 0x3D45ABCDu, commit.Snapshot.Battle.MainSeed);
        Assert.Equal(0x80ABCDEFu, commit.Snapshot.Battle.ThinkingSeed);
        if (id != 12) Assert.Equal(failed ? 8 : 3, scene.Action.ConstructionEffects.First(e => e.RandomRange.HasValue).RandomRange!.Value);
        var next = FinishBattleScenes(session, commit).Snapshot;
        Assert.Equal(id == 15 ? 1 : 39, next.Battle.GetActor(Hero).Exp!.Value);
    }

    [Fact]
    public void AppleLearnsBeforeExpAndNeverReplaysTheLevel()
    {
        var session = StartWith(15, GrowthItemEffect.Level, 3);
        Accept(session, new Confirm());
        var commit = Use(session);
        var paid = commit.Snapshot.Battle.GetActor(Hero);
        Assert.Equal(0, paid.Exp!.Value);
        Assert.Equal(4, paid.Level);
        Assert.Equal(0xF6F0ABCDu, commit.Snapshot.Battle.MainSeed);
        Assert.Equal(new SpellRef("heal", 1), Assert.Single(paid.Spells));
        Assert.Equal(0, paid.SourceLoadout!.Spells[0]);
        List<BattleGrowthNotice> notices = [];
        var step = commit;
        while (session.Current.BattleScene is { } scene)
        {
            if (scene.GrowthNotice is { } notice) notices.Add(notice);
            if (scene.Phase == BattleScenePhase.RewardMessage) Assert.Equal(BattleGrowthNoticeKind.Spell, notices.Last().Kind);
            step = Accept(session, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
                new CompletePresentation(scene.Token, scene.CompletionKind));
        }
        Assert.Equal(new BattleGrowthNotice(BattleGrowthNoticeKind.Level, 4), notices.First());
        Assert.Equal(new SpellRef("heal", 1), notices.Last().Spell);
        FinishBattleScenes(session, step);
        var cold = Continue(session.Definition, session.Current).Current.Battle.GetActor(Hero);
        Assert.Equal(4, cold.Level);
        Assert.Equal(1, cold.Exp!.Value);
        Assert.Equal(paid.Spells, cold.Spells);
    }

    [Fact]
    public void WaterRebuildsBuffedAttackFromTheNewBaseAndShiftedWeapon()
    {
        var battle = StartWith(9, GrowthItemEffect.Attack, 14).Current.Battle;
        var hero = battle.GetActor(Hero);
        var equipped = hero.Definition.WithEquipment(new(14, [new(71, "Sword", 1, 3, 1, 1)]));
        var holder = new BattleActorState(hero.Deployment with { Definition = equipped }, 7, 2, 38,
            hero.Position, 4, 2, status: 0xC000, progress: hero.Progress,
            sourceLoadout: new([9, 199, 127, 127], [63, 63, 63, 63]));
        var current = battle.With(actors: battle.Actors.Select(a => a == hero ? holder : a));
        var action = BattleActionRules.Prepare(new Sf2ItemAction(), current, Hero, holder.Position!,
            new(BattleActionKind.Item, ItemSlot: 0), Hero, new Sf2BattleProgressionRule());
        var grown = action.Prepared.GetActor(Hero);
        Assert.Equal(18, grown.BaseAttack);
        Assert.Equal(27, grown.Attack); // 18 + floor(18 * 3/8) + 3
        Assert.Equal(0, BattleEquipment.EquippedSlot(grown.Definition, grown.SourceLoadout));
    }

    [Fact]
    public void GrowthCannotUseNeutralOrAutomaticActorsOrDamagedWords()
    {
        var battle = StartWith(12, GrowthItemEffect.Move).Current.Battle;
        var hero = battle.GetActor(Hero);
        var enemy = battle.GetActor(new("enemy"));
        var pack = hero.SourceLoadout!;
        foreach (var actor in new[] { hero.With(activationWord: 8), hero.With(hp: 0), enemy.With(sourceLoadout: pack),
            hero.With(sourceLoadout: new([115, 268, 0, 127], pack.Spells)) })
        {
            var changed = battle.With(actors: battle.Actors.Select(a => a.Actor == actor.Actor ? actor : a));
            Assert.Throws<BattleRuleException>(() => new Sf2ItemAction().RequireAction(changed, actor.Actor,
                new(BattleActionKind.Item, ItemSlot: 1)));
        }
    }

    [Theory]
    [InlineData(0x0000ABCDu, 2)]
    [InlineData(0x0900ABCDu, 3)]
    public void PriestGetsOneExpAndCrossesTheThresholdOnlyAfterTheItemResult(uint seed, int amount)
    {
        var session = StartWith(13, GrowthItemEffect.Hp, 20, seed, exp: 99, sourceClass: 4);
        Accept(session, new Confirm());
        var commit = Use(session);
        var paid = commit.Snapshot.Battle.GetActor(Hero);
        Assert.Equal(20 + amount, paid.MaxHp);
        Assert.Equal(3, paid.Level);
        Assert.Equal(99, paid.Exp!.Value);
        Assert.Equal(1, commit.Snapshot.BattleScene!.RewardAmount);
        var after = FinishBattleScenes(session, commit).Snapshot.Battle.GetActor(Hero);
        Assert.Equal(4, after.Level);
        Assert.Equal(0, after.Exp!.Value);
        Assert.Equal(new SpellRef("heal", 1), Assert.Single(after.Spells));
    }

    private static SessionResult Use(GameSession session)
    {
        Accept(session, new SelectItem(1));
        Accept(session, new SelectTarget(Hero));
        return Accept(session, new Confirm());
    }

    private static GameSession Continue(ScenarioDefinition definition, SessionSnapshot current)
    {
        var data = BattleSaveFixture.Capture(definition, current);
        var wire = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(new BattleSaveRecord(
            1, 1, DateTimeOffset.UnixEpoch, data)), 1);
        var result = SaveRecordRestore.Restore(definition, wire, RuleCompositions.Sf2());
        Assert.True(result is SessionStarted, (result as SessionStartFailed)?.Failure.Code);
        return ((SessionStarted)result).Session;
    }

    private static GameSession StartWith(byte id, GrowthItemEffect effect, byte basis = 6,
        uint main = 0x1234ABCDu, byte exp = 38, byte sourceClass = 0)
    {
        var (source, start) = BattleSaveFixture.Create(main, growthItem: new(id, "Supply", effect));
        var b = start.Battle;
        var hero = b.GetActor(Hero);
        var progress = hero.Progress!;
        progress = effect switch
        {
            GrowthItemEffect.Defense => progress with { Defense = basis },
            GrowthItemEffect.Agility => progress with { Agility = basis },
            GrowthItemEffect.Move => progress with { BaseMove = basis == 6 ? null : basis },
            GrowthItemEffect.Hp => progress with { MaxHp = basis },
            GrowthItemEffect.Mp => progress with { MaxMp = basis },
            GrowthItemEffect.Level => progress with { Level = basis },
            _ => progress,
        };
        var encounter = b.Definition.WithOutcome(b.Definition.Outcome!, retreatItems: [new(115, "Wing")]);
        if (effect == GrowthItemEffect.Level || sourceClass != 0)
        {
            var curve = Enumerable.Repeat(new StatGrowthFraction(32, 16), 29).ToArray();
            progress = progress with { ClassId = sourceClass };
            var growth = new BattleGrowthDefinition(sourceClass, 0, Enumerable.Repeat(new StatGrowth(5, 25, curve), 5).ToArray(),
                [new(4, 0)], new Dictionary<byte, SpellRef> { [0] = new("heal", 1) });
            var member = new BattleActorDefinition(Hero, Sf2ClassRules.FromSource(sourceClass)!.Value,
                1, 20, 5, 8, 4, 6, false, 6, [], hero.Definition.Physical! with { Promoted = sourceClass >= 12 },
                sourceLoadout: hero.Definition.SourceLoadout, growth: growth);
            encounter = encounter.WithDeployments(encounter.Deployments.Select(d => d.Actor == Hero
                ? d with { Definition = member } : d));
        }
        var scenario = new ScenarioDefinition(source.Package, [encounter, source.Encounters["opening"]],
            exploration: source.Exploration, encounterStarts: source.EncounterStarts.Values) { SaveRecipeRevision = 1 };
        var holder = new BattleActorState(encounter.Deployments[0], 7, basis == 0 ? (byte)0 : (byte)2, exp,
            hero.Position, 4, 2, status: 0, activationWord: 0, progress: progress with { CurrentStats = new(15, null, null) },
            sourceLoadout: new([115, id, 0, 127], [63, 63, 63, 63]));
        var battle = new EngineBattleState(encounter, b.Actors.Select(a => a == hero ? holder : a), b.MainSeed,
            b.ThinkingSeed, b.Round, b.Queue, b.Cursor, b.Gold, b.StartPolicy, b.Regions,
            itemCustody: b.ItemCustody, deathCredit: b.DeathCredit);
        return Continue(scenario, BattleSaveFixture.At(battle, start.Story));
    }
}
