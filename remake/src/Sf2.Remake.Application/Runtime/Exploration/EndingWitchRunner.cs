using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using static Sf2.Remake.Application.Runtime.Exploration.EndingPhase;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class EndingWitchRunner
{
    internal static StoryState Begin(SessionSnapshot current, EndingOperation operation, WaitToken token, EndingWitchDefinition art)
    {
        var story = current.Story;
        var state = story.Ending;
        if (operation == EndingOperation.EnterFarewell && state is null && story.Display is
            { Period: > 0, Visibility: FullFadeVisibility.Black } display && story.TextSettings is not null)
            return story.Copy(story.Cursor, new EndingServiceWait(token), ending: new(display.Period),
                continuation: ProgramContinuation.Ending, clearEventCaller: true);
        var next = (operation, state?.Phase) switch
        {
            (EndingOperation.LeaveOldWitch, OldSpeech) => state.Start(ToWhite) with
                { Plane = art.Old.Layout, EyesClosed = false, MouthOpen = false },
            (EndingOperation.RecordCompletion, White) => state.Start(Completion),
            (EndingOperation.RevealRestoredWitch, White) when state.Completion == CompletionResult.Confirmed =>
                state.Start(MountRestored) with { Form = EndingForm.Restored, Plane = art.Restored.Layout },
            (EndingOperation.PlayJewels, RestoredSpeech) => state.Start(FaceHold),
            (EndingOperation.HoldJewels, MusicFade) => state.Start(LongHold),
            (EndingOperation.RemoveScreen, Notice) => state.Start(ToBlack) with { Period = 3 },
            _ => throw new BattleRuleException("ending-sequence", "program.ending", true),
        };
        return story.Copy(story.Cursor, new EndingServiceWait(token), ending: next);
    }

    internal static StoryState Drawn(StoryState story, WaitToken token)
    {
        var state = story.Ending!;
        EndingPhase next = state.Phase switch
        {
            MountOld => OldFade, WhiteDraw => White, MountRestored => RestoredHold, MountJewels => RevealBackground,
            PatchDraw => PatchHold, BlackDraw => Removed, _ => throw new InvalidOperationException(),
        };
        if (next is White or Removed) return Finish(story, state.Start(next));
        return story.Copy(story.Cursor, new EndingServiceWait(token), ending: state.Start(next));
    }

    internal static StoryState CompletionDelivered(StoryState story, CompletionResult result)
    {
        var state = story.Ending! with { Completion = result };
        return result == CompletionResult.Confirmed ? Finish(story, state.Start(White)) :
            story.Copy(story.Cursor, story.Wait, ending: state);
    }

    private static StoryState Finish(StoryState story, EndingWitchState state) =>
        story.Copy(ProgramRunner.Next(story.Cursor!.Value), ending: state);

    // Window movement and text transitions precede the face service; the phase clock runs last.
    internal static SessionSnapshot Service(ScenarioDefinition definition, SessionSnapshot current,
        List<SessionObservation> observations, bool textWork)
    {
        current = ExplorationMusicRunner.BeforeService(current, observations);
        var story = current.Story;
        var state = story.Ending!;
        story = story.Copy(story.Cursor, story.Wait, logicalText: ExplorationTextRunner.ServiceWindow(story.LogicalText),
            simulationTick: checked(story.SimulationTick + 1));
        if (textWork) story = ExplorationTextRunner.AfterService(story);
        var world = current.Exploration!;
        var party = world.Party;
        uint seed = party.MainSeed;
        state = EndingWitchPresentation.Face(state, definition.Exploration!.Visuals!.EndingWitch!, story.Typewriting, ref seed);
        var active = seed == party.MainSeed ? current.Active : new ActiveExploration(world.WithParty(party.WithSeeds(seed, party.ThinkingSeed)));
        return ProgramRunner.Commit(current, active, story.Copy(story.Cursor, story.Wait, ending: state), observations, "ending-service");
    }

    internal static SessionSnapshot Tick(ScenarioDefinition definition, SessionSnapshot current, List<SessionObservation> observations)
    {
        var art = definition.Exploration!.Visuals!.EndingWitch!;
        if (current.Story.Ending!.Phase == CastleHold)
            current = ExplorationDispatcher.Service(definition, current, observations, "ending-castle-service");
        else
            current = Service(definition, current, observations, false);
        var story = current.Story;
        var state = story.Ending! with { Age = story.Ending!.Age + 1 };
        int age = state.Age, fade = 8 * state.Period + 1, step = Math.Min(7, age / state.Period);
        switch (state.Phase)
        {
            case CastleHold when age == 60:
                state = EndingWitchPresentation.Patch(state.Start(MountOld) with
                    { Form = EndingForm.Old, Plane = art.Old.Layout }, art.Old, 0x700, 0x15c, 7, 7);
                story = story.Copy(story.Cursor, story.Wait, logicalView: story.LogicalView! with { TargetSlot = null, HideWindows = false },
                    entityServices: false, clearSpeaker: true, clearCameraEntity: true, clearCameraTarget: true,
                    textSettings: story.TextSettings! with { MouthControl = 0 }, logicalText: new(), portraitWindow: new ClosedPortraitWindow(),
                    textWindow: new ClosedTextWindow(), typewriting: false, windowFixPending: false);
                break;
            case OldFade:
                state = state with { FirstOffset = -7 + step, SecondOffset = -7 + step };
                if (age == fade) state = state.Start(WindowService);
                break;
            case WindowService:
                state = state.Start(OldSpeech) with { EyeCounter = 30, MouthCounter = 6 };
                break;
            case ToWhite:
                state = state with { FirstOffset = step, SecondOffset = step };
                if (age == fade) state = state.Start(WhiteDraw);
                break;
            case RestoredHold when age == 60: state = state.Start(FromWhite); break;
            case FromWhite:
                state = state with { FirstOffset = 7 - step, SecondOffset = 7 - step };
                if (age == fade) state = state.Start(RestoredSpeech) with { EyeCounter = 30 };
                break;
            case FaceHold when age == 90: state = state.Start(FadeBackground); break;
            case FadeBackground:
                state = state with { FirstOffset = -step };
                if (age == 60) state = state.Start(Fall);
                break;
            case Fall:
                state = state with { ForegroundV = state.ForegroundV - 1, FirstOffset = -Math.Min(7, (60 + age) / state.Period) };
                if (age == 30) state = state.Start(FadeOverlay);
                break;
            case FadeOverlay:
                state = state with { ForegroundV = state.ForegroundV - 1, FirstOffset = -Math.Min(7, (90 + age) / state.Period), SecondOffset = -step };
                if (age == 60) state = state.Start(MountJewels) with
                    { Form = EndingForm.Jewels, Plane = art.Jewels.Layout, FirstOffset = -7, SecondOffset = -7 };
                break;
            case RevealBackground:
                state = state with { FirstOffset = -7 + step };
                if (age == 120) state = Jewel(state, art);
                break;
            case PatchHold when age == 4: state = state.Jewel < 6 ? Jewel(state, art) : state.Start(AfterPatches); break;
            case AfterPatches when age == 120: state = state.Start(RevealOverlay); break;
            case RevealOverlay:
                state = state with { SecondOffset = -7 + step };
                if (age == 300) state = state.Start(MusicFade);
                break;
            case LongHold when age == 10800: state = state.Start(Notice); break;
            case ToBlack:
                state = state with { FirstOffset = -step, SecondOffset = -step };
                if (age == fade) state = state.Start(BlackDraw);
                break;
        }
        if (state.Phase is OldSpeech or RestoredSpeech or Notice or MusicFade) story = Finish(story, state);
        else story = story.Copy(story.Cursor, state.AwaitDraw ? new EndingServiceWait(new(current.ObservationSequence + 1)) : story.Wait, ending: state);
        return ProgramRunner.Commit(current, current.Active, story, observations, "ending-clock");
    }

    private static EndingWitchState Jewel(EndingWitchState state, EndingWitchDefinition art)
    {
        int index = state.Jewel + 1;
        return EndingWitchPresentation.Patch(state.Start(PatchDraw) with { Jewel = index }, art.Jewels,
            0x700 + 30 * index, 0x31c, 5, 3);
    }

    internal static SessionResult RequestBonus(ScenarioDefinition definition, SessionRules rules, SessionSnapshot current, RequestBonusBattle row, WaitToken token,
        List<SessionObservation> observations)
    {
        if (current.Story.Ending?.Phase != Removed || row != new RequestBonusBattle(63, 0, 12, 32, 36))
            throw new BattleRuleException("ending-bonus-admission", "program.row", true);
        var world = current.Exploration!;
        var retired = new ExplorationState(world.Definition, world.Layout, world.Player, [], world.Party,
            currentEntities: [], populationSource: world.PopulationSource);
        var flags = current.Story.Flags.ToHashSet();
        flags.Add(400);
        var request = new BonusBattleRequested(token, row.Map, 0, row.X, row.Y, row.Width, row.Height,
            flags.Contains(88), BonusReturn.ResetAfterBonus);
        if (flags.Contains(500)) flags.Remove(400);
        var story = current.Story.Copy(current.Story.Cursor, request, flags: flags, clearEnding: true,
            clearEventCaller: true, clearWarp: true, clearScriptWarp: true, stepCounter: 0, battleRequest: false);
        current = ProgramRunner.Commit(current, new ActiveExploration(retired), story, observations, "bonus-battle-requested");
        return BonusBattleEntry.Consume(definition, current, observations, rules);
    }
}
