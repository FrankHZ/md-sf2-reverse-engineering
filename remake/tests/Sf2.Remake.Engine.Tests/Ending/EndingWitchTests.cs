using System.Text.Json;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class EndingWitchTests
{
    private const string Bundle = "SF2_PRIVATE_ENDING_WITCH_WORLD";

    [Fact]
    public void CompletedBonusRowPublishesItsAreaAndKeepsSuspendWithoutUnlocking()
    {
        var session = Start("ending-finale");
        var before = session.Current;
        var story = before.Story.Copy(new("endgame", 10), flags: [88, 500],
            ending: new(3, EndingPhase.Removed), continuation: ProgramContinuation.Ending);
        var result = EndingWitchRunner.RequestBonus(session.Definition, session.Rules, before.WithStory(story), new(63, 0, 12, 32, 36), new(4), []);
        Assert.Equal(SessionStopReason.Unsupported, result.StopReason);
        Assert.Equal(new BonusBattleRequested(new(4), 63, 0, 0, 12, 32, 36, true, BonusReturn.ResetAfterBonus),
            result.Snapshot.Story.Wait);
        Assert.Equal(new[] { 88, 500 }, result.Snapshot.Story.Flags);
        Assert.Empty(result.Snapshot.Exploration!.Aliases);
        Assert.Same(before.Exploration!.Party, result.Snapshot.Exploration.Party);
    }

    [Theory]
    [InlineData(CompletionResult.Invalid)]
    [InlineData(CompletionResult.Uncertain)]
    public void FailedPublicationRetainsWhiteAndCursorUntilConfirmed(CompletionResult result)
    {
        var session = Start("ending-finale");
        var cursor = new ProgramLocation("endgame", 0);
        var wait = new EndingServiceWait(new(6));
        var white = new EndingWitchState(3, EndingPhase.Completion) { FirstOffset = 7, SecondOffset = 7, Form = EndingForm.Old };
        var story = session.Current.Story.Copy(cursor, wait, ending: white);
        var response = EndingWitchRunner.CompletionDelivered(story, result);
        Assert.Same(wait, response.Wait);
        Assert.Equal(cursor, response.Cursor);
        Assert.Equal(white with { Completion = result }, response.Ending);
        var stale = ExplorationDispatcher.Submit(session.Definition, session.Current.WithStory(response),
            new DeliverEndingCompletion(new(5), CompletionResult.Confirmed));
        Assert.Equal("stale-ending-completion", stale.Failure!.Code);
        var recovered = EndingWitchRunner.CompletionDelivered(response, CompletionResult.Confirmed);
        Assert.Null(recovered.Wait);
        Assert.Equal(new ProgramLocation("endgame", 1), recovered.Cursor);
        Assert.Equal(CompletionResult.Confirmed, recovered.Ending!.Completion);
    }

    [PrivateInputFact(Bundle)]
    public void ControlledMapLoadStillUsesItsBasePalette()
    {
        var admitted = Assert.IsType<ExplorationReadAccepted>(ReadControlled(null));
        Assert.Null(admitted.Start.EntryProgram);
        Assert.Equal(FullFadeVisibility.BaseRestored, admitted.Start.Display!.Visibility);
        Assert.Equal(admitted.Start.Display.Base, admitted.Start.Display.Current);
    }

    [PrivateInputFact(Bundle)]
    public void ControlledCampaignRejectsAnOrdinaryProgramEntry()
    {
        var rejected = Assert.IsType<ScenarioReadRejected>(ReadControlled("endcutscene"));
        Assert.Equal("campaign-start-map-load", rejected.Failure.Code);
    }

    private static ScenarioReadResult ReadControlled(string? program)
    {
        string root = PrivateInputFactAttribute.RequireInput(Bundle);
        string input = Path.GetTempFileName();
        try
        {
            string Role(string key) => Path.Combine(root, "opening-inputs", "SF2_PRIVATE_" + key + ".json");
            var start = JsonSerializer.SerializeToNode(new { map = "map-20", player = "entity-0", position = new { x = 19, y = 53 },
                facing = 1, speed = 32, flags = new[] { 0, 32, 543 }, textSettings = new { messageSpeed = 2, mouthControl = 0, viewSpeed = 0 } })!;
            if (program is not null)
            {
                start["program"] = JsonSerializer.SerializeToNode(new { program, instruction = 0 });
                start["display"] = JsonSerializer.SerializeToNode(new
                {
                    period = 3,
                    @base = new { color2 = 0xe84, color3 = 0x024 },
                    current = new { color2 = 0, color3 = 0 },
                    visibility = "black",
                });
            }
            File.WriteAllText(input, JsonSerializer.Serialize(new { formatVersion = 1, controlledBoundary = "Controlled campaign entry", start }));
            return PrivateExplorationReader.CampaignStart(Path.Combine(root, "world.json"), input, Role("BATTLE01_DATA"),
                Role("BATTLE01_SCENE"), Role("BATTLE01_TERRAIN"), Role("STATIC_DATA"), Role("ENEMY_DATA"), Role("ENEMY_GOLD"),
                Path.Combine(root, "main-scenes.json")).Read();
        }
        finally { File.Delete(input); }
    }

    [PrivateInputFact(Bundle)]
    public void BedsideYesReturnsThroughCastleAndWitchToBonusRequest()
    {
        var (world, catalog) = Battle42OutcomeTests.ReadWorld(Bundle);
        var def = world.Definition.Exploration!;
        var map = def.Maps[new("map-20")];
        var carried = world.Start.Party;
        var party = new BattleStartInput(carried.Encounter, carried.Actors, carried.MainSeed, carried.ThinkingSeed,
            61, carried.NewBattle, carried.ActiveAllies, itemCustody: new([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 1, 2, 3, 4, 7, 8, 10, 11, 28, 32, 39, 67, 80, 89, 399, 543, 981, 982];
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(19, 53), 1, 32, flags, party,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56"))
            { Names = new Dictionary<string,string> { ["ally-0"] = "Nova" } };
        var s = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(s);
        Accept(s, new Move(ExplorationDirection.North));
        Complete(s, until: c => c.Story.Wait is ChoiceWait);
        Accept(s, new ChoiceHeldInput(s.Current.Story.Wait!.Token, false));
        Complete(s, until: c => c.CanWaitForChoice);
        Accept(s, new PollChoice(s.Current.Story.Wait!.Token, ChoiceInput.ConfirmC));
        Complete(s, until: c => c.Story.Wait is EndingKissWait);
        void CreditsOrKiss(PresentationCueKind kind)
        {
            Accept(s, new CompletePresentation(s.Current.Story.Wait!.Token, kind));
            while (s.Current.Story.Wait is EndingKissWait { Phase: EndingKissPhase.Running } or EndingCreditsWait { Running: true })
                Accept(s, new AdvanceSimulation(s.Current.Story.Wait.Token, 600));
            Accept(s, new CompletePresentation(s.Current.Story.Wait!.Token, kind));
        }
        CreditsOrKiss(PresentationCueKind.EndingKiss);
        CreditsOrKiss(PresentationCueKind.EndingCredits);
        Complete(s, until: c => c.Story.Ending is not null);
        Assert.Empty(s.Current.Story.Callers);
        Assert.Equal("MUSIC_PIANO_THEME", s.Current.Story.Music!.Cue);
        var entry = s.Current;
        EndingWitchState State() => s.Current.Story.Ending!;
        WaitToken Token() => s.Current.Story.Wait!.Token;
        void Ticks(int count) => Accept(s, new AdvanceSimulation(Token(), count));
        void Draw(EndingPhase phase)
        {
            Assert.Equal(phase, State().Phase);
            Accept(s, new SubmitEndingDraw(Token(), phase));
        }
        void Speech(int id)
        {
            var text = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
            Assert.Equal(id, text.Text);
            var translated = catalog.Resolve(text, def, reflow: true);
            Assert.Equal("zh-CN", translated.EffectiveLocale);
            if (id == 239)
            {
                Assert.Contains("Nova", translated.Text);
                Assert.Contains("Nova", text.Projection);
            }
            Accept(s, new CompleteTextReveal(Token()));
            int delays = 0;
            while (s.Current.Story.Wait is FieldTextWait field && !field.LogicalDone)
            {
                if (field.AutomaticDelay && field.Remaining == 119) delays++;
                Ticks(1);
            }
            if (id != 465) Assert.Equal(id == 238 ? 6 : 5, delays);
        }
        Ticks(60);
        Draw(EndingPhase.MountOld);
        Ticks(600);
        Speech(238);
        Ticks(600); // close
        Ticks(600);
        Assert.Equal(CompletionResult.Pending, State().Completion);
        Draw(EndingPhase.WhiteDraw);
        Assert.Equal(new ProgramLocation("endgame", 0), s.Current.Story.Cursor);
        Assert.Equal(EndingPhase.Completion, State().Phase);
        Assert.NotNull(Send(s, new AdvanceSimulation(Token())).Failure);
        Accept(s, new DeliverEndingCompletion(Token(), CompletionResult.Confirmed));
        Draw(EndingPhase.MountRestored);
        Ticks(600);
        Speech(239);
        Ticks(600);
        Ticks(90);
        Ticks(60);
        Assert.Equal((-7, 0, 0), (State().FirstOffset, State().SecondOffset, State().ForegroundV));
        Ticks(30);
        Assert.Equal(-30, State().ForegroundV);
        Ticks(60);
        Assert.Equal((-7, -7, -90), (State().FirstOffset, State().SecondOffset, State().ForegroundV));
        Draw(EndingPhase.MountJewels);
        Ticks(120);
        for (int i = 0; i < 7; i++)
        {
            Assert.Equal((i, 0, -7), (State().Jewel, State().FirstOffset, State().SecondOffset));
            Draw(EndingPhase.PatchDraw);
            Ticks(4);
        }
        Ticks(120);
        Ticks(300);
        Assert.Equal(PresentationCueKind.SoundFade, Assert.IsType<PresentationWait>(s.Current.Story.Wait).Cue.Kind);
        Accept(s, new CompletePresentation(Token(), PresentationCueKind.SoundFade));
        for (int i = 0; i < 17; i++) Ticks(600);
        Ticks(599);
        Assert.Equal((EndingPhase.LongHold, 10799), (State().Phase, State().Age));
        Assert.NotNull(Send(s, new Move(ExplorationDirection.South)).Failure);
        Assert.False(DialogueSegmentSkip.Eligible(s.Current));
        Ticks(1);
        Speech(465);
        Assert.True(s.Current.CanWaitForText);
        Accept(s, new Acknowledge(Token()));
        Ticks(600);
        Ticks(600);
        Assert.Equal(EndingPhase.BlackDraw, State().Phase);
        var final = Send(s, new SubmitEndingDraw(Token(), State().Phase));
        Assert.Equal("bonus-battle-execution", final.Failure!.Code);
        var bonus = Assert.IsType<BonusBattleRequested>(s.Current.Story.Wait);
        Assert.Equal((63, 0, 0, 12, 32, 36, false, BonusReturn.ResetAfterBonus),
            (bonus.Map, bonus.Battle, bonus.X, bonus.Y, bonus.Width, bonus.Height, bonus.SuspendFlag, bonus.Return));
        Assert.Equal(entry.Story.Flags.Append(400).Order(), s.Current.Story.Flags);
        Assert.Equal(entry.Story.EgressMap, s.Current.Story.EgressMap);
        Assert.Equal(entry.Exploration!.Party.Actors, s.Current.Exploration!.Party.Actors);
        Assert.Equal(entry.Exploration.Party.ItemCustody, s.Current.Exploration.Party.ItemCustody);
        Assert.Equal(entry.Exploration.Party.Gold, s.Current.Exploration.Party.Gold);
        Assert.Empty(s.Current.Exploration.AllEntities);
    }
}
