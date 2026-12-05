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
using static Sf2.Remake.Domain.Maps.ExplorationDirection;

namespace Sf2.Remake.Engine.Tests;

public sealed class GalamReturnTests
{
    private const string Bundle = "SF2_PRIVATE_GALAM_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate = new(() =>
    {
        var root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var world = (ExplorationReadAccepted)read;
        Assert.Equal(45, world.Definition.Encounters.Count);
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), world.Definition);
        Assert.Null(catalog.Error);
        return (world, catalog.Catalog!);
    });

    private static GameSession At(int map, int x, int y, params int[] history) => Visit(map, x, y, 3, history);

    private static GameSession Visit(int map, int x, int y, byte facing, params int[] history) =>
        StartAt(Candidate.Value.World, map, new(x, y),
            [0, 4, 7, 22, 24, 32, 39, 65, 67, 70, 80, 399, 440, 442, 443, 484, 485, 486, 487, 505, 508,
             530, 531, 532, 533, 534, 535, 536, 537, 611, 612, 660, 661, 662, 663, 664, 700, 830, 833, 836, 910, 999, .. history],
            facing: facing, egress: 38);

    [PrivateInputFact(Bundle)]
    public void RedBaronRoadRunsTheAudienceAndDepartureBeforeGeshpsFirstMenu()
    {
        var s = At(77, 31, 62, 76);
        var party = s.Current.Exploration!.Party;
        Step(s, South, 66, 31, 1);
        Walk(s, South, 1);
        Walk(s, East, 1);
        Walk(s, South, 2);
        Step(s, South, 16, 45, 1);
        Walk(s, South, 12);
        Walk(s, West, 3);
        Walk(s, South, 17);
        Walk(s, West, 16);
        Assert.Equal(new MapPosition(26, 30), s.Current.Exploration!.PlayerEntity.Position);
        Accept(s, new Move(South));
        Complete(s, until: state => state.Story.Wait is ScenePaletteWait { LogicalDone: true });
        var fade = Assert.IsType<ScenePaletteWait>(s.Current.Story.Wait);
        Assert.Equal(new MapId("map-59"), s.Current.Exploration!.Map);
        AssertActors(s);
        Assert.DoesNotContain(920, s.Current.Story.Flags);
        Accept(s, new CompletePresentation(fade.Token, PresentationCueKind.ScenePalette));
        int[] speakers = [130, 128, 130, 130, 128, 128, 130, 130, 128, 130, 128, 130, 129, 130, 130, 129, 129, 129];
        for (int i = 0; i < speakers.Length; i++)
        {
            Line(s, 3681 + i, speakers[i]);
            if (i == 5)
            {
                Complete(s, until: st => st.Story.Wait is PresentationWait { Cue.Resource: "SFX_BIG_DOOR_RUMBLE" });
                var audio = s.Definition.Exploration!.Visuals!.Audio;
                var cue = ExplorationAudio.SelectCue(audio, 93, audio[s.Current.Story.Music!.Cue].TimerB);
                Assert.True(audio[cue].SampleFrames > 0);
            }
            if (i == 11)
            {
                var oddEye = s.Current.Exploration!.Entities[new("entity-129")];
                Assert.Equal(new MapPosition(13, 10), oddEye.Position);
                Assert.Equal(new MapPosition(63, 63), s.Current.Exploration.Entities[new("entity-128")].Position);
            }
        }
        // The copied live bank, including the actor offset, is the base for WarpOut.
        Complete(s, until: state => state.Story.Wait is FullFadeWait { Purpose: FullFadePurpose.WarpOut });
        var copied = s.Current.Story.Display!;
        var bank = copied.Scene!;
        Assert.Same(fade.Previous.Resource, bank.Resource);
        Assert.Equal(bank.Resource.Base.Select(word => ScenePaletteState.Offset(word, -2)), bank.Terrain);
        Assert.Equal(new PalettePair(bank.Terrain[2], bank.Terrain[3]), copied.Base);
        Assert.Equal(copied.Base, copied.Current);
        Assert.Equal(-2, bank.ActorOffset);
        for (int entry = 1; entry <= 7; entry++)
        {
            Complete(s, until: state => state.Story.Wait is FullFadeWait wait && wait.Entry == entry);
            var display = s.Current.Story.Display!;
            Assert.Equal(bank.Terrain.Select(word => ScenePaletteState.Offset(word, -entry)), display.Scene!.Terrain);
            Assert.Equal(Math.Max(-7, -2 - entry), display.Scene.ActorOffset);
            Assert.Equal(new PalettePair(display.Scene.Terrain[2], display.Scene.Terrain[3]), display.Current);
        }
        Complete(s);
        Assert.Null(s.Current.Story.Display!.Scene);
        Assert.Equal(s.Current.Exploration!.Definition.BasePalette, s.Current.Story.Display.Current);
        Assert.Equal((new MapId("map-18"), new MapPosition(9, 10)),
            (s.Current.Exploration.Map, s.Current.Exploration.PlayerEntity.Position));
        Assert.Contains(920, s.Current.Story.Flags);
        AssertActors(s);
        Assert.False(s.Current.Exploration.Entities[new("entity-128")].Visible);
        Assert.False(s.Current.Exploration.Entities[new("entity-130")].Visible);
        Walk(s, South, 11);
        Accept(s, new Move(South));
        Line(s, 879, 26);
        Assert.Contains(76, s.Current.Story.Flags);
        Complete(s);
        Assert.DoesNotContain(76, s.Current.Story.Flags);
        Assert.DoesNotContain(26, s.Current.Story.Flags);
        Assert.Contains(921, s.Current.Story.Flags);
        Walk(s, South, 6);
        Step(s, South, 66, 31, 9);
        Accept(s, new Move(South));
        foreach (var (id, speaker) in Enumerable.Range(3003, 9).Zip(new[] { 128, 128, 128, 128, 31, 31, 128, 128, 128 }))
            Line(s, id, speaker);
        Complete(s, until: state => state.HasBattleControl && state.StopReason == SessionStopReason.PlayerInput);
        Assert.Equal("battle-38", s.Current.Battle.Definition.Encounter);
        Assert.Equal(new[] { 0, 4, 7, 22, 24 }, s.Current.Story.PartyLists!.Joined);
        Assert.Equal(new[] { 0, 7 }, s.Current.Story.PartyLists.Active);
        Assert.Equal(party.Gold, s.Current.Battle.Gold);
        Assert.Equal(party.ItemCustody!.Depot, s.Current.Battle.ItemCustody!.Depot);
        Assert.Equal(party.ItemCustody.Deals, s.Current.Battle.ItemCustody.Deals);
        Assert.Equal(party.ItemCustody.OnceFlags, s.Current.Battle.ItemCustody.OnceFlags);
        foreach (int member in s.Current.Story.PartyLists.Joined)
        {
            var actor = s.Current.Battle.GetActor(new($"ally-{member}"));
            Assert.Equal(party.Actors.Single(a => a.Actor == actor.Actor).SourceLoadout!.Items, actor.SourceLoadout!.Items);
        }
        Assert.Equal(new MapId("map-38"), s.Current.Story.EgressMap);
        foreach (int flag in new[] {530, 537, 663, 910, 920, 921, 999}) Assert.Contains(flag, s.Current.Story.Flags);
        Accept(s, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, s.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void FirstAudienceWithNoFollowingZynkReturnsTheBridgeToWalking()
    {
        var s = At(16, 26, 30);
        Accept(s, new Move(South));
        Complete(s, until: st => st.Story.Wait is ScenePaletteWait { LogicalDone: true });
        var fade = Assert.IsType<ScenePaletteWait>(s.Current.Story.Wait);
        Accept(s, new CompletePresentation(fade.Token, PresentationCueKind.ScenePalette));
        Line(s, 3681, 130);
        Line(s, 3698, 129);
        Complete(s);
        Assert.Contains(920, s.Current.Story.Flags);
        Assert.DoesNotContain(76, s.Current.Story.Flags);
        Assert.DoesNotContain(921, s.Current.Story.Flags);
        Step(s, South, 18, 9, 11);
    }

    [PrivateInputFact(Bundle)]
    public void HeldAudienceReturnsAcrossTheGateAndY22WithoutRemovingAJoinedMember()
    {
        foreach (bool alreadyLeft in new[] { false, true })
        {
            int[] history = alreadyLeft ? [920, 921, 26] : [920];
            var s = At(16, 26, 30, history);
            var carried = s.Current.Exploration!.Party;
            Accept(s, new Move(South));
            var texts = new List<(int Id, int? Speaker)>();
            Complete(s, texts);
            AssertActors(s);
            Assert.False(s.Current.Exploration.Entities[new("entity-130")].Visible);
            Walk(s, South, 11);
            Accept(s, new Move(South));
            Complete(s, texts);
            Assert.DoesNotContain(texts, t => t.Id == 879 || t.Id is >= 3681 and <= 3698);
            Assert.Equal(alreadyLeft, s.Current.Story.Flags.Contains(921));
            Assert.Equal(alreadyLeft, s.Current.Story.Flags.Contains(26));
            Assert.DoesNotContain(76, s.Current.Story.Flags);
            Walk(s, North, 12);
            Step(s, North, 16, 26, 30);
            Walk(s, North, 1);
            Assert.Equal(carried.Gold, s.Current.Exploration.Party.Gold);
            Assert.Same(carried.ItemCustody, s.Current.Exploration.Party.ItemCustody);
        }
    }

    [PrivateInputFact(Bundle)]
    public void LateCastleReturnsToTownAndTheEarlyGateStillSelectsItsVisit()
    {
        var s = At(16, 17, 15, 76);
        Step(s, North, 17, 11, 8);
        Assert.Equal("ms-map17-flag530", s.Current.Exploration!.Definition.Body.Setup!.Value);
        Step(s, South, 16, 17, 15);
        Walk(s, South, 1);
        var early = StartAt(Candidate.Value.World, 17, new(11, 8), [0, 32, 80, 505, 660, 661, 662, 663]);
        Step(early, South, 16, 17, 15);
        Assert.Equal("ms-map16-flag663", early.Current.Exploration!.Definition.Body.Setup!.Value);
    }

    [PrivateInputFact(Bundle)]
    public void ResidentsMerchantsAndCaravanReturnWithCarriedProperty()
    {
        var talk = Visit(16, 46, 12, 1);
        Interact(talk, 128);
        Line(talk, 3488, 128);
        Line(talk, 3489, 128);
        Complete(talk);
        var hole = Visit(16, 23, 25, 1);
        Interact(hole, 142);
        NazcaPostCrashContentTests.ReadLine(hole, Candidate.Value.Catalog, 423);
        var investigation = Assert.IsType<FieldTextWait>(hole.Current.Story.Wait);
        Assert.Equal(0, Assert.Single(investigation.DisplayNames!).Member);
        NazcaPostCrashContentTests.ReadLine(hole, Candidate.Value.Catalog, 4082);
        Complete(hole);
        var book = Visit(16, 20, 6, 1);
        Accept(book, new Search());
        var result = Assert.IsType<FieldSearchWait>(book.Current.Story.Wait);
        Assert.Equal(new[] { 427, 4074 }, result.Result.Texts);
        Accept(book, new Acknowledge(result.Token));
        foreach (var (x, id, stock) in new (int, int, byte[])[] {
            (35, 137, [0, 1, 2, 3, 5, 4]), (39, 143, [63, 64, 78, 79, 38, 39, 49, 50, 91, 92, 28, 29]) })
        {
            var shop = Visit(16, x, 26, 1);
            var party = shop.Current.Exploration!.Party;
            Interact(shop, id);
            Complete(shop, until: st => st.Story.Wait is ShopWait);
            var menu = Assert.IsType<ShopWait>(shop.Current.Story.Wait);
            Assert.Equal(stock, menu.Definition.Stock);
            Accept(shop, new BackShop(menu.Token));
            Complete(shop);
            Assert.Same(party.ItemCustody, shop.Current.Exploration.Party.ItemCustody);
            Assert.Equal(party.Gold, shop.Current.Exploration.Party.Gold);
            Assert.Equal(new MapId("map-38"), shop.Current.Story.EgressMap);
        }
        var caravan = Visit(16, 29, 24, 1);
        var held = caravan.Current.Exploration!.Party;
        Interact(caravan, 145);
        Complete(caravan, until: st => st.Story.Wait is CaravanWait);
        Accept(caravan, new BackCaravan(caravan.Current.Story.Wait!.Token));
        Complete(caravan);
        Assert.Same(held.ItemCustody, caravan.Current.Exploration.Party.ItemCustody);
        Walk(caravan, South, 1);
    }

    [PrivateInputFact(Bundle)]
    public void OnlyPublishedChurchRecordChangesTheRefuge()
    {
        var s = Visit(16, 27, 7, 1);
        var party = s.Current.Exploration!.Party;
        foreach (bool save in new[] {false, true})
        {
            Interact(s, 138);
            Complete(s, until: st => st.Story.Wait is ChurchWait);
            Accept(s, new LeaveChurch(s.Current.Story.Wait!.Token, Save: save));
            Complete(s);
            Assert.Equal(new MapId("map-38"), s.Current.Story.EgressMap);
        }
        for (int i = 0; i < 180 && !s.QueryFieldSnapshot(church: true).Allowed; i++)
        {
            foreach (var actor in s.Current.Exploration.AllEntities.Where(e => e.WaitingForSprite && e.SpriteReady != e.SpriteRequest))
                Accept(s, new EntitySpriteReady(actor.Slot, actor.SpriteRequest));
            Accept(s, new AdvanceSimulation(Ticks: 1));
        }
        bool published = false;
        var record = s.RecordChurchSnapshot(s.Current.SessionId, s.Current.Revision, data =>
        {
            Assert.Equal(new FieldReturnAnchor(new("map-16"), new(27, 7), 1), data.Landing);
            return published = true;
        });
        Assert.Null(record.Error);
        Assert.True(published);
        Assert.Equal(new MapId("map-16"), s.Current.Story.EgressMap);
        Assert.Equal(party.Actors, s.Current.Exploration.Party.Actors);
        Assert.Same(party.ItemCustody, s.Current.Exploration.Party.ItemCustody);
        Walk(s, South, 1);
    }

    private static void Interact(GameSession s, int id)
    {
        EntityRef target = new($"entity-{id}");
        Assert.Equal(target, s.QueryExplorationInteraction());
        Accept(s, new Interact(target));
    }

    private static void Line(GameSession s, int text, int speaker) =>
        NazcaPostCrashContentTests.ReadLine(s, Candidate.Value.Catalog, text, new($"entity-{speaker}"));

    private static void Step(GameSession s, ExplorationDirection dir, int map, int x, int y)
    {
        Accept(s, new Move(dir));
        Complete(s);
        var field = s.Current.Exploration!;
        Assert.Equal((new MapId($"map-{map}"), new MapPosition(x,y)), (field.Map, field.PlayerEntity.Position));
    }

    private static void Walk(GameSession s, ExplorationDirection dir, int tiles)
    {
        var field = s.Current.Exploration!;
        int x = field.PlayerEntity.Position.X, y = field.PlayerEntity.Position.Y;
        for (int i = 1; i <= tiles; i++)
            Step(s, dir, int.Parse(field.Map.Value[4..]), x + (dir == East ? i : dir == West ? -i : 0),
                y + (dir == South ? i : dir == North ? -i : 0));
    }

    private static void AssertActors(GameSession s)
    {
        var field = s.Current.Exploration!;
        var actors = Enumerable.Range(128, 4).Select(id => field.Entities[new($"entity-{id}")]).ToArray();
        Assert.Equal(47, actors[2].Slot);
        Assert.Equal(251, actors[2].Sprite);
        Assert.Equal(actors[1].Slot + 1, actors[3].Slot);
        Assert.Equal(4, actors.Select(actor => actor.Slot).Distinct().Count());
        Assert.All(actors, actor => Assert.Equal(actor.Slot, field.Aliases[actor.Entity]));
    }
}
