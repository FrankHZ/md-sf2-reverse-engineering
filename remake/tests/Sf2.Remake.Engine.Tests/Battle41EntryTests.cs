using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle41EntryTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE41_WORLD";
    private static readonly MapId Tower = new("map-56");
    private static readonly EntityRef Reaper = new("entity-128");
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate = new(() =>
    {
        var root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var world = (ExplorationReadAccepted)read;
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), world.Definition);
        Assert.Null(catalog.Error);
        return (world, catalog.Catalog!);
    });

    private static GameSession At(int x, int y, params int[] flags)
    {
        var world = Candidate.Value.World;
        var map = world.Definition.Exploration!.Maps[Tower];
        var carried = world.Start.Party;
        var party = carried.WithResources(carried.Actors.Select(a => a.Actor.Value == "ally-7"
            ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a), 61);
        var start = new ExplorationStartInput(Tower, new("entity-0"), new(x, y), 3, 32,
            [0, 7, 28, 32, 39, 67, 70, 71, 80, 399, 490, 540, 902, 910, 930, .. flags], party,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Tower);
        var started = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        return started.Session;
    }

    private static void FirstMenu(GameSession session, BattleStartInput party, List<(int Id, int? Speaker)>? lines = null)
    {
        Complete(session, lines, s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        var state = session.Current;
        Assert.Equal("battle-41", state.Battle.Definition.Encounter);
        Assert.Equal(Tower, state.Battle.Definition.SourceMapRegion!.Map);
        Assert.Equal(Tower, state.Story.EgressMap);
        Assert.Equal(new[] { 0, 7, 28 }, state.Story.PartyLists!.Joined);
        Assert.Equal(new[] { 0, 7 }, state.Story.PartyLists.Active);
        Assert.Equal(party.Gold, state.Battle.Gold);
        Assert.Equal(party.ItemCustody!.Depot, state.Battle.ItemCustody!.Depot);
        Assert.Equal(party.ItemCustody.Deals, state.Battle.ItemCustody.Deals);
        foreach (int member in state.Story.PartyLists.Joined)
        {
            var actor = state.Battle.GetActor(new($"ally-{member}"));
            Assert.Equal(party.Actors.Single(a => a.Actor == actor.Actor).SourceLoadout!.Items, actor.SourceLoadout!.Items);
        }
        Assert.Contains((ushort)67, state.Battle.GetActor(new("ally-7")).SourceLoadout!.Items);
        Assert.Contains(491, state.Story.Flags);
        Assert.DoesNotContain(903, state.Story.Flags);
        Assert.DoesNotContain(904, state.Story.Flags);
        Assert.Equal(BattleSelectionStage.Movement, state.Selection!.Stage);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void TheTowerStairPlaysReapersChallengeAndHandsOverTheFirstTurn()
    {
        var session = At(42, 40, 441, 76);
        var party = session.Current.Exploration!.Party;
        Accept(session, new Move(South));
        Complete(session, until: s => s.Story.EnteringBattle?.Encounter == "battle-41");
        // The warp destination selects BattleLoop before the exploration landing is installed.
        Assert.Equal(new MapPosition(42, 40), session.Current.Exploration!.PlayerEntity.Position);

        ExplorationEntity Actor(int alias) => session.Current.Exploration!.Entities[new($"entity-{alias}")];
        void Read(int id)
        {
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, Reaper);
            var story = session.Current.Story;
            var window = Assert.IsType<OpenTextWindow>(story.TextWindow);
            Assert.Equal(id is 3085 or 3086 ? TextDisplayMode.Continued : TextDisplayMode.Single, window.Mode);
            Assert.Equal(0, window.SpeakerFlags);
            Assert.IsType<ClosedPortraitWindow>(story.PortraitWindow);
            Assert.DoesNotContain(491, story.Flags);
        }
        void Camera(int y)
        {
            var view = session.Current.Story.LogicalView!;
            Assert.Equal((12 * 384, y * 384), (view.AX.Position, view.AY.Position));
        }

        Read(3083);
        Assert.Equal("MUSIC_BATTLE_THEME_3", session.Current.Story.Music!.Cue);
        Camera(21);
        foreach (var (alias, x) in new[] { (0, 17), (7, 16), (31, 15), (28, 14), (26, 13) })
            Assert.Equal((new MapPosition(x, 24), (byte)0), (Actor(alias).Position, Actor(alias).Motion.Facing));
        Assert.Equal((99, new MapPosition(16, 6), (byte)3), (Actor(128).Sprite, Actor(128).Position, Actor(128).Motion.Facing));
        var visual = session.Definition.Exploration!.Visuals!.Sprites[99];
        Assert.Null(visual.Portrait);
        Assert.Equal(74, visual.Speech);

        Complete(session, until: s => s.Story.Wait is ViewWait && s.Story.LogicalView!.Scrolling);
        Assert.Equal((byte)1, Actor(0).Motion.Facing);
        Read(3084);
        Camera(4);
        Complete(session, until: s => s.Story.Wait is EntityWait { Entity.Value: "entity-128" } &&
            Actor(128).Motion.Y > 6 * 384 && Actor(128).Motion.Y < 8 * 384);
        Read(3085);
        Assert.Equal((new MapPosition(16, 8), (byte)3), (Actor(128).Position, Actor(128).Motion.Facing));
        Read(3086);
        Read(3087);
        Complete(session, until: s => s.Story.Continuation == ProgramContinuation.BattleLoadFinished);
        Assert.DoesNotContain(491, session.Current.Story.Flags);
        FirstMenu(session, party);
        foreach (int flag in new[] { 70, 71, 76, 441 }) Assert.Contains(flag, session.Current.Story.Flags);
        Assert.DoesNotContain(541, session.Current.Story.Flags);
    }

    [PrivateInputFact(Bundle)]
    public void ASeenOpeningSkipsTheChallengeAndOnlyCompletionConsumesTheUnlock()
    {
        foreach (var completed in new[] { false, true })
        {
            var session = At(43, 40, completed ? [441, 491, 541] : [441, 491]);
            var party = session.Current.Exploration!.Party;
            var lines = new List<(int Id, int? Speaker)>();
            Accept(session, new Move(South));
            FirstMenu(session, party, lines);
            Assert.Empty(lines);
            Assert.Equal(completed, session.Current.Story.Flags.Contains(541));
            Assert.Equal(!completed, session.Current.Story.Flags.Contains(441));
        }
    }

    [PrivateInputFact(Bundle)]
    public void TheUnarmedLandingKeepsWalkingAndTheNorthExitStillStopsAtTheFrontier()
    {
        var stairs = At(43, 40);
        Accept(stairs, new Move(South));
        Complete(stairs);
        Assert.Equal(new MapPosition(16, 24), stairs.Current.Exploration!.PlayerEntity.Position);
        Assert.DoesNotContain(441, stairs.Current.Story.Flags);
        Assert.DoesNotContain(491, stairs.Current.Story.Flags);
        Accept(stairs, new Move(South));
        Complete(stairs);
        Assert.Equal(new MapPosition(16, 25), stairs.Current.Exploration!.PlayerEntity.Position);

        var north = At(16, 6);
        Accept(north, new Move(North));
        var wait = Assert.IsType<FieldSearchWait>(north.Current.Story.Wait);
        Assert.Equal(FieldSearchKind.Unavailable, wait.Result.Kind);
        Accept(north, new Acknowledge(wait.Token));
        Accept(north, new Move(South));
        Complete(north);
        Assert.Equal(Tower, north.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(16, 7), north.Current.Exploration.PlayerEntity.Position);
    }
}
