using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle29RulesTests
{
    private const string World = "SF2_PRIVATE_EXPLORATION_CONTENT";
    private static string Input(string name) => PrivateInputFactAttribute.RequireInput(name);

    [PrivateInputFact(World, "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD")]
    public void SelectedWorldAdmitsMap0AndBeginsTheActualBattle29Route()
    {
        string folder = Path.Combine(Path.GetTempPath(), "sf2-battle29-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string start = Path.Combine(folder, "map0-first-entry.json");
            File.WriteAllText(start, """
                {
                  "formatVersion": 1,
                  "controlledBoundary": "Battle29 selected-content admission and first-route test.",
                  "start": {
                    "map": "map-0", "player": "entity-0",
                    "position": { "x": 14, "y": 34 }, "facing": 0, "speed": 32,
                    "flags": [0, 1, 2, 32, 33, 34, 429],
                    "textSettings": { "messageSpeed": 2, "mouthControl": 0, "viewSpeed": 0 }
                  }
                }
                """);
            var read = PrivateExplorationReader.CampaignStart(
                Input(World), start, Input("SF2_PRIVATE_BATTLE01_DATA"),
                Input("SF2_PRIVATE_BATTLE01_SCENE"), Input("SF2_PRIVATE_BATTLE01_TERRAIN"),
                Input("SF2_PRIVATE_STATIC_DATA"), Input("SF2_PRIVATE_ENEMY_DATA"),
                Input("SF2_PRIVATE_ENEMY_GOLD"), null).Read();
            Assert.True(read is ExplorationReadAccepted,
                read is ScenarioReadRejected failed ? failed.Failure.ToString() : "world admission");
            var admitted = (ExplorationReadAccepted)read;
            var field = admitted.Definition.Exploration!.Maps[new("map-0")];
            Assert.Contains(field.Battles, route => route.Encounter == "battle-29");
            Assert.Contains("battle-29", admitted.Definition.Encounters.Keys);
            var encounter = admitted.Definition.Encounters["battle-29"];
            var enemies = encounter.Deployments.Where(row => row.Faction == BattleFaction.Enemy).ToArray();
            Assert.Equal(15, enemies.Length);
            Assert.Equal(new byte[] { 21, 22, 82, 20, 72, 46, 46, 22, 82, 72, 82, 20, 20, 20, 46 },
                enemies.Select(row => row.SourceEnemy!.Value));
            var knight = enemies[0].Definition.Physical!;
            Assert.Equal((4, 2, 32, 16), (knight.Critical.ChanceDenominator,
                knight.Critical.DamageBonusDenominator, knight.Critical.DoubleChanceDenominator,
                knight.Critical.CounterChanceDenominator));

            var started = Assert.IsType<SessionStarted>(
                GameSession.Start(admitted.Definition, admitted.Start));
            Assert.Equal("map-0", started.Session.Current.Exploration!.Map.Value);
            Assert.Equal("battle-29", started.Session.Current.Story.EnteringBattle?.Encounter);
            Assert.Equal("bbcs-29", started.Session.Current.Story.Cursor?.Program);
            CompleteUntil(started.Session, current => current.HasBattleControl);
            Assert.True(started.Session.Current.HasBattleControl,
                $"mode={started.Session.Current.Mode}; wait={started.Session.Current.Story.Wait}; " +
                $"cursor={started.Session.Current.Story.Cursor}; stop={started.Session.Current.StopReason}");
            Assert.Equal(15, started.Session.Current.Battle.Actors.Count(row => !row.IsAlly));
            Assert.All(started.Session.Current.Battle.Actors, row => Assert.True(row.Initialized));
            Assert.Contains(479, started.Session.Current.Story.Flags);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [PrivateInputFact(World, "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD")]
    public void ActualBattleSaveColdRestoreAcceptsALegalLeaderDefeatWithOtherEnemiesAlive()
    {
        string folder = Path.Combine(Path.GetTempPath(), "sf2-battle29-save-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string start = Path.Combine(folder, "map0-battle-save.json");
            File.WriteAllText(start, """
                {
                  "formatVersion": 1,
                  "controlledBoundary": "Battle29 current-format battle save and controlled leader defeat test.",
                  "start": {
                    "map": "map-0", "player": "entity-0",
                    "position": { "x": 14, "y": 34 }, "facing": 0, "speed": 32,
                    "flags": [0, 1, 2, 32, 33, 34, 429],
                    "textSettings": { "messageSpeed": 2, "mouthControl": 0, "viewSpeed": 0 }
                  }
                }
                """);
            var read = PrivateExplorationReader.CampaignStart(
                Input(World), start, Input("SF2_PRIVATE_BATTLE01_DATA"),
                Input("SF2_PRIVATE_BATTLE01_SCENE"), Input("SF2_PRIVATE_BATTLE01_TERRAIN"),
                Input("SF2_PRIVATE_STATIC_DATA"), Input("SF2_PRIVATE_ENEMY_DATA"),
                Input("SF2_PRIVATE_ENEMY_GOLD"), null).Read();
            Assert.True(read is ExplorationReadAccepted,
                read is ScenarioReadRejected failed ? failed.Failure.ToString() : "world admission");
            var admitted = (ExplorationReadAccepted)read;
            var supplied = admitted.Start.Party;
            var naturalParty = new BattleStartInput(supplied.Encounter, supplied.Actors,
                supplied.MainSeed, supplied.ThinkingSeed, supplied.Gold,
                supplied.NewBattle! with
                {
                    Origin = BattleStartOrigin.NewGame,
                    BridgeBoundary = "",
                    AlreadyRefreshedAllies = true,
                    RosterOnly = true,
                    SkipIntro = false,
                },
                supplied.ActiveAllies, supplied.ItemCustody, supplied.StoryFlags, supplied.Visuals,
                supplied.RetainedSourceSlots, supplied.DeathCredit);
            var source = admitted.Start;
            var naturalStart = new ExplorationStartInput(source.Map, source.Player, source.Position,
                source.Facing, source.Speed, source.Flags, naturalParty, source.EntryProgram,
                source.EntityPhases, source.Display, source.TextSettings, source.StepCounter, source.EgressMap)
            { Names = source.Names };
            var session = Assert.IsType<SessionStarted>(
                GameSession.Start(admitted.Definition, naturalStart)).Session;
            CompleteUntil(session, current => current.HasBattleControl);
            var music = session.Current.Story.Music!;
            Accept(session, new ObserveBattleMusic(music.Map, music.Area,
                new(music.Cue, music.Previous)));

            var current = session.Current;
            var player = current.Battle.GetActor(current.Selection!.Actor);
            var leader = current.Battle.Actors.Single(row => row.Deployment.SourceEnemy == 21);
            var leaderPosition = leader.Position!;
            var adjacent = new[]
            {
                new MapPosition(leaderPosition.X + 1, leaderPosition.Y),
                new MapPosition(leaderPosition.X - 1, leaderPosition.Y),
                new MapPosition(leaderPosition.X, leaderPosition.Y + 1),
                new MapPosition(leaderPosition.X, leaderPosition.Y - 1),
            }.First(position => position.X >= 0 && position.Y >= 0 &&
                position.X < current.Battle.Definition.Width && position.Y < current.Battle.Definition.Height &&
                current.Battle.Actors.All(row => row.Actor == player.Actor || row.Position != position));
            var actors = current.Battle.Actors.Select(row => row.Actor == player.Actor
                ? row.With(position: adjacent)
                : row.Actor == leader.Actor ? row.With(hp: 1) : row).ToArray();
            var controlledBattle = current.Battle.With(actors: actors);
            var preview = BattleMovement.Preview(controlledBattle, player.Actor, adjacent);
            var controlled = new SessionSnapshot(current.SessionId, current.Revision,
                current.ObservationSequence, new ActiveBattle(controlledBattle,
                    new(player.Actor, preview, BattleSelectionStage.Movement)),
                current.Story, SessionStopReason.PlayerInput);
            var captured = BattleSave.Capture(session.Definition, controlled, session.Rules,
                controlled.SessionId, controlled.Revision);
            Assert.Null(captured.Error);
            var record = new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, captured.Data!);
            var wire = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(record), 1);
            var cold = Assert.IsType<SessionStarted>(
                SaveRecordRestore.Restore(session.Definition, wire, session.Rules)).Session;
            Assert.Equal(adjacent, cold.Current.Battle.GetActor(player.Actor).Position);
            Assert.Equal((ushort)1, cold.Current.Battle.GetActor(leader.Actor).Hp);
            Assert.Equal(14, cold.Current.Battle.Actors.Count(row => !row.IsAlly && row.Actor != leader.Actor && row.Hp > 0));

            Accept(cold, new Confirm());
            Accept(cold, new ChooseAction(SessionAction.PhysicalAttack));
            Accept(cold, new SelectTarget(leader.Actor));
            var begun = Accept(cold, new Confirm());
            var scene = Assert.IsType<BattleSceneState>(begun.Snapshot.BattleScene);
            Assert.Equal(player.Actor, scene.Actor);
            Assert.Equal(leader.Actor, scene.Target);
            Assert.Equal(leader.Actor, scene.DisplayedEnemy);
            var visual = session.Definition.ScenesFor("battle-29")!.Enemies[leader.Actor];
            Assert.Equal((3, 2), (visual.Sprite, visual.Palette));

            CompleteUntil(cold, snapshot => snapshot.Mode == SessionMode.Battle &&
                snapshot.Battle.GetActor(leader.Actor).Hp == 0);
            Assert.Equal(14, cold.Current.Battle.Actors.Count(row =>
                !row.IsAlly && row.Actor != leader.Actor && row.Hp > 0));
            CompleteUntil(cold, snapshot => snapshot.CanWaitAtInput);
            Assert.Equal(new MapPosition(14, 30), cold.Current.Exploration!.PlayerEntity.Position);
            Assert.Contains(529, cold.Current.Story.Flags);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    [PrivateInputFact(World, "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD")]
    public void ActualDoorSceneReturnsControlAndTheBoundarySurvivesAColdFieldRestore()
    {
        string folder = Path.Combine(Path.GetTempPath(), "sf2-battle29-door-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(folder);
        try
        {
            string start = Path.Combine(folder, "map0-door.json");
            File.WriteAllText(start, """
                {
                  "formatVersion": 1,
                  "controlledBoundary": "Battle29 outcome, door, boundary, and settled save test.",
                  "start": {
                    "map": "map-0", "player": "entity-0",
                    "position": { "x": 14, "y": 34 }, "facing": 0, "speed": 32,
                    "flags": [0, 1, 2, 32, 33, 34, 429],
                    "textSettings": { "messageSpeed": 2, "mouthControl": 0, "viewSpeed": 0 }
                  }
                }
                """);
            var read = PrivateExplorationReader.CampaignStart(
                Input(World), start, Input("SF2_PRIVATE_BATTLE01_DATA"),
                Input("SF2_PRIVATE_BATTLE01_SCENE"), Input("SF2_PRIVATE_BATTLE01_TERRAIN"),
                Input("SF2_PRIVATE_STATIC_DATA"), Input("SF2_PRIVATE_ENEMY_DATA"),
                Input("SF2_PRIVATE_ENEMY_GOLD"), null).Read();
            Assert.True(read is ExplorationReadAccepted,
                read is ScenarioReadRejected failed ? failed.Failure.ToString() : "world admission");
            var admitted = (ExplorationReadAccepted)read;
            var supplied = admitted.Start.Party;
            var naturalParty = new BattleStartInput(supplied.Encounter, supplied.Actors,
                supplied.MainSeed, supplied.ThinkingSeed, supplied.Gold,
                supplied.NewBattle! with { Origin = BattleStartOrigin.NewGame, BridgeBoundary = "" },
                supplied.ActiveAllies, supplied.ItemCustody, supplied.StoryFlags, supplied.Visuals,
                supplied.RetainedSourceSlots, supplied.DeathCredit);
            var source = admitted.Start;
            var naturalStart = new ExplorationStartInput(source.Map, source.Player, source.Position,
                source.Facing, source.Speed, source.Flags, naturalParty, source.EntryProgram,
                source.EntityPhases, source.Display, source.TextSettings, source.StepCounter, source.EgressMap)
            { Names = source.Names };
            var session = Assert.IsType<SessionStarted>(
                GameSession.Start(admitted.Definition, naturalStart)).Session;
            CompleteUntil(session, current => current.HasBattleControl);
            Accept(session, new DebugWinBattle());
            CompleteUntil(session, current => current.CanWaitAtInput);
            Assert.Equal(new MapPosition(14, 30), session.Current.Exploration!.PlayerEntity.Position);
            Assert.Contains(529, session.Current.Story.Flags);
            Assert.DoesNotContain(429, session.Current.Story.Flags);

            foreach (var direction in Enumerable.Repeat(ExplorationDirection.North, 5)
                .Append(ExplorationDirection.West)
                .Concat(Enumerable.Repeat(ExplorationDirection.North, 13))
                .Append(ExplorationDirection.East))
            {
                Accept(session, new Move(direction));
                CompleteUntil(session, current => current.CanWaitAtInput);
            }
            Assert.Equal(new MapPosition(14, 12), session.Current.Exploration!.PlayerEntity.Position);
            Assert.Contains(801, session.Current.Story.Flags);
            Assert.Contains(840, session.Current.Story.Flags);

            Accept(session, new Move(ExplorationDirection.North));
            CompleteUntil(session, current => current.CanWaitForText);
            Assert.Equal(60005, Assert.IsType<FieldTextWait>(session.Current.Story.Wait).Text);
            CompleteUntil(session, current => current.CanWaitAtInput);
            Assert.Equal(new MapPosition(14, 11), session.Current.Exploration!.PlayerEntity.Position);

            Accept(session, new Move(ExplorationDirection.South));
            CompleteUntil(session, current => current.CanWaitAtInput);
            Assert.Equal(new MapPosition(14, 12), session.Current.Exploration!.PlayerEntity.Position);
            var captured = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision);
            var party = session.Current.Exploration.Party;
            Assert.True(captured.Error is null,
                $"error={captured.Error}; newBattle={party.NewBattle}; death={party.DeathCredit}; " +
                $"positions={string.Join(',', party.Actors.Select(row => row.PositionOverride))}; " +
                $"retained={string.Join(',', party.Actors.Select(row => row.RetainDeadPosition))}");
            var record = new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, captured.Data!);
            var wire = OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(record), 1);
            var restored = Assert.IsType<SessionStarted>(
                SaveRecordRestore.Restore(session.Definition, wire, session.Rules)).Session;
            Assert.Equal(session.Current.Exploration.Layout.Words, restored.Current.Exploration!.Layout.Words);
            Assert.Equal(session.Current.Story.Flags, restored.Current.Story.Flags);
            Accept(restored, new Move(ExplorationDirection.South));
            CompleteUntil(restored, current => current.CanWaitAtInput);
            Assert.Equal(new MapPosition(14, 13), restored.Current.Exploration.PlayerEntity.Position);
            Accept(restored, new Search());
            var search = Assert.IsType<FieldSearchWait>(restored.Current.Story.Wait);
            Assert.Equal(FieldSearchKind.Empty, search.Result.Kind);
            Assert.Equal(new[] { 423, 412 }, search.Result.Texts);
            Accept(restored, new Acknowledge(search.Token));
            CompleteUntil(restored, current => current.CanWaitAtInput);
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }

    private static void CompleteUntil(GameSession session, Func<SessionSnapshot, bool> done)
    {
        for (int step = 0; !done(session.Current) && step < 2_000; step++)
        {
            var current = session.Current;
            if (current.BattleMovement is { } movement)
            {
                Accept(session, new CompletePresentation(movement.Token, movement.CompletionKind));
                continue;
            }
            if (current.BattleScene is { } scene)
            {
                Accept(session, scene.RequiresAcknowledgement
                    ? new Acknowledge(scene.Token)
                    : new CompletePresentation(scene.Token, scene.CompletionKind));
                continue;
            }
            var requested = current.Exploration?.AllEntities.FirstOrDefault(row =>
                row.WaitingForSprite && row.SpriteReady != row.SpriteRequest);
            if (requested is not null)
            {
                Accept(session, new EntitySpriteReady(requested.Slot, requested.SpriteRequest));
                continue;
            }
            var wait = current.Story.Wait;
            switch (wait)
            {
                case EntitySetSpriteWait:
                    var pending = current.Exploration!.AllEntities.First(row => row.WaitingForSprite);
                    Accept(session, new EntitySpriteReady(pending.Slot, pending.SpriteRequest));
                    break;
                case EntitySpriteWait sprite:
                    Accept(session, new EntitySpriteReady(sprite.Slot, sprite.Request));
                    break;
                case FieldTextWait text when !text.LogicalDone:
                    Accept(session, new AdvanceSimulation(text.Token, 600));
                    break;
                case FieldTextWait text when !text.Revealed:
                    Accept(session, new CompleteTextReveal(text.Token));
                    break;
                case FieldTextWait text when current.CanWaitForText:
                    Accept(session, new Acknowledge(text.Token));
                    break;
                case W1TextWait text when !text.Revealed:
                    Accept(session, new CompleteTextReveal(text.Token));
                    break;
                case W1TextWait text:
                    Accept(session, new Acknowledge(text.Token));
                    break;
                case DialogueWait text:
                    Accept(session, new Acknowledge(text.Token));
                    break;
                case NodWait { ActualDone: false } nod:
                    Accept(session, new CompletePresentation(nod.Token, PresentationCueKind.Gesture));
                    break;
                case PresentationWait presentation:
                    Accept(session, new CompletePresentation(presentation.Token, presentation.Cue.Kind));
                    break;
                case FullFadeWait fade when !fade.ActualDone:
                    Accept(session, new CompletePresentation(fade.Token, fade.Kind));
                    break;
                case MusicWait music when current.Story.Music is { ActualDone: false } playing:
                    Accept(session, new CompleteMusic(playing.Generation, playing.Cue));
                    break;
                default:
                    Accept(session, new AdvanceSimulation(wait?.Token));
                    break;
            }
        }
        Assert.True(done(session.Current),
            $"mode={session.Current.Mode}; wait={session.Current.Story.Wait}; " +
            $"cursor={session.Current.Story.Cursor}; stop={session.Current.StopReason}");
    }

    [Fact]
    public void PackedRearAdvancesAndWrapsWithoutOwningTheCameraWait()
    {
        var session = ExplorationTextWaitTests.StartFieldText("A{W1}");
        var world = session.Current.Exploration!;
        var initial = session.Current.Story.LogicalView!;
        var area = initial.Area with
        {
            Layer = 255, ForegroundX = 0, ForegroundY = 0, MaxX = 20,
            BackgroundX = 24, BackgroundY = 0,
            ParallaxAX = 256, ParallaxAY = 256, ParallaxBX = 16, ParallaxBY = 256,
            AutoscrollAX = 0, AutoscrollAY = 0, AutoscrollBX = 0, AutoscrollBY = 1,
        };
        var view = initial with
        {
            Area = area, TargetSlot = null, AX = new(0), AY = new(0), BX = new(24 * 384),
            BY = new(24575, 24576, 1),
        };

        var directed = ExplorationViewRunner.SetDestination(view, new(1, 0));
        Assert.Equal(24 * 384 + 24, directed.BX.Destination);
        Assert.Equal(view.BY, directed.BY);
        Assert.True(directed.Scrolling);

        var first = ExplorationViewRunner.Tick(world, directed, new(2, 0, 48));
        Assert.Equal(48, first.AX.Position);
        Assert.Equal(24 * 384 + 3, first.BX.Position);
        Assert.Equal(new LogicalViewAxis(0, 1, 1), first.BY);

        var settled = first with { AX = new(384), BX = new(24 * 384 + 24) };
        var next = ExplorationViewRunner.Tick(world, settled, new(2, 0, 48));
        Assert.False(next.Scrolling);
        Assert.Equal(new LogicalViewAxis(1, 2, 1), next.BY);
        Assert.Throws<BattleRuleException>(() => ExplorationViewRunner.Validate(area with { BackgroundX = 12 }));
    }

    [Fact]
    public void WorkingLayoutAppliesAnOpenedChestAfterOverlappingFlagCopies()
    {
        var words = new ushort[WorkingMapLayout.WordCount];
        words[2] = 0x1234;
        var initial = new WorkingMapLayout(words);
        var map = new ExplorationMapDefinition(new("authored-projection"), initial,
            new([new(0, 0, 7, 7)]), [], [],
            layoutEvents: new([], [new(100, new(2, 0, 3, 0, 1, 1))], new([])),
            search: new([new(new(3, 0), 101, 2, null)], [], [], 0xd801, 0xd802));

        Assert.Equal(0x1234, FieldLayout.Load(map, [100])[3, 0]);
        Assert.Equal(0xd802, FieldLayout.Load(map, [100, 101])[3, 0]);
        Assert.Equal(0, map.Layout[3, 0]);
    }
}
