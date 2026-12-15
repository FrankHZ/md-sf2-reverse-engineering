using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Domain.Battles;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class PresentationCueRunner
{
    // The source return wrapper omits the reveal when setup already restored the pair.
    internal static bool SkipsReturnFade(PresentCue cue, StoryState story, ProgramLocation cursor, StoryProgram program) =>
        cue is { Kind: PresentationCueKind.FadeIn, Resource: "black", FullBlack: null } &&
        story.Continuation == ProgramContinuation.OutcomeMapLoaded && cursor.Program == "source-outcome-return" &&
        cursor.Instruction > 0 && program.Instructions[cursor.Instruction - 1] is ReturnBattleMap &&
        story.Display is { } display && display.Base == display.Current;

    // A rejected flash or fade retains the snapped colors at the reached instruction.
    internal static SessionSnapshot SnapColors(SessionSnapshot current, PresentCue cue)
    {
        if (current.Story.Display is not { Colors: { } colors } display ||
            (cue.Kind != PresentationCueKind.FlashWhite && !MapTransfer.IsPalette(cue))) return current;
        return current.WithStory(current.Story.Copy(current.Story.Cursor,
            display: display with { Colors = colors.SnapToBase(current.Story.SimulationTick) }));
    }

    // Full fades use MapTransfer's own wait and commit. All other cues hold the current PC.
    internal static (ActiveSessionState Active, StoryState Story, FullFadeColor? Fade) Begin(
        ScenarioDefinition definition, SessionSnapshot current, PresentCue cue, WaitToken token)
    {
        var story = current.Story;
        if (cue.Kind == PresentationCueKind.CameraWait && story.TextSettings is not null && current.BattleRound is not { Program: true })
        {
            ExplorationTextRunner.ValidateContext(current);
            return (current.Active, story.Copy(story.Cursor, new ViewWait(token, !story.LogicalView!.Scrolling)), null);
        }
        if (cue.Kind == PresentationCueKind.SoundWait && story.TextSettings is not null)
            return (current.Active, story.Copy(story.Cursor, ExplorationMusicRunner.Begin(current, token)), null);

        if (cue.Kind == PresentationCueKind.FlashWhite)
        {
            MapTransfer.ValidateFlash(cue);
            if (story.Display is { } display) MapTransfer.ValidateDisplay(display with { Scene = null });
        }
        if (cue.FullBlack is not null && current.Active is not ActiveExploration)
            throw new BattleRuleException("full-fade-context", "program.presentation", true);
        if (cue.FullBlack is not null || current.Active is ActiveExploration && story.Display is not null && MapTransfer.IsPalette(cue))
        {
            MapTransfer.ValidateCue(cue);
            return (current.Active, story, cue.Resource == "white" ? FullFadeColor.White : FullFadeColor.Black);
        }

        if (cue.Entity is { } reference) cue = cue with { Entity = ProgramRunner.Entity(current, reference).Entity };
        var active = current.Active;
        GestureRestore? restore = null;
        if (cue is { Kind: PresentationCueKind.Gesture, Resource: "nod" or "shake-head", Entity: { } nodding })
        {
            bool boundNod = cue.Resource == "nod" && story.TextSettings is not null;
            if (boundNod) ExplorationTextRunner.ValidateContext(current);
            active = ProgramRunner.EditEntity(current, nodding, entity =>
                entity with { Motion = entity.Motion with { AnimationCounter = 255 } });
            if (boundNod) return (active, story.Copy(story.Cursor, new NodWait(token, nodding)), null);
        }
        if (cue is { Kind: PresentationCueKind.Gesture, Resource: "shiver", Entity: { } shivering })
        {
            var entity = ProgramRunner.Entity(current, shivering);
            var world = current.Exploration!;
            restore = new(entity.Motion.AnimationCounter, world.SpriteSize);
            active = new ActiveExploration(world.WithEntities(world.AllEntities.Select(row => row.Slot == entity.Slot
                ? row with { Motion = row.Motion with { AnimationCounter = 255 } } : row), spriteSize: 21));
        }
        var music = story.Music;
        if (story.TextSettings is not null || story.MapMusicPending)
        {
            if (cue.Kind == PresentationCueKind.Sound)
                music = ExplorationMusicRunner.Request(definition.Exploration!, current, cue.Resource, token);
            else if (cue.Kind == PresentationCueKind.PreviousMusic)
                music = ExplorationMusicRunner.Previous(definition.Exploration!, current, token);
            else if (cue.Kind is (PresentationCueKind.SoundFade or PresentationCueKind.SoundCut) && music is not null)
                music = music with { EndStep = null, ActualDone = false, PreviousEligible = false };
        }
        return (active, story.Copy(story.Cursor, new PresentationWait(token, cue, restore), music: music), null);
    }
}
