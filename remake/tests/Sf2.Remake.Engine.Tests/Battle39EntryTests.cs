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
using static Sf2.Remake.Domain.Maps.ExplorationDirection;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle39EntryTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE39_WORLD";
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

    private static GameSession OnRoad(params int[] flags) =>
        StartAt(Candidate.Value.World, 66, new(25, 27), [0, 7, 22, 24, 32, 39, 65, 67, 70, 71, 76,
            80, 488, 508, 537, 611, 910, .. flags], facing: 3, egress: 38);

    private static void StepIntoBattle(GameSession session, List<(int Id, int? Speaker)>? texts = null)
    {
        Assert.DoesNotContain(439, session.Current.Story.Flags);
        Accept(session, new Move(South));
        Complete(session, texts, s => s.Story.BattleRequest);
        Assert.Contains(439, session.Current.Story.Flags);
        Complete(session, texts, s => s.Story.EnteringBattle?.Encounter == "battle-39");
        Assert.False(session.Current.Story.BattleRequest);
    }

    private static void OpenFirstMenu(GameSession session, BattleStartInput carried, List<(int Id, int? Speaker)>? texts = null)
    {
        Complete(session, texts, s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        var state = session.Current;
        foreach (int flag in new[] { 65, 71, 76, 439, 489, 538 }) Assert.Contains(flag, state.Story.Flags);
        foreach (int flag in new[] { 26, 28, 58, 60, 539 }) Assert.DoesNotContain(flag, state.Story.Flags);
        Assert.Equal(new MapId("map-38"), state.Story.EgressMap);
        Assert.Equal(new[] { 0, 7, 22, 24 }, state.Story.PartyLists!.Joined);
        Assert.Equal(new[] { 0, 7 }, state.Story.PartyLists.Active);
        var battle = state.Battle;
        Assert.Equal("battle-39", battle.Definition.Encounter);
        var crop = battle.Definition.SourceMapRegion!;
        Assert.Equal((new MapId("map-66"), new MapPosition(17, 20)), (crop.Map, crop.Origin));
        var init = battle.Definition.Initialization!;
        Assert.Equal(12, init.AllyFormation!.Count);
        var scene = session.Definition.ScenesFor(battle.Definition)!;
        Assert.Equal(14, scene.Enemies.Count);
        foreach (var (enemy, sprite) in scene.FieldDeath!.EnemySprites)
        {
            Assert.NotNull(battle.GetActor(enemy).Position);
            Assert.NotEmpty(session.Definition.Exploration!.Visuals!.Sprites[sprite].Directions);
            Assert.NotEmpty(scene.Enemies[enemy].Frames);
        }
        Assert.Equal(carried.Gold, battle.Gold);
        Assert.Equal(carried.ItemCustody!.Depot, battle.ItemCustody!.Depot);
        Assert.Equal(carried.ItemCustody.Deals, battle.ItemCustody.Deals);
        Assert.Equal(carried.ItemCustody.OnceFlags, battle.ItemCustody.OnceFlags);
        foreach (int member in state.Story.PartyLists.Joined)
        {
            var actor = battle.GetActor(new($"ally-{member}"));
            var input = carried.Actors.Single(a => a.Actor == actor.Actor);
            Assert.Equal((input.Hp, input.Mp), (actor.Hp, actor.Mp));
            Assert.Equal(input.SourceLoadout!.Items, actor.SourceLoadout!.Items);
            int slot = state.Story.PartyLists.Active.ToList().IndexOf(member);
            Assert.Equal(slot < 0 ? null : init.AllyFormation[slot], actor.Position);
        }
        Assert.Equal(BattleSelectionStage.Movement, state.Selection!.Stage);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void ShrineApproachPlaysTheSevenLinesAndReachesTheFirstMenu()
    {
        var session = OnRoad(538);
        var carried = session.Current.Exploration!.Party;
        StepIntoBattle(session);
        Assert.Equal(new MapPosition(25, 28), session.Current.Exploration!.PlayerEntity.Position);
        ExplorationEntity Actor(int number) => session.Current.Exploration!.Entities[new($"entity-{number}")];
        void Read(int id, int speaker)
        {
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, new($"entity-{speaker}"));
            Assert.IsType<ClosedPortraitWindow>(session.Current.Story.PortraitWindow);
            Assert.DoesNotContain(489, session.Current.Story.Flags);
        }
        void Camera(int y)
        {
            var view = session.Current.Story.LogicalView!;
            Assert.Equal((3 * 384, y * 384), (view.AX.Position, view.AY.Position));
        }

        Complete(session, until: s => s.Story.Wait is FullFadeWait { Kind: PresentationCueKind.FadeIn }
            && s.Story.Cursor?.Program == "cs-4e41a");
        Assert.Equal(new MapPosition(8, 9), session.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(new MapPosition(9, 8), Actor(7).Position);
        Assert.Equal((62, new MapPosition(8, 8)), (Actor(30).Sprite, Actor(30).Position));
        Assert.Equal((209, new MapPosition(7, 8)), (Actor(31).Sprite, Actor(31).Position));
        Assert.Equal(new MapPosition(8, 7), Actor(26).Position);
        Assert.Equal(new MapPosition(63, 62), Actor(28).Position);
        foreach (var (id, sprite, x, y) in new[] {
            (128, 97, 8, 20), (129, 138, 7, 23), (130, 148, 9, 23),
            (131, 129, 6, 23), (132, 95, 10, 23) })
            Assert.Equal((sprite, new MapPosition(x, y)), (Actor(id).Sprite, Actor(id).Position));
        Read(3029, 128);
        Assert.Equal(48, (int)session.Current.Story.TextSettings!.ViewSpeed);
        Camera(18);
        Read(3030, 128);
        Read(3031, 128);
        Assert.Equal(new MapPosition(8, 21), Actor(128).Position);
        Read(3032, 128);

        // Three scripts run alongside the wait on Cyclops. Sample their actual movement.
        Complete(session, until: s => s.Story.Wait is EntityWait { Entity.Value: "entity-132" });
        var moved = new HashSet<int>();
        Complete(session, until: s =>
        {
            for (int id = 129; id <= 132; id++)
                if (Actor(id).Motion.Y != 23 * 384) moved.Add(id);
            return s.Story.Wait is TickWait { Remaining: 50 };
        });
        Assert.Equal(new[] { 129, 130, 131, 132 }, moved.Order());
        int gunnerY = Actor(131).Motion.Y;
        int cyclopsY = Actor(132).Motion.Y;
        Read(3033, 131);
        Assert.Equal(gunnerY - 384, Actor(131).Motion.Y);
        Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 60 });
        Camera(5);
        Assert.Equal(cyclopsY - 384, Actor(132).Motion.Y);
        Read(3034, 131);
        Camera(18);
        Read(3035, 128);
        Assert.Equal((new MapPosition(8, 24), (byte)1), (Actor(128).Position, Actor(128).Motion.Facing));
        Complete(session, until: s => s.Story.Continuation == ProgramContinuation.BattleLoadFinished);
        Assert.DoesNotContain(489, session.Current.Story.Flags);
        OpenFirstMenu(session, carried);
    }

    [PrivateInputFact(Bundle)]
    public void SeenOpeningSkipsTheDialogueAndStillLoadsTheShrineBattle()
    {
        var session = OnRoad(538, 489);
        var carried = session.Current.Exploration!.Party;
        var texts = new List<(int Id, int? Speaker)>();
        StepIntoBattle(session, texts);
        OpenFirstMenu(session, carried, texts);
        Assert.Empty(texts);
    }

    [PrivateInputFact(Bundle)]
    public void Y28RequiresGeshpCompletionAndAnUnfinishedShrineBattle()
    {
        foreach (int[] flags in new int[][] { [], [538, 539] })
        {
            var session = OnRoad(flags);
            foreach (int y in new[] { 28, 29 })
            {
                Accept(session, new Move(South));
                Complete(session);
                Assert.Equal(new MapPosition(25, y), session.Current.Exploration!.PlayerEntity.Position);
                Assert.DoesNotContain(439, session.Current.Story.Flags);
                Assert.False(session.Current.Story.BattleRequest);
                Assert.Null(session.Current.Story.EnteringBattle);
            }
        }
    }
}
