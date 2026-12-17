using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;

namespace Sf2.Remake.Engine.Tests;

public sealed class MitulaReturnTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(16)]
    [InlineData(7)]
    public void LayerInstructionChangesOnlyTheResolvedMotionLayerOrRejects(int layer)
    {
        var basis = Start("harbor-arrival");
        var field = basis.Current.Exploration!;
        var actor = field.PlayerEntity;
        var definition = new ScenarioDefinition("layer", basis.Definition.Encounters.Values,
            exploration: new([field.Definition], [new("layer",
                [new SetEntityLayer(actor.Entity, (byte)layer), new EndProgram()])]));
        var before = new SessionSnapshot(Guid.NewGuid(), 0, 0, new ActiveExploration(field),
            new StoryState(cursor: new("layer", 0)), SessionStopReason.SimulationWait);
        var result = ProgramRunner.Run(definition, before, []);
        if (layer == 7)
        {
            Assert.Equal("entity-layer", result.Failure!.Code);
            Assert.Equal(actor, result.Snapshot.Exploration!.PlayerEntity);
            return;
        }
        Assert.Null(result.Failure);
        Assert.Equal(actor with { Motion = actor.Motion with { Layer = (byte)layer } },
            result.Snapshot.Exploration!.PlayerEntity);
        Assert.Same(field.Party, result.Snapshot.Exploration.Party);
        Assert.Equal(before.Story.Flags, result.Snapshot.Story.Flags);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void RainTristanRunsTheCompleteConditionalRecruitmentWithoutResettingTheParty()
    {
        var admitted = ReadSelected();
        Assert.True(admitted.Definition.Exploration!.Maps[new("map-15")].Setups.ContainsKey(new("ms-map15-flag530")));
        foreach (var (rescued, completed, joined, capacity, active) in new[]
        { (false, false, false, 11, false), (false, false, true, 11, false), (true, true, false, 11, false),
          (true, false, false, 11, false), (true, false, false, 12, false), (true, false, true, 12, false),
          (true, false, true, 11, true), (true, true, true, 11, true) })
        {
            int[] flags = [.. Enumerable.Range(0, capacity), .. Enumerable.Range(32, capacity), 80, 83, 399, 530, 700,
                .. rescued ? new[] { 724 } : [], .. completed ? new[] { 820 } : [], .. joined ? new[] { 20 } : [],
                .. active ? new[] { 52 } : []];
            var session = StartAt(admitted, 15, new(23, 18), flags);
            var party = session.Current.Exploration!.Party;
            var texts = new List<(int Id, int? Speaker)>();
            Accept(session, new Move(ExplorationDirection.East));
            Complete(session, texts);
            Assert.True(session.Current.CanWaitAtInput);
            bool ran = rescued && !completed;
            Assert.Equal(completed || ran, session.Current.Story.Flags.Contains(820));
            Assert.Equal(joined || ran, session.Current.Story.Flags.Contains(20));
            Assert.Equal(active || ran && capacity < 12, session.Current.Story.Flags.Contains(52));
            Assert.Equal((byte)0, session.Current.Exploration!.Entities[new("entity-20")].Motion.Layer);
            Assert.Equal(party.Gold, session.Current.Exploration.Party.Gold);
            Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
            Assert.Same(party.ItemCustody, session.Current.Exploration.Party.ItemCustody);
            if (ran) Assert.All(Enumerable.Range(2006, 11), id => Assert.Contains(texts, text => text.Id == id));
            else Assert.DoesNotContain(texts, text => text.Id is >= 2006 and <= 2016);
            var position = session.Current.Exploration.PlayerEntity.Position;
            Accept(session, new Move(ExplorationDirection.West));
            Complete(session);
            Assert.NotEqual(position, session.Current.Exploration.PlayerEntity.Position);
            ColdRestore(session);
            var rebuilt = MapTransfer.Build(admitted.Definition.Exploration.Maps[new("map-15")],
                new("entity-0"), new(12, 16), 1, 32, session.Current.Exploration.Party,
                session.Current.Story.Flags);
            Assert.Equal(new MapPosition(63, 63), rebuilt.Entities[new("entity-20")].Position);
            Assert.Same(session.Current.Exploration.Party, rebuilt.Party);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void FrayjaOfferBoundaryPreservesHeldProgressAndJoinedVisibility()
    {
        var admitted = ReadSelected();
        foreach (bool joined in new[] { false, true })
        foreach (bool offered in new[] { false, true })
        {
            int[] flags = [0, 32, 399, 530, 700, .. joined ? new[] { 22, 54, 82 } : [], .. offered ? new[] { 811 } : []];
            var session = StartAt(admitted, 36, new(27, 9), flags, 1);
            Assert.Equal(!joined, session.Current.Exploration!.Entities[new("entity-22")].Visible);
            var before = session.Current.Story.Flags.ToArray();
            if (!joined)
            {
                var texts = new List<(int Id, int? Speaker)>();
                Accept(session, new Interact(new("entity-22"))); Complete(session, texts);
                Assert.Equal(!offered, texts.Any(row => row.Id == 60008));
            }
            Assert.Equal(before, session.Current.Story.Flags);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void RealRainChurchArrivalsAndMerchantsRemainUsableAndPersist()
    {
        var admitted = ReadSelected();
        int[] flags = [0, 1, 2, 7, 32, 33, 34, 39, 80, 83, 399, 530, 700];
        foreach (int map in new[] { 2, 15, 36 })
        {
            var anchor = admitted.Definition.Exploration!.Maps[new($"map-{map}")].ChurchSavepoint!;
            var session = StartAt(admitted, map, anchor.Position, flags);
            Assert.Equal($"ms-map{map}-flag530", session.Current.Exploration!.Definition.Body.Setup!.Value);
            var restored = ColdRestore(session);
            var before = restored.Current.Exploration!.PlayerEntity.Position;
            Accept(restored, new Move(ExplorationDirection.South)); Complete(restored);
            Assert.NotEqual(before, restored.Current.Exploration!.PlayerEntity.Position);
            Assert.Contains(530, restored.Current.Story.Flags);
        }
        foreach (var (map, entity, x, y, facing) in new[] { (2, 135, 15, 7, 1), (15, 135, 3, 25, 1) })
        {
            var session = StartAt(admitted, map, new(x, y), flags, (byte)facing);
            var gold = session.Current.Exploration!.Party.Gold!.Value;
            Accept(session, new Interact(new($"entity-{entity}")));
            Complete(session, until: current => current.Story.Wait is ShopWait);
            var shop = Assert.IsType<ShopWait>(session.Current.Story.Wait);
            ShopServiceTests.Buy(session, 0, new("ally-0"));
            var price = ShopServiceTests.Wait(session).Offer!.Price;
            ShopServiceTests.Pay(session);
            Assert.Equal(gold - price, session.Current.Exploration!.Party.Gold);
            ShopServiceTests.Continue(session);
            for (int i = 0; i < 4 && session.Current.Story.Wait is ShopWait wait; i++) Accept(session, new BackShop(wait.Token));
            Complete(session);
            ColdRestore(session);
        }
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void ActualFieldEgressPaysBeforeReturningToEachRetainedRainChurchAnchor()
    {
        var admitted = ReadSelected();
        foreach (int destination in new[] { 2, 15, 36 })
        {
            int[] flags = [0, 1, 2, 7, 32, 33, 34, 39, 80, 83, 399, 530, 700,
                .. Enumerable.Range(500, 30)];
            var session = StartAt(admitted, 74, new(52, 21), flags, egress: destination);
            var caster = new ActorRef("ally-0");
            var before = session.Current.Exploration!.Party;
            var mp = before.Actors.Single(a => a.Actor == caster).Mp;
            var paid = Accept(session, new FieldCast(caster, new("egress", 1)));
            Assert.Single(paid.Observations, row => row.Kind == "field-egress-paid");
            Assert.Equal(Math.Max(0, mp - 8), session.Current.Exploration!.Party.Actors.Single(a => a.Actor == caster).Mp);
            Complete(session);
            var field = session.Current.Exploration!;
            Assert.Equal(new MapId($"map-{destination}"), field.Map);
            Assert.Equal(admitted.Definition.Exploration!.Maps[field.Map].ChurchSavepoint!.Position, field.PlayerEntity.Position);
            Assert.Equal($"ms-map{destination}-flag530", field.Definition.Body.Setup!.Value);
            Assert.Equal(before.Gold, field.Party.Gold);
            Assert.Equal(before.ItemCustody, field.Party.ItemCustody);
            Assert.Equal(flags.Order(), session.Current.Story.Flags.Order());
            var cold = ColdRestore(session);
            var position = cold.Current.Exploration!.PlayerEntity.Position;
            Accept(cold, new Move(ExplorationDirection.South)); Complete(cold);
            Assert.NotEqual(position, cold.Current.Exploration!.PlayerEntity.Position);
        }
    }

    internal static GameSession ColdRestore(GameSession session, int? expectedVersion = null)
    {
        for (int tick = 0; tick < 180; tick++)
        {
            foreach (var entity in session.Current.Exploration!.AllEntities.Where(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest).ToArray())
                Accept(session, new EntitySpriteReady(entity.Slot, entity.SpriteRequest));
            var check = session.QueryFieldSnapshot();
            if (check.Error is null) break;
            Assert.Contains(check.Error, new[] { "field-visit-action-pending", "field-visit-sprite-pending", "field-snapshot-busy" });
            Accept(session, new AdvanceSimulation(Ticks: 1));
        }
        var capture = session.CaptureFieldSnapshot(session.Current.SessionId, session.Current.Revision);
        Assert.Null(capture.Error);
        var bytes = OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, capture.Data!));
        var record = Assert.IsType<FieldSnapshotRecord>(OpeningSaveJson.ReadRecord(bytes, 1));
        if (expectedVersion is { } version) Assert.Equal(version, record.FormatVersion);
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition, record, session.Rules)).Session;
        var recapture = cold.CaptureFieldSnapshot(cold.Current.SessionId, cold.Current.Revision);
        Assert.Null(recapture.Error);
        Assert.Equal(bytes, OpeningSaveJson.WriteRecord(new FieldSnapshotRecord(1, 1, DateTimeOffset.UnixEpoch, recapture.Data!)));
        return cold;
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void AdmittedBattleRetreatConsumesEachRainAnchorWithoutClaimingBattle30Progress()
    {
        var admitted = ReadSelected();
        foreach (int destination in new[] { 2, 15, 36 })
        {
            var map = admitted.Definition.Exploration!.Maps[new("map-0")];
            var palette = map.BasePalette!;
            var start = new ExplorationStartInput(map.Map, new("entity-0"), new(14, 34), 0, 32,
                [0, 32, 80, 83, 399, 429, 530, 700], admitted.Start.Party,
                display: new(3, palette, palette, FullFadeVisibility.BaseRestored), textSettings: new(2, 0, 0),
                stepCounter: 0, egressMap: new($"map-{destination}"));
            var session = Assert.IsType<SessionStarted>(GameSession.Start(admitted.Definition, start)).Session;
            Complete(session, until: current => current.HasBattleControl);
            var actor = session.Current.Selection!.Actor;
            Assert.Equal(new ActorRef("ally-0"), actor);
            Accept(session, new Confirm());
            Accept(session, new SelectSpell(new("egress", 1)));
            Accept(session, new SelectTarget(actor));
            Accept(session, new Confirm());
            Complete(session);
            Assert.Equal(new MapId($"map-{destination}"), session.Current.Exploration!.Map);
            Assert.Contains(530, session.Current.Story.Flags);
            Assert.DoesNotContain(529, session.Current.Story.Flags);
            ColdRestore(session);
        }
    }

    internal static ExplorationReadAccepted ReadSelected()
    {
        string Input(string key) => PrivateInputFactAttribute.RequireInput("SF2_PRIVATE_" + key);
        var read = new OpeningNewGameReader(Input("EXPLORATION_CONTENT"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Input("BATTLE_SCENE_CONTENT")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        return (ExplorationReadAccepted)read;
    }

    internal static GameSession StartAt(ExplorationReadAccepted admitted, int id, MapPosition position, int[] flags, byte facing = 0, int? egress = null)
    {
        var map = admitted.Definition.Exploration!.Maps[new($"map-{id}")];
        var palette = map.BasePalette!;
        // Controlled carried resources make an accidental reinitialization observable.
        var party = admitted.Start.Party.WithResources(admitted.Start.Party.Actors.Select(actor =>
            actor.Actor.Value == "ally-20" ? actor with { Hp = 0, Mp = 0, Exp = 37 } : actor).ToArray(), 60);
        var start = new ExplorationStartInput(map.Map, new("entity-0"), position, facing, 32, flags, party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored), textSettings: new(2, 0, 0),
            stepCounter: 0, egressMap: new MapId($"map-{egress ?? id}"));
        var outcome = GameSession.Start(admitted.Definition, start);
        Assert.True(outcome is SessionStarted, (outcome as SessionStartFailed)?.Failure.ToString());
        var started = (SessionStarted)outcome;
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        return started.Session;
    }

    internal static void Complete(GameSession session, List<(int Id, int? Speaker)>? texts = null,
        Func<SessionSnapshot, bool>? until = null)
    {
        until ??= current => current.CanWaitAtInput;
        for (int tick = 0; tick < 10000 && !until(session.Current); tick++)
        {
            var current = session.Current;
            if (current.BattleMovement is { } movement)
            {
                Accept(session, new CompletePresentation(movement.Token, movement.CompletionKind)); continue;
            }
            if (current.BattleScene is { } scene)
            {
                Accept(session, scene.RequiresAcknowledgement ? new Acknowledge(scene.Token) :
                    new CompletePresentation(scene.Token, scene.CompletionKind)); continue;
            }
            if (current.BattleRetreat is { } retreat)
            {
                Accept(session, retreat.Phase == BattleRetreatPhase.Text
                    ? retreat.Revealed ? new Acknowledge(retreat.Token) : new CompleteTextReveal(retreat.Token)
                    : new CompletePresentation(retreat.Token, retreat.CompletionKind)); continue;
            }
            var pending = current.Exploration?.AllEntities.FirstOrDefault(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest);
            if (pending is not null)
            {
                Accept(session, new EntitySpriteReady(pending.Slot, pending.SpriteRequest));
                continue;
            }
            if (current.Story.TextWindow is OpenTextWindow window) texts?.Add((window.Text, null));
            SessionCommand command = current.Story.Wait switch
            {
                FieldTextWait { LogicalDone: true, Revealed: false } text => new CompleteTextReveal(text.Token),
                FieldTextWait text when current.CanWaitForText => new Acknowledge(text.Token),
                W1TextWait { Revealed: false } text => new CompleteTextReveal(text.Token),
                W1TextWait text => new Acknowledge(text.Token),
                DialogueWait text => new Acknowledge(text.Token),
                NodWait { ActualDone: false } nod => new CompletePresentation(nod.Token, PresentationCueKind.Gesture),
                PresentationWait cue => new CompletePresentation(cue.Token, cue.Cue.Kind),
                FullFadeWait { ActualDone: false } fade => new CompletePresentation(fade.Token, fade.Kind),
                MusicWait when current.Story.Music is { ActualDone: false } music => new CompleteMusic(music.Generation, music.Cue),
                var wait => new AdvanceSimulation(wait?.Token),
            };
            Accept(session, command);
        }
        Assert.True(until(session.Current), $"cursor={session.Current.Story.Cursor}; wait={session.Current.Story.Wait}");
    }
}
