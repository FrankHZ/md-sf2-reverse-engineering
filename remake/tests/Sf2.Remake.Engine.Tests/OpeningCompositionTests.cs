using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class OpeningCompositionTests
{
    [PrivateInputFact("SF2_STAGED_OPENING_CONTENT")]
    public void Intro2StagesTheBlankSceneBeforeRevealingItsActors()
    {
        var prepared = OpeningSequenceReader.Read(
            PrivateInputFactAttribute.RequireInput("SF2_STAGED_OPENING_CONTENT"), act: 2);
        var started = Assert.IsType<SessionStarted>(prepared.Outcome);
        Assert.Null(started.Result.Failure);
        Assert.Null(DisplayCatalogReader.Read(File.ReadAllBytes(prepared.Catalog), started.Session.Definition).Error);
        var session = started.Session;

        var reveal = AdvanceTo(session, state => state.Story.Wait is FullFadeWait { Kind: PresentationCueKind.FadeIn });
        Assert.Equal(0, Assert.IsType<FullFadeWait>(reveal.Story.Wait).Entry);
        Assert.Equal(FullFadeVisibility.Transitioning, reveal.Story.Display!.Visibility);
        Assert.Equal(new PalettePair(0, 0), reveal.Story.Display.Current);
        AssertClosedWindows(reveal);
        AssertStagedView(reveal);
        Assert.True(reveal.Exploration!.Layout.BlankBlockZero);
        Assert.All(reveal.Exploration.Layout.Words, word => Assert.Equal(0, word));

        var dialogue = AdvanceTo(session, state => state.Story.Wait is FieldTextWait { Text: 4202 });
        AssertStagedView(dialogue);
        Assert.Same(reveal.Exploration.Layout, dialogue.Exploration!.Layout);
        Assert.IsType<OpenPortraitWindow>(dialogue.Story.PortraitWindow);
        Assert.IsType<OpenTextWindow>(dialogue.Story.TextWindow);

        var populated = AdvanceTo(session, state => state.Story.Wait is TickWait &&
            state.Story.Display?.Visibility == FullFadeVisibility.Black && !state.Exploration!.Layout.BlankBlockZero);
        AssertClosedWindows(populated);
        AssertStagedView(populated);
        Assert.Contains(populated.Exploration!.Layout.Words, word => word != 0);
    }

    private static void AssertClosedWindows(SessionSnapshot state)
    {
        Assert.IsType<ClosedTextWindow>(state.Story.TextWindow);
        Assert.IsType<ClosedPortraitWindow>(state.Story.PortraitWindow);
        Assert.False(state.Story.LogicalText!.Open);
    }

    private static void AssertStagedView(SessionSnapshot state)
    {
        var world = state.Exploration!;
        Assert.Equal(new MapId("map-65"), world.Map);
        var view = state.Story.LogicalView!;
        Assert.Null(view.TargetSlot);
        Assert.False(view.Scrolling);
        Assert.Equal((7 * 384, 2 * 384), (view.AX.Position, view.AY.Position));
        Assert.Equal((7 * 384, 2 * 384), (view.BX.Position, view.BY.Position));
        Assert.Equal((0, 0, 17, 18), (view.Area.MinX, view.Area.MinY, view.Area.MaxX, view.Area.MaxY));
        Assert.Same(MapBlockCopyLifecycleState.Inactive, world.RoofState);
        Assert.Equal(world.Definition.BasePalette, state.Story.Display!.Base);
    }

    private static SessionSnapshot AdvanceTo(GameSession session, Func<SessionSnapshot, bool> reached)
    {
        for (int i = 0; i < 1200; i++)
        {
            var state = session.Current;
            if (reached(state)) return state;
            var sprite = state.Exploration!.AllEntities.FirstOrDefault(entity =>
                entity.WaitingForSprite && entity.SpriteReady != entity.SpriteRequest);
            if (sprite is not null)
            {
                EngineTestContent.Accept(session, new EntitySpriteReady(sprite.Slot, sprite.SpriteRequest));
                continue;
            }
            var wait = Assert.IsAssignableFrom<ProgramWait>(state.Story.Wait);
            SessionCommand command = wait switch
            {
                FullFadeWait { LogicalDone: true } fade => new CompletePresentation(wait.Token, fade.Kind),
                PresentationWait presentation => new CompletePresentation(wait.Token, presentation.Cue.Kind),
                FieldTextWait { LogicalDone: true, Revealed: false } => new CompleteTextReveal(wait.Token),
                FieldTextWait { LogicalDone: true } => new Acknowledge(wait.Token),
                _ => new AdvanceSimulation(wait.Token),
            };
            EngineTestContent.Accept(session, command);
        }
        throw new InvalidOperationException($"Intro2 stopped at {session.Current.Story.Cursor} ({session.Current.Story.Wait}) before the expected scene boundary.");
    }
}
