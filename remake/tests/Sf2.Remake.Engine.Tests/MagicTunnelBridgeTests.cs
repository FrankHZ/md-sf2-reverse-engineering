using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MagicTunnelAccessTests;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class MagicTunnelBridgeTests
{
    private const string Bundle = "SF2_PRIVATE_MAGIC_TUNNEL_BRIDGE";
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(() => Battle42OutcomeTests.ReadWorld(Bundle).World);

    [PrivateInputFact(Bundle)]
    public void WalkingAcrossTheBridgeTriggersTheOtherEndAndClosingBlocksTheReturn()
    {
        var s = StartAt(Candidate.Value, 50, new(27, 7), NorthFlags, 1, 56);
        Step(s, North, 4);
        At(s, 63, 8, 51, 0);
        Step(s, East, 6);
        var original = At(s, 63, 14, 55, 0).Layout;
        Toggle(s, East, opening: true);
        var open = At(s, 63, 15, 55, 0);
        s = ColdRestore(s);
        Assert.Contains(256, s.Current.Story.Flags);
        Assert.Equal(open.Layout.Words, s.Current.Exploration!.Layout.Words);

        // The CURRENT pair is in a disconnected pocket. Exercise its transfer boundary directly.
        var warp = open.Definition.Events.Single(e => e.X == 37 && e.Y == 40);
        var kept = MapTransfer.Apply(s.Definition, s.Current, warp.DestinationMap!, warp.Destination!,
            warp.Facing, warp.LoadMode, s.Current.Story, [], s.Rules);
        Assert.Contains(256, kept.Story.Flags);
        Assert.Same(s.Current.Exploration.Layout, kept.Exploration!.Layout);

        Step(s, North, 7);
        At(s, 63, 15, 48, 1);
        Step(s, West, 2);
        Step(s, North, 5);
        At(s, 63, 13, 43, 1);
        Toggle(s, North, opening: false);
        Assert.Equal(original.Words, At(s, 63, 13, 42, 1).Layout.Words);
        s = ColdRestore(s);
        Step(s, South);
        At(s, 63, 13, 42, 3);
        Step(s, North);
        At(s, 63, 13, 41, 1);
        Step(s, South);
        Assert.Contains(256, s.Current.Story.Flags);
        Step(s, South, 6);
        Step(s, East, 2);
        Step(s, South, 7);
        Assert.DoesNotContain(256, s.Current.Story.Flags);
        Assert.Equal(original.Words, At(s, 63, 15, 55, 3).Layout.Words);

        Step(s, West);
        Step(s, East);
        Assert.Contains(256, s.Current.Story.Flags);
        Step(s, West, 7);
        At(s, 50, 27, 3, 3);
        Assert.DoesNotContain(256, s.Current.Story.Flags);
        Step(s, South);
        Step(s, North);
        Assert.Equal(original.Words, At(s, 63, 8, 51, 0).Layout.Words);
    }

    private static void Toggle(GameSession s, ExplorationDirection move, bool opening)
    {
        var before = s.Current.Exploration!.Layout;
        var request = Assert.IsType<EntityWait>(Accept(s, new Move(move)).Snapshot.Story.Wait);
        Assert.Equal(move, request.PendingMove);
        Assert.Same(before, s.Current.Exploration!.Layout);
        Complete(s, until: state => state.Story.EventCaller is ZoneEventContext || state.CanWaitAtInput);
        Assert.IsType<ZoneEntityActions>(s.Current.Exploration!.PlayerEntity.ActionSource);
        Assert.True(s.Current.Exploration.PlayerEntity.Motion.IsMoving);
        int[] waits = opening ? [20, 18, 16, 14, 12, 10, 8, 6, 5, 4, 3, 2, 1, 1] : [30, 25, 20, 15, 10, 5, 1];
        for (int i = 0; i < waits.Length; i++)
        {
            var layout = s.Current.Exploration!.Layout;
            int edits = layout.Words.Zip(before.Words).Count(pair => pair.First != pair.Second);
            Assert.Equal((i + 1) * (opening ? 1 : 2), edits);
            Assert.Equal(opening ? before[16, 54] : before[12, 43], layout[13, 43]);
            Assert.Equal(opening && i < waits.Length - 1 ? before[15, 54] :
                opening ? before[16, 54] : before[16, 53], layout[15, 54]);
            if (opening)
            {
                var sound = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
                Assert.Equal(PresentationCueKind.Sound, sound.Cue.Kind);
                Assert.Equal("SFX_DOOR_OPEN_HIGH_PITCH", sound.Cue.Resource);
                if (i == 0)
                {
                    var audio = s.Definition.Exploration!.Visuals!.Audio;
                    var music = audio[s.Current.Story.Music!.Cue];
                    Assert.Equal((35, 0xBD), (music.Command, music.TimerB));
                    string cue = ExplorationAudio.SelectCue(audio, 78, music.TimerB);
                    Assert.Equal($"{sound.Cue.Resource}_TIMER_CB", cue);
                    Assert.Null(audio[cue].LoopBegin);
                    Assert.True(audio[cue].SampleFrames > 0);
                    Busy(s);
                }
                Accept(s, new CompletePresentation(sound.Token, sound.Cue.Kind));
            }
            var wait = Assert.IsType<TickWait>(s.Current.Story.Wait);
            Assert.Equal(waits[i], wait.Remaining);
            Assert.Equal(!opening, s.Current.Story.Flags.Contains(256));
            if (i == 0) Busy(s);
            Complete(s, until: state => state.Story.Wait?.Token != wait.Token);
        }
        Assert.IsType<ZoneArrivalWait>(s.Current.Story.Wait);
        Assert.True(Assert.IsType<ZoneEventContext>(s.Current.Story.EventCaller).Returning);
        Assert.Equal(opening, s.Current.Story.Flags.Contains(256));
        Busy(s);
        Complete(s);
        Assert.Null(s.Current.Story.EventCaller);
    }

    private static void Busy(GameSession s)
    {
        var before = s.Current;
        Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
        Assert.Equal("program-owns-control", Send(s, new Move(West)).Failure?.Code);
        Assert.Same(before, s.Current);
    }

    [PrivateInputFact(Bundle)]
    public void RestoredFlagChoosesTheScriptWhileWorkingWordsDecidePassage()
    {
        var s = ColdRestore(StartAt(Candidate.Value, 63, new(13, 41), [.. NorthFlags, 29], 3, 56));
        var saved = SettledFieldSnapshotTests.Capture(s.Definition, s.Current);
        Assert.Empty(saved.Visit.Layout);
        var mismatch = saved with
        {
            Registers = saved.Registers with { Flags = saved.Registers.Flags.Append(256).Order().ToArray() },
            Visit = saved.Visit with
            {
                Layout = [new(43 * WorkingMapLayout.ColumnCount + 12, 0x001B),
                    new(53 * WorkingMapLayout.ColumnCount + 16, 0xC001)]
            }
        };
        s = Assert.IsType<SessionStarted>(GameSession.RestoreField(s.Definition, new(mismatch), s.Rules)).Session;
        Assert.Contains(256, s.Current.Story.Flags);
        Assert.Equal(0xC000, s.Current.Exploration!.Layout[15, 54]);
        Step(s, South);
        Assert.DoesNotContain(256, s.Current.Story.Flags);
        var closed = s.Current.Exploration!;
        Assert.Equal(new MapPosition(13, 42), closed.PlayerEntity.Position);
        Assert.Equal("ms-map63-flag29", closed.Definition.Body.Setup!.Value);
        Assert.Equal(0xC001, closed.Layout[15, 54]);
        Assert.Equal(0xC001, closed.Layout[13, 44]);
        // The clear flag does not close a passable word copied from the restored source.
        Step(s, South);
        Assert.Equal(new MapPosition(13, 43), s.Current.Exploration!.PlayerEntity.Position);
        Step(s, South);
        Assert.Equal(new MapPosition(13, 43), s.Current.Exploration!.PlayerEntity.Position);
    }
}
