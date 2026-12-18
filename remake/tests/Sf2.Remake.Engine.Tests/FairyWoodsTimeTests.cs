using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Persistence;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class FairyWoodsTimeTests
{
    [Fact]
    public void DisplayedSecondsDecideTheRecordAndOnlyTheBestCarriesToRetry()
    {
        var first = new FairyWoodsTrial(179).Finish(true);
        Assert.Equal(new FairyWoodsTrial(null, 2, 2, true), first);
        var retry = first.Start();
        Assert.Equal(new FairyWoodsTrial(0, 2), retry);
        Assert.Equal(new FairyWoodsTrial(null, 2, 2), (retry with { Steps = 120 }).Finish(true));
        Assert.Equal(new FairyWoodsTrial(null, 2, 3), (retry with { Steps = 180 }).Finish(true));
        Assert.Equal(new FairyWoodsTrial(null, 1, 1, true), (retry with { Steps = 119 }).Finish(true));
        Assert.Equal(new FairyWoodsTrial(null, 2), retry.Finish(true));
    }

    [Fact]
    public void OtherBattlesCarryTheRecordWithoutStartingAClock()
    {
        var (definition, current) = BattleSaveFixture.Create();
        var story = current.Story.Copy(null, fairyWoods: new(BestSeconds: 65));
        var saved = BattleSaveFixture.Capture(definition, current.WithStory(story));
        var record = new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, saved);
        var read = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(record), 1);
        var session = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, read, RuleCompositions.Sf2())).Session;
        session.AdvanceFairyWoodsClock();
        Assert.Equal(story.FairyWoods, session.Current.Story.FairyWoods);
        var invalid = saved with { Story = saved.Story with { FairyWoodsSteps = 1 } };
        Assert.IsType<SessionStartFailed>(GameSession.RestoreBattle(definition, invalid, RuleCompositions.Sf2()));
    }

    [Theory]
    [InlineData(null, 9)]
    [InlineData(100, 19)]
    public void LegacySaveHasNoClockAndDebugCannotSetBest(int? steps, int version)
    {
        var (definition, current) = BattleSaveFixture.Create(encounterId: "battle-44");
        var story = current.Story.Copy(null, fairyWoods: new(steps));
        var saved = BattleSaveFixture.Capture(definition, current.WithStory(story));
        var record = new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, saved);
        var read = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(record), 1);
        Assert.Equal(version, read.FormatVersion);
        var session = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, read, RuleCompositions.Sf2())).Session;
        session.AdvanceFairyWoodsClock();
        Assert.Equal(steps + 1, session.Current.Story.FairyWoods.Steps);
        var result = EngineTestContent.Send(session, new DebugWinBattle());
        Assert.Null(result.Failure);
        Assert.Equal(default, result.Snapshot.Story.FairyWoods);
    }
}
