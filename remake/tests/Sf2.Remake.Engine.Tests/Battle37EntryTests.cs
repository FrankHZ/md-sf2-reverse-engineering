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

public sealed class Battle37EntryTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE37_WORLD";
    private static readonly EntityRef Geshp = new("entity-128"), RedBaron = new("entity-129");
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

    private static GameSession OnPrismField(params int[] flags) =>
        StartAt(Candidate.Value.World, 53, new(10, 30), [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80,
            399, 440, 442, 443, 484, 485, 486, 532, 533, 534, 535, 830, 833, 836, 999, .. flags],
            facing: 3, egress: 38);

    private static void ConfirmFirstTurn(GameSession session, BattleStartInput carried)
    {
        var state = session.Current;
        Assert.True(state.HasBattleControl);
        Assert.Equal(SessionStopReason.PlayerInput, state.StopReason);
        var battle = state.Battle;
        Assert.Equal("battle-37", battle.Definition.Encounter);
        Assert.Equal(new MapId("map-77"), battle.Definition.SourceMapRegion!.Map);
        Assert.Equal(18, battle.Actors.Count(a => !a.IsAlly && a.Initialized && a.Hp > 0));
        var leader = battle.GetActor(battle.Definition.Initialization!.SourceCombatants[128]);
        Assert.Equal((byte)94, leader.Deployment.SourceEnemy);
        var members = state.Story.PartyLists!;
        Assert.Equal(new[] { 0, 7, 22, 24 }, members.Joined);
        Assert.Equal(new[] { 0, 7 }, members.Active);
        Assert.Contains(76, state.Story.Flags);
        Assert.DoesNotContain(26, state.Story.Flags);
        Assert.DoesNotContain(58, state.Story.Flags);
        Assert.Contains(487, state.Story.Flags);
        Assert.Equal(new MapId("map-38"), state.Story.EgressMap);
        Assert.Equal(carried.Gold, battle.Gold);
        Assert.Equal(carried.ItemCustody!.Depot, battle.ItemCustody!.Depot);
        foreach (var member in members.Joined)
        {
            var actor = battle.GetActor(new($"ally-{member}"));
            var input = carried.Actors.Single(a => a.Actor == actor.Actor);
            Assert.Equal((input.Hp, input.Mp), (actor.Hp, actor.Mp));
            Assert.Equal(input.SourceLoadout!.Items, actor.SourceLoadout!.Items);
            Assert.Equal(members.Active.Contains(member), actor.Position is not null);
        }
        Assert.Equal(BattleSelectionStage.Movement, state.Selection!.Stage);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void SouthernWarpAndZonePlayTheRedBaronOpeningBeforeFirstControl()
    {
        var session = OnPrismField(536);
        var party = session.Current.Exploration!.Party;
        Accept(session, new Move(ExplorationDirection.South));
        Complete(session);
        var road = session.Current.Exploration!;
        Assert.Equal(new MapId("map-77"), road.Map);
        Assert.Equal(new MapPosition(57, 35), road.PlayerEntity.Position);
        Assert.Equal(3, road.PlayerEntity.Motion.Facing);
        Assert.NotNull(road.Entities[new("entity-26")].Follower);
        Assert.DoesNotContain(437, session.Current.Story.Flags);
        Assert.Null(session.Current.Story.EnteringBattle);

        Accept(session, new Move(ExplorationDirection.South));
        Complete(session, until: s => s.Story.BattleRequest);
        Assert.Contains(437, session.Current.Story.Flags);
        Complete(session, until: s => s.Story.EnteringBattle?.Encounter == "battle-37");
        Assert.False(session.Current.Story.BattleRequest);
        Assert.Equal(new MapPosition(57, 36), session.Current.Exploration!.PlayerEntity.Position);

        void Effect(string name) => Complete(session, until: s => s.Story.Wait is PresentationWait cue &&
            cue.Cue.Kind == PresentationCueKind.EntityEffect && cue.Cue.Resource == name && cue.Cue.Entity == Geshp);
        void Camera(int x, int y)
        {
            var view = session.Current.Story.LogicalView!;
            Assert.Equal((x * 384, y * 384), (view.AX.Position, view.AY.Position));
        }
        int[] speakers = [128, 31, 128, 7, 128, 128, 128, 129, 128, 128, 128, 128, 128, 128, 7, 31];
        for (int i = 0; i < speakers.Length; i++)
        {
            int id = 2956 + i;
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, new($"entity-{speakers[i]}"));
            var field = session.Current.Exploration!;
            Assert.DoesNotContain(487, session.Current.Story.Flags);
            switch (id)
            {
                case 2956:
                    Camera(50, 33);
                    Assert.Equal(party.Actors, field.Party.Actors);
                    Assert.Equal(new MapPosition(55, 36), field.PlayerEntity.Position);
                    Assert.Equal(new MapPosition(56, 37), field.Entities[new("entity-7")].Position);
                    Assert.Equal(new MapPosition(56, 35), field.Entities[new("entity-31")].Position);
                    var caravan = field.Entities[new("entity-30")];
                    Assert.Equal((62, new MapPosition(56, 36)), (caravan.Sprite, caravan.Position));
                    Assert.Equal(new MapPosition(63, 62), field.Entities[new("entity-26")].Position);
                    Assert.Equal((159, new MapPosition(63, 63)), (field.Entities[Geshp].Sprite, field.Entities[Geshp].Position));
                    Assert.Equal((158, new MapPosition(35, 60)), (field.Entities[RedBaron].Sprite, field.Entities[RedBaron].Position));
                    break;
                case 2957:
                    Effect("mosaic-out");
                    Effect("mosaic-in");
                    break;
                case 2958:
                    Camera(40, 44);
                    Assert.Equal(new MapPosition(45, 47), field.Entities[Geshp].Position);
                    break;
                case 2962:
                    Complete(session, until: s => s.Story.Wait is EntityWait first && first.Entity == RedBaron);
                    var token = session.Current.Story.Wait!.Token;
                    Complete(session, until: s => s.Story.Wait is EntityWait second && second.Entity == RedBaron && second.Token != token);
                    break;
                case 2963:
                    Camera(30, 54);
                    break;
                case 2969:
                    Camera(40, 44);
                    Effect("mosaic-out");
                    break;
                case 2971:
                    Camera(50, 33);
                    Assert.Equal(0, Assert.Single(Assert.IsType<FieldTextWait>(session.Current.Story.Wait).DisplayNames!).Member);
                    break;
            }
        }
        Complete(session, until: s => s.Story.Wait is NodWait { Entity.Value: "entity-0" });
        Complete(session, until: s => s.Story.Continuation == ProgramContinuation.BattleLoadFinished);
        Assert.DoesNotContain(487, session.Current.Story.Flags);
        Complete(session, until: s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        Assert.Contains(536, session.Current.Story.Flags);
        Assert.DoesNotContain(537, session.Current.Story.Flags);
        Assert.Contains(437, session.Current.Story.Flags);
        ConfirmFirstTurn(session, party);
    }

    [PrivateInputFact(Bundle)]
    public void HeldUnlockAndCompletionOnMapArrivalConsumeTheUnlockAndSkipTheSeenIntro()
    {
        var session = OnPrismField(437, 487, 537);
        var party = session.Current.Exploration!.Party;
        Assert.Contains(437, session.Current.Story.Flags);
        var texts = new List<(int Id, int? Speaker)>();
        Accept(session, new Move(ExplorationDirection.South));
        Complete(session, texts, s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        Assert.Empty(texts);
        Assert.DoesNotContain(437, session.Current.Story.Flags);
        Assert.DoesNotContain(536, session.Current.Story.Flags);
        Assert.Contains(537, session.Current.Story.Flags);
        ConfirmFirstTurn(session, party);
    }
}
