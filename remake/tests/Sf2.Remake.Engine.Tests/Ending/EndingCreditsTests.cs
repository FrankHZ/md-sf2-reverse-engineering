using System.Text.Json.Nodes;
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

public sealed class EndingCreditsTests
{
    private const string Bundle = "SF2_PRIVATE_ENDING_CREDITS_WORLD";
    private const PresentationCueKind Credits = PresentationCueKind.EndingCredits;
    private static EndingCreditsWait Wait(GameSession s) => Assert.IsType<EndingCreditsWait>(s.Current.Story.Wait);

    private static GameSession Authored(bool shortStaff = false, bool empty = false)
    {
        var doc = Document("ending-credits");
        if (shortStaff)
        {
            var credits = doc["world"]!["presentation"]!["endingCredits"]!;
            var stream = Convert.FromBase64String((string)credits["staff"]!);
            // First text record (5 bytes), then seven 3-byte records.
            credits["staff"] = Convert.ToBase64String([.. stream.Take(26), 255]);
        }
        var read = Reader(doc).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var world = (ExplorationReadAccepted)read;
        var start = world.Start;
        var party = start.Party.WithResources(start.Party.Actors.Select(a => a.Actor.Value == "guard-a"
            ? a with { Progress = new(1, 12, 0, 11, 6, 3, [], null, 12) } : a), start.Party.Gold);
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, new ExplorationStartInput(
            start.Map, start.Player, start.Position, start.Facing, start.Speed, empty ? [] : start.Flags, party,
            start.EntryProgram, display: start.Display)));
        Assert.Null(opened.Result.Failure);
        return opened.Session;
    }

    private static WaitToken Mount(GameSession s)
    {
        var mount = Wait(s);
        Assert.Equal((EndingCreditsPhase.AwaitMount, -7), (mount.Phase, mount.DisplayOffset));
        var cursor = s.Current.Story.Cursor;
        Assert.NotNull(Send(s, new AdvanceSimulation(mount.Token)).Failure);
        Assert.NotNull(Send(s, new CompletePresentation(mount.Token, PresentationCueKind.EndingKiss)).Failure);
        Assert.NotNull(Send(s, new CompleteSkippedEntryPresentation(mount.Token, Credits)).Failure);
        Assert.NotNull(s.Submit(new(Guid.NewGuid(), s.Current.Revision, null, new CompletePresentation(mount.Token, Credits))).Failure);
        Assert.NotNull(s.Submit(new(s.Current.SessionId, s.Current.Revision - 1, null, new CompletePresentation(mount.Token, Credits))).Failure);
        Accept(s, new CompletePresentation(mount.Token, Credits));
        var token = Wait(s).Token;
        Assert.NotEqual(mount.Token, token);
        Assert.NotNull(Send(s, new CompletePresentation(token, Credits)).Failure);
        Assert.NotNull(Send(s, new AdvanceSimulation(mount.Token)).Failure);
        Assert.NotNull(Send(s, new Move(ExplorationDirection.South)).Failure);
        Assert.NotNull(Send(s, new Acknowledge(token)).Failure);
        Assert.NotNull(Send(s, new PollChoice(token, ChoiceInput.Cancel)).Failure);
        Assert.NotNull(Send(s, new SkipBattleEntry()).Failure);
        Assert.False(s.Current.HasOrdinaryFieldTime);
        Assert.Equal(cursor, s.Current.Story.Cursor);
        return token;
    }

    private static void Return(GameSession s, ProgramLocation caller, string finale)
    {
        var wait = Wait(s);
        Assert.Equal((EndingCreditsPhase.AwaitRemoval, -7, -7), (wait.Phase, wait.DisplayOffset, wait.PortraitOffset));
        Assert.Equal(new ExplorationDisplay(5, new(0, 0), new(0, 0), FullFadeVisibility.Black), s.Current.Story.Display);
        Assert.NotNull(Send(s, new AdvanceSimulation(wait.Token)).Failure);
        var stopped = Send(s, new CompletePresentation(wait.Token, Credits));
        Assert.Equal("program-opcode", stopped.Failure?.Code);
        Assert.Contains("PlayIntroOrEndCutscene(-1)", stopped.Failure!.Field);
        Assert.Equal(new ProgramLocation(finale, 0), s.Current.Story.Cursor);
        Assert.Equal(caller with { Instruction = caller.Instruction + 1 }, Assert.Single(s.Current.Story.Callers));
        Assert.False(s.Current.CanWaitAtInput);
        Assert.NotNull(Send(s, new CompletePresentation(wait.Token, Credits)).Failure);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void StaffAndPortraitsJoinAtTheirLaterCompletion(bool shortStaff)
    {
        var s = Authored(shortStaff);
        var caller = Assert.Single(s.Current.Story.Callers);
        var party = s.Current.Exploration!.Party;
        uint seed = party.MainSeed;
        var token = Mount(s);
        var content = s.Definition.Exploration!.Visuals!.EndingCredits!;
        Assert.Equal(shortStaff ? 8 : 22, content.Staff.Count);
        Assert.Equal(1, content.FontIndices[('A' - 32) * 128 + 1]);
        Assert.Equal(2, content.FontIndices[('B' - 32) * 128 + 2]);
        Accept(s, new AdvanceSimulation(token, 4));
        Assert.Equal(-7, Wait(s).DisplayOffset);
        Accept(s, new AdvanceSimulation(token, 1));
        Assert.Equal(-6, Wait(s).DisplayOffset);
        Accept(s, new AdvanceSimulation(token, 36));
        Assert.Equal((EndingCreditsPhase.LeadIn, 0, 0), (Wait(s).Phase, Wait(s).StaffCursor, Wait(s).DisplayOffset));
        bool sawStaffFirst = false, sawPortraitsFirst = false, cleared = false;
        while (Wait(s).Phase != EndingCreditsPhase.TailHold)
        {
            var before = Wait(s);
            var step = Accept(s, new AdvanceSimulation(token));
            var after = Wait(s);
            bool even = (s.Current.Story.SimulationTick & 1) == 0;
            Assert.Equal(before.ForegroundV + (even && before.StaffCursor < content.Staff.Count ? 1 : 0), after.ForegroundV);
            if (after.StaffCursor != before.StaffCursor)
            {
                int slot = (((before.ForegroundV >> 3) + 28) & 31) / 2;
                Assert.Same(content.Staff[before.StaffCursor], after.Rows[slot]);
                if (before.StaffCursor == 16)
                {
                    Assert.Equal("A B", before.Rows[14]!.Text);
                    Assert.Equal(new CreditsLine(0, ""), after.Rows[14]);
                    cleared = true;
                }
            }
            if (after.MemberIndex != before.MemberIndex)
            {
                var portrait = after.MemberIndex == 0 ? new CreditsMember(0, 4, 0) : new CreditsMember(1, 12, 3);
                Assert.Equal(portrait, after.Portrait);
                var x = BattleRandom.NextMain(seed, 64); var y = BattleRandom.NextMain(x.After, 96);
                var draws = step.Observations.Where(o => o.Kind == "credits-portrait-rng").ToArray();
                Assert.Collection(draws, a => Assert.Equal((x.Before, x.After, (ushort?)64, x.Value),
                    (a.Before, a.After, a.RandomRange, a.RandomValue)), b => Assert.Equal((y.Before, y.After, (ushort?)96, y.Value),
                    (b.Before, b.After, b.RandomRange, b.RandomValue)));
                Assert.Equal(draws[0].Sequence + 1, draws[1].Sequence);
                Assert.Equal((128 + x.Value, -(32 + y.Value), -7), ((int)after.BackgroundH, (int)after.BackgroundV, after.PortraitOffset));
                seed = y.After;
            }
            else Assert.Equal(unchecked((short)(before.BackgroundH - (even ? 1 : 0))), after.BackgroundH);
            Assert.Equal(seed, s.Current.Exploration.Party.MainSeed);
            if (after.Phase == EndingCreditsPhase.PortraitIn && after.Age == 5) Assert.Equal(-6, after.PortraitOffset);
            if (after.Phase == EndingCreditsPhase.PortraitOut && after.Age == 5) Assert.Equal(-1, after.PortraitOffset);
            sawStaffFirst |= after.StaffCursor == content.Staff.Count && after.Phase == EndingCreditsPhase.PortraitIn;
            sawPortraitsFirst |= after.Phase == EndingCreditsPhase.WaitStaff;
        }
        Assert.Equal((shortStaff, !shortStaff, !shortStaff), (sawStaffFirst, sawPortraitsFirst, cleared));
        Assert.Equal(new[] { 0, 1 }, s.Current.Story.PartyLists!.Joined);
        Assert.Equal(new[] { 1 }, s.Current.Story.PartyLists.Reserve);
        Assert.Equal(0, party.Actors.Single(a => a.Actor.Value == "guard-a").Hp);
        Assert.Equal(party.Actors, s.Current.Exploration.Party.Actors);
        Accept(s, new AdvanceSimulation(token, 180));
        Assert.Equal(EndingCreditsPhase.ExitFade, Wait(s).Phase);
        Accept(s, new AdvanceSimulation(token, 5));
        Assert.Equal(-1, Wait(s).DisplayOffset);
        Accept(s, new AdvanceSimulation(token, 36 + 119));
        Assert.Equal((EndingCreditsPhase.BlackHold, 119), (Wait(s).Phase, Wait(s).Age));
        long tick = s.Current.Story.SimulationTick;
        Accept(s, new AdvanceSimulation(token, 600));
        Assert.Equal(tick + 1, s.Current.Story.SimulationTick);
        Assert.NotNull(Send(s, new CompletePresentation(token, Credits)).Failure);
        Return(s, caller, "finale");
    }

    [Fact]
    public void EmptyForceFailsBeforeUsingItsFirstSeed()
    {
        var s = Authored(empty: true);
        uint seed = s.Current.Exploration!.Party.MainSeed;
        var result = Send(s, new AdvanceSimulation(Mount(s), 161));
        Assert.Equal("credits-empty-force", result.Failure?.Code);
        Assert.Equal(seed, s.Current.Exploration.Party.MainSeed);
        Assert.Equal(new ProgramLocation("credits", 0), s.Current.Story.Cursor);
    }

    [Fact]
    public void AbsentClassPortraitFailsPackageAdmission()
    {
        var doc = Document("ending-credits");
        doc["world"]!["presentation"]!["portraits"]!.AsArray().RemoveAt(3);
        Assert.Equal("credits-portrait", Assert.IsType<ScenarioReadRejected>(Reader(doc).Read()).Failure.Code);
    }

    [Theory]
    [InlineData("!", "credits-encoding")]
    [InlineData("AkE=", "credits-text")]
    [InlineData("/wA=", "credits-terminator")]
    public void MalformedStaffCannotEnterTheService(string staff, string code)
    {
        var doc = Document("ending-credits");
        doc["world"]!["presentation"]!["endingCredits"]!["staff"] = staff;
        Assert.Equal(code, Assert.IsType<ScenarioReadRejected>(Reader(doc).Read()).Failure.Code);
    }

    [PrivateInputFact(Bundle)]
    public void BedsideYesReturnsFromTheCompletePrivateRollToTheFinale()
    {
        var (world, catalog) = Battle42OutcomeTests.ReadWorld(Bundle);
        var definition = world.Definition.Exploration!;
        var credits = definition.Visuals!.EndingCredits!;
        Assert.Equal((222, 90, 1168, 8192, 30, 5), (credits.Staff.Count, credits.Staff.Count(l => l.Column != 0),
            credits.Staff.Sum(l => l.Text.Length), credits.FontIndices.Count, credits.MemberPortraits.Count, credits.ClassPortraits.Count));
        Assert.Equal("zh-CN", catalog.Resolve(4014, definition, [], reflow: true).EffectiveLocale);
        var map = definition.Maps[new("map-20")];
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(19, 53), 1, 32,
            [0, 1, 2, 3, 4, 7, 8, 11, 28, 32, 39, 80, 89, 399, 543, 981, 982], world.Start.Party,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0);
        var s = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(s);
        Accept(s, new Move(ExplorationDirection.North));
        Complete(s, until: x => x.Story.Wait is ChoiceWait);
        Accept(s, new ChoiceHeldInput(s.Current.Story.Wait!.Token, false));
        Complete(s, until: x => x.CanWaitForChoice);
        Accept(s, new PollChoice(s.Current.Story.Wait!.Token, ChoiceInput.ConfirmC));
        Complete(s, until: x => x.Story.Wait is EndingKissWait);
        Accept(s, new CompletePresentation(s.Current.Story.Wait!.Token, PresentationCueKind.EndingKiss));
        while (s.Current.Story.Wait is EndingKissWait { Phase: EndingKissPhase.Running } picture)
            Accept(s, new AdvanceSimulation(picture.Token, 600));
        Accept(s, new CompletePresentation(s.Current.Story.Wait!.Token, PresentationCueKind.EndingKiss));
        var caller = Assert.Single(s.Current.Story.Callers);
        var token = Mount(s);
        long initial = s.Current.Story.SimulationTick;
        var music = s.Current.Story.Music!;
        while (Wait(s).Running) Accept(s, new AdvanceSimulation(token, 600));
        Assert.InRange(s.Current.Story.SimulationTick - initial, 7455, 7456);
        Assert.Equal(222, Wait(s).StaffCursor);
        Assert.Equal(start.Flags.Where(f => f < 30), Wait(s).Members.Select(m => m.Member));
        Assert.Equal(music.Generation, s.Current.Story.Music!.Generation);
        Assert.Equal("MUSIC_ENDING", music.Cue);
        Return(s, caller, "playintroorendcutscene-end");
        Assert.Equal(start.Flags.Order(), s.Current.Story.Flags.Order());
        Assert.Equal(start.Party.Actors, s.Current.Exploration!.Party.Actors);
    }
}
