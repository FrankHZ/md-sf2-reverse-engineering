using System.Reflection;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class BonusBattleJourneyTests
{
    internal const string Bundle = "SF2_PRIVATE_BONUS_TERMINAL_WORLD";

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void CastleMusicRetiresWhenTheFarewellHandsControlToTheBoard()
    {
        var world = MitulaReturnTests.ReadSelected();
        ExerciseDirectFarewell(world);
        var map = world.Definition.Exploration!.Maps[new("map-20")];
        var party = world.Start.Party.WithResources(world.Start.Party.Actors.Select(a => a.Actor.Value == "ally-0"
            ? a with { Hp = 70, Progress = a.Progress! with { MaxHp = 100, Agility = 100 } } : a).ToArray(), 61);
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(19, 53), 1, 32,
            [0, 32, 80, 543], party, entryProgram: new("playintroorendcutscene-end", 0),
            display: new(3, map.BasePalette!, new(0, 0), FullFadeVisibility.Black),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56"));
        var wrapper = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        var pending = wrapper.Current;
        var piano = pending.Story.Music!;
        Assert.Equal(("MUSIC_PIANO_THEME", 2), (piano.Cue, piano.Area));
        Assert.NotEmpty(piano.Previous);

        // Restore the post-credits return address at the wrapper's Sound wait. The real
        // scene load, return, farewell and final draw all run on this one controlled session.
        var zone = world.Definition.Programs["map20-21f-zoneevent0"];
        var initial = pending.WithStory(pending.Story.Copy(pending.Story.Cursor, pending.Story.Wait,
            callers: [new(zone.Id, zone.Instructions.Count - 1)]));
        var session = (GameSession)Activator.CreateInstance(typeof(GameSession), BindingFlags.Instance | BindingFlags.NonPublic,
            null, [world.Definition, initial, wrapper.Rules], null)!;
        MitulaReturnTests.Complete(session, until: state => state.Story.Ending is not null);
        Assert.Equal(piano with { Area = 1 }, session.Current.Story.Music);
        var black = ReachBlackDraw(session);
        Assert.Equal(CompletionResult.Confirmed, black.Story.Ending!.Completion);
        Assert.Equal(piano with { Area = 1 }, black.Story.Music);
        var draw = new SubmitEndingDraw(black.Story.Wait!.Token, EndingPhase.BlackDraw);
        var suspend = black.WithStory(black.Story.Copy(black.Story.Cursor, black.Story.Wait, flags: black.Story.Flags.Append(88)));
        var held = ExplorationDispatcher.Submit(world.Definition, suspend, draw, session.Rules);
        Assert.Equal("suspended-battle-entry", held.Failure!.Code);
        Assert.Empty(held.Snapshot.Exploration!.Entities);
        Assert.Same(black.Story.Music, held.Snapshot.Story.Music);

        var result = Accept(session, draw);
        Assert.Contains(result.Observations, o => o.Kind == "bonus-battle-requested");
        Assert.Equal("battle-0", result.Snapshot.Battle.Definition.Encounter);
        Assert.Null(result.Snapshot.Story.LogicalView);
        Assert.False(result.Snapshot.Story.Music!.HistoryBound);
        Assert.Equal(black.Exploration!.Party.Gold, result.Snapshot.Battle.Gold);
        Assert.Equal(100, result.Snapshot.Battle.GetActor(new("ally-0")).Hp);
        ReachMovement(session);
        FinishMovement(session, Accept(session, new Move(ExplorationDirection.West)));
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    private static SessionSnapshot ReachBlackDraw(GameSession session)
    {
        for (int i = 0; i < 500 && session.Current.Story.Ending is not { Phase: EndingPhase.BlackDraw }; i++)
        {
            var before = session.Current;
            var wait = before.Story.Wait!;
            var token = wait.Token;
            SessionCommand step = wait switch
            {
                EndingServiceWait when before.Story.Ending!.AwaitDraw => new SubmitEndingDraw(token, before.Story.Ending.Phase),
                EndingServiceWait when before.Story.Ending!.Phase == EndingPhase.Completion => new DeliverEndingCompletion(token, CompletionResult.Confirmed),
                FieldTextWait { Revealed: false } => new CompleteTextReveal(token),
                FieldTextWait when before.CanWaitForText => new Acknowledge(token),
                PresentationWait cue => new CompletePresentation(token, cue.Cue.Kind),
                _ => new AdvanceSimulation(token, 600),
            };
            Accept(session, step);
        }
        Assert.Equal(EndingPhase.BlackDraw, session.Current.Story.Ending!.Phase);
        return session.Current;
    }

    [PrivateInputFact(Bundle)]
    public void FarewellEntersTheBoardWithTheLiveParty() =>
        ExerciseDirectFarewell(Battle42OutcomeTests.ReadWorld(Bundle).World, boardOnly: true);

    internal static void ExerciseDirectFarewell(ExplorationReadAccepted world, bool boardOnly = false, bool? joined = null)
    {
        var def = world.Definition;
        var map = def.Exploration!.Maps[new("map-20")];
        var carried = world.Start.Party.WithEnemyTargeting(EnemyTargeting.Focused);
        var actors = carried.Actors.Select(a => a.Actor.Value switch
        {
            "ally-0" => a with { Mp = 1, Hp = 2, Status = 4, Kills = 9, Defeats = 3, Exp = 27,
                SourceLoadout = new([.. a.Progress!.SourceLoadout!.Items.Take(1), 4, 127, 127], a.Progress.SourceLoadout.Spells),
                Progress = a.Progress with { MaxHp = 83, MaxMp = 21, Agility = 100, CurrentStats = new(5, 4, 3) } },
            "ally-1" => a with { Hp = 0, Status = 0xC4, Progress = a.Progress! with { CurrentStats = new(11, 22, 3) } },
            "ally-2" => a with { Hp = 0, Mp = 0, Status = 4 },
            "ally-7" or "ally-28" => a with { Hp = 0 },
            _ => a
        });
        var party = new BattleStartInput(carried.Encounter, actors, 0x12345678, 0x9abcdef0, 61,
            carried.NewBattle, carried.ActiveAllies, itemCustody: new([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 1, 2, 7, 28, 32, 33, 39, 67, 80, 89, 90, 105, 543, .. joined == true ? new[] { 29 } : []];
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(19, 53), 1, 32, flags, party,
            entryProgram: new("witchend", 0), display: new(3, map.BasePalette!, new(0, 0), FullFadeVisibility.Black),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56"))
            { Names = new Dictionary<string, string> { ["ally-0"] = "Nova" } };
        var session = Assert.IsType<SessionStarted>(GameSession.Start(def, start)).Session;
        var black = ReachBlackDraw(session);
        Assert.Null(black.Story.Music);
        var draw = new SubmitEndingDraw(black.Story.Wait!.Token, EndingPhase.BlackDraw);
        foreach (int flag in new[] { 450, 500, 88 })
        {
            var branch = black.WithStory(black.Story.Copy(black.Story.Cursor, black.Story.Wait, flags: black.Story.Flags.Append(flag)));
            var result = ExplorationDispatcher.Submit(def, branch, draw, session.Rules);
            if (flag == 88)
            {
                Assert.Equal("suspended-battle-entry", result.Failure!.Code);
                Assert.IsType<BonusBattleRequested>(result.Snapshot.Story.Wait);
                Assert.Contains(88, result.Snapshot.Story.Flags);
                Assert.Same(black.Exploration!.Party, result.Snapshot.Exploration!.Party);
                continue;
            }
            Assert.Null(result.Failure);
            Assert.Equal("battle-0", result.Snapshot.Battle.Definition.Encounter);
            Assert.Equal(flag != 500, result.Snapshot.Story.Flags.Contains(400));
            Assert.Equal(flag == 450, result.Snapshot.Story.Flags.Contains(450));
            Assert.Equal(flag != 450, result.Observations.Any(o => o.Program?.Program == "ms-empty"));
            // Change 450 after initialization. The load wrapper must read the live bit
            // again even when the before wrapper took the opposite branch.
            var state = result.Snapshot;
            var changed = flag == 450 ? state.Story.Flags.Where(f => f != 450) : state.Story.Flags.Append(450);
            state = state.WithStory(state.Story.Copy(state.Story.Cursor, state.Story.Wait, flags: changed));
            var steps = new List<SessionObservation>();
            while (state.Story.Wait is PresentationWait service)
            {
                var next = ExplorationDispatcher.Submit(def, state, new CompletePresentation(service.Token, service.Cue.Kind), session.Rules);
                Assert.Null(next.Failure);
                steps.AddRange(next.Observations);
                state = next.Snapshot;
            }
            Assert.Contains(450, state.Story.Flags);
            Assert.Equal(flag == 450, steps.Any(o => o.Program?.Program == "ms-empty"));
        }
        var crowded = black.WithStory(black.Story.Copy(black.Story.Cursor, black.Story.Wait,
            flags: black.Story.Flags.Concat(Enumerable.Range(0, 14)).Concat(Enumerable.Range(32, 14))));
        var limited = ExplorationDispatcher.Submit(def, crowded, draw, session.Rules);
        Assert.Null(limited.Failure);
        Assert.Equal(Enumerable.Range(0, 12), limited.Snapshot.Story.PartyLists!.Active);
        Assert.DoesNotContain(44, limited.Snapshot.Story.Flags);
        Assert.DoesNotContain(45, limited.Snapshot.Story.Flags);
        var board = def.Exploration.Maps[new("map-63")];
        Assert.Null(BattleEntry.First(def, black.Story, board, session.Rules));
        if (boardOnly)
            Assert.Equal("board-only-map", Assert.Throws<BattleRuleException>(() =>
                MapTransfer.Build(board, start.Player, new(15, 27), 3, 32, party, flags)).Code);
        if (joined is not null)
        {
            var visit = MapTransfer.Build(board, start.Player, new(37, 57), 1, 32, party, flags);
            Assert.Equal(joined.Value ? "ms-map63-flag29" : "ms-map63", visit.Definition.Body.Setup!.Value);
        }
        Accept(session, draw);
        var loaded = session.Current;
        Assert.Equal(black.SessionId, loaded.SessionId);
        Assert.Equal((black.Exploration!.Party.MainSeed, black.Exploration.Party.ThinkingSeed),
            (loaded.Battle.MainSeed, loaded.Battle.ThinkingSeed));
        Assert.NotNull(loaded.Story.EnteringBattle?.ResetAfterBonus);
        Assert.Equal((32, 36), (loaded.Battle.Definition.Width, loaded.Battle.Definition.Height));
        for (int y = 0; y < 36; y++)
            for (int x = 0; x < 32; x++)
                Assert.Equal(board.Layout[x, y + 12], loaded.Battle.Layout![x, y]);
        Assert.Null(loaded.Story.FieldPlayer);
        Assert.Equal(12, loaded.Battle.Actors.Count(a => !a.IsAlly && a.Position is not null));
        Assert.Equal(83, loaded.Battle.GetActor(new("ally-0")).Hp);
        Assert.Equal(21, loaded.Battle.GetActor(new("ally-0")).Mp);
        var bowie = loaded.Battle.GetActor(new("ally-0"));
        Assert.Equal((0, 9, 3, 27), ((int)bowie.Status, bowie.Kills ?? -1, bowie.Defeats ?? -1, bowie.Exp ?? -1));
        Assert.Null(bowie.Progress!.CurrentStats);
        Assert.Equal(4, bowie.SourceLoadout!.Items[1]);
        Assert.Equal(joined == true ? new[] { 2, 28, 29 } : [2, 28], loaded.Story.PartyLists!.Reserve);
        var reserve = loaded.Battle.GetActor(new("ally-2"));
        Assert.Equal((0, 0, 4), ((int)reserve.Hp, (int)reserve.Mp, (int)reserve.Status));
        Assert.Null(reserve.Position);
        var lemon = loaded.Battle.GetActor(new("ally-28"));
        Assert.Equal(lemon.MaxHp, lemon.Hp);
        Assert.Null(lemon.Position);
        var casualty = loaded.Battle.GetActor(new("ally-1"));
        Assert.Equal((0, 0xC4), ((int)casualty.Hp, (int)casualty.Status));
        Assert.Null(casualty.Position);
        Assert.Equal(new BattleCurrentStats(11, 22, 3), casualty.Progress!.CurrentStats);
        Assert.True(loaded.Battle.GetActor(new("ally-7")).Hp > 0);
        Assert.Equal("Nova", loaded.Story.Names["ally-0"]);
        Assert.Same(party.ItemCustody, loaded.Battle.ItemCustody);
        Assert.Equal((uint)61, loaded.Battle.Gold);
        Assert.Equal("map-56", loaded.Story.EgressMap!.Value);
        Assert.DoesNotContain(90, loaded.Story.Flags);
        Assert.DoesNotContain(105, loaded.Story.Flags);
        Assert.NotNull(Send(session, draw).Failure);
        Assert.Equal(loaded.Revision, session.Current.Revision);
        ReachMovement(session);
        var choice = session.QueryEnemyTargeting();
        Assert.Equal(EnemyTargeting.Focused, choice.ThisBattle);
        Assert.Null(choice.NextBattle);
        Assert.False(choice.Allowed);
        var before = session.Current;
        Assert.NotNull(Send(session, new SetEnemyTargeting(EnemyTargeting.Normal)).Failure);
        Assert.Same(before, session.Current);
        Assert.Equal("bonus-battle-suspend", session.QueryBattleSave().Error);
        Assert.Equal("bonus-battle-suspend", session.CaptureBattleSave(session.Current.SessionId, session.Current.Revision).Error);
        BonusBattleOutcomeTests.Exercise(session);
    }

    private static void ReachMovement(GameSession session)
    {
        while (session.Current.Story.Wait is PresentationWait cue)
            Accept(session, new CompletePresentation(cue.Token, cue.Cue.Kind));
        Assert.Contains(450, session.Current.Story.Flags);
        for (int i = 0; i < 250 && session.Current.Selection is null; i++)
        {
            var state = session.Current;
            if (state.BattleRound is { } round) Accept(session, new CompletePresentation(round.Token, round.CompletionKind));
            else FinishBattleScenes(session, Accept(session, new AdvanceSimulation()));
        }
        Assert.Equal(BattleSelectionStage.Movement, session.Current.Selection!.Stage);
    }
}
