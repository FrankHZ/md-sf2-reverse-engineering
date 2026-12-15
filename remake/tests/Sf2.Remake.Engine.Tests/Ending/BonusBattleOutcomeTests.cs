using System.Reflection;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

internal static class BonusBattleOutcomeTests
{
    private static readonly ActorRef Bowie = new("ally-0"), Zeon = new("enemy-0"), Smoke = new("enemy-1");

    // Supply controlled combat positions on the admitted board. The public dispatcher owns
    // every command, damage, cost, death, service and subsequent terminal publication.
    private static GameSession At(GameSession entered, EngineBattleState board, StoryState story, ActorRef? next = null)
    {
        var actor = board.GetActor(next ?? Bowie);
        int cursor = board.TurnOrder.ToList().FindIndex(row => row.Actor == actor.Actor);
        Assert.True(cursor >= 0);
        board = board.With(cursor: cursor);
        var active = new ActiveBattle(board, actor.IsAlly ? new(actor.Actor, BattleMovement.Preview(board, actor.Actor,
            actor.Position!), BattleSelectionStage.Movement) : null);
        var original = entered.Current;
        var state = new SessionSnapshot(original.SessionId, original.Revision, original.ObservationSequence,
            active, story, actor.IsAlly ? SessionStopReason.PlayerInput : SessionStopReason.SimulationWait);
        return (GameSession)Activator.CreateInstance(typeof(GameSession), BindingFlags.Instance | BindingFlags.NonPublic,
            null, [entered.Definition, state, entered.Rules], null)!;
    }

