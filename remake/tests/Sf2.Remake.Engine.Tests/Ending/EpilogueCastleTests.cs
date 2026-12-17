using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.Battle32ContentTests;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class EpilogueCastleTests
{
    private static GameSession Visit(int map, int x, int y, params int[] progress)
    {
        var world = Campaign.Value.World;
        var id = new MapId($"map-{map}");
        var palette = world.Definition.Exploration!.Maps[id].BasePalette!;
        int[] flags = [0, 1, 2, 3, 4, 5, 7, 8, 10, 11, 19, 26, 28, 32, 39, 80, 89, 399, 543, .. progress];
        var party = world.Start.Party.WithActiveAllies([new("ally-0"), new("ally-7")]);
        var start = new ExplorationStartInput(id, new("entity-0"), new(x, y), 1, 32, flags, party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56"));
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(opened.Result.Failure);
        Complete(opened.Session);
        Assert.Equal(flags.Order(), opened.Session.Current.Story.Flags.Order());
        return opened.Session;
    }

    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Campaign =
        new(() => VoyageModJourneyTests.Read(false));

    [PrivateInputFact(VoyageModJourneyTests.Media)]
    public void WestTowerGuardSpeaksAfterTheRoyalStairsAndAllowsAReturn()
    {
        var s = Visit(20, 23, 38, 981, 982, 983, 984);
        var flags = s.Current.Story.Flags;
        Walk(s, North);
        var castle = s.Current.Exploration!;
        Assert.Equal("ms-map19-flag982", castle.Definition.Body.Setup!.Value);
        Assert.Equal((new MapPosition(23, 3), (byte)2), (castle.PlayerEntity.Position, castle.PlayerEntity.Motion.Facing));
        Walk(s, West, 5);
        Walk(s, South);
        Walk(s, West, 13);
        Walk(s, North, 2);
        Walk(s, East);
        var field = s.Current.Exploration!;
        Assert.Equal("ms-map20-flag543", field.Definition.Body.Setup!.Value);
        Assert.Equal(new MapPosition(6, 37), field.PlayerEntity.Position);
        Walk(s, West, 2);
        field = s.Current.Exploration!;
        Assert.Equal(new MapPosition(4, 37), field.PlayerEntity.Position);
        Assert.Equal(0x410D, field.Layout[4, 37]);
        Assert.Equal(0x50FF, field.Layout[3, 36]);
        Accept(s, new Move(West));
        Complete(s, until: state => state.Exploration?.Map.Value == "map-21" &&
            state.Story.Wait is PresentationWait { Cue.Resource: "MUSIC_TOWN" });
        Assert.Equal("MUSIC_TOWN", s.Current.Story.Music!.Cue);
        Complete(s, until: state => state.Story.Wait is FullFadeWait { Kind: PresentationCueKind.FadeIn });
        Complete(s);
        Assert.Equal(FullFadeVisibility.BaseRestored, s.Current.Story.Display!.Visibility);
        field = s.Current.Exploration!;
        Assert.Equal("ms-map21-flag543", field.Definition.Body.Setup!.Value);
        Assert.Equal((new MapPosition(3, 16), (byte)0), (field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        var guard = field.Entities[new("entity-128")];
        Assert.Equal(new MapPosition(5, 16), guard.Position);
        Assert.Equal(206, guard.Sprite);
        Assert.Equal(3, guard.Motion.Facing);
        Walk(s, East);
        Assert.Equal(new MapPosition(4, 16), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, East);
        Assert.Equal(new MapPosition(4, 16), s.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(guard.Entity, s.QueryExplorationInteraction());
        Accept(s, new Interact(guard.Entity));
        foreach (int id in new[] { 568, 569 })
        {
            NazcaPostCrashContentTests.ReadLine(s, Campaign.Value.Catalog, id, guard.Entity);
            var wait = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
            var english = DisplayCatalog.Canonical(wait, s.Definition.Exploration!, reflow: true);
            Assert.Equal("en", english.EffectiveLocale);
            Assert.Null(english.Reason);
            Assert.NotEmpty(english.Text);
        }
        Complete(s);
        Assert.IsType<ClosedTextWindow>(s.Current.Story.TextWindow);
        var restored = ColdRestore(s);
        foreach (var visit in new[] { s, restored })
        {
            Walk(visit, West);
            field = visit.Current.Exploration!;
            Assert.Equal("ms-map20-flag543", field.Definition.Body.Setup!.Value);
            Assert.Equal((new MapPosition(3, 36), (byte)0), (field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
            Walk(visit, East);
            Assert.Equal(new MapPosition(4, 37), visit.Current.Exploration!.PlayerEntity.Position);
            Assert.Equal(flags, visit.Current.Story.Flags);
        }
    }

    [PrivateInputFact(VoyageModJourneyTests.Media)]
    public void ControlledSouthExitReturnsToTheLaterCastWithoutReplayingCouncil()
    {
        var s = Visit(19, 26, 30, 981, 982, 983, 984);
        var flags = s.Current.Story.Flags;
        Walk(s, South);
        var town = s.Current.Exploration!;
        Assert.Equal("ms-map3-flag543", town.Definition.Body.Setup!.Value);
        Assert.Equal(new MapPosition(29, 2), town.PlayerEntity.Position);
        Assert.Equal(0x1015, town.Layout[29, 1]);
        Assert.Equal(flags, s.Current.Story.Flags);
        Accept(s, new Move(North));
        List<(int Id, int? Speaker)> texts = [];
        Complete(s, texts);
        Assert.Empty(texts);
        var castle = s.Current.Exploration!;
        Assert.Equal("ms-map19-flag982", castle.Definition.Body.Setup!.Value);
        Assert.Equal(18, castle.Definition.Entities.Count);
        Assert.DoesNotContain(castle.AllEntities, e => e.Entity.Value is "entity-1" or "entity-4");
        Assert.Equal((new MapPosition(26, 30), (byte)1), (castle.PlayerEntity.Position, castle.PlayerEntity.Motion.Facing));
        Assert.Equal(flags, s.Current.Story.Flags);
        ApproachHall(s);
        CheckHall(s);
        foreach (var direction in new[] { West, North, East })
        {
            Walk(s, direction);
            Assert.Equal(new MapPosition(29, 14), s.Current.Exploration!.PlayerEntity.Position);
        }
    }

    [PrivateInputFact(VoyageModJourneyTests.Media)]
    public void VisitingBeforeTheInvitationLeadsBackToAstralThenToTheBedside()
    {
        var s = Visit(3, 56, 3);
        // Leave the house and walk directly to the castle, without visiting the school.
        Walk(s, West, 2);
        Walk(s, East);
        Walk(s, South, 5);
        Walk(s, East, 2);
        Walk(s, South, 4);
        Walk(s, East, 10);
        Walk(s, North, 7);
        Walk(s, East, 11);
        Walk(s, North, 3);
        Walk(s, East, 2);
        Walk(s, North);
        Assert.Equal(new MapPosition(29, 2), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, North);
        Assert.Equal("ms-map19-flag543", s.Current.Exploration!.Definition.Body.Setup!.Value);
        Assert.Equal(new MapPosition(26, 30), s.Current.Exploration.PlayerEntity.Position);
        Walk(s, South);
        Assert.Equal(new MapPosition(29, 2), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, North);
        ApproachHall(s);
        Walk(s, West, 9);
        Assert.Equal(new MapPosition(20, 11), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, North, 7);
        Walk(s, East, 3);
        EnterChamber(s);
        Walk(s, South);
        Walk(s, East, 2);
        Assert.Equal(new MapPosition(26, 51), s.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(new MapPosition(27, 51), s.Current.Exploration.Entities[new("entity-128")].Position);
        Accept(s, new Interact(new("entity-128")));
        Complete(s, until: x => x.Story.Wait is FieldTextWait { Text: 3944 });
        Complete(s);
        Assert.DoesNotContain(984, s.Current.Story.Flags);

        // Retrace the stairs and leave for the school.
        Walk(s, West);
        Walk(s, North);
        Walk(s, East, 2);
        Walk(s, South, 3);
        Walk(s, West, 4);
        Walk(s, North, 2);
        Assert.Equal(new MapPosition(23, 3), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, West, 3);
        Walk(s, South, 7);
        Walk(s, East, 9);
        Assert.Equal(new MapPosition(29, 14), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, South, 11);
        Walk(s, West, 3);
        Walk(s, South, 6);
        Assert.Equal(new MapPosition(29, 2), s.Current.Exploration!.PlayerEntity.Position);
        Assert.DoesNotContain(981, s.Current.Story.Flags);
        Assert.DoesNotContain(982, s.Current.Story.Flags);
        Walk(s, South);
        Walk(s, East, 2);
        Walk(s, South, 3);
        Walk(s, East, 2);
        Walk(s, South, 3);
        Walk(s, East, 2);
        Walk(s, South, 8);
        Walk(s, East, 5);
        Walk(s, North, 3);
        Walk(s, East);
        Walk(s, North, 3);
        Walk(s, East);
        Walk(s, North);
        Assert.Equal(new MapPosition(42, 10), s.Current.Exploration!.PlayerEntity.Position);
        AcceptInvitationAndVisitBedside(s);
    }

    private static void ApproachHall(GameSession s)
    {
        Walk(s, North, 5);
        Walk(s, East, 3);
        Walk(s, North, 11);
        Assert.Equal(new MapPosition(29, 14), s.Current.Exploration!.PlayerEntity.Position);
    }

    private static void CheckHall(GameSession s)
    {
        var cast = s.Current.Exploration!.Entities;
        Assert.Equal(new MapPosition(28, 14), cast[new("entity-26")].Position);
        Assert.Equal(new MapPosition(29, 13), cast[new("entity-2")].Position);
        Assert.Equal(new MapPosition(30, 14), cast[new("entity-11")].Position);
    }

    private static void EnterChamber(GameSession s)
    {
        Assert.Equal("map-20", s.Current.Exploration!.Map.Value);
        Assert.Equal(new MapPosition(23, 37), s.Current.Exploration.PlayerEntity.Position);
        Walk(s, South, 2);
        Walk(s, East, 4);
        Walk(s, North, 3);
        Walk(s, West, 2);
        Assert.Equal(new MapPosition(25, 50), s.Current.Exploration!.PlayerEntity.Position);
    }

    [PrivateInputFact(VoyageModJourneyTests.Media)]
    public void SwitchedExitRemainsUnavailable()
    {
        var s = Visit(19, 26, 30, 640, 981, 982);
        Accept(s, new Move(South));
        var wait = Assert.IsType<FieldSearchWait>(s.Current.Story.Wait);
        Assert.Equal(FieldSearchKind.Unavailable, wait.Result.Kind);
        Accept(s, new Acknowledge(wait.Token));
        Walk(s, North);
        Assert.Equal(new MapPosition(26, 29), s.Current.Exploration!.PlayerEntity.Position);
    }

    private static void AcceptInvitationAndVisitBedside(GameSession s)
    {
        Accept(s, new Interact(new("entity-138")));
        Complete(s, until: x => x.Story.Wait is ChoiceWait);
        var token = s.Current.Story.Wait!.Token;
        Accept(s, new ChoiceHeldInput(token, false));
        Complete(s, until: x => x.CanWaitForChoice);
        Accept(s, new PollChoice(token, ChoiceInput.ConfirmC));
        Complete(s, until: x => x.Exploration?.Map.Value == "map-19");
        Assert.Equal(new MapPosition(26, 30), s.Current.Exploration!.PlayerEntity.Position);
        Assert.Contains(981, s.Current.Story.Flags);
        Assert.DoesNotContain(982, s.Current.Story.Flags);
        Complete(s, until: x => x.Story.Wait is FieldTextWait { Text: 3967 });
        Complete(s);
        Assert.Contains(982, s.Current.Story.Flags);
        Assert.Equal(20, s.Current.Exploration!.Definition.Entities.Count);
        CheckHall(s);
        Assert.Equal(new MapPosition(29, 10), s.Current.Exploration!.PlayerEntity.Position);
        // Chester blocks the central approach. The royal stairs remain on this side.
        Walk(s, South, 3);
        Assert.Equal(new MapPosition(29, 12), s.Current.Exploration!.PlayerEntity.Position);
        Walk(s, North, 2);
        InheritedEndingJourneyTests.VisitChamber(s);
        Assert.Equal(new MapPosition(19, 53), s.Current.Exploration!.PlayerEntity.Position);
        Assert.Contains(983, s.Current.Story.Flags);
        Assert.Contains(984, s.Current.Story.Flags);
        Accept(s, new Move(North));
        Complete(s, until: x => x.Story.Wait is ChoiceWait);
        Assert.Equal(4014, Assert.IsType<OpenTextWindow>(s.Current.Story.TextWindow).Text);
    }
}
