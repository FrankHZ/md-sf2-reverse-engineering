using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Gameplay;
using Sf2.Remake.Application.Gameplay.Sf2;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Content.Persistence;
using Xunit;

namespace Sf2.Remake.Engine.Tests;

public sealed class BattleSaveRegionTests
{
    [Fact]
    public void CompletedRegionProgramAndActivationContinueWithoutReplayingTheProgram()
    {
        var (basis, original) = BattleSaveFixture.Create();
        var b = original.Battle; var d = b.Definition; var init = d.Initialization!;
        var encounter = new BattleDefinition(d.Encounter, d.Map, d.Width, d.Height, d.Terrain, d.Deployments, [],
            d.Rewards, new([new(6, [new(3, 4), new(6, 4), new(6, 7), new(3, 7)]), init.Regions[1]],
                BattleRegionProgram.Authored, init.AllyFormation, init.AiPoints, init.SourceCombatants, init.EnemyCount,
                [new(6, 386, "region")]), d.Outcome, sourceMapRegion: new(new("region-map"), new(0, 0)));
        var world = basis.Exploration!;
        var words = new ushort[4096];
        words[20 * 64 + 15] = 0xC400;
        words[20 * 64 + 16] = 0x8412;
        var map = new ExplorationMapDefinition(new("region-map"), new(words), new([new(0, 0, 63, 63)]), [], [],
            layoutEvents: new([], [new(386, new(16, 20, 1, 1, 1, 1))], new([])));
        var exploration = new ExplorationDefinition(world.Maps.Values.Append(map),
            world.Programs.Values.Append(new("region", [new CopyMapLayout(new(15, 20, 1, 1, 1, 1)), new WriteFlag(700, true), new EndProgram()])),
            provenance: world.Provenance, partyFlags: world.PartyFlags, visuals: world.Visuals);
        var definition = new ScenarioDefinition(basis.Package,
            basis.Encounters.Values.Select(e => e.Encounter == encounter.Encounter ? encounter : e),
            exploration: exploration, encounterStarts: basis.EncounterStarts.Values) { SaveRecipeRevision = 1 };
        var battle = new EngineBattleState(encounter, b.Actors, b.MainSeed, b.ThinkingSeed, b.Round,
            [new(new("ally-0"), 25), new(null, 255)], 0, b.Gold, b.StartPolicy, b.Regions,
            itemCustody: b.ItemCustody, deathCredit: b.DeathCredit);
        battle = battle.With(layout: map.Layout);
        var initial = BattleSaveFixture.Capture(definition, BattleSaveFixture.At(battle, original.Story));
        static SaveRecord Wire(BattleSaveData data) => OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(
            new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, data)), 1);
        var legacy = CaravanDepotPersistenceTests.LegacyBattle(initial, 2);
        Assert.Equal(2, legacy.FormatVersion);
        var session = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, legacy, RuleCompositions.Sf2())).Session;
        Assert.Equal((ushort)0, session.Current.Battle.Layout![1, 1]);
        Assert.Equal(1, Stay(session));
        Assert.Contains(386, session.Current.Story.Flags); Assert.Contains(700, session.Current.Story.Flags);
        Assert.True(session.Current.Battle.Regions!.Flags[6]);
        Assert.NotEqual(0, session.Current.Battle.GetActor(new("enemy")).ActivationWord!.Value & 1);
        // Native history can be published only after the real region program completes.
        Assert.Equal("save-battle-music-unknown", session.QueryBattleSave().Error);
        var music = original.Story.Music!;
        var before = session.Current;
        var observed = session.Submit(new(before.SessionId, before.Revision, null,
            new ObserveBattleMusic(music.Map, music.Area, new(music.Cue, music.Previous))));
        Assert.Null(observed.Failure);
        Assert.Same(before.Active, session.Current.Active);
        Assert.True(session.QueryBattleSave().Allowed);
        var saved = session.CaptureBattleSave(session.Current.SessionId, session.Current.Revision).Data!;
        Assert.Equal((ushort)0xC400, session.Current.Battle.Layout![1, 1]);
        Assert.Equal((ushort)0x8412, Sf2.Remake.Application.Runtime.Exploration.FieldLayout.Load(map, saved.Story.Flags)[1, 1]);
        var record = Wire(saved);
        Assert.Equal(9, record.FormatVersion);
        var previous = CaravanDepotPersistenceTests.LegacyBattle(saved, 7);
        Assert.Equal(7, previous.FormatVersion);
        var old = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, previous, session.Rules)).Session;
        Assert.Equal(session.Current.Battle.Layout.Words, old.Current.Battle.Layout!.Words);
        Assert.Throws<SaveFormatException>(() => Wire(saved with { LayoutWords = [1] }));
        var pending = session.Current.Battle.With(itemCustody: session.Current.Battle.ItemCustody!.WithMithrilOrders(new([69, 0, 0, 0])));
        var paid = Wire(BattleSaveFixture.Capture(definition, BattleSaveFixture.At(pending, session.Current.Story)));
        Assert.Equal(17, paid.FormatVersion);
        var continued = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, paid, session.Rules)).Session;
        Assert.Equal(pending.Layout!.Words, continued.Current.Battle.Layout!.Words);
        Assert.Equal(pending.ItemCustody!.MithrilOrders, continued.Current.Battle.ItemCustody!.MithrilOrders);
        var resumed = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(definition, record, session.Rules)).Session;
        Assert.NotEqual(session.Current.SessionId, resumed.Current.SessionId);
        Assert.Equal(session.Current.Battle.Layout.Words, resumed.Current.Battle.Layout!.Words);
        Assert.Equal(session.Current.Selection!.Actor, resumed.Current.Selection!.Actor);
        Assert.Equal(0, Stay(session)); Assert.Equal(0, Stay(resumed));
        Assert.True(resumed.Current.Battle.Round > saved.Battle.Round);
        BattleSaveFixture.EqualBattle(session.Current.Battle, resumed.Current.Battle);
        Assert.Equal(session.Current.Battle.Layout!.Words, resumed.Current.Battle.Layout!.Words);
        Assert.Equal(session.Current.Story.Flags, resumed.Current.Story.Flags);
    }

    private static int Stay(GameSession session)
    {
        int programs = 0;
        void Send(SessionCommand command)
        {
            var result = EngineTestContent.Send(session, command); Assert.Null(result.Failure);
            programs += result.Observations.Count(o => o.Kind == "region-program-started");
        }
        Send(new Confirm()); Send(new ChooseAction(SessionAction.Stay)); Send(new Confirm());
        for (int guard = 0; session.Current.StopReason != SessionStopReason.PlayerInput; guard++)
        {
            Assert.True(guard < 1000);
            var current = session.Current;
            Send(current.BattleMovement is { } move ? new CompletePresentation(move.Token, move.CompletionKind) :
                current.BattleScene is { } scene ? scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) : new CompletePresentation(scene.Token, scene.CompletionKind) :
                new AdvanceSimulation(current.Story.Wait?.Token));
        }
        return programs;
    }
}
