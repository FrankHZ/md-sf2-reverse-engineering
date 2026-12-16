using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle42EntryTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE42_WORLD";
    private static readonly MapId Stairs = new("map-60"), Gate = new("map-59"), Refuge = new("map-56");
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

    private static GameSession AtExit(params int[] flags)
    {
        var world = Candidate.Value.World;
        var carried = world.Start.Party;
        var members = carried.Actors.Select(a => a.Actor.Value == "ally-7"
            ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a);
        var party = new BattleStartInput(carried.Encounter, members, carried.MainSeed, carried.ThinkingSeed, 61,
            carried.NewBattle, carried.ActiveAllies, new BattleItemCustody([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 1)])));
        var map = world.Definition.Exploration!.Maps[Stairs];
        var start = new ExplorationStartInput(Stairs, new("entity-0"), new(8, 52), 1, 32,
            [0, 7, 28, 32, 39, 67, 70, 71, 76, 80, 399, 491, 541, 902, 903, 904, 910, 930, 999, .. flags],
            party, display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Refuge);
        var started = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        var field = started.Session.Current.Exploration!;
        var exit = Assert.Single(field.Definition.Events, e => e.Y == 51 && e.RequiredFlag == 999 && e.RequiredFlagValue);
        Assert.Equal((Gate, new MapPosition(13, 36), (byte)1), (exit.DestinationMap, exit.Destination, exit.Facing));
        Assert.Equal(exit.RequiredMarker, (ushort)(field.Layout[8, 51] & 0x3c00));
        return started.Session;
    }

    private static void FirstMenu(GameSession s, bool completed)
    {
        var state = s.Current;
        var battle = state.Battle;
        Assert.Equal("battle-42", battle.Definition.Encounter);
        Assert.Equal(Gate, battle.Definition.SourceMapRegion!.Map);
        var init = battle.Definition.Initialization!;
        Assert.Equal((12, 19, 4, 1), (init.AllyFormation!.Count, battle.Actors.Count(a => !a.IsAlly),
            init.Regions.Count, init.AiPoints.Count));
        Assert.Equal((byte)97, battle.GetActor(init.SourceCombatants[128]).Deployment.SourceEnemy);
        Assert.Equal((byte)85, battle.GetActor(init.SourceCombatants[129]).Deployment.SourceEnemy);
        Assert.Equal(15, battle.Actors.Count(a => !a.IsAlly && a.Initialized));
        Assert.Equal(new[] { 0, 7, 28 }, state.Story.PartyLists!.Joined);
        Assert.Equal(new[] { 0, 7 }, state.Story.PartyLists.Active);
        Assert.Contains((ushort)67, battle.GetActor(new("ally-7")).SourceLoadout!.Items);
        Assert.Equal(61u, battle.Gold);
        Assert.Contains((byte)18, battle.ItemCustody!.OnceFlags);
        Assert.Equal(1, battle.ItemCustody.Deals[97]);
        Assert.Equal(new DepotStack(0, 1), Assert.Single(battle.ItemCustody.Depot));
        Assert.Equal(Refuge, state.Story.EgressMap);
        var elis = Assert.Single(s.Definition.ScenesFor(battle.Definition)!.FieldDeath!.Neutrals!);
        Assert.Equal(new NeutralBattleSprite(204, 13, 15, 3, 542, LyingLeft: true), elis);
        Assert.Equal(completed, state.Story.Flags.Contains(elis.CompletedFlag));
        Assert.Equal(!completed, state.Story.Flags.Contains(442));
        Assert.Contains(492, state.Story.Flags);
        Assert.DoesNotContain(543, state.Story.Flags);

        var original = s.Definition.Exploration!.Maps[Gate].Layout;
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 7; x++)
                Assert.Equal(completed ? original[12 + x, 54 + y] : original[10 + x, 3 + y],
                    battle.Layout![10 + x, 3 + y]);
        Assert.Equal(BattleSelectionStage.Movement, state.Selection!.Stage);
        Accept(s, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, s.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void TheSwitchedStairPlaysGalamsOpeningBeforeTheFirstAction()
    {
        var s = AtExit(442, 443);
        Accept(s, new Move(ExplorationDirection.North));
        Complete(s, until: state => state.Story.EnteringBattle?.Encounter == "battle-42");
        Assert.Equal(Stairs, s.Current.Exploration!.Map);
        Assert.DoesNotContain(492, s.Current.Story.Flags);
        Complete(s, until: state => state.Story.Wait is ScenePaletteWait { LogicalDone: true });
        var half = Assert.IsType<ScenePaletteWait>(s.Current.Story.Wait);
        var visuals = s.Definition.Exploration!.Visuals!;
        var palette = s.Current.Story.Display!.Scene!;
        Assert.Same(visuals.Maps[Gate].ScenePalette, palette.Resource);
        Assert.Equal(-2, palette.ActorOffset);
        Assert.Equal(palette.Resource.Base.Select(word => ScenePaletteState.Offset(word, -2)), palette.Terrain);
        Accept(s, new CompletePresentation(half.Token, PresentationCueKind.ScenePalette));
        Assert.Equal(60, Assert.IsType<TickWait>(s.Current.Story.Wait).Remaining);

        ExplorationEntity Actor(int id) => s.Current.Exploration!.Entities[new($"entity-{id}")];
        void Camera(int y) => Assert.Equal((8 * 384, y * 384),
            (s.Current.Story.LogicalView!.AX.Position, s.Current.Story.LogicalView.AY.Position));
        void Line(int id, int speaker) =>
            NazcaPostCrashContentTests.ReadLine(s, Candidate.Value.Catalog, id, new($"entity-{speaker}"));
        Line(3088, 7);
        Camera(29);
        Assert.Equal(new MapPosition(12, 34), Actor(7).Position);
        Assert.Equal((209, new MapPosition(14, 36)), (Actor(31).Sprite, Actor(31).Position));
        Assert.Equal(new MapPosition(63, 62), Actor(26).Position);
        Assert.Equal((164, new MapPosition(13, 18)), (Actor(128).Sprite, Actor(128).Position));
        var elis = Actor(129);
        Assert.Equal((204, new MapPosition(13, 15), 255, 1),
            (elis.Sprite, elis.Position, (int)elis.Motion.AnimationCounter, elis.Motion.FlagsB & 3));
        var music = visuals.Audio[s.Current.Story.Music!.Cue];
        Assert.Equal((10, 0xC1), (music.Command, music.TimerB));
        Line(3089, 128);
        Complete(s, until: state => state.Story.Wait is EntityWait { Entity.Value: "entity-28" } &&
            Actor(28).Motion.Y < 36 * 384);
        Assert.True(Actor(0).Motion.Y < 35 * 384);
        Line(3090, 31);
        Assert.Equal(new MapPosition(14, 33), Actor(31).Position);
        Line(3091, 128);
        Line(3092, 128);
        var full = s.Current.Story.Display!;
        Assert.Equal(FullFadeVisibility.BaseRestored, full.Visibility);
        Assert.Equal(0, full.Scene!.ActorOffset);
        Assert.Equal(palette.Resource.Base, full.Scene.Terrain);
        Line(3093, 31);
        Line(3094, 28);
        Assert.Equal(new MapPosition(13, 32), Actor(28).Position);
        Line(3095, 128);
        Camera(13);
        var wait = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
        Assert.Equal(28, Assert.Single(wait.DisplayNames!).Member);
        Assert.Contains("莱蒙", Candidate.Value.Catalog.Resolve(wait, s.Definition.Exploration, reflow: true).Text);
        Line(3096, 31);
        Line(3097, 128);
        Line(3098, 128);
        Line(3099, 7);
        Complete(s, until: state => state.Story.Wait is TickWait { Remaining: 40 });
        Assert.Equal((byte)1, Actor(128).Motion.Facing);
        Line(3100, 128);
        Line(3101, 31);
        Line(3102, 31);
        Line(3103, 128);
        Line(3104, 128);
        Line(3105, 128);
        Complete(s, until: state => state.Story.Wait is PresentationWait);
        var lightning = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
        Assert.Equal((PresentationCueKind.Sound, "SFX_INTRO_LIGHTNING"), (lightning.Cue.Kind, lightning.Cue.Resource));
        var binding = visuals.Audio[ExplorationAudio.SelectCue(visuals.Audio, 118, music.TimerB)];
        Assert.Equal((118, 0xC2), (binding.Command, binding.TimerB));
        Assert.True(binding.SampleFrames > 0);
        Accept(s, new CompletePresentation(lightning.Token, lightning.Cue.Kind));
        var flash = Assert.IsType<PresentationWait>(s.Current.Story.Wait);
        Assert.Equal((PresentationCueKind.FlashWhite, 30, 3),
            (flash.Cue.Kind, flash.Cue.DurationTicks, (int)s.Current.Exploration!.Quake));
        Complete(s, until: state => state.Story.Wait is TickWait { Remaining: 20 });
        Complete(s, until: state => state.Story.Continuation == ProgramContinuation.BattleLoadFinished);
        Assert.DoesNotContain(492, s.Current.Story.Flags);
        Complete(s, until: state => state.HasBattleControl && state.StopReason == SessionStopReason.PlayerInput);
        FirstMenu(s, completed: false);
    }

    [PrivateInputFact(Bundle)]
    public void CompletedGalamWinsThisAdmissionOverZeonAndSkipsTheSeenOpening()
    {
        var s = AtExit(442, 443, 492, 542);
        Accept(s, new Move(ExplorationDirection.North));
        var lines = new List<(int Id, int? Speaker)>();
        Complete(s, lines, state => state.HasBattleControl && state.StopReason == SessionStopReason.PlayerInput);
        Assert.Empty(lines);
        Assert.Contains(443, s.Current.Story.Flags);
        FirstMenu(s, completed: true);
    }

    [PrivateInputFact(Bundle)]
    public void TheSwitchedExitReportsZeonWhenOnlyHisUnlockIsArmed()
    {
        var s = AtExit(443);
        var step = Accept(s, new Move(ExplorationDirection.North));
        Assert.Equal("battle-43", Assert.Single(step.Observations, e => e.Kind == "battle-entry-unavailable").Detail);
        var feedback = Assert.IsType<FieldSearchWait>(s.Current.Story.Wait);
        Assert.Equal(FieldSearchKind.Unavailable, feedback.Result.Kind);
        Assert.Null(s.Current.Story.EnteringBattle);
        Assert.Equal(Stairs, s.Current.Exploration!.Map);
    }
}
