using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class GransealCouncilTests
{
    private const string Bundle = "SF2_PRIVATE_GRANSEAL_COUNCIL_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate =
        new(() => Battle42OutcomeTests.ReadWorld(Bundle));
    private static readonly MapId Castle = new("map-19"), Refuge = new("map-56");

    private static GameSession Visit(params int[] visitFlags)
    {
        var world = Candidate.Value.World;
        var carried = world.Start.Party;
        var actors = carried.Actors.Select(a => a.Actor.Value == "ally-1"
            ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a);
        var party = new BattleStartInput(carried.Encounter, actors, carried.MainSeed, carried.ThinkingSeed,
            61, carried.NewBattle, carried.ActiveAllies, itemCustody: new([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 1, 2, 3, 4, 5, 7, 10, 11, 19, 26, 28, 32, 33, 34, 35, 36, 39, 80, 399, 543, .. visitFlags];
        var palette = world.Definition.Exploration!.Maps[Castle].BasePalette!;
        var start = new ExplorationStartInput(Castle, Id(0), new(26, 30), 1, 32, flags, party,
            display: new(3, palette, new(0, 0), FullFadeVisibility.Black),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Refuge);
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(opened.Result.Failure);
        return opened.Session;
    }

    private static EntityRef Id(int actor) => new($"entity-{actor}");

    private static readonly int[] Speakers =
    [
        129, 128, 129, 129, 129, 129, 7, 128, 129, 7, // 3967–3976
        10, 10, 129, 129, 3, 3, 7, 5, 5, 8,           // 3977–3986
        19, 19, 129, 1, 1, 1, 2, 4, 2, 4,              // 3987–3996
        2, 11, 26, 11, 10, 10, 10, 129, 129, 129,     // 3997–4006
        128, 128, 129,
    ];

    private static void NextLine(GameSession s, int previous, int expected)
    {
        Complete(s, until: state => state.Story.Wait is FieldTextWait w && w.Text != previous);
        var wait = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
        Assert.Equal(expected, wait.Text);
        NazcaPostCrashContentTests.ReadLine(s, Candidate.Value.Catalog, expected, Id(Speakers[expected - 3967]));
        if (expected is 3976 or 4002)
            Assert.Equal(expected == 3976 ? new int?[] { 0, 10 } : [4, 1],
                wait.DisplayNames!.Select(name => name.Member));
    }

    [PrivateInputFact(Bundle)]
    public void AbsentMaySkipsHerLineAndRejoinsAtHigins()
    {
        var s = Visit(981);
        for (int id = 3967; id <= 3985; id++) NextLine(s, id - 1, id);
        Assert.False(s.Current.Exploration!.Entities[Id(8)].Visible);
        NextLine(s, 3985, 3987);
    }

    [PrivateInputFact(Bundle)]
    public void CouncilReturnsWalkingAndTheNewTalkTableOnTheSameCastleVisit()
    {
        var s = Visit(8, 981);
        var before = s.Current;
        var arrival = before.Exploration!;
        Assert.Equal(("ms-map19-flag543", 20), (arrival.Definition.Body.Setup!.Value, arrival.Definition.Entities.Count));
        foreach (int member in new[] { 0, 1, 2, 3, 4 })
            Assert.True(arrival.Party.Actors.Single(a => a.Actor.Value == $"ally-{member}").Hp > 0);
        Complete(s, until: state => state.Story.Wait is EntityWait { Entity.Value: "entity-129" } &&
            state.Story.Cursor?.Program == "cs-62d0e");
        Assert.Equal(arrival.Entities[Id(129)].Slot, s.Current.Story.LogicalView!.TargetSlot);
        Complete(s, until: state => state.Exploration!.RoofState is MapBlockCopyLifecycleActiveState);
        var roof = s.Current.Exploration!;
        var activeRoof = Assert.IsType<MapBlockCopyLifecycleActiveState>(roof.RoofState);
        Assert.Equal((2, 32, 38, 23), (activeRoof.DestinationX, activeRoof.DestinationY, activeRoof.Width, activeRoof.Height));
        Assert.Equal(new MapPosition(29, 23), roof.Entities[Id(129)].Position);
        for (int y = 0; y < activeRoof.Height; y++)
            for (int x = 0; x < activeRoof.Width; x++)
            {
                Assert.Equal(arrival.Layout[2 + x, 32 + y], activeRoof.SavedWords[y * 38 + x]);
                Assert.Equal(0, roof.Layout[2 + x, 32 + y]);
            }
        Complete(s, until: state => state.Story.Wait is ViewWait && state.Story.LogicalView!.TargetSlot is null);
        NextLine(s, 3966, 3967);
        var view = s.Current.Story.LogicalView!;
        Assert.False(view.Scrolling);
        Assert.Equal((24 * 384, 5 * 384), view.Area.Layer == 0
            ? (view.BX.Position, view.BY.Position) : (view.AX.Position, view.AY.Position));
        for (int id = 3968; id <= 3992; id++) NextLine(s, id - 1, id);
        var field = s.Current.Exploration!;
        int sarah = field.Entities[Id(1)].Slot, kazin = field.Entities[Id(4)].Slot;
        Assert.Contains(field.Entities[Id(2)].Slot, field.CurrentEntities);
        Assert.Null(field.Entities[Id(2)].Follower);

        // Observe Chester's live facings while Sarah runs to the exit and before Init replaces his loop.
        var facings = new List<int>();
        Complete(s, until: state =>
        {
            var chester = state.Exploration!.Entities[Id(2)];
            if (chester.Actions?.Actions.OfType<JumpEntityAction>().Any(j => j.Instruction == 0) == true &&
                (facings.Count == 0 || facings[^1] != chester.Motion.Facing))
                facings.Add(chester.Motion.Facing);
            return state.Story.Wait is FieldTextWait { Text: 3993 };
        });
        Assert.Equal(new[] { 2, 1, 0, 3, 2 }, facings.SkipWhile(facing => facing != 2).Take(5));
        for (int id = 3993; id <= 4009; id++)
        {
            NextLine(s, id - 1, id);
            if (id is 3993 or 3997)
            {
                var cast = s.Current.Exploration!;
                Assert.DoesNotContain(Id(1), cast.Aliases.Keys);
                Assert.False(cast.AllEntities.Single(a => a.Slot == sarah).Visible);
                Assert.Equal(id == 3993, cast.Aliases.ContainsKey(Id(4)));
                Assert.Equal(id == 3993, cast.AllEntities.Single(a => a.Slot == kazin).Visible);
            }
        }

        Complete(s, until: state => state.Story.Wait is TickWait { Remaining: 10 });
        var atReturn = s.Current.Exploration!;
        Assert.DoesNotContain(982, s.Current.Story.Flags);
        Assert.NotEmpty(atReturn.CurrentEntities);
        var tail = Accept(s, new AdvanceSimulation(s.Current.Story.Wait!.Token, 10));
        var ops = tail.Observations.Where(o => o.Program?.Program == "byte-62cce" &&
                o.Detail is nameof(WriteFlag) or nameof(ClearCurrentEntities))
            .Select(o => s.Definition.Programs["byte-62cce"].Instructions[o.Program!.Value.Instruction]);
        Assert.True(s.Current.CanWaitAtInput);
        Assert.Equal<StoryInstruction>([new WriteFlag(982, true), new ClearCurrentEntities()], ops);
        var returned = s.Current.Exploration!;
        Assert.Same(arrival.Definition, returned.Definition);
        Assert.Same(atReturn.Layout, returned.Layout);
        Assert.Equal(atReturn.Aliases, returned.Aliases);
        Assert.Equal(arrival.AllEntities.Select(a => a.Slot), returned.AllEntities.Select(a => a.Slot));
        Assert.Empty(returned.CurrentEntities);
        Assert.Equal(before.Story.Flags.Append(982).Order(), s.Current.Story.Flags.Order());
        Assert.Equal(before.Story.PartyLists!.Joined, s.Current.Story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, s.Current.Story.PartyLists.Active);
        Assert.Equal(arrival.Party.Actors, returned.Party.Actors);
        Assert.Equal(arrival.Party.Gold, returned.Party.Gold);
        Assert.Equal(arrival.Party.ItemCustody, returned.Party.ItemCustody);
        Assert.Equal(Refuge, s.Current.Story.EgressMap);
        Assert.Equal((new MapPosition(29, 10), (byte)1),
            (returned.PlayerEntity.Position, returned.PlayerEntity.Motion.Facing));
        Assert.Equal(new MapPosition(29, 9), returned.Entities[Id(129)].Position);
        Assert.Equal(Id(129), s.QueryExplorationInteraction());
        Accept(s, new Interact(Id(129)));
        NazcaPostCrashContentTests.ReadLine(s, Candidate.Value.Catalog, 4009);
        Assert.Equal(Id(129), Assert.IsType<EntityEventContext>(s.Current.Story.EventCaller).Entity);
        Assert.Equal("map19-3d6-entityevent12", s.Current.Story.Cursor?.Program);
        Complete(s);
        Accept(s, new Move(ExplorationDirection.South));
        Complete(s);
        Assert.Equal(new MapPosition(29, 11), s.Current.Exploration!.PlayerEntity.Position);
    }

    [PrivateInputFact(Bundle)]
    public void ReturningAndUninvitedVisitsUseTownMusicAndFadeStraightToInput()
    {
        foreach (bool returned in new[] { true, false })
        {
            var s = Visit(returned ? [8, 981, 982] : [8]);
            var field = s.Current.Exploration!;
            Assert.Equal(returned ? "ms-map19-flag982" : "ms-map19-flag543", field.Definition.Body.Setup!.Value);
            Assert.Equal(returned ? 18 : 20, field.Definition.Entities.Count);
            Assert.Equal(!returned, field.AllEntities.Any(a => a.Entity == Id(1)));
            Assert.Equal(!returned, field.AllEntities.Any(a => a.Entity == Id(4)));
            var flags = s.Current.Story.Flags;
            string branch = returned ? "byte-62cf2" : "byte-62cfc";
            Complete(s, until: state => state.Story.Cursor?.Program == branch &&
                state.Story.Wait is PresentationWait { Cue.Resource: "MUSIC_TOWN" });
            Assert.Equal("MUSIC_TOWN", s.Current.Story.Music!.Cue);
            Complete(s, until: state => state.Story.Cursor?.Program == branch &&
                state.Story.Wait is FullFadeWait { Kind: PresentationCueKind.FadeIn });
            Complete(s);
            Assert.Equal(flags, s.Current.Story.Flags);
            Assert.Equal(FullFadeVisibility.BaseRestored, s.Current.Story.Display!.Visibility);
            Assert.Equal(new MapPosition(26, 30), s.Current.Exploration!.PlayerEntity.Position);
        }
    }
}
