using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

// Actual chapter consumers. Controlled field starts do not claim natural campaign reach.
public sealed class Battle33ContentTests
{
    private static readonly Lazy<ExplorationReadAccepted> Selected = new(ReadSelected);
    private static readonly int[] ArrivalFlags = [..Battle32ContentTests.Flags, 532];

    [Fact]
    public void RegionOnTheCropBoundaryActivatesWithoutAddingADeployableRow()
    {
        var input = Admitted("hidden-spawns");
        var old = input.Definition.Encounters[input.Start.Encounter];
        var init = old.Initialization!;
        var region = new BattleActivationRegion(0,
            [new(0,0), new(0,old.Height), new(old.Width - 1,old.Height), new(old.Width - 1,0)]);
        var definition = new BattleDefinition(old.Encounter, old.Map, old.Width, old.Height,
            old.Terrain, old.Deployments, old.Spells.Values, old.Rewards,
            new([region], BattleRegionProgram.None, sourceCombatants: init.SourceCombatants,
                enemyCount: init.EnemyCount), outcome: old.Outcome);
        var before = BattleTurnFlow.Start(definition, input.Start);
        var after = BattleActivationRules.BeforeRound(before);
        Assert.True(after.Regions!.Flags[0]);
        Assert.Equal(old.Height, after.Definition.Height);
        Assert.All(after.Actors.Where(actor => actor.Position is not null),
            actor => Assert.True(actor.Position!.Y < old.Height));
        Assert.Equal(before.Actors.Select(actor => actor.Position), after.Actors.Select(actor => actor.Position));
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG",
        "SF2_OPENING_CONTENT", "SF2_ENTRY_CONTENT")]
    public void FourSelectedRolesReadAndMounCatalogResolvesWithoutFallback()
    {
        var admitted = Selected.Value;
        Assert.Contains("battle-33", admitted.Definition.Encounters.Keys);
        var mud = admitted.Definition.Encounters["battle-33"].Deployments
            .First(row => row.Definition.Physical?.Critical == PhysicalCriticalRule.OneIn8WithFrequentDoubleAndCounter);
        Assert.Equal(8, mud.Definition.Physical!.Critical.ChanceDenominator);
        Assert.Equal(2, mud.Definition.Physical.Critical.DamageBonusDenominator);
        Assert.Equal(16, mud.Definition.Physical.Critical.DoubleChanceDenominator);
        Assert.Equal(16, mud.Definition.Physical.Critical.CounterChanceDenominator);
        var world = admitted.Definition.Exploration!;
        Assert.Contains(new MapId("voyage-sea"), world.Maps.Keys);
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), admitted.Definition);
        Assert.Null(catalog.Error);
        foreach (int id in new[] { 2024, 2030, 2043, 2053, 2876, 4165 })
        {
            var names = world.TextTokens[id].Select((token, index) => (token, index))
                .Where(pair => pair.token.Kind == ExplorationTextTokenKind.MemberName && pair.token.Member is not null)
                .Select(pair => new DisplayNameBinding(pair.index, pair.token.Member!.Value,
                    world.MemberNames[pair.token.Member.Value], null)).ToArray();
            var resolved = catalog.Catalog!.Resolve(id, world, names, reflow: true);
            Assert.Null(resolved.Reason);
            Assert.Equal("zh-CN", resolved.EffectiveLocale);
        }
        var opening = OpeningSequenceReader.Read(PrivateInputFactAttribute.RequireInput("SF2_OPENING_CONTENT"));
        var openingSession = Assert.IsType<SessionStarted>(opening.Outcome).Session;
        Assert.Null(DisplayCatalogReader.Read(File.ReadAllBytes(opening.Catalog), openingSession.Definition).Error);
        var entry = EntryPresentationReader.Read(PrivateInputFactAttribute.RequireInput("SF2_ENTRY_CONTENT"));
        Assert.NotEmpty(entry.Images);
        Assert.NotEmpty(entry.Dialogue);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void OrdinaryMounDoorRunsTheBeforeSceneAndPaidEgressReturnsToThePriorChurch()
    {
        var session = Field(74, new(3,24), [..ArrivalFlags, 433]);
        Complete(session);
        Accept(session, new Move(ExplorationDirection.South));
        Complete(session, until: current => current.HasBattleControl);
        Assert.Equal("battle-33", session.Current.Battle.Definition.Encounter);
        Assert.Contains(483, session.Current.Story.Flags);
        Assert.Contains(831, session.Current.Story.Flags);
        Assert.Contains(22, session.Current.Story.Flags);
        Assert.DoesNotContain(82, session.Current.Story.Flags);
        Assert.DoesNotContain(533, session.Current.Story.Flags);
        Assert.Equal(new MapId("map-15"), session.Current.Story.EgressMap);
        for (int turn = 0; session.Current.Selection!.Actor != new ActorRef("ally-0"); turn++)
        {
            Assert.True(turn < 12);
            Accept(session, new Confirm()); Accept(session, new ChooseAction(SessionAction.Stay));
            Accept(session, new Confirm()); Complete(session, until: current => current.HasBattleControl);
        }
        var leader = session.Current.Battle.GetActor(new("ally-0"));
        Assert.True(leader.Mp >= 8);
        Accept(session, new Confirm()); Accept(session, new SelectSpell(new("egress",1)));
        Accept(session, new SelectTarget(leader.Actor)); Accept(session, new Confirm());
        Assert.Equal(leader.Mp - 8, session.Current.Battle.GetActor(leader.Actor).Mp);
        Complete(session);
        Assert.Equal(new MapId("map-15"), session.Current.Exploration!.Map);
        Assert.Contains(831, session.Current.Story.Flags);
        Assert.Contains(22, session.Current.Story.Flags);
        Assert.DoesNotContain(533, session.Current.Story.Flags);
        var cold = ColdRestore(session);
        Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
        Assert.True(cold.Current.CanWaitAtInput);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void SettledMounBasementReturnsSavesAndColdSessionAcceptsTheNextWalk()
    {
        var session = Field(39, new(3,21), [..ArrivalFlags, 22,54,533,833,830]);
        Complete(session);
        var flags = session.Current.Story.Flags.ToArray();
        var party = session.Current.Exploration!.Party;
        // The admitted arrival is on a diagonal staircase: horizontal input
        // follows its slope, then the reverse step reaches the original warp.
        Accept(session, new Move(ExplorationDirection.East)); Complete(session);
        Assert.Equal(new MapId("map-39"), session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(4,22), session.Current.Exploration.PlayerEntity.Position);
        Accept(session, new Move(ExplorationDirection.West)); Complete(session);
        Assert.Equal(new MapId("map-31"), session.Current.Exploration!.Map);
        Assert.Equal(flags, session.Current.Story.Flags);
        Assert.Equal(party.Gold, session.Current.Exploration.Party.Gold);
        Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
        var cold = ColdRestore(session);
        Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
        Assert.Equal(new MapId("map-31"), cold.Current.Exploration!.Map);
        Assert.True(cold.Current.CanWaitAtInput);
        Assert.Equal(flags, cold.Current.Story.Flags);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void MounPriestUsesTheLocalChurchAnchorAndReturnsToSaveableFieldControl()
    {
        var anchor = Selected.Value.Definition.Exploration!.Maps[new("map-31")].ChurchSavepoint!;
        var session = Field(31, anchor.Position, [..ArrivalFlags,22,54,533,833,830], anchor.Facing);
        Complete(session);
        var party = session.Current.Exploration!.Party;
        Accept(session, new Interact(new("entity-135")));
        Complete(session, until: current => current.Story.Wait is ChurchWait);
        var menu = Assert.IsType<ChurchWait>(session.Current.Story.Wait);
        Assert.Equal(new MapId("map-15"), session.Current.Story.EgressMap);
        Accept(session, new LeaveChurch(menu.Token, Save: true)); Complete(session);
        Assert.Equal(party.Gold, session.Current.Exploration!.Party.Gold);
        Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
        session = ColdRestore(session);
        byte[]? bytes = null;
        var saved = session.RecordChurchSnapshot(session.Current.SessionId, session.Current.Revision, data =>
        {
            bytes = OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1,1,DateTimeOffset.UnixEpoch,data));
            return true;
        });
        Assert.Null(saved.Error);
        Assert.NotNull(bytes);
        Assert.Equal(new MapId("map-31"), session.Current.Story.EgressMap);
        var record = Assert.IsType<FieldSnapshotRecord>(OpeningSaveJson.ReadRecord(bytes,1));
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition,record,session.Rules)).Session;
        Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
        Assert.NotEqual(anchor.Position, cold.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(new MapId("map-31"), cold.Current.Story.EgressMap);
    }

    private static GameSession Field(int id, MapPosition position, int[] flags, byte facing = 3)
    {
        var admitted = Selected.Value;
        var map = admitted.Definition.Exploration!.Maps[new($"map-{id}")];
        var palette = map.BasePalette!;
        var start = new ExplorationStartInput(map.Map, new("entity-0"), position, facing, 32, flags,
            admitted.Start.Party, display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2,0,0), stepCounter: 0, egressMap: new("map-15"));
        var outcome = GameSession.Start(admitted.Definition, start);
        Assert.True(outcome is SessionStarted, (outcome as SessionStartFailed)?.Failure.ToString());
        var result = (SessionStarted)outcome;
        Assert.Null(result.Result.Failure);
        return result.Session;
    }
}
