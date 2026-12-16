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
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class Battle40OutcomeTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE40_OUTCOME";
    private static readonly ActorRef Bowie = new("ally-0"), Peter = new("ally-7");
    private static readonly FieldReturnAnchor Roft = new(new("map-38"), new(21, 27), 0);
    private static readonly WorkingMapBlockCopy FirstRegion = new(11, 53, 7, 18, 13, 8);
    private static readonly WorkingMapBlockCopy SecondRegion = new(0, 52, 13, 10, 10, 7);
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate = new(() =>
    {
        string root = PrivateInputFactAttribute.RequireInput(Bundle);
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
        var world = Candidate.Value.World;
        var map = world.Definition.Exploration!.Maps[new("map-28")];
        var carried = world.Start.Party;
        var actors = carried.Actors.Select(a => a.Actor == Peter
            ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a);
        var party = new BattleStartInput(carried.Encounter, actors, carried.MainSeed, carried.ThinkingSeed, 61,
            carried.NewBattle, carried.ActiveAllies, itemCustody: new([14], new Dictionary<byte, byte> { [25] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 7, 28, 32, 39, 67, 70, 71, 76, 80, 387, 399, 440, 490, 539, 902, 910, 930];
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(16, 16), 1, 32,
            completed ? [.. flags, 388, 540] : flags, party,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Roft.Map);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(session);
        Accept(session, new Move(North));
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-40", session.Current.Battle.Definition.Encounter);
        Assert.Contains(490, session.Current.Story.Flags);
        Assert.Contains(387, session.Current.Story.Flags);
        Assert.Equal(completed, session.Current.Story.Flags.Contains(388));
        Assert.Equal(!completed, session.Current.Story.Flags.Contains(440));
        Assert.Equal(completed, session.Current.Story.Flags.Contains(540));
        return session;
    }

    private static void ReachBowie(GameSession session)
    {
        for (int turn = 0; session.Current.Selection!.Actor != Bowie; turn++)
        {
            Assert.True(turn < 12, "Bowie did not reach player input");
            Stay(session);
            Complete(session, until: s => s.CanDebugWinBattle);
        }
    }

    private static FieldReturnAnchor Anchor(SessionSnapshot before)
    {
        var first = before.Battle.GetActor(new($"ally-{before.Story.PartyLists!.Active.First()}"));
        return new(new("map-54"), first.Position!, first.Facing);
    }

    private static void Walk(GameSession session, FieldReturnAnchor anchor, ExplorationDirection step, MapPosition next)
    {
        var field = session.Current.Exploration!;
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Null(session.Current.Story.EnteringBattle);
        Assert.Equal(anchor, new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Accept(session, new Move(step));
        Complete(session);
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Equal((anchor.Map, next), (session.Current.Exploration!.Map, session.Current.Exploration.PlayerEntity.Position));
    }

    private static void CheckVictoryReturn(GameSession session, SessionSnapshot before)
    {
        var story = session.Current.Story;
        var field = session.Current.Exploration!;
        Assert.Equal(before.Story.Flags.Where(f => f != 440).Append(540).Distinct().Order(), story.Flags.Order());
        Assert.Equal(before.Story.PartyLists!.Joined, story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, story.PartyLists.Active);
        Assert.Equal(Roft.Map, story.EgressMap);
        Assert.Equal(before.Battle.Gold, field.Party.Gold);
        foreach (var a in before.Battle.Actors.Where(a => a.IsAlly))
            Assert.Equal(a.SourceLoadout!.Items, field.Party.Actors.Single(b => b.Actor == a.Actor).SourceLoadout!.Items);
        foreach (var a in before.Story.FieldPlayer!.RetainedAllies ?? [])
            Assert.Equal(a.SourceLoadout?.Items, field.Party.Actors.Single(b => b.Actor == a.Actor).SourceLoadout?.Items);
        Assert.Contains((ushort)67, field.Party.Actors.Single(a => a.Actor == Peter).SourceLoadout!.Items);
        Assert.Equal(before.Battle.ItemCustody!.OnceFlags, field.Party.ItemCustody!.OnceFlags);
        Assert.Equal(before.Battle.ItemCustody.Deals, field.Party.ItemCustody.Deals);
        Assert.Equal(before.Battle.ItemCustody.Depot, field.Party.ItemCustody.Depot);
        Assert.IsType<MapPopulationSource>(field.PopulationSource);
        Assert.Same(field.Definition.Population, field.Population);
        Assert.NotNull(field.Entities[new("entity-31")].Follower);
        Assert.DoesNotContain(field.AllEntities, entity => entity.Sprite is 160 or 173);
        var expected = field.Definition.Layout.ApplyBlockCopy(FirstRegion);
        if (story.Flags.Contains(388)) expected = expected.ApplyBlockCopy(SecondRegion);
        Assert.Equal(expected.Words, field.Layout.Words);
        var anchor = Anchor(before);
        Walk(session, anchor, South, new(anchor.Position.X, anchor.Position.Y + 1));
    }

    [PrivateInputFact(Bundle)]
    public void OddEyeSaysFarewellBeforeThePartyWalksFromItsBattlePosition()
    {
        var session = Enter();
        ReachBowie(session);
        var from = session.Current.Battle.GetActor(Bowie).Position!;
        FinishMovement(session, Accept(session, new Move(North)));
        Stay(session);
        Complete(session, until: s => s.CanDebugWinBattle);
        var before = session.Current;
        Assert.Equal(new MapPosition(from.X, from.Y - 1), Anchor(before).Position);
        var drops = Assert.IsType<EnemyItemDropDefinition>(before.Battle.Definition.ItemDrops);
        Assert.Equal(new EnemyDropRow[] { new(40, 142, 7, 17), new(40, 128, 68, 28) }, drops.Rows);
        foreach (var row in drops.Rows)
        {
            var actor = before.Battle.Definition.Initialization!.SourceCombatants[row.EnemySlot];
            Assert.Equal(row.EnemySlot, drops.EnemySlots[actor]);
            Assert.Contains((ushort)(row.ItemId == 68 ? 0xc4 : 7), before.Battle.GetActor(actor).SourceLoadout!.Items);
            Assert.Equal(row.ItemId == 68, drops.Items[row.ItemId].Rare);
            Assert.DoesNotContain(row.OnceFlag, before.Battle.ItemCustody!.OnceFlags);
        }
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, o => o.Kind == "outcome-program-started" && o.Detail == "Victory");
        Assert.Equal(Anchor(before), win.Snapshot.Story.OutcomeReturn);
        ObserveFarewell(session);
        Complete(session);
        CheckVictoryReturn(session, before);
    }

    private static void ObserveFarewell(GameSession session)
    {
        ExplorationEntity Actor(int id) => session.Current.Exploration!.Entities[new($"entity-{id}")];
        Complete(session, until: s => s.Exploration!.PopulationSource is ProgramPopulationSource);
        var initial = session.Current.Exploration!.Layout;
        Assert.Equal(new MapPosition(15, 10), Actor(0).Position);
        Assert.Equal((160, new MapPosition(15, 8)), (Actor(131).Sprite, Actor(131).Position));

        void Music(string cue, int command, int timer)
        {
            Complete(session, until: s => s.Story.Wait is PresentationWait sound && sound.Cue.Resource == cue);
            var binding = session.Definition.Exploration!.Visuals!.Audio[session.Current.Story.Music!.Cue];
            Assert.Equal((command, timer), (binding.Command, binding.TimerB));
            Assert.True(binding.SampleFrames > 0);
        }
        Music("MUSIC_SAD_THEME_1", 16, 0xd1);
        var backup = initial.ApplyBlockCopy(new(11, 6, 44, 0, 11, 29));
        var after = backup.ApplyBlockCopy(SecondRegion);
        Assert.False(backup.Words.SequenceEqual(after.Words));
        Assert.Equal(after.Words, session.Current.Exploration!.Layout.Words);
        Assert.DoesNotContain(388, session.Current.Story.Flags);
        Assert.Equal(new MapPosition(15, 6), Actor(31).Position);
        Assert.Equal(new MapPosition(63, 62), Actor(26).Position);
        Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 60 });
        int[] speakers = [131, 131, 0, 131, 131, 7, 131, 0, 131, 131, 7, 131, 131, 131, 7, 28, 31, 31];
        for (int id = 3065; id <= 3082; id++)
        {
            if (id == 3079)
            {
                ObserveDeparture(session);
                Music("MUSIC_SAD_THEME_3", 15, 0xc0);
            }
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, new($"entity-{speakers[id - 3065]}"));
            var story = session.Current.Story;
            Assert.DoesNotContain(540, story.Flags);
            if (id is 3065 or 3071 or 3076 or 3079)
            {
                var names = Assert.IsType<FieldTextWait>(story.Wait).DisplayNames!;
                Assert.Equal(id is 3065 or 3079 ? 0 : 7, Assert.Single(names).Member);
            }
            if (id == 3078) Assert.Equal(new MapPosition(14, 8), Actor(7).Position);
        }
        Complete(session, until: s => s.Story.Cursor?.Program == "source-outcome-return");
        foreach (var (follower, leader) in new[] { (7, 0), (31, 7), (28, 31) })
            Assert.Equal(new EntityFollower(Actor(leader).Slot, -24, 0), Actor(follower).Follower);
    }

    private static void ObserveDeparture(GameSession session)
    {
        void Flash(int ticks)
        {
            Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.EntityEffect });
            var cue = Assert.IsType<PresentationWait>(session.Current.Story.Wait).Cue;
            Assert.Equal(("flash-white", new EntityRef("entity-131"), ticks), (cue.Resource, cue.Entity, cue.DurationTicks));
        }
        Flash(32);
        Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 8 });
        var field = session.Current.Exploration!;
        for (int id = 128; id <= 130; id++) Assert.Equal(173, field.Entities[new($"entity-{id}")].Sprite);
        var effect = field.Entities[new("entity-128")];
        Assert.Equal(new MapPosition(15, 8), effect.Position);
        var wait = Assert.IsType<TickWait>(session.Current.Story.Wait);
        Complete(session, until: s => s.Story.Wait is TickWait next && next.Token != wait.Token);
        Assert.True(session.Current.Exploration!.Entities[effect.Entity].Motion.X > effect.Motion.X);
        Flash(124);
        for (int id = 128; id <= 130; id++)
            Assert.False(session.Current.Exploration!.TryResolveEntity(new($"entity-{id}"), out _));
        Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.SoundFade });
        Assert.False(session.Current.Exploration!.TryResolveEntity(new("entity-131"), out _));
        Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 120 });
    }

    [PrivateInputFact(Bundle)]
    public void HeldCompletionSkipsFarewellAndRebuildsBothRegionCopies()
    {
        var session = Enter(completed: true);
        var before = session.Current;
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, o => o.Kind == "after-battle-join" && o.Detail == "0");
        Assert.Equal("source-outcome-return", win.Snapshot.Story.Cursor?.Program);
        Assert.Equal(Anchor(before), win.Snapshot.Story.OutcomeReturn);
        var lines = new List<(int, int?)>();
        Complete(session, lines);
        Assert.Empty(lines);
        CheckVictoryReturn(session, before);
    }

    [PrivateInputFact(Bundle)]
    public void PaidEgressReturnsToRoftWithTheOddEyeUnlockPolicy()
    {
        foreach (bool completed in new[] { false, true })
        {
            var session = Enter(completed);
            ReachBowie(session);
            var before = session.Current;
            Assert.False(before.Story.EnteringBattle!.Outcome!.FixedEgress);
            var spell = new SpellRef("egress", 1);
            Accept(session, new Confirm());
            Accept(session, new SelectSpell(spell));
            Accept(session, new SelectTarget(Bowie));
            Accept(session, new Confirm());
            var text = Assert.IsType<BattleRetreatState>(session.Current.BattleRetreat);
            Assert.Equal(new SpellRetreatPayment(spell, 8), text.Payment);
            Assert.Equal(before.Battle.GetActor(Bowie).Mp - 8, session.Current.Battle.GetActor(Bowie).Mp);
            Accept(session, new CompleteTextReveal(text.Token));
            Assert.True(session.Current.BattleRetreat!.Revealed);
            Accept(session, new Acknowledge(text.Token));
            if (completed)
            {
                // The ordinary repeat scan has already cleared F440. Supply an armed copy at close
                // to observe the retreat's conditional clear independently of that earlier scan.
                var effect = session.Current.BattleRetreat!;
                Accept(session, new CompletePresentation(effect.Token, effect.CompletionKind));
                var current = session.Current;
                var close = current.BattleRetreat!;
                var armed = current.WithStory(current.Story.Copy(null, flags: current.Story.Flags.Append(440)));
                var result = BattleRetreatContinuation.Submit(session.Definition, armed,
                    new CompletePresentation(close.Token, close.CompletionKind), session.Rules);
                Assert.Null(result.Failure);
                Assert.Contains(result.Observations, e => e.Kind == "battle-unlock-cleared" && e.Detail == "440");
                Assert.DoesNotContain(440, result.Snapshot.Story.Flags);
                Assert.Contains(540, result.Snapshot.Story.Flags);
            }
            Complete(session);
            Assert.Equal(before.Story.Flags.Order(), session.Current.Story.Flags.Order());
            Assert.Equal(!completed, session.Current.Story.Flags.Contains(440));
            Assert.Equal(completed, session.Current.Story.Flags.Contains(540));
            Assert.Equal(Roft.Map, session.Current.Story.EgressMap);
            Assert.Equal(before.Battle.Gold, session.Current.Exploration!.Party.Gold);
            Walk(session, Roft, West, new(20, 27));
        }
    }
}
