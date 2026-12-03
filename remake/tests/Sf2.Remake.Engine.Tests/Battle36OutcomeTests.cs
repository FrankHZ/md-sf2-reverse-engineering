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

public sealed class Battle36OutcomeTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE36_OUTCOME";
    private static readonly ActorRef Bowie = new("ally-0");
    private static readonly EntityRef Geshp = new("entity-128");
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
        // Post-Roft, seen intro, Bowie and Peter active, Astral and unjoined Zynk following.
        int[] flags = [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 399, 436, 440, 442, 443,
            484, 485, 486, 532, 533, 534, 535, 830, 833, 836, 910, 999];
        var world = Candidate.Value.World;
        var party = world.Start.Party;
        // Use the admitted standalone Bowie's HP and defense so he can finish a turn here.
        party = party.WithResources(party.Actors.Select(a => a.Actor == Bowie
            ? a with { Hp = 80, Progress = a.Progress! with { MaxHp = 80, Defense = 100 } } : a), 60);
        var map = world.Definition.Exploration!.Maps[new("map-77")];
        var palette = map.BasePalette!;
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(57, 35), 1, 32,
            completed ? [.. flags, 536] : flags, party, display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-38"));
        var session = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(session);
        Accept(session, new Move(North));
        Complete(session, until: state => state.CanDebugWinBattle);
        Assert.Equal("battle-36", session.Current.Battle.Definition.Encounter);
        Assert.Equal(!completed, session.Current.Story.Flags.Contains(436));
        Assert.Equal(completed, session.Current.Story.Flags.Contains(536));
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

    private static void WalkFromReturn(GameSession session, FieldReturnAnchor anchor, ExplorationDirection step = East)
    {
        var field = session.Current.Exploration!;
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Null(session.Current.Story.EnteringBattle);
        Assert.Equal(anchor, new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Assert.Equal(FullFadeVisibility.BaseRestored, session.Current.Story.Display!.Visibility);
        Assert.Equal(session.Current.Story.Display.Base, session.Current.Story.Display.Current);
        Accept(session, new Move(step));
        Complete(session);
        Assert.Equal(anchor.Map, session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(anchor.Position.X + (step == East ? 1 : -1), anchor.Position.Y),
            session.Current.Exploration.PlayerEntity.Position);
    }

    [PrivateInputFact(Bundle)]
    public void GeshpSceneReturnsToTheMovedFirstAllyWithThePartyAndDropCustodyIntact()
    {
        var session = Enter();
        ReachBowie(session);
        var initial = session.Current.Battle.GetActor(Bowie).Position!;
        FinishMovement(session, Accept(session, new Move(West)));
        Stay(session);
        Complete(session, until: state => state.CanDebugWinBattle || state.Mode == SessionMode.Exploration);
        var entry = session.Current;
        Assert.True(entry.CanDebugWinBattle, $"{entry.Mode} {entry.StopReason} {entry.Story.Cursor} {entry.Story.Continuation}");
        var members = MapPartyMembership.Rebuild(entry.Story.Flags, session.Definition.Exploration!.PartyFlags!);
        var first = Assert.Single(entry.Battle.Actors, a => a.Deployment.Initialization?.AllyPartyMember == members.Active.First());
        Assert.Equal(Bowie, first.Actor);
        Assert.Equal(new MapPosition(initial.X - 1, initial.Y), first.Position);
        var anchor = new FieldReturnAnchor(new("map-53"), first.Position!, first.Facing);
        var drops = Assert.IsType<EnemyItemDropDefinition>(entry.Battle.Definition.ItemDrops);
        var executioner = entry.Battle.GetActor(new("enemy-0"));
        Assert.Equal((byte)28, executioner.Deployment.SourceEnemy);
        Assert.Equal((byte)128, drops.EnemySlots[executioner.Actor]);
        Assert.Equal(new EnemyDropRow(36, 128, 66, 25), Assert.Single(drops.Rows));
        Assert.Contains((ushort)(66 | 0x80), executioner.SourceLoadout!.Items);
        Assert.DoesNotContain((byte)25, entry.Battle.ItemCustody!.OnceFlags);

        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "outcome-program-started" && e.Detail == "Victory");
        ExplorationEntity Actor(int id) => session.Current.Exploration!.Entities[new($"entity-{id}")];
        void Effect(string name) => Complete(session, until: state => state.Story.Wait is PresentationWait cue &&
            cue.Cue.Kind == PresentationCueKind.EntityEffect && cue.Cue.Resource == name && cue.Cue.Entity == Geshp);
        Effect("mosaic-out");
        Assert.Equal(anchor, session.Current.Story.OutcomeReturn);
        Assert.Equal(new MapPosition(11, 20), session.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(new MapPosition(10, 19), Actor(7).Position);
        Assert.Equal(new MapPosition(12, 19), Actor(31).Position);
        Assert.Equal(new MapPosition(63, 62), Actor(26).Position);
        Assert.Equal(new MapPosition(11, 23), Actor(128).Position);
        Assert.Equal(new MapPosition(11, 19), Actor(129).Position);
        Complete(session, until: state => state.Story.Wait is FullFadeWait { Kind: PresentationCueKind.FadeIn });
        Effect("mosaic-in");
        Complete(session, until: state => state.Story.Wait is EntityWait jump && jump.Entity == Geshp);
        Complete(session, until: state => state.Story.Wait is TickWait { Remaining: 5 });
        Complete(session, until: state => state.Story.Wait is TickWait { Remaining: 120 });
        Assert.NotNull(Actor(128).Actions);
        for (int id = 2953; id <= 2955; id++)
        {
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, Geshp);
            Assert.Equal(id == 2955 ? 1 : 3, Actor(128).Motion.Facing);
        }
        Assert.Equal(members.Active.First(), Assert.Single(Assert.IsType<FieldTextWait>(session.Current.Story.Wait).DisplayNames!).Member);
        Effect("mosaic-out");
        Assert.DoesNotContain(536, session.Current.Story.Flags);
        Complete(session, until: state => state.Story.Flags.Contains(536));
        Assert.Equal(new EntityFollower(Actor(0).Slot, -24, 0), Actor(129).Follower);
        Assert.Equal(new EntityFollower(Actor(129).Slot, 0, -24), Actor(7).Follower);
        Assert.Equal(new EntityFollower(Actor(129).Slot, 0, 24), Actor(31).Follower);
        Complete(session);
        var field = session.Current.Exploration!;
        Assert.DoesNotContain(436, session.Current.Story.Flags);
        Assert.Contains(536, session.Current.Story.Flags);
        foreach (int flag in new[] { 486, 76, 26, 58, 437, 537 })
            Assert.Equal(entry.Story.Flags.Contains(flag), session.Current.Story.Flags.Contains(flag));
        var returned = MapPartyMembership.Rebuild(session.Current.Story.Flags, session.Definition.Exploration.PartyFlags!);
        Assert.Equal(members.Joined, returned.Joined);
        Assert.Equal(members.Active, returned.Active);
        Assert.Equal(entry.Battle.Gold, field.Party.Gold);
        Assert.Equal(entry.Story.EgressMap, session.Current.Story.EgressMap);
        foreach (var actor in entry.Battle.Actors.Where(a => a.IsAlly))
            Assert.Equal(actor.SourceLoadout!.Items, field.Party.Actors.Single(a => a.Actor == actor.Actor).SourceLoadout!.Items);
        foreach (var reserve in entry.Story.FieldPlayer!.RetainedAllies ?? [])
            Assert.Equal(reserve.SourceLoadout?.Items, field.Party.Actors.Single(a => a.Actor == reserve.Actor).SourceLoadout?.Items);
        Assert.Equal(entry.Battle.ItemCustody.OnceFlags, field.Party.ItemCustody!.OnceFlags);
        Assert.Equal(entry.Battle.ItemCustody.Deals, field.Party.ItemCustody.Deals);
        Assert.Equal(entry.Battle.ItemCustody.Depot, field.Party.ItemCustody.Depot);
        WalkFromReturn(session, anchor);
    }

    [PrivateInputFact(Bundle)]
    public void AlreadyCompletedBattleSkipsGeshpAndReturnsToTheField()
    {
        var session = Enter(completed: true);
        var bowie = session.Current.Battle.GetActor(Bowie);
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "outcome-program-started" && e.Detail == "Victory");
        Assert.Equal("source-outcome-return", win.Snapshot.Story.Cursor?.Program);
        var lines = new List<(int, int?)>();
        Complete(session, lines);
        Assert.Empty(lines);
        Assert.Contains(536, session.Current.Story.Flags);
        Assert.DoesNotContain(436, session.Current.Story.Flags);
        WalkFromReturn(session, new(new("map-53"), bowie.Position!, bowie.Facing));
    }

    [PrivateInputFact(Bundle)]
    public void PaidEgressReturnsToTheRecordedRoftChurch()
    {
        var session = Enter();
        ReachBowie(session);
        var leader = session.Current.Battle.GetActor(Bowie);
        var spell = new SpellRef("egress", 1);
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(spell));
        Accept(session, new SelectTarget(Bowie));
        Accept(session, new Confirm());
        var text = Assert.IsType<BattleRetreatState>(session.Current.BattleRetreat);
        Assert.Equal(BattleRetreatPhase.Text, text.Phase);
        Assert.Equal(Bowie, text.Actor);
        Assert.Equal(new SpellRetreatPayment(spell, 8), text.Payment);
        Assert.Equal(leader.Mp - 8, session.Current.Battle.GetActor(Bowie).Mp);
        Accept(session, new CompleteTextReveal(text.Token));
        Accept(session, new Acknowledge(text.Token));
        Complete(session);
        Assert.DoesNotContain(536, session.Current.Story.Flags);
        Assert.Equal(new MapId("map-38"), session.Current.Story.EgressMap);
        WalkFromReturn(session, new(new("map-38"), new(21, 27), 0), West);
    }
}