    internal static void Exercise(GameSession entered)
    {
        var board = entered.Current.Battle;
        var source = entered.Current.Story;
        Assert.Contains(board.GetActor(Bowie).SourceLoadout!.Spells, s => (s & 63) != 63);
        var poor = At(entered, board.With(actors: board.Actors.Select(a => a.Actor == Bowie ? a.With(mp: 7) : a)), source);
        Accept(poor, new Confirm());
        Assert.Equal("insufficient-mp", Send(poor, new SelectSpell(new("egress", 1))).Failure?.Code);
        Assert.Equal(7, poor.Current.Battle.GetActor(Bowie).Mp);
        Assert.Null(poor.Current.BattleRetreat);
        foreach (bool wing in new[] { false, true })
        {
            var actor = board.GetActor(Bowie);
            var pack = actor.SourceLoadout!;
            int slot = pack.Items.ToList().FindIndex(word => (word & 127) == 127);
            Assert.True(slot >= 0);
            var equipped = new BattleSourceLoadout(pack.Items.Select((word, i) => wing && i == slot ? (ushort)4 : word), pack.Spells);
            var live = board.With(actors: board.Actors.Select(a => a.Actor == Bowie ? a.With(mp: wing ? (byte)0 : (byte)12, sourceLoadout: equipped) : a));
            var s = At(entered, live, source.Copy(null, flags: wing ? source.Flags.Append(500).Append(64) : source.Flags));
            Accept(s, new Confirm());
            Accept(s, wing ? new SelectItem(slot) : new SelectSpell(new("egress", 1)));
            Accept(s, new SelectTarget(Bowie));
            if (wing)
            {
                var ready = s.Current;
                var changed = ready.Battle.With(actors: ready.Battle.Actors.Select(a => a.Actor == Bowie ? a.With(sourceLoadout: pack) : a));
                var stale = new SessionSnapshot(ready.SessionId, ready.Revision, ready.ObservationSequence,
                    new ActiveBattle(changed, ready.Selection), ready.Story, ready.StopReason);
                var refused = BattleCommandDispatcher.Submit(stale, new Confirm(), s.Rules);
                Assert.Equal("stale-item-selection", refused.Failure?.Code);
                Assert.Same(stale, refused.Snapshot);
            }
            else
            {
                FinishMovement(s, Accept(s, new Cancel()));
                Assert.Equal(12, s.Current.Battle.GetActor(Bowie).Mp);
                Assert.Null(s.Current.BattleRetreat);
                Accept(s, new Confirm());
                Accept(s, new SelectSpell(new("egress", 1)));
                Accept(s, new SelectTarget(Bowie));
            }
            Accept(s, new Confirm());
            var paid = s.Current.BattleRetreat!;
            Assert.Equal(wing ? 0 : 4, s.Current.Battle.GetActor(Bowie).Mp);
            if (wing) Assert.Equal(127, s.Current.Battle.GetActor(Bowie).SourceLoadout!.Items[slot]);
            Assert.NotNull(Send(s, new CompleteTextReveal(new(paid.Token.Value - 1))).Failure);
            Assert.Null(s.Current.BattleResult);
            Accept(s, new CompleteTextReveal(paid.Token)); Accept(s, new Acknowledge(paid.Token));
            var effect = s.Current.BattleRetreat!;
            Assert.NotNull(Send(s, new CompletePresentation(effect.Token, PresentationCueKind.FadeOut)).Failure);
            Accept(s, new CompletePresentation(effect.Token, effect.CompletionKind));
            var close = s.Current.BattleRetreat!;
            Assert.Null(s.Current.BattleResult);
            var missing = s.Current.WithStory(new StoryState(s.Current.Story.Flags, enteringBattle: source.EnteringBattle));
            var failed = BattleRetreatContinuation.Submit(entered.Definition, missing,
                new CompletePresentation(close.Token, close.CompletionKind), s.Rules);
            Assert.Equal("egress-map", failed.Failure?.Code);
            Assert.Equal(BattleRetreatPhase.Return, failed.Snapshot.BattleRetreat!.Phase);
            Assert.Same(missing.Battle, failed.Snapshot.Battle);
            Assert.Null(failed.Snapshot.BattleResult);
            Accept(s, new CompletePresentation(close.Token, close.CompletionKind));
            Assert.Equal(BattleOutcomeKind.Retreat, s.Current.BattleResult);
            Assert.Equal(!wing, s.Current.Story.Flags.Contains(400));
            Assert.Equal(board.Gold, s.Current.Battle.Gold);
            Assert.Equal(source.EgressMap, s.Current.Story.OutcomeReturn!.Map);
            if (wing) Assert.Equal(new MapId("map-69"), s.Current.Story.Raft!.Map);
        }

        foreach (bool completed in new[] { false, true })
        {
            var leader = board.GetActor(Bowie);
            var pos = leader.Position!;
            var live = board.With(actors: board.Actors.Select(a => a.Actor == Zeon ? a.With(hp: 1, position: new(pos.X + 1, pos.Y)) :
                a.IsAlly || !completed && a.Actor == Smoke ? a : a.With(hp: 0, clearPosition: true)));
            var story = source.Copy(null, flags: completed ? source.Flags.Append(500) : source.Flags);
            var s = At(entered, live, story);
            Attack(s, Zeon);
            if (!completed)
            {
                Assert.Equal(0, s.Current.Battle.GetActor(Zeon).Hp);
                Assert.Null(s.Current.BattleResult);
                Assert.False(s.Current.Story.ReturningFromBonus);
                live = s.Current.Battle.With(actors: s.Current.Battle.Actors.Select(a => a.Actor == Smoke ?
                    a.With(hp: 1, position: new(pos.X + 1, pos.Y)) : a));
                s = At(s, live, s.Current.Story);
                Attack(s, Smoke);
                Speech(s, 466, "MUSIC_ITEM");
            }
            Assert.Equal(BattleOutcomeKind.Victory, s.Current.BattleResult);
            Assert.Contains(500, s.Current.Story.Flags); Assert.DoesNotContain(400, s.Current.Story.Flags);
            Assert.Contains(450, s.Current.Story.Flags);
        }

        var bowie = board.GetActor(Bowie);
        var defeat = board.With(actors: board.Actors.Select(a => a.Actor == Bowie ? a.With(hp: 1) :
            a.Actor == Smoke ? a.With(position: new(bowie.Position!.X + 1, bowie.Position.Y)) : a));
        var loss = At(entered, defeat, source.Copy(null, flags: source.Flags.Append(500).Append(64)), Smoke);
        FinishBattleScenes(loss, Accept(loss, new AdvanceSimulation()));
        Assert.Equal(0, loss.Current.Battle.GetActor(Bowie).Hp);
        Assert.DoesNotContain(400, loss.Current.Story.Flags);
        var other = loss.Current.Battle.Actors.First(a => a.IsAlly && a.Actor != Bowie && a.Hp > 0);
        Speech(loss, 363, "MUSIC_SAD_THEME_2");
        Assert.Equal(BattleOutcomeKind.Defeat, loss.Current.BattleResult);
        Assert.Equal(bowie.MaxHp, loss.Current.Battle.GetActor(Bowie).Hp);
        Assert.Equal(other.Hp, loss.Current.Battle.GetActor(other.Actor).Hp);
        Assert.Equal(board.Gold >> 1, loss.Current.Battle.Gold);
        Assert.Equal(BattleOutcomeKind.Defeat, BattleOutcomeRules.Check(board.With(actors: board.Actors.Select(a => a.With(hp: 0)))));
    }

    private static void Attack(GameSession s, ActorRef target)
    {
        Accept(s, new Confirm()); Accept(s, new ChooseAction(SessionAction.PhysicalAttack));
        Accept(s, new SelectTarget(target));
        FinishBattleScenes(s, Accept(s, new Confirm()));
    }

    private static void Speech(GameSession s, int id, string music)
    {
        var cue = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
        Assert.Equal(music, cue.Cue.Resource);
        Assert.Equal(music, s.Current.Story.Music!.Cue);
        Assert.Null(s.Current.BattleResult);
        Accept(s, new CompletePresentation(cue.Token, cue.Cue.Kind));
        var text = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
        Assert.Equal(id, text.Text);
        if (id == 363) Assert.Contains("Nova", text.Projection);
        Assert.NotNull(Send(s, new CompleteTextReveal(cue.Token)).Failure);
        Accept(s, new CompleteTextReveal(text.Token));
        Accept(s, new AdvanceSimulation(text.Token, 600));
        Assert.True(s.Current.CanWaitForText);
        Accept(s, new Acknowledge(text.Token));
        for (int i = 0; i < 5 && s.Current.BattleResult is null; i++)
            Accept(s, new AdvanceSimulation(s.Current.Story.Wait!.Token, 600));
        Assert.Null(s.Current.Story.Wait);
        Assert.Equal(SessionStopReason.BattleEnded, s.Current.StopReason);
    }
}
