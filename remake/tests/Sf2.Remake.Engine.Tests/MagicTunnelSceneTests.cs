using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MagicTunnelAccessTests;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class MagicTunnelSceneTests
{
    private const string Bundle = "SF2_PRIVATE_MAGIC_TUNNEL_SCENE";
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(() => Battle42OutcomeTests.ReadWorld(Bundle).World);
    private static readonly MapId Pipe = new("map-64");
    private static readonly EntityRef Resident = new("entity-29");

    [PrivateInputFact(Bundle)]
    public void PipeCannotHostFieldInputOrAVisit()
    {
        var world = Candidate.Value;
        var s = StartAt(world, 63, new(8, 6), NorthFlags, 3, 56);
        Assert.Equal("scene-only-map", Assert.IsType<SessionStartFailed>(GameSession.Start(world.Definition,
            new ExplorationStartInput(Pipe, new("entity-0"), new(5, 4), 1, 32, NorthFlags, world.Start.Party))).Failure.Code);
        Assert.Equal("scene-only-map", Assert.Throws<BattleRuleException>(() => MapTransfer.Apply(world.Definition,
            s.Current, Pipe, new(5, 4), 1, MapLoadMode.Rebuild, s.Current.Story, [], s.Rules)).Code);
        var saved = SettledFieldSnapshotTests.Capture(s.Definition, ColdRestore(s).Current);
        var invalid = saved with { Visit = saved.Visit with { Body = new(Pipe, null) } };
        Assert.Equal("scene-only-map", Assert.Throws<BattleRuleException>(() => invalid.Build(s.Definition, s.Rules)).Code);
    }

    [PrivateInputFact(Bundle)]
    public void BothDirectionsReturnToWalkingWithDifferentResidentPoses()
    {
        var s = StartAt(Candidate.Value, 66, new(40, 8), NorthFlags, 1, 56);
        Step(s, North, 18);
        Step(s, West, 9);
        At(s, 63, 8, 6, 2);
        Travel(s, South);
        s = ColdRestore(s);
        var resident = At(s, 63, 10, 21, 3).Entities[Resident];
        Assert.Equal(176, resident.Sprite);
        Assert.Equal(255, resident.Motion.AnimationCounter);
        Step(s, South);
        At(s, 63, 10, 22, 3);
        Travel(s, North);
        s = ColdRestore(s);
        resident = At(s, 63, 8, 7, 3).Entities[Resident];
        Assert.Equal(58, resident.Sprite); // Class sprite, without the init pose.
        Assert.NotEqual(255, resident.Motion.AnimationCounter);
        Step(s, North);
        At(s, 63, 8, 6, 1);
    }

    [PrivateInputFact(Bundle)]
    public void ReturningToTheHubReloadsTheBridgeWithoutClearingItsFlag()
    {
        var s = StartAt(Candidate.Value, 50, new(27, 7), [.. NorthFlags, 29], 1, 56);
        Step(s, North, 4);
        var original = s.Current.Exploration!.Layout;
        Step(s, East, 7);
        Step(s, North, 7);
        Step(s, West, 2);
        Step(s, North, 7);
        Step(s, South);
        Assert.Contains(256, s.Current.Story.Flags);
        Assert.NotEqual(original[13, 43], s.Current.Exploration!.Layout[13, 43]);
        Step(s, North, 7);
        Step(s, West);
        Step(s, North, 14);
        Step(s, West);
        At(s, 63, 11, 21, 2);
        Travel(s, West);
        s = ColdRestore(s);
        Assert.Equal(original.Words, At(s, 63, 8, 7, 3).Layout.Words);
        Assert.Contains(256, s.Current.Story.Flags);
        Step(s, North);
        Travel(s, South);
        s = ColdRestore(s);
        Assert.Contains(256, s.Current.Story.Flags);
        Assert.Equal(original.Words, At(s, 63, 10, 21, 3).Layout.Words);
        Step(s, South);
        Step(s, East);
        Step(s, South, 8);
        Step(s, East);
        Step(s, South, 6);
        Step(s, East);
        Step(s, South, 6);
        At(s, 63, 13, 42, 3);
        Assert.DoesNotContain(256, s.Current.Story.Flags);
        Step(s, South);
        At(s, 63, 13, 42, 3);
    }

    private static void Travel(GameSession s, ExplorationDirection direction)
    {
        var start = s.Current.Exploration!;
        var flags = s.Current.Story.Flags;
        var music = s.Current.Story.Music!;
        bool forward = direction == South;
        var destination = forward ? new MapPosition(10, 21) : new MapPosition(8, 7);
        var followers = start.AllEntities.Where(e => e.Origin is FollowerEntityOrigin).Select(e => e.Entity).ToArray();
        Assert.NotEmpty(followers);
        Accept(s, new Move(direction));
        Complete(s, until: state => state.Story.EventCaller is ZoneEventContext || state.CanWaitAtInput);
        var scroll = new List<int>();
        var fades = new List<PresentationCueKind>();
        int loads = 0, rebuilds = 0, flashes = 0;
        var delays = new List<int>();
        for (int n = 0; !s.Current.CanWaitAtInput && n < 100; n++)
        {
            var snapshot = s.Current;
            var field = snapshot.Exploration!;
            var story = snapshot.Story;
            var view = story.LogicalView!;
            var wait = story.Wait!;
            bool pipe = field.Map == Pipe;
            Assert.IsType<ZoneEventContext>(story.EventCaller);
            Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
            Assert.Equal("program-owns-control", Send(s, new Move(East)).Failure?.Code);
            Assert.Same(snapshot, s.Current);
            Assert.Equal((music.Cue, field.Map), (story.Music!.Cue, story.Music.Map));
            switch (wait)
            {
                case PresentationWait { Cue.Resource: "flash-white" }:
                    flashes++;
                    break;
                case FullFadeWait fade:
                    Assert.Equal(FullFadeColor.White, fade.Color);
                    fades.Add(fade.Kind);
                    break;
                case TickWait { Remaining: 1 }:
                    Assert.Equal(++loads == 1, pipe);
                    Assert.Equal(FullFadeVisibility.White, story.Display!.Visibility);
                    Assert.True(story.Display.Current.White);
                    Assert.Null(view.TargetSlot);
                    Assert.Equal(pipe ? (0, 0) : forward ? (5, 17) : (3, 3),
                        (view.AX.Position / 384, view.AY.Position / 384));
                    Assert.Equal(pipe ? start.Definition.Body : new FieldMapBody(Pipe, null),
                        Assert.IsType<MapPopulationSource>(field.PopulationSource).Body);
                    break;
                case EntitySetSpriteWait:
                    Assert.Equal(++rebuilds == 1, pipe);
                    Assert.Equal(pipe ? new MapPosition(5, 4) : destination, field.PlayerEntity.Position);
                    Assert.Equal(1, field.PlayerEntity.Motion.Facing);
                    Assert.Equal(followers, field.AllEntities.Where(e => e.Origin is FollowerEntityOrigin).Select(e => e.Entity));
                    Assert.Equal(!pipe && !flags.Contains(29), field.AllEntities.Any(e => e.Entity == Resident));
                    Assert.Equal(field.Definition.Body, Assert.IsType<MapPopulationSource>(field.PopulationSource).Body);
                    break;
                case TickWait tick when pipe:
                    delays.Add(tick.Remaining);
                    scroll.Add(view.Area.AutoscrollBY);
                    var facings = new HashSet<byte>();
                    Complete(s, until: state =>
                    {
                        if (state.Story.Wait?.Token != wait.Token) return true;
                        facings.Add(state.Exploration!.PlayerEntity.Motion.Facing);
                        return false;
                    });
                    if (tick.Remaining >= 20) Assert.Equal(4, facings.Count);
                    continue;
            }
            Complete(s, until: state => state.Story.Wait?.Token != wait.Token || state.CanWaitAtInput);
        }
        Assert.Equal((2, 2, 2), (loads, rebuilds, flashes));
        Assert.Equal(new[] { PresentationCueKind.FadeOut, PresentationCueKind.FadeIn,
            PresentationCueKind.FadeOut, PresentationCueKind.FadeIn }, fades);
        Assert.Equal(new[] { 30, 20, 20, 20, 20, 20, 20, 20, 20, 20, 30, 40, 2 }, delays);
        int sign = forward ? 1 : -1;
        Assert.Equal(Enumerable.Range(0, 11).Select(i => sign * (87 + 4 * i)).Append(sign * 127).Append(0), scroll);
        // Up at allocation, then rotation continues through the arrival waits.
        var hub = At(s, 63, destination.X, destination.Y, 3);
        Assert.Equal(flags.Contains(29) ? "ms-map63-flag29" : "ms-map63", hub.Definition.Body.Setup!.Value);
        Assert.Equal(0, s.Current.Story.LogicalView!.Area.AutoscrollBY);
        Assert.Equal(hub.PlayerEntity.Slot, s.Current.Story.LogicalView.TargetSlot);
        Assert.Null(s.Current.Story.EventCaller);
        Assert.Null(hub.PlayerEntity.Actions);
        Assert.Equal(flags, s.Current.Story.Flags);
        Assert.Equal(start.Party.Gold, hub.Party.Gold);
        Assert.Same(start.Party.ItemCustody, hub.Party.ItemCustody);
    }
}
