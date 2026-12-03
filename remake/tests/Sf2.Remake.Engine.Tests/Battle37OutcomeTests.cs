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

public sealed class Battle37OutcomeTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE37_OUTCOME";
    private static readonly ActorRef Bowie = new("ally-0");
    private static readonly EntityRef Peter = new("entity-7"), Astral = new("entity-31"), Lemon = new("entity-28");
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

    private static GameSession Enter(bool completed = false)
    {
        int[] flags = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 399, 440, 442, 443, 484, 485,
            486, 487, 532, 533, 534, 535, 536, 830, 833, 836, 910, 999];
        var world = Candidate.Value.World;
        var party = world.Start.Party;
        party = party.WithResources(party.Actors.Select(a => a.Actor == Bowie
            ? a with { Hp = 80, Progress = a.Progress! with { MaxHp = 80, Defense = 100 } } : a), 60);
        // On repeat, the Map53 exit reaches Map77 with the unlock held. Otherwise walk onto its zone.
        var map = world.Definition.Exploration!.Maps[new(completed ? "map-53" : "map-77")];
        var palette = map.BasePalette!;
        var start = new ExplorationStartInput(map.Map, new("entity-0"), completed ? new(10, 30) : new(57, 35),
            3, 32, completed ? [.. flags, 437, 537] : flags, party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored), textSettings: new(2, 0, 0),
            stepCounter: 0, egressMap: new("map-38"));
        var session = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(session);
        Accept(session, new Move(South));
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-37", session.Current.Battle.Definition.Encounter);
        Assert.Equal(!completed, session.Current.Story.Flags.Contains(437));
        Assert.Equal(completed, session.Current.Story.Flags.Contains(537));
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
        return new(new("map-77"), new(first.Position!.X + 16, first.Position.Y + 32), first.Facing);
    }

    private static void WalkFromReturn(GameSession session, FieldReturnAnchor anchor, ExplorationDirection direction)
    {
        var field = session.Current.Exploration!;
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Null(session.Current.Story.EnteringBattle);
        Assert.Equal(anchor, new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Accept(session, new Move(direction));
        Complete(session);
        Assert.Equal(anchor.Map, session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(anchor.Position.X + (direction == West ? -1 : 1), anchor.Position.Y),
            session.Current.Exploration.PlayerEntity.Position);
    }

    private static void AssertVictoryCustody(GameSession session, SessionSnapshot before)
    {
        var story = session.Current.Story;
        var field = session.Current.Exploration!;
        Assert.DoesNotContain(437, story.Flags);
        Assert.Contains(487, story.Flags);
        Assert.Contains(537, story.Flags);
        foreach (int flag in new[] { 28, 60, 71 }) Assert.DoesNotContain(flag, story.Flags);
        Assert.Equal(before.Story.PartyLists!.Joined, story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, story.PartyLists.Active);
        Assert.Contains(76, story.Flags);
        Assert.NotNull(field.Entities[new("entity-26")].Follower);
        Assert.DoesNotContain(field.AllEntities, e => e.Entity == Lemon);
        Assert.Equal(before.Story.EgressMap, story.EgressMap);
        Assert.Equal(before.Battle.Gold, field.Party.Gold);
        var bowie = field.Party.Actors.Single(a => a.Actor == Bowie);
        Assert.Equal(bowie.Progress!.MaxHp, bowie.Hp);
        Assert.Equal(bowie.Progress.MaxMp, bowie.Mp);
        foreach (var ally in before.Battle.Actors.Where(a => a.IsAlly))
            Assert.Equal(ally.SourceLoadout!.Items, field.Party.Actors.Single(a => a.Actor == ally.Actor).SourceLoadout!.Items);
        foreach (var reserve in before.Story.FieldPlayer!.RetainedAllies ?? [])
            Assert.Equal(reserve.SourceLoadout?.Items, field.Party.Actors.Single(a => a.Actor == reserve.Actor).SourceLoadout?.Items);
        Assert.Equal(before.Battle.ItemCustody!.OnceFlags, field.Party.ItemCustody!.OnceFlags);
        Assert.Equal(before.Battle.ItemCustody.Deals, field.Party.ItemCustody.Deals);
        Assert.Equal(before.Battle.ItemCustody.Depot, field.Party.ItemCustody.Depot);
    }

    [PrivateInputFact(Bundle)]
    public void LemonLeavesAfterTheUnmaskingAndThePartyCanWalkFromItsBattlePosition()
    {
        var session = Enter();
        ReachBowie(session);
        var start = session.Current.Battle.GetActor(Bowie).Position!;
        FinishMovement(session, Accept(session, new Move(West)));
        Stay(session);
        Complete(session, until: s => s.CanDebugWinBattle);
        var entry = session.Current;
        Assert.Equal(new MapPosition(start.X - 1, start.Y), entry.Battle.GetActor(Bowie).Position);
        var anchor = FirstActiveAnchor(entry);
        Assert.Contains((ushort)(70 | 128), entry.Battle.GetActor(new("enemy-0")).SourceLoadout!.Items);
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "outcome-program-started" && e.Detail == "Victory");

        ExplorationEntity Actor(int id) => session.Current.Exploration!.Entities[new($"entity-{id}")];
        void Cue(PresentationCueKind kind, string resource, EntityRef actor) =>
            Complete(session, until: s => s.Story.Wait is PresentationWait w &&
                w.Cue.Kind == kind && w.Cue.Resource == resource && w.Cue.Entity == actor);
        void Jump(EntityRef actor) => Complete(session, until: s => s.Story.Wait is EntityWait w && w.Entity == actor);
        Complete(session, until: s => s.Story.Wait is FullFadeWait { Kind: PresentationCueKind.FadeIn } &&
            s.Exploration!.Entities.ContainsKey(Lemon));
        Assert.Equal(anchor, session.Current.Story.OutcomeReturn);
        Assert.Equal(new MapPosition(35, 59), Actor(28).Position);
        Assert.Equal(57, Actor(28).Sprite);
        Assert.Equal(255, Actor(28).Motion.AnimationCounter);
        Assert.Equal(1, Actor(28).Motion.FlagsB & 3); // ac_orientLeft pose bits
        Assert.Equal(new MapPosition(37, 59), Actor(30).Position);
        Assert.Equal(new MapPosition(34, 57), Actor(31).Position);
        Assert.Equal(new MapPosition(63, 62), Actor(26).Position);

        EntityRef?[] speakers = [Peter, Astral, Astral, null, Lemon, Astral, Peter, Peter, Astral, Lemon,
            Lemon, Lemon, Lemon, Astral, Lemon, Astral, Astral, Astral, Lemon, Lemon, Lemon, Astral,
            Astral, Lemon, Lemon, Lemon, Astral, Peter, Peter, Astral, Astral];
        for (int id = 2972; id <= 3002; id++)
        {
            var speaker = speakers[id - 2972];
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, speaker);
            Assert.Equal(speaker, Assert.IsType<OpenTextWindow>(session.Current.Story.TextWindow).Speaker);
            var names = Assert.IsType<FieldTextWait>(session.Current.Story.Wait).DisplayNames!;
            if (id is 2977 or 2980 or 2990 or 2998 or 2999 or 3001)
                Assert.Equal(Enumerable.Repeat((int?)28, id == 2980 ? 2 : 1), names.Select(n => n.Member));
            if (id == 3002) Assert.Equal(entry.Story.PartyLists!.Active.First(), Assert.Single(names).Member);
            switch (id)
            {
                case 2976:
                    Jump(Astral);
                    var firstJump = session.Current.Story.Wait!.Token;
                    Complete(session, until: s => s.Story.Wait is EntityWait w && w.Entity == Astral && w.Token != firstJump);
                    break;
                case 2977:
                    Cue(PresentationCueKind.Gesture, "shiver", Peter);
                    break;
                case 2978:
                    Cue(PresentationCueKind.Gesture, "shiver", Lemon);
                    Cue(PresentationCueKind.EntityEffect, "flash-white", Lemon);
                    Assert.Equal(60, Assert.IsType<PresentationWait>(session.Current.Story.Wait).Cue.DurationTicks);
                    break;
                case 2982:
                    Assert.Equal(3, Actor(28).Motion.Facing);
                    Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 5 });
                    Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 120 });
                    break;
                case 2985:
                    Jump(Lemon);
                    break;
                case 2991:
                    Assert.Equal(new MapPosition(35, 61), Actor(28).Position);
                    break;
                case 2998:
                    Assert.Equal((35 * 384, 64 * 384), ((int)Actor(28).Motion.X, (int)Actor(28).Motion.Y));
                    Assert.False(Actor(28).Motion.IsMoving);
                    break;
            }
        }
        Assert.DoesNotContain(537, session.Current.Story.Flags);
        Complete(session);
        AssertVictoryCustody(session, entry);
        WalkFromReturn(session, anchor, West);
    }

    [PrivateInputFact(Bundle)]
    public void CompletedBattleSkipsLemonAndReturnsWithoutRecruitmentOrRewards()
    {
        var session = Enter(completed: true);
        var entry = session.Current;
        var anchor = FirstActiveAnchor(entry);
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "after-battle-join" && e.Detail == "0");
        Assert.Equal("source-outcome-return", win.Snapshot.Story.Cursor?.Program);
        var lines = new List<(int, int?)>();
        Complete(session, lines);
        Assert.Empty(lines);
        AssertVictoryCustody(session, entry);
        WalkFromReturn(session, anchor, West);
    }

    [PrivateInputFact(Bundle)]
    public void PaidEgressReturnsToTheRecordedRoftChurch()
    {
        var session = Enter();
        ReachBowie(session);
        var mp = session.Current.Battle.GetActor(Bowie).Mp;
        var spell = new SpellRef("egress", 1);
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(spell));
        Accept(session, new SelectTarget(Bowie));
        Accept(session, new Confirm());
        var text = Assert.IsType<BattleRetreatState>(session.Current.BattleRetreat);
        Assert.Equal(Bowie, text.Actor);
        Assert.Equal(new SpellRetreatPayment(spell, 8), text.Payment);
        Assert.Equal(mp - 8, session.Current.Battle.GetActor(Bowie).Mp);
        Assert.Equal(BattleRetreatPhase.Text, text.Phase);
        Accept(session, new CompleteTextReveal(text.Token));
        Assert.True(session.Current.BattleRetreat!.Revealed);
        Accept(session, new Acknowledge(text.Token));
        Complete(session);
        Assert.DoesNotContain(537, session.Current.Story.Flags);
        Assert.Equal(new MapId("map-38"), session.Current.Story.EgressMap);
        WalkFromReturn(session, new(new("map-38"), new(21, 27), 0), West);
    }
}
