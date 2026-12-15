using System.Text.Json.Nodes;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class EndingKissTests
{
    private const string Bundle = "SF2_PRIVATE_ENDING_KISS_WORLD";
    private const PresentationCueKind Kiss = PresentationCueKind.EndingKiss;

    private static GameSession Authored(int hp = 95, Action<JsonNode>? change = null)
    {
        var document = Document("ending-kiss");
        document["battle"]!["start"]!["actors"]![0]!["hp"] = hp;
        change?.Invoke(document);
        var read = Reader(document).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var world = (ExplorationReadAccepted)read;
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, world.Start));
        Assert.Null(opened.Result.Failure);
        Complete(opened.Session);
        return opened.Session;
    }

    private static void Ask(GameSession s)
    {
        Accept(s, new Move(North));
        Complete(s, until: x => x.Story.Wait is FieldTextWait { Text: 4014 });
        Assert.Null(Assert.IsType<OpenTextWindow>(s.Current.Story.TextWindow).Speaker);
        Assert.Null(s.Current.Story.Speaker);
        Assert.IsType<ClosedPortraitWindow>(s.Current.Story.PortraitWindow);
        Assert.IsType<ZoneEventContext>(s.Current.Story.EventCaller);
        Complete(s, until: x => x.Story.Wait is ChoiceWait);
        var token = s.Current.Story.Wait!.Token;
        Accept(s, new ChoiceHeldInput(token, false));
        Complete(s, until: x => x.CanWaitForChoice);
        Assert.True(Assert.IsType<ChoiceWait>(s.Current.Story.Wait).Work!.Yes);
    }

    private static void DeclineAndReturn(GameSession s, bool cancel)
    {
        var start = s.Current;
        var music = start.Story.Music!;
        Assert.Equal("MUSIC_TOWN", music.Cue);
        Ask(s);
        var token = s.Current.Story.Wait!.Token;
        if (!cancel) Accept(s, new PollChoice(token, ChoiceInput.Right));
        Accept(s, new PollChoice(token, cancel ? ChoiceInput.Cancel : ChoiceInput.ConfirmC));
        Complete(s, until: x => x.Story.Wait is PresentationWait { Cue.Resource: "MUSIC_STOP" });
        var stop = s.Current.Story.Music!;
        Assert.True(stop.Generation > music.Generation);
        Assert.Equal(music.Cue, stop.Previous[0]);
        Complete(s);
        var town = s.Current.Story.Music!;
        Assert.True(town.Generation > stop.Generation);
        Assert.Equal("MUSIC_TOWN", town.Cue);
        Assert.Equal(new[] { "MUSIC_STOP", "MUSIC_TOWN" }, town.Previous.Take(2));
        Assert.Null(s.Current.Story.EventCaller);
        Accept(s, new Move(South));
        Complete(s);
        Assert.Equal(start.Exploration!.PlayerEntity.Position, s.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(start.Exploration.Party.Actors, s.Current.Exploration.Party.Actors);
        Assert.Equal(start.Story.Flags.Order(), s.Current.Story.Flags.Order());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RefusalRestoresTownAndRearmsAnOrdinaryCrossing(bool cancel)
    {
        var s = Authored();
        DeclineAndReturn(s, cancel);
        Assert.Contains(89, s.Current.Story.Flags);
        Assert.Empty(s.Current.Story.Flags.Intersect(new[] { 983, 984 }));
        Ask(s);
    }

    private static void Yes(GameSession s) =>
        Accept(s, new PollChoice(s.Current.Story.Wait!.Token, ChoiceInput.ConfirmC));

    [Theory]
    [InlineData(95, "guarded", true)]
    [InlineData(0, "guarded", false)]
    [InlineData(0, "npc-alias", true)]
    [InlineData(0, "legacy-ally", true)]
    public void ApproachReadsPartyHpBeforeResolvingTheFieldSlot(int hp, string target, bool writes)
    {
        var s = Authored(hp, doc =>
        {
            if (target == "guarded") return;
            var approach = doc["world"]!["programs"]![3]!["instructions"]!.AsArray();
            foreach (var row in approach.Where(row => row!["aliveGuard"] is not null))
            {
                row!.AsObject().Remove("aliveGuard");
                if (target == "npc-alias") row["entity"] = "entity-128";
            }
        });
        if (target == "npc-alias") Assert.Equal(s.Current.Exploration!.PlayerEntity.Slot, s.Current.Exploration.Aliases[new("entity-128")]);
        Ask(s);
        var before = s.Current.Exploration!.PlayerEntity;
        Assert.NotEqual((byte)0, before.Motion.Facing);
        Yes(s);
        Complete(s, until: x => x.Story.Cursor?.Program == "approach" && x.Story.Wait is EntitySpriteWait or TickWait);
        var faced = s.Current.Exploration!.PlayerEntity;
        Assert.Null(s.Current.Story.LogicalView!.TargetSlot);
        Assert.Equal(writes ? (byte)0 : before.Motion.Facing, faced.Motion.Facing);
        Assert.Equal(before.SpriteRequest + (writes ? 1 : 0), faced.SpriteRequest);
        Assert.Equal(writes, s.Current.Story.Wait is EntitySpriteWait);
        Complete(s, until: x => x.Story.Wait is PresentationWait { Cue.Resource: "MUSIC_ENDING" });
        var counter = s.Current.Exploration.PlayerEntity.Motion.AnimationCounter;
        Assert.NotEqual((byte)255, counter);
        Accept(s, new CompletePresentation(s.Current.Story.Wait!.Token, PresentationCueKind.Sound));
        Assert.Equal(writes ? (byte)255 : counter, s.Current.Exploration.PlayerEntity.Motion.AnimationCounter);
        Complete(s, until: x => x.Story.Cursor is { Program: "approach", Instruction: 8 });
        Assert.Equal(new ProgramEntityActions(new("approach", 7)), s.Current.Exploration.PlayerEntity.ActionSource);
        Complete(s, until: x => x.Story.Wait is EndingKissWait);
        PictureAndReturn(s, "approach", "credits");
        Assert.Equal(hp, s.Current.Exploration.Party.Actors.Single(a => a.Actor.Value == "ally-0").Hp);
    }

    private static void PictureAndReturn(GameSession s, string approach, string credits)
    {
        var mount = Assert.IsType<EndingKissWait>(s.Current.Story.Wait);
        var entry = s.Current.Story.Cursor;
        Assert.Equal(approach, entry!.Value.Program);
        var returnTo = Assert.Single(s.Current.Story.Callers);
        long tick = s.Current.Story.SimulationTick;
        Assert.Equal((EndingKissPhase.AwaitMount, 0, SessionStopReason.PresentationWait),
            (mount.Phase, mount.FillPass, s.Current.StopReason));
        Assert.NotNull(Send(s, new AdvanceSimulation(mount.Token)).Failure);
        Assert.NotNull(Send(s, new CompletePresentation(mount.Token, PresentationCueKind.Sound)).Failure);
        Assert.NotNull(s.Submit(new(Guid.NewGuid(), s.Current.Revision, null, new CompletePresentation(mount.Token, Kiss))).Failure);
        Assert.NotNull(s.Submit(new(s.Current.SessionId, s.Current.Revision - 1, null, new CompletePresentation(mount.Token, Kiss))).Failure);
        Accept(s, new CompletePresentation(mount.Token, Kiss));
        var running = Assert.IsType<EndingKissWait>(s.Current.Story.Wait);
        Assert.NotEqual(mount.Token, running.Token);
        Assert.NotNull(Send(s, new CompletePresentation(mount.Token, Kiss)).Failure);
        Assert.NotNull(Send(s, new CompletePresentation(running.Token, Kiss)).Failure);
        Assert.NotNull(Send(s, new Move(South)).Failure);
        EndingKissWait At(int elapsed)
        {
            int steps = elapsed - (int)(s.Current.Story.SimulationTick - tick);
            while (steps > 0)
            {
                int batch = Math.Min(steps, 600);
                Accept(s, new AdvanceSimulation(running.Token, batch));
                steps -= batch;
            }
            Assert.Equal(entry, s.Current.Story.Cursor);
            var wait = Assert.IsType<EndingKissWait>(s.Current.Story.Wait);
            Assert.Equal(tick + wait.Elapsed, s.Current.Story.SimulationTick);
            return wait;
        }
        var picture = s.Definition.Exploration!.Visuals!.EndingKiss!;
        Assert.Equal(1, At(1).FillPass);
        if (approach == "approach")
        {
            // Authored P[i]=(5*i+7)%64. Tile zero's first two revealed pixels are (5,4) and (0,4).
            Assert.Equal((4 * 128 + 5, 4 * 128), (picture.PixelAt(1, 0), picture.PixelAt(2, 0)));
            Assert.Equal((byte)1, picture.Indices[picture.PixelAt(1, 0)]);
            Assert.Equal((byte)12, picture.Indices[picture.PixelAt(2, 0)]);
        }
        Assert.Equal((ushort)0xEEE, At(48).ActorTint);
        Assert.True(At(49).ActorTint < 0xEEE);
        Assert.Equal(64, At(64).FillPass);
        Assert.Equal((ushort)0x666, At(424).TerrainTint);
        var terrain = At(456);
        Assert.Equal(((ushort)0, (ushort)0x666, (ushort)0xEEE), (terrain.TerrainTint, terrain.ActorTint, terrain.PictureColor(0xEEE)));
        Assert.Equal((ushort)0xEEE, At(1294).PictureColor(0xEEE));
        Assert.Equal((ushort)0, At(1326).PictureColor(0xEEE));
        Assert.Equal(EndingKissPhase.Running, At(1473).Phase);
        var remove = At(1500); // A larger final batch stops exactly at the removal edge.
        Assert.Equal((EndingKissPhase.AwaitRemoval, 1474), (remove.Phase, remove.Elapsed));
        Assert.NotEqual(running.Token, remove.Token);
        Assert.NotNull(Send(s, new CompletePresentation(running.Token, Kiss)).Failure);
        Assert.Equal(new ExplorationDisplay(5, new(0, 0), new(0, 0), FullFadeVisibility.Black), s.Current.Story.Display);
        var stopped = Send(s, new CompletePresentation(remove.Token, Kiss));
        Assert.Equal("program-opcode", stopped.Failure?.Code);
        Assert.Contains("PlayEndingCredits", stopped.Failure!.Field);
        Assert.Equal(new ProgramLocation(credits, 0), s.Current.Story.Cursor);
        Assert.Equal(returnTo with { Instruction = returnTo.Instruction + 1 }, Assert.Single(s.Current.Story.Callers));
        Assert.False(s.Current.CanWaitAtInput);
        Assert.Equal("MUSIC_ENDING", s.Current.Story.Music!.Cue);
    }

    [PrivateInputFact(Bundle)]
    public void ChamberMarkerReadsItsPairedQuestionAndReturnsTheKissScriptToCredits()
    {
        var (world, catalog) = Battle42OutcomeTests.ReadWorld(Bundle);
        var def = world.Definition.Exploration!;
        var map = def.Maps[new("map-20")];
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(19, 53), 1, 32,
            [0, 1, 2, 3, 4, 7, 8, 11, 28, 32, 39, 80, 89, 399, 543, 981, 982], world.Start.Party,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0);
        var s = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(s);
        var resolved = catalog.Resolve(4014, def, [], reflow: true);
        Assert.Equal("zh-CN", resolved.EffectiveLocale);
        Assert.Null(resolved.Reason);
        var approach = def.Programs["cs-endingkiss"].Instructions;
        Assert.Equal("ally-0", Assert.Single(approach.OfType<SetEntityFacing>()).AliveGuard?.Value);
        Assert.Equal("ally-0", Assert.Single(approach.OfType<SetMapEntityAnimation>()).AliveGuard?.Value);
        Assert.Null(Assert.Single(def.Programs["cs-6335e"].Instructions.OfType<SetEntityFacing>()).AliveGuard);
        foreach (var (cue, command, timer) in new[] { ("MUSIC_STOP", 32, 200), ("MUSIC_TOWN", 8, 203), ("MUSIC_ENDING", 41, 198) })
        {
            var sound = def.Visuals!.Audio[cue];
            Assert.Equal((command, timer), (sound.Command, sound.TimerB));
        }
        Assert.Equal(12288, def.Visuals!.EndingKiss!.Indices.Count);
        DeclineAndReturn(s, false);
        Ask(s);
        Yes(s);
        Complete(s, until: x => x.Story.Wait is EndingKissWait);
        PictureAndReturn(s, "cs-endingkiss", "playendingcredits");
        Assert.Equal(start.Flags.Order(), s.Current.Story.Flags.Order());
        Assert.Equal(start.Party.Actors, s.Current.Exploration!.Party.Actors);
    }
}
