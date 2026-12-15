using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.GalamGuidanceTests;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class EndingGuidanceTests
{
    private static readonly Lazy<ExplorationReadAccepted> Selected = new(ReadSelected);
    private static readonly int[] Party = [0, 1, 2, 3, 4, 7, 8, 32, 39, 80, 399, 543];

    private static GameSession At(int map, int x, int y, byte facing, params int[] flags) =>
        StartAt(Selected.Value, map, new(x, y), [.. Party, .. flags], facing, egress: 56);

    private static void Choose(GameSession s, bool yes, bool cancel = false)
    {
        Complete(s, until: x => x.Story.Wait is ChoiceWait);
        Assert.Null(s.QueryFieldGuidance());
        var token = s.Current.Story.Wait!.Token;
        Accept(s, new ChoiceHeldInput(token, false));
        Complete(s, until: x => x.CanWaitForChoice);
        if (!cancel && !yes) Accept(s, new PollChoice(token, ChoiceInput.Right));
        Accept(s, new PollChoice(token, cancel ? ChoiceInput.Cancel : ChoiceInput.ConfirmC));
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void TheTownTaskSurvivesAnOptionalResidentAndAnInvitationRefusal()
    {
        var resident = At(3, 4, 11, 1);
        Expect(resident, "visit-epilogue-granseal", null, "granseal");
        Accept(resident, new Interact(new("entity-128")));
        Complete(resident, until: x => x.Story.Wait is FieldTextWait { Text: 3919 });
        Assert.Null(resident.QueryFieldGuidance());
        Complete(resident);
        Expect(resident, "visit-epilogue-granseal", null, "granseal");

        var s = At(3, 42, 10, 1);
        Accept(s, new Interact(new("entity-138")));
        Choose(s, false);
        Complete(s);
        Assert.DoesNotContain(981, s.Current.Story.Flags);
        Accept(s, new Move(South));
        Complete(s);
        Assert.Equal(new MapPosition(42, 11), s.Current.Exploration!.PlayerEntity.Position);
        Expect(s, "visit-epilogue-granseal", null, "granseal");

        var invited = At(3, 42, 10, 1, 981);
        Expect(invited, "visit-granseal-king", null, "granseal-castle");
        Accept(invited, new Interact(new("entity-138")));
        Choose(invited, false, cancel: true);
        Complete(invited);
        Assert.Contains(981, invited.Current.Story.Flags);
        Expect(invited, "visit-granseal-king", null, "granseal-castle");
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void CouncilDisclosureKeepsTheVisitToElisAcrossTheOrdinaryCastleExit()
    {
        var world = Selected.Value;
        var palette = world.Definition.Exploration!.Maps[new("map-19")].BasePalette!;
        var start = new ExplorationStartInput(new("map-19"), new("entity-0"), new(26, 30), 1, 32,
            [.. Party, 981], world.Start.Party, display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56"));
        var council = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(council, until: x => x.Story.Wait is FieldTextWait { Text: 3967 });
        Assert.Null(council.QueryFieldGuidance());
        Complete(council);
        Assert.Contains(982, council.Current.Story.Flags);
        Expect(council, "visit-royal-chamber", null, "royal-chamber");

        var s = At(19, 26, 30, 3, 982);
        Expect(s, "visit-royal-chamber", null, "royal-chamber");
        Accept(s, new Move(South));
        Complete(s);
        Assert.Equal(new MapId("map-3"), s.Current.Exploration!.Map);
        Expect(s, "visit-royal-chamber", null, "royal-chamber");

        var chamber = At(20, 25, 50, 0, 982);
        Expect(chamber, "visit-royal-chamber", null, "royal-chamber");
        Accept(chamber, new Move(East));
        Complete(chamber, until: x => x.Story.Wait is FieldTextWait { Text: 4009 });
        Assert.Null(chamber.QueryFieldGuidance());
        Complete(chamber);
        Assert.Contains(983, chamber.Current.Story.Flags);
        Assert.DoesNotContain(984, chamber.Current.Story.Flags);
        Expect(chamber, "visit-royal-chamber", null, "royal-chamber");
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void TheMinisterCanDiscloseTheOptionalDetailEarlyAndTheBedsideChoiceOwnsInput()
    {
        var s = At(20, 27, 53, 1);
        Expect(s, "visit-epilogue-granseal", null, "granseal");
        Accept(s, new Move(North));
        Complete(s, until: x => x.Story.Wait is FieldTextWait { Text: 4012 });
        Assert.Null(s.QueryFieldGuidance());
        Assert.DoesNotContain(984, s.Current.Story.Flags);
        Complete(s);
        Assert.Contains(984, s.Current.Story.Flags);
        Assert.Empty(s.Current.Story.Flags.Intersect([981, 982, 983]));
        Expect(s, "visit-royal-chamber", "minister-bedside-hint", "royal-chamber");

        var bedside = At(20, 19, 53, 1, 984);
        foreach (bool cancel in new[] { false, true })
        {
            Expect(bedside, "visit-royal-chamber", "minister-bedside-hint", "royal-chamber");
            Accept(bedside, new Move(North));
            Complete(bedside, until: x => x.Story.Wait is FieldTextWait { Text: 4014 });
            Assert.Null(bedside.QueryFieldGuidance());
            Choose(bedside, false, cancel);
            Complete(bedside);
            Accept(bedside, new Move(South));
            Complete(bedside);
            Assert.Equal(new MapPosition(19, 53), bedside.Current.Exploration!.PlayerEntity.Position);
        }
        Expect(bedside, "visit-royal-chamber", "minister-bedside-hint", "royal-chamber");
        Accept(bedside, new Move(North));
        Choose(bedside, true);
        Assert.False(bedside.Current.HasOrdinaryFieldTime);
        Assert.Null(bedside.QueryFieldGuidance());
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void WitchEndAndTheConnectedBonusTerminalNeverOfferAFieldTask()
    {
        var world = Selected.Value;
        var map = world.Definition.Exploration!.Maps[new("map-20")];
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(19, 53), 1, 32,
            [.. Party, 984], world.Start.Party, entryProgram: new("witchend", 0),
            display: new(3, map.BasePalette!, new(0, 0), FullFadeVisibility.Black),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56"));
        var s = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;

        for (int step = 0; step < 500 && s.Current.Story.Ending?.Phase != EndingPhase.BlackDraw; step++)
        {
            var current = s.Current;
            Assert.Null(s.QueryFieldGuidance());
            var wait = current.Story.Wait!;
            var token = wait.Token;
            SessionCommand delivery = wait switch
            {
                EndingServiceWait when current.Story.Ending!.AwaitDraw =>
                    new SubmitEndingDraw(token, current.Story.Ending.Phase),
                EndingServiceWait when current.Story.Ending!.Phase == EndingPhase.Completion =>
                    new DeliverEndingCompletion(token, CompletionResult.Confirmed),
                FieldTextWait { Revealed: false } => new CompleteTextReveal(token),
                FieldTextWait when current.CanWaitForText => new Acknowledge(token),
                PresentationWait cue => new CompletePresentation(token, cue.Cue.Kind),
                _ => new AdvanceSimulation(token, 600),
            };
            Accept(s, delivery);
        }
        Assert.Equal(EndingPhase.BlackDraw, s.Current.Story.Ending!.Phase);
        Assert.Null(s.QueryFieldGuidance());
        Accept(s, new SubmitEndingDraw(s.Current.Story.Wait!.Token, EndingPhase.BlackDraw));
        Complete(s, until: x => x.CanDebugWinBattle);
        Assert.Equal("battle-0", s.Current.Battle.Definition.Encounter);
        Assert.Null(s.QueryFieldGuidance());
        Accept(s, new DebugWinBattle());
        Complete(s, until: x => x.StopReason == SessionStopReason.BattleEnded);
        Assert.NotNull(s.Current.BattleResult);
        Assert.Null(s.QueryFieldGuidance());
    }
}
