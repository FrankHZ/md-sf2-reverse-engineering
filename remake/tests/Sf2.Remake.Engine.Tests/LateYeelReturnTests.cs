using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Persistence;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class LateYeelReturnTests
{
    private const string Bundle = "SF2_PRIVATE_YEEL_WORLD";
    private static DisplayCatalog? Catalog;
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(() =>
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
        Catalog = catalog.Catalog;
        return world;
    });


    private static void Walk(GameSession session, string directions)
    {
        foreach (char direction in directions)
        {
            Accept(session, new Move(direction switch
            {
                'N' => ExplorationDirection.North,
                'S' => ExplorationDirection.South,
                'E' => ExplorationDirection.East,
                _ => ExplorationDirection.West,
            }));
            Complete(session);
        }
    }

    [PrivateInputFact(Bundle)]
    public void PianoOpensTheChurchAndOrdinaryStairReachesTheUndergroundScene()
    {
        var s = StartAt(Candidate.Value, 66, new(18, 21), History(944), egress: 38);
        Walk(s, "S");
        Walk(s, "ESSSSSSSSSEEEEEESESESSSSSSSSEEENNEEENNNNNN");
        Assert.Equal(new MapPosition(22, 12), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, "N");
        Assert.Equal(new MapPosition(22, 12), s.Current.Exploration!.PlayerEntity.Position);
        Accept(s, new Search());
        Complete(s, until: state => state.Story.Wait is ChoiceWait);
        Accept(s, new ChoiceHeldInput(s.Current.Story.Wait!.Token, false));
        Complete(s, until: state => state.Story.Wait is ChoiceWait { Work.Phase: ChoicePhase.Input });
        Accept(s, new ChooseDialogue(((ChoiceWait)s.Current.Story.Wait!).Token, false));
        Complete(s);
        Assert.DoesNotContain(940, s.Current.Story.Flags);
        Accept(s, new Search(false));
        Complete(s, until: state => state.Story.Wait is ChoiceWait);
        Accept(s, new ChoiceHeldInput(s.Current.Story.Wait!.Token, false));
        Complete(s, until: state => state.Story.Wait is ChoiceWait { Work.Phase: ChoicePhase.Input });
        Accept(s, new PollChoice(s.Current.Story.Wait!.Token, ChoiceInput.Cancel));
        Complete(s);
        Assert.DoesNotContain(940, s.Current.Story.Flags);
        Accept(s, new Search(false));
        Complete(s, until: state => state.Story.Wait is ChoiceWait);
        Accept(s, new ChoiceHeldInput(s.Current.Story.Wait!.Token, false));
        Complete(s, until: state => state.Story.Wait is ChoiceWait { Work.Phase: ChoicePhase.Input });
        Accept(s, new ChooseDialogue(((ChoiceWait)s.Current.Story.Wait!).Token, true));
        Complete(s, until: state => state.Story.Wait is PresentationWait { Cue.SoundCommand: 93 });
        Assert.DoesNotContain(940, s.Current.Story.Flags);
        Assert.NotEqual(s.Current.Exploration!.Layout[32, 45], s.Current.Exploration.Layout[11, 4]);
        Complete(s);
        Assert.Contains(940, s.Current.Story.Flags);
        Assert.Equal(s.Current.Exploration!.Layout[32, 45], s.Current.Exploration.Layout[11, 4]);
        Accept(s, new Search(false));
        Complete(s);
        Assert.True(s.Current.CanWaitAtInput);
        Walk(s, "WSSWWSSSSSSWWWWWWNNNNNNNWWNNNN");
        Assert.Equal(new MapPosition(11, 9), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, "N");
        Assert.Contains(941, s.Current.Story.Flags);
        Walk(s, "NNNN");
        Assert.Contains(942, s.Current.Story.Flags);
        Walk(s, "WSWWWWN");
        Assert.Equal(new MapPosition(23, 53), s.Current.Exploration!.PlayerEntity.Position);
        Accept(s, new Interact(new("entity-27")));
        Complete(s);
        Assert.Contains(27, s.Current.Story.Flags);
        Walk(s, "EENEN");
        Accept(s, new Interact(new("entity-128")));
        Complete(s, until: state => state.Story.Wait is ChurchWait);
        Accept(s, new LeaveChurch(s.Current.Story.Wait!.Token));
        Complete(s);
        Assert.Equal(new MapId("map-38"), s.Current.Story.EgressMap);
        s = ColdRestore(s);
        var record = s.QueryFieldSnapshot(church: true);
        Assert.True(record.Allowed, record.Error);
        var published = s.RecordChurchSnapshot(record.SessionId, record.Revision, _ => true);
        Assert.Null(published.Error);
        Assert.Equal(new MapId("map-5"), s.Current.Story.EgressMap);
        s = ColdRestore(s);
        Assert.Equal(s.Current.Exploration!.Layout[32, 45], s.Current.Exploration.Layout[11, 4]);
        WalkTo(s, new(4, 57));
        Assert.Equal(new MapPosition(11, 4), s.Current.Exploration!.PlayerEntity.Position);
        WalkTo(s, new(21, 42));
        Assert.True(s.Current.Story.Flags.Contains(28), $"Player={s.Current.Exploration!.PlayerEntity.Position}; flags={string.Join(",",s.Current.Story.Flags)}");
        Assert.Contains(71, s.Current.Story.Flags);
        Assert.Contains(945, s.Current.Story.Flags);
        WalkTo(s, new(21, 43));
        Assert.Equal(new MapId("map-66"), s.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(19, 24), s.Current.Exploration.PlayerEntity.Position);
    }

    [PrivateInputFact(Bundle)]
    public void PriorLemonAndOpenedDevilsHeadTakeBothAlternateScenesWithoutASecondJoin()
    {
        var s = StartAt(Candidate.Value, 66, new(18, 21), History(28, 71, 930, 940, 944), egress: 38);
        Walk(s, "S");
        Assert.Equal(new MapPosition(11, 10), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, "N");
        var texts = new List<(int Id, int? Speaker)>();
        Accept(s, new Move(ExplorationDirection.North));
        Complete(s, texts);
        Assert.Contains(941, s.Current.Story.Flags);
        Assert.Contains(texts, row => row.Id == 3434);
        Assert.DoesNotContain(texts, row => row.Id == 3426);
        Walk(s, "NN");
        Accept(s, new Move(ExplorationDirection.North));
        texts.Clear();
        Complete(s, texts);
        Assert.Contains(942, s.Current.Story.Flags);
        Assert.Contains(texts, row => row.Id == 3468);
        Assert.DoesNotContain(texts, row => row.Id == 3446);
        Assert.Single(s.Current.Exploration!.AllEntities, actor => actor.Entity == new EntityRef("entity-28"));
        Assert.Contains(28, s.Current.Story.Flags);
        Assert.Contains(71, s.Current.Story.Flags);
        Assert.Contains(930, s.Current.Story.Flags);
        WalkTo(s, new(4, 57));
        Assert.Equal(new MapPosition(11, 4), s.Current.Exploration!.PlayerEntity.Position);
    }

    private static void WalkTo(GameSession session, MapPosition destination)
    {
        var blocked = new HashSet<(MapPosition, char)>();
        for (int step = 0; step < 256; step++)
        {
            var world = session.Current.Exploration!;
            var start = world.PlayerEntity.Position;
            if (start == destination) return;
            var queue = new Queue<MapPosition>();
            var paths = new Dictionary<MapPosition, string> { [start] = "" };
            queue.Enqueue(start);
            while (queue.TryDequeue(out var position) && !paths.ContainsKey(destination))
                foreach (var (direction, key) in new[] {
                    (ExplorationDirection.North, 'N'), (ExplorationDirection.South, 'S'),
                    (ExplorationDirection.East, 'E'), (ExplorationDirection.West, 'W') })
                {
                    if (blocked.Contains((position, key))) continue;
                    var move = world.Definition.Traversal.TryMove(world.Layout, position, direction);
                    if (move.Outcome != OriginalMapTraversalOutcome.Moved || paths.ContainsKey(move.Position)) continue;
                    paths.Add(move.Position, paths[position] + key);
                    queue.Enqueue(move.Position);
                }
            Assert.True(paths.ContainsKey(destination), $"No route from {start} to {destination}");
            var route = paths[destination];
            for (int attempt = 0; attempt < 2; attempt++)
            {
                Walk(session, route[0].ToString());
                if (session.Current.Exploration!.PlayerEntity.Position != start) break;
            }
            if (session.Current.Exploration!.PlayerEntity.Position == start)
                blocked.Add((start, route[0]));
            else if (route.Length == 1) return; // The destination can perform a stair/exit transfer.
        }
        Assert.Fail($"Walking did not reach {destination}");
    }


    [PrivateInputFact(Bundle)]
    public void JoinedLemonRevisitSelectsTheLateBodyAndKeepsIndependentFollowing()
    {
        Assert.Equal("ms-map5-flag28", Candidate.Value.Definition.Exploration!.Maps[new("map-5")]
            .SelectedSetup([28])!.Value);
        foreach (bool follower in new[] { false, true })
        {
            var s = StartAt(Candidate.Value, 66, new(18, 21),
                History([27, 28, 650, 940, 941, 942, 944, .. follower ? new[] { 71 } : []]), egress: 38);
            Walk(s, "S");
            Assert.Equal(new MapPosition(7, 1), s.Current.Exploration!.PlayerEntity.Position);
            Assert.Contains(945, s.Current.Story.Flags);
            var lemon = s.Current.Exploration.AllEntities.Where(entity => entity.Entity == new EntityRef("entity-28")).ToArray();
            Assert.Equal(follower ? 1 : 0, lemon.Length);
            if (follower) Assert.NotNull(lemon[0].Follower);
            else Assert.Equal(0, s.Current.Exploration.Aliases[new("entity-28")]);
            Walk(s, "N");
            Assert.Equal(new MapId("map-66"), s.Current.Exploration!.Map);
        }
    }

    [PrivateInputFact(Bundle)]
    public void EarlyVisitsRetainTheirPopulationAndOrdinaryNorthExit()
    {
        foreach (int[] flags in new[] { new[] { 0, 1, 2, 32, 33, 34 }, new[] { 0, 1, 2, 32, 33, 34, 650 } })
        {
            var s = StartAt(Candidate.Value, 5, new(7, 1), flags);
            Assert.Equal(flags.Contains(650) ? "ms-map5-flag650" : "ms-map5",
                s.Current.Exploration!.Definition.Body.Setup!.Value);
            Assert.DoesNotContain(944, s.Current.Story.Flags);
            Walk(s, "N");
            Assert.Equal(new MapId("map-66"), s.Current.Exploration!.Map);
            Assert.Equal(new MapPosition(18, 21), s.Current.Exploration.PlayerEntity.Position);
        }
    }

    private static int[] History(params int[] extra) =>
        [0, 4, 7, 22, 24, 32, 39, 65, 67, 70, 80, 399, 484, 485, 486, 487, 505, 508,
         530, 531, 532, 533, 534, 535, 536, 537, 538, 611, 612, 660, 661, 662, 663, 664,
         700, 830, 833, 836, 910, 999, .. extra];

    [PrivateInputFact(Bundle)]
    public void RecruitmentKeepsActiveCapacitySeparateFromFollowingAndDoesNotGrantSwordProgress()
    {
        foreach (bool full in new[] { false, true })
        {
            int[] capacity = full ? [.. Enumerable.Range(0, 12), .. Enumerable.Range(32, 12)] : [];
            var chaz = StartAt(Candidate.Value, 5, new(25, 54),
                History([940, 941, 942, 944, .. capacity]).Distinct().ToArray(), facing: 1);
            Accept(chaz, new Interact(new("entity-27")));
            Complete(chaz);
            Assert.Contains(27, chaz.Current.Story.Flags);
            Assert.Equal(!full, chaz.Current.Story.Flags.Contains(59));
            var actor = chaz.Current.Exploration!.Party.Actors.Single(a => a.Actor.Value == "ally-27");
            Assert.True(actor.Hp > 0);
            Assert.Equal((byte)17, actor.Progress!.ClassId);
            Assert.NotNull(chaz.Current.Exploration.Entities[new("entity-27")].Follower);
            Assert.DoesNotContain(930, chaz.Current.Story.Flags);

            var lemon = StartAt(Candidate.Value, 5, new(21, 41),
                History([27, 940, 941, 942, 944, .. capacity]).Distinct().ToArray(), facing: 3);
            Walk(lemon, "S");
            Assert.Contains(28, lemon.Current.Story.Flags);
            Assert.Equal(!full, lemon.Current.Story.Flags.Contains(60));
            Assert.Contains(71, lemon.Current.Story.Flags);
            Assert.Contains(945, lemon.Current.Story.Flags);
            actor = lemon.Current.Exploration!.Party.Actors.Single(a => a.Actor.Value == "ally-28");
            Assert.True(actor.Hp > 0);
            Assert.Equal((byte)31, actor.Progress!.ClassId);
            Assert.NotNull(lemon.Current.Exploration.Entities[new("entity-28")].Follower);
            Assert.DoesNotContain(930, lemon.Current.Story.Flags);
        }
    }

    [PrivateInputFact(Bundle)]
    public void ThreePickupsAndFourDescriptionsUseOrdinarySearchAndRetainOneTimeCustody()
    {
        foreach (var (x, y, flag, item) in new[] { (15, 48, 196, 11), (24, 60, 197, 32), (24, 26, 134, 1) })
        {
            var s = StartAt(Candidate.Value, 5, new(x, y + 1), History(940, 941, 942, 944), facing: 1);
            Accept(s, new Search());
            var search = Assert.IsType<FieldSearchWait>(s.Current.Story.Wait);
            Assert.Equal(FieldSearchKind.Item, search.Result.Kind);
            Assert.Equal((ushort)item, search.Result.ItemWord);
            Assert.Contains(flag, s.Current.Story.Flags);
            Accept(s, new Acknowledge(s.Current.Story.Wait!.Token));
            Complete(s);
            var party = s.Current.Exploration!.Party;
            Accept(s, new Search());
            Assert.Equal(FieldSearchKind.Empty, Assert.IsType<FieldSearchWait>(s.Current.Story.Wait).Result.Kind);
            Assert.Same(party, s.Current.Exploration!.Party);
            Accept(s, new Acknowledge(s.Current.Story.Wait!.Token));
            Complete(s);
        }
        foreach (var (x, y, text) in new[] { (9, 15, 3484), (10, 16, 3485), (11, 16, 3486), (23, 50, 3487) })
        {
            var s = StartAt(Candidate.Value, 5, new(x, y + 1), History(940, 941, 942, 944), facing: 1);
            Accept(s, new Search());
            Assert.Contains(text, Assert.IsType<FieldSearchWait>(s.Current.Story.Wait).Result.Texts);
            Accept(s, new Acknowledge(s.Current.Story.Wait!.Token));
            Complete(s);
        }
    }

    [PrivateInputFact(Bundle)]
    public void FullInventoriesRefuseEachPickupWithoutConsumingItsFlag()
    {
        var read = Candidate.Value;
        var old = read.Start;
        var party = old.Party.WithResources(old.Party.Actors.Select(actor => actor with
            { SourceLoadout = new([0, 0, 0, 0], actor.SourceLoadout!.Spells) }).ToArray(), old.Party.Gold);
        var full = read with { Start = new(old.Map, old.Player, old.Position, old.Facing, old.Speed, old.Flags, party) };
        foreach (var (x, y, flag) in new[] { (15, 48, 196), (24, 60, 197), (24, 26, 134) })
        {
            var s = StartAt(full, 5, new(x, y + 1), History(940, 941, 942, 944), facing: 1);
            var before = s.Current.Exploration!.Layout[x, y];
            Accept(s, new Search());
            Assert.Equal(FieldSearchKind.Full, Assert.IsType<FieldSearchWait>(s.Current.Story.Wait).Result.Kind);
            Assert.DoesNotContain(flag, s.Current.Story.Flags);
            Assert.Equal(before, s.Current.Exploration!.Layout[x, y]);
            Accept(s, new Acknowledge(s.Current.Story.Wait!.Token));
            Complete(s);
        }
    }

    [PrivateInputFact(Bundle)]
    public void BothOverworldEntrancesCompleteFirstCliffSceneAndAllowMovement()
    {
        foreach (var start in new[] { new MapPosition(19, 24), new MapPosition(18, 21) })
        {
            var s = StartAt(Candidate.Value, 66, start, History(), egress: 38);
            Accept(s, new Move(start.X == 19 ? ExplorationDirection.North : ExplorationDirection.South));
            var texts = new List<(int Id, int? Speaker)>();
            Complete(s, texts);
            Assert.Equal(new MapId("map-5"), s.Current.Exploration!.Map);
            Assert.Contains(944, s.Current.Story.Flags);
            Assert.DoesNotContain(28, s.Current.Story.Flags);
            Assert.All(Enumerable.Range(3388, 8), id => Assert.Contains(texts, text => text.Id == id));
            var before = s.Current.Exploration.PlayerEntity.Position;
            Accept(s, new Move(ExplorationDirection.South));
            Complete(s);
            Assert.NotEqual(before, s.Current.Exploration!.PlayerEntity.Position);
        }
    }

    [PrivateInputFact(Bundle)]
    public void OrbTalkAndSearchKeepTheirDifferentRepeatRulesAndTheShopReturnsNormally()
    {
        foreach (bool joined in new[] { false, true })
        {
            int[] flags = History([940, 941, 942, 944, .. joined ? new[] { 28, 71 } : []]);
            var s = StartAt(Candidate.Value, 5, new(19, 34), flags, facing: 1);
            var texts = new List<(int Id, int? Speaker)>();
            Accept(s, new Interact(new("entity-130")));
            if (!joined)
            {
                NazcaPostCrashContentTests.ReadLine(s, Catalog!, 3483, new("entity-28"));
                Assert.Equal(new EntityRef("entity-28"), s.Current.Story.Speaker);
            }
            else NazcaPostCrashContentTests.ReadLine(s, Catalog!, 423);
            Complete(s, texts);
            Assert.Contains(texts, row => row.Id == (joined ? 4082 : 3483));
            Assert.Contains(945, s.Current.Story.Flags);
            texts.Clear();
            Accept(s, new Interact(new("entity-130")));
            Complete(s, texts);
            Assert.Equal(joined, texts.Any(row => row.Id == 4082));
            Assert.DoesNotContain(texts, row => row.Id == 3483);
            texts.Clear();
            Accept(s, new Search());
            Complete(s, texts);
            Assert.Contains(texts, row => row.Id == (joined ? 4082 : 3483));
        }
        var shop = StartAt(Candidate.Value, 5, new(19, 57), History(940, 941, 942, 944), facing: 1);
        Accept(shop, new Interact(new("entity-129")));
        Complete(shop, until: state => state.Story.Wait is ShopWait);
        var wait = Assert.IsType<ShopWait>(shop.Current.Story.Wait);
        Assert.NotEmpty(wait.Definition.Stock);
        Accept(shop, new BackShop(wait.Token));
        Complete(shop);
        Assert.True(shop.Current.CanWaitAtInput);
    }

    [PrivateInputFact(Bundle)]
    public void RepeatNorthEntryUsesTheHeldCliffRecordAndReturnsThroughTheNorthExit()
    {
        var s = StartAt(Candidate.Value, 66, new(18, 21), History(944), egress: 38);
        Accept(s, new Move(ExplorationDirection.South));
        Complete(s);
        Assert.Equal(new MapPosition(7, 1), s.Current.Exploration!.PlayerEntity.Position);
        Accept(s, new Move(ExplorationDirection.North));
        Complete(s);
        Assert.Equal(new MapId("map-66"), s.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(18, 21), s.Current.Exploration.PlayerEntity.Position);
    }

    [PrivateInputFact(Bundle, "SF2_PRIVATE_YEEL_PRIOR_SAVE")]
    public void PredecessorRecordContinuesIntoTheNewLateVisit()
    {
        var record = OpeningSaveJson.ReadRecord(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_PRIVATE_YEEL_PRIOR_SAVE")), 1);
        var restored = SaveRecordRestore.Restore(Candidate.Value.Definition, record,
            Sf2.Remake.Application.Gameplay.RuleCompositions.Sf2());
        Assert.True(restored is SessionStarted, (restored as SessionStartFailed)?.Failure.ToString());
        var s = ((SessionStarted)restored).Session;
        Walk(s, "S");
        Assert.Equal(new MapId("map-5"), s.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(7, 1), s.Current.Exploration.PlayerEntity.Position);
        Walk(s, "N");
        Assert.Equal(new MapId("map-66"), s.Current.Exploration!.Map);
    }
}
