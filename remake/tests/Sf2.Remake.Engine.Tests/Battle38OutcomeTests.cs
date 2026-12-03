using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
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

public sealed class Battle38OutcomeTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE38_OUTCOME";
    private static readonly ActorRef Bowie = new("ally-0");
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

    private static GameSession Enter(out ExplorationState initialField, bool completed = false, bool wounded = false)
    {
        int[] flags = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 399, 440, 442, 443, 484,
            485, 486, 487, 488, 508, 532, 533, 534, 535, 536, 537, 611, 830, 833, 836, 910, 999];
        var world = Candidate.Value.World;
        // Local vitals keep one full player turn observable, or expose leader defeat.
        var party = world.Start.Party.WithResources(world.Start.Party.Actors.Select(a => a.Actor == Bowie
            ? a with { Hp = (byte)(wounded ? 1 : 80), Progress = a.Progress! with { MaxHp = 80, Defense = 100 } } : a), 60);
        var map = world.Definition.Exploration!.Maps[new(completed ? "map-18" : "map-66")];
        var palette = map.BasePalette!;
        var start = new ExplorationStartInput(map.Map, new("entity-0"), completed ? new(9, 28) : new(30, 8),
            3, 32, completed ? [.. flags, 438, 538, 439, 539] : flags, party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored), textSettings: new(2, 0, 0),
            stepCounter: 0, egressMap: new("map-38"));
        var session = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(session);
        initialField = session.Current.Exploration!;
        Accept(session, new Move(South));
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-38", session.Current.Battle.Definition.Encounter);
        Assert.Equal(!completed, session.Current.Story.Flags.Contains(438));
        Assert.Equal(completed, session.Current.Story.Flags.Contains(538));
        return session;
    }

    private static void ReachBowie(GameSession session)
    {
        for (int turn = 0; session.Current.Selection!.Actor != Bowie; turn++)
        {
            Assert.True(turn < 12);
            Stay(session);
            Complete(session, until: state => state.CanDebugWinBattle);
        }
    }

    private static FieldReturnAnchor FirstActiveAnchor(SessionSnapshot entry)
    {
        int member = entry.Story.PartyLists!.Active.First();
        var first = Assert.Single(entry.Battle.Actors, a => a.Deployment.Initialization?.AllyPartyMember == member);
        Assert.Equal(Bowie, first.Actor);
        return new(new("map-66"), new(first.Position!.X + 17, first.Position.Y), first.Facing);
    }

    private static void WalkFromReturn(GameSession session, FieldReturnAnchor anchor, ExplorationDirection step)
    {
        var field = session.Current.Exploration!;
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Null(session.Current.Story.EnteringBattle);
        Assert.Equal(anchor, new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Assert.Equal(FullFadeVisibility.BaseRestored, session.Current.Story.Display!.Visibility);
        Assert.Equal(session.Current.Story.Display.Base, session.Current.Story.Display.Current);
        if (anchor.Map == new MapId("map-66"))
        {
            Assert.IsType<MapPopulationSource>(field.PopulationSource);
            Assert.NotNull(field.Entities[new("entity-26")].Follower);
            Assert.Same(field.Definition.Population, field.Population);
        }
        Accept(session, new Move(step));
        Complete(session);
        Assert.Equal(anchor.Map, session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(anchor.Position.X - (step == West ? 1 : 0),
            anchor.Position.Y + (step == South ? 1 : 0)), session.Current.Exploration.PlayerEntity.Position);
    }

    private static void AssertVictoryCustody(GameSession session, SessionSnapshot before)
    {
        var story = session.Current.Story;
        var field = session.Current.Exploration!;
        Assert.Equal(before.Story.Flags.Where(f => f != 438).Append(538).Distinct().Order(), story.Flags.Order());
        Assert.Equal(before.Story.PartyLists!.Joined, story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, story.PartyLists.Active);
        Assert.Equal(before.Story.EgressMap, story.EgressMap);
        Assert.Equal(before.Battle.Gold, field.Party.Gold);
        foreach (var ally in before.Battle.Actors.Where(a => a.IsAlly))
            Assert.Equal(ally.SourceLoadout!.Items, field.Party.Actors.Single(a => a.Actor == ally.Actor).SourceLoadout!.Items);
        foreach (var reserve in before.Story.FieldPlayer!.RetainedAllies ?? [])
            Assert.Equal(reserve.SourceLoadout?.Items, field.Party.Actors.Single(a => a.Actor == reserve.Actor).SourceLoadout?.Items);
        Assert.Equal(before.Battle.ItemCustody!.OnceFlags, field.Party.ItemCustody!.OnceFlags);
        Assert.Equal(before.Battle.ItemCustody.Deals, field.Party.ItemCustody.Deals);
        Assert.Equal(before.Battle.ItemCustody.Depot, field.Party.ItemCustody.Depot);
    }

    [PrivateInputFact(Bundle)]
    public void GeshpsLastEscapeEndsBeforeThePartyCanWalkFromItsBattlePosition()
    {
        var session = Enter(out var initialField);
        ReachBowie(session);
        var initial = session.Current.Battle.GetActor(Bowie).Position!;
        FinishMovement(session, Accept(session, new Move(South)));
        Stay(session);
        Complete(session, until: s => s.CanDebugWinBattle);
        var entry = session.Current;
        var anchor = FirstActiveAnchor(entry);
        Assert.Equal(new MapPosition(initial.X, initial.Y + 1), entry.Battle.GetActor(Bowie).Position);
        var drops = Assert.IsType<EnemyItemDropDefinition>(entry.Battle.Definition.ItemDrops);
        Assert.Equal(new EnemyDropRow(38, 137, 52, 14), Assert.Single(drops.Rows));
        Assert.Equal((byte)137, drops.EnemySlots[entry.Battle.Definition.Initialization!.SourceCombatants[137]]);
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "outcome-program-started" && e.Detail == "Victory");
        Assert.Equal(anchor, session.Current.Story.OutcomeReturn);
        ObserveAftermath(session);
        Complete(session);
        AssertVictoryCustody(session, entry);
        var field = session.Current.Exploration!;
        Assert.Equal(initialField.AllEntities.Select(a => (a.Entity, a.Slot, a.Sprite, a.Follower?.LeaderSlot)),
            field.AllEntities.Select(a => (a.Entity, a.Slot, a.Sprite, a.Follower?.LeaderSlot)));
        Assert.Equal(initialField.Aliases.OrderBy(a => a.Key.Value), field.Aliases.OrderBy(a => a.Key.Value));
        WalkFromReturn(session, anchor, South);
    }

    private static void ObserveAftermath(GameSession session)
    {
        ExplorationEntity Actor(int id) => session.Current.Exploration!.Entities[new($"entity-{id}")];
        void Line(int id, int speaker)
        {
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, new($"entity-{speaker}"));
            Assert.False(session.Current.CanWaitAtInput);
            Assert.DoesNotContain(538, session.Current.Story.Flags);
        }
        void Cue(PresentationCueKind kind, string resource, int? ticks = null)
        {
            Complete(session, until: s => s.Story.Wait is PresentationWait);
            var wait = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
            Assert.Equal((kind, resource), (wait.Cue.Kind, wait.Cue.Resource));
            if (ticks is not null) Assert.Equal(ticks.Value, wait.Cue.DurationTicks);
            Accept(session, new CompletePresentation(wait.Token, kind));
        }
        void Palette(params int[] offsets)
        {
            Complete(session, until: s => s.Story.Wait is ScenePaletteWait { LogicalDone: true });
            var wait = Assert.IsType<ScenePaletteWait>(session.Current.Story.Wait);
            Assert.Equal(offsets, Assert.IsType<FadeScenePalette>(wait.Operation).Offsets);
            Accept(session, new CompletePresentation(wait.Token, PresentationCueKind.ScenePalette));
        }
        Line(3012, 136);
        Assert.Equal((159, new MapPosition(6, 27)), (Actor(136).Sprite, Actor(136).Position));
        Assert.Equal((162, new MapPosition(63, 63)), (Actor(137).Sprite, Actor(137).Position));
        Assert.Equal(new MapPosition(9, 24), Actor(30).Position);
        Assert.Equal(new MapPosition(63, 62), Actor(26).Position);
        Line(3013, 136);
        Complete(session, until: s => s.Story.Wait is EntityWait && Actor(136).Motion.IsMoving);
        Assert.Equal((8, 8), ((int)Actor(136).Motion.XSpeed, (int)Actor(136).Motion.YSpeed));
        Line(3014, 136);
        Assert.Equal(new MapPosition(8, 27), Actor(136).Position);
        Line(3015, 136);
        Line(3016, 31);
        Line(3017, 136);
        Line(3018, 7);
        Line(3019, 136);
        Line(3020, 136);
        Assert.Equal(Actor(136).Slot, session.Current.Story.LogicalView!.TargetSlot);
        Assert.Equal(8, (int)session.Current.Story.TextSettings!.ViewSpeed);
        Assert.Equal(new MapPosition(8, 20), Actor(136).Position);
        Cue(PresentationCueKind.FlashWhite, "white-four-pulses", 30);
        Cue(PresentationCueKind.Sound, "SFX_BATTLEFIELD_DEATH");
        Complete(session, until: s => s.Exploration!.Quake == 3);
        Palette(-1, -2);
        Line(3021, 137);
        Line(3022, 137);
        Line(3023, 137);
        Assert.Equal(0, Assert.Single(Assert.IsType<FieldTextWait>(session.Current.Story.Wait).DisplayNames!).Member);
        Line(3024, 137);
        Line(3025, 136);
        Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.FlashWhite });
        MapPosition[] ring = [new(8,13), new(10,14), new(11,16), new(10,18), new(8,19), new(6,18), new(5,16), new(6,14)];
        for (int i = 0; i < ring.Length; i++)
            Assert.Equal((178, ring[i]), (Actor(128 + i).Sprite, Actor(128 + i).Position));
        var flash = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
        Assert.Equal(24, flash.Cue.DurationTicks);
        Accept(session, new CompletePresentation(flash.Token, flash.Cue.Kind));
        Palette(-1, -2);
        var audio = session.Definition.Exploration!.Visuals!.Audio;
        var timer = audio[session.Current.Story.Music!.Cue].TimerB;
        var boltAudio = audio[ExplorationAudio.SelectCue(audio, 119, timer)];
        Assert.Equal((119, 0xCB), (boltAudio.Command, boltAudio.TimerB));
        Assert.Equal(0xC2, timer);
        Assert.Equal(timer, audio[ExplorationAudio.SelectCue(audio, 116, timer)].TimerB);
        for (int i = 0; i < ring.Length; i++)
        {
            Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.Sound });
            var bolt = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
            Assert.Equal("SFX_BOLT_SPELL", bolt.Cue.Resource);
            Assert.Equal(3, session.Current.Exploration!.Quake);
            if (i > 0) Assert.Equal(180, Actor(136).Sprite);
            Accept(session, new CompletePresentation(bolt.Token, bolt.Cue.Kind));
        }
        Complete(session, until: s => Actor(136).Sprite == 63);
        Palette(-1, 0);
        Line(3026, 31);
        Assert.Equal(48, (int)session.Current.Story.TextSettings!.ViewSpeed);
        var view = session.Current.Story.LogicalView!;
        Assert.Equal((3 * 384, 20 * 384), (view.AX.Position, view.AY.Position));
        Assert.Equal(63, Actor(136).Sprite);
        Assert.Equal(0, session.Current.Exploration!.Quake);
        Assert.Equal(new MapPosition(63, 63), Actor(136).Position);
        for (int i = 128; i <= 135; i++) Assert.False(session.Current.Exploration.Entities.ContainsKey(new($"entity-{i}")));
        Line(3027, 7);
        Line(3028, 31);
        Complete(session, until: s => s.Story.Cursor?.Program == "source-outcome-return");
        Assert.False(session.Current.CanWaitAtInput);
        foreach (var (follower, leader, x, y) in new[] { (30, 0, -24, 0), (7, 30, 0, -24), (31, 30, 0, 24) })
            Assert.Equal(new EntityFollower(Actor(leader).Slot, x, y), Actor(follower).Follower);
    }

    [PrivateInputFact(Bundle)]
    public void CompletedGeshpBattleSkipsTheWholeSceneAndReturnsWalkingControl()
    {
        var session = Enter(out _, completed: true);
        var entry = session.Current;
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "after-battle-join" && e.Detail == "0");
        Assert.Equal("source-outcome-return", win.Snapshot.Story.Cursor?.Program);
        var lines = new List<(int, int?)>();
        Complete(session, lines);
        Assert.Empty(lines);
        AssertVictoryCustody(session, entry);
        WalkFromReturn(session, FirstActiveAnchor(entry), South);
    }

    [PrivateInputFact(Bundle)]
    public void EgressDisarmsUncompletedGeshpAndReturnsToRoftAfterPayment()
    {
        var session = Enter(out _);
        ReachBowie(session);
        var flags = session.Current.Story.Flags;
        var mp = session.Current.Battle.GetActor(Bowie).Mp;
        var spell = new SpellRef("egress", 1);
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(spell));
        Accept(session, new SelectTarget(Bowie));
        Accept(session, new Confirm());
        var text = Assert.IsType<BattleRetreatState>(session.Current.BattleRetreat);
        Assert.Equal(new SpellRetreatPayment(spell, 8), text.Payment);
        Assert.Equal("Bowie cast EGRESS level 1!", text.TextFor("Bowie"));
        Assert.Equal(mp - 8, session.Current.Battle.GetActor(Bowie).Mp);
        Assert.Contains(438, session.Current.Story.Flags);
        Accept(session, new CompleteTextReveal(text.Token));
        Assert.True(session.Current.BattleRetreat!.Revealed);
        Accept(session, new Acknowledge(text.Token));
        var lines = new List<(int, int?)>();
        Complete(session, lines);
        Assert.Empty(lines);
        Assert.Equal(flags.Where(f => f != 438).Order(), session.Current.Story.Flags.Order());
        Assert.Equal(new MapId("map-38"), session.Current.Story.EgressMap);
        var returned = session.Current.Exploration!.Party.Actors.Single(a => a.Actor == Bowie);
        Assert.Equal(returned.Progress!.MaxMp, returned.Mp);
        WalkFromReturn(session, new(new("map-38"), new(21, 27), 0), West);
    }

    [PrivateInputFact(Bundle)]
    public void DefeatedLeaderLosesGoldAndDisarmsUncompletedGeshp()
    {
        var session = Enter(out _, wounded: true);
        var gold = session.Current.Battle.Gold;
        for (int turn = 0; session.Current.Mode == SessionMode.Battle; turn++)
        {
            Assert.True(turn < 12);
            Stay(session);
            Complete(session, until: s => s.CanDebugWinBattle || s.Mode == SessionMode.Exploration);
        }
        Complete(session);
        Assert.Equal(new MapId("map-38"), session.Current.Story.EgressMap);
        Assert.Contains(488, session.Current.Story.Flags);
        Assert.Equal(gold / 2, session.Current.Exploration!.Party.Gold);
        Assert.DoesNotContain(438, session.Current.Story.Flags);
        Assert.DoesNotContain(538, session.Current.Story.Flags);
        WalkFromReturn(session, new(new("map-38"), new(21, 27), 0), West);
    }
}
