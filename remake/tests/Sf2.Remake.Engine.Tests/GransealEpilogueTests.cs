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

public sealed class GransealEpilogueTests
{
    private const string Bundle = "SF2_PRIVATE_GRANSEAL_EPILOGUE_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate =
        new(() => Battle42OutcomeTests.ReadWorld(Bundle));
    private static readonly MapId Town = new("map-3"), Castle = new("map-19"), Refuge = new("map-56");

    private static GameSession InTown(MapPosition position, byte facing, params int[] extraFlags)
    {
        var world = Candidate.Value.World;
        var carried = world.Start.Party;
        var actors = carried.Actors.Select(a => a.Actor.Value == "ally-7"
            ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a);
        var party = new BattleStartInput(carried.Encounter, actors, carried.MainSeed, carried.ThinkingSeed,
            61, carried.NewBattle, carried.ActiveAllies, itemCustody: new([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 1, 2, 3, 4, 7, 8, 11, 28, 32, 39, 80, 399, 543, .. extraFlags];
        var palette = world.Definition.Exploration!.Maps[Town].BasePalette!;
        var start = new ExplorationStartInput(Town, new("entity-0"), position, facing, 32, flags, party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Refuge);
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(opened.Result.Failure);
        Complete(opened.Session);
        return opened.Session;
    }

    private static EntityRef Id(int actor) => new($"entity-{actor}");

    private static ExplorationEntity Actor(GameSession s, int id)
    {
        Assert.True(s.Current.Exploration!.TryResolveEntity(Id(id), out var entity), $"missing entity {id}");
        return entity;
    }

    private static void Talk(GameSession s, int actor)
    {
        Assert.Equal(Id(actor), s.QueryExplorationInteraction());
        Accept(s, new Interact(Id(actor)));
    }

    private static void Line(GameSession s, int text, EntityRef? scriptSpeaker = null) =>
        NazcaPostCrashContentTests.ReadLine(s, Candidate.Value.Catalog, text, scriptSpeaker);

    private static void Walk(GameSession s, ExplorationDirection direction, int x, int y)
    {
        Accept(s, new Move(direction));
        Complete(s);
        Assert.Equal(new MapPosition(x, y), s.Current.Exploration!.PlayerEntity.Position);
    }

    [PrivateInputFact(Bundle)]
    public void GransealResidentsSpeakWithTheirOwnCallerAndLocalizedPartyNames()
    {
        foreach (var (actor, start, text, member) in new[]
        {
            (128, new MapPosition(4, 11), 3919, 0),
            (131, new MapPosition(10, 24), 3924, 28),
            (134, new MapPosition(45, 19), 3928, 2),
        })
        {
            var s = InTown(start, 1);
            Talk(s, actor);
            Line(s, text);
            Assert.Equal(Id(actor), Assert.IsType<EntityEventContext>(s.Current.Story.EventCaller).Entity);
            var wait = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
            Assert.Equal(member, Assert.Single(wait.DisplayNames!).Member);
            var catalog = Candidate.Value.Catalog;
            var name = catalog.ResolveName("name.ally", member, "");
            Assert.Equal("zh-CN", name.EffectiveLocale);
            Assert.Contains(name.Text, catalog.Resolve(text, s.Definition.Exploration!, wait.DisplayNames!).Text);
            if (actor != 131) Line(s, text + 1);
            Complete(s);
            if (actor == 128) Walk(s, ExplorationDirection.East, 5, 11);
        }
    }

    [PrivateInputFact(Bundle)]
    public void WomanAndManFinishTheirSceneAndTheManCanStillBeAddressed()
    {
        var s = InTown(new(26, 28), 1);
        var flags = s.Current.Story.Flags;
        Talk(s, 135);
        Line(s, 3915, Id(135));
        Line(s, 3916, Id(135));
        Line(s, 3917, Id(136));
        Assert.Equal((new MapPosition(25, 28), (byte)1), (Actor(s, 0).Position, Actor(s, 0).Motion.Facing));
        Assert.Equal((new MapPosition(25, 27), (byte)0), (Actor(s, 136).Position, Actor(s, 136).Motion.Facing));
        Assert.Equal(2, Actor(s, 135).Motion.Facing);
        Line(s, 3918, Id(136));
        WaitToken? last = null;
        for (int jump = 0; jump < 2; jump++)
        {
            Complete(s, until: state => state.Story.Wait is EntityWait { Entity.Value: "entity-135",
                Completion: EntityWaitCompletion.ScriptIdle } w && w.Token != last);
            last = s.Current.Story.Wait!.Token;
        }
        Complete(s);
        Talk(s, 136);
        Line(s, 3930);
        Line(s, 3931);
        Complete(s);
        Assert.Equal(flags, s.Current.Story.Flags);
    }

    [PrivateInputFact(Bundle)]
    public void WestGuardApproachesThePlayerAtTheZoneAndWalkingResumes()
    {
        var s = InTown(new(3, 25), 2);
        var flags = s.Current.Story.Flags;
        Accept(s, new Move(ExplorationDirection.West));
        Line(s, 3912);
        Assert.IsType<ZoneEventContext>(s.Current.Story.EventCaller);
        Assert.Equal(new MapPosition(2, 25), Actor(s, 0).Position);
        Assert.Equal((new MapPosition(1, 25), (byte)0), (Actor(s, 137).Position, Actor(s, 137).Motion.Facing));
        Line(s, 3913);
        Line(s, 3914);
        Complete(s);
        Walk(s, ExplorationDirection.East, 3, 25);
        Assert.Equal(flags, s.Current.Story.Flags);
    }

    private static void AnswerAstral(GameSession s, bool yes, bool cancel = false)
    {
        Talk(s, 138);
        Line(s, 3932);
        Line(s, 3933);
        Complete(s, until: state => state.Story.Wait is ChoiceWait);
        var choice = Assert.IsType<ChoiceWait>(s.Current.Story.Wait);
        Assert.Null(choice.ResultFlag);
        Accept(s, new ChoiceHeldInput(choice.Token, false));
        Accept(s, new AdvanceSimulation(choice.Token, 5));
        Accept(s, cancel ? new PollChoice(choice.Token, ChoiceInput.Cancel) : new ChooseDialogue(choice.Token, yes));
        Line(s, yes ? 4033 : 4034);
    }

    [PrivateInputFact(Bundle)]
    public void DecliningOrCancellingAstralPreservesTheInvitationAndTownControl()
    {
        foreach (bool held in new[] { false, true })
        {
            var s = InTown(new(42, 10), 1, held ? [89, 981] : []);
            var flags = s.Current.Story.Flags;
            AnswerAstral(s, false, cancel: held);
            Complete(s);
            Assert.Equal(flags, s.Current.Story.Flags);
            Assert.Equal(Town, s.Current.Exploration!.Map);
            Walk(s, ExplorationDirection.South, 42, 11);
        }
    }

    [PrivateInputFact(Bundle)]
    public void AcceptingAstralGathersThePartyAndAdmitsTheCastleCouncil()
    {
        var s = InTown(new(42, 10), 1);
        var before = s.Current;
        AnswerAstral(s, true);
        Assert.DoesNotContain(981, s.Current.Story.Flags);
        void AwaitActor(int actor, EntityWaitCompletion completion) =>
            Complete(s, until: state => state.Story.Wait is EntityWait wait &&
                wait.Entity == Id(actor) && wait.Completion == completion);

        AwaitActor(138, EntityWaitCompletion.ScriptIdle);
        Assert.Contains(981, s.Current.Story.Flags);
        var meeting = new MapPosition(42, 10);
        foreach (int member in new[] { 0, 4, 1, 3, 2 })
        {
            AwaitActor(member, EntityWaitCompletion.MotionStopped);
            var motion = Actor(s, member).Motion;
            Assert.Equal((meeting.X * 384, meeting.Y * 384), ((int)motion.XDestination, (int)motion.YDestination));
        }
        AwaitActor(138, EntityWaitCompletion.ScriptIdle);
        foreach (var (member, leader) in new[] { (0, 138), (4, 138), (1, 138), (3, 4), (2, 1) })
        {
            Assert.Equal(meeting, Actor(s, member).Position);
            Assert.Equal(Actor(s, leader).Slot, Actor(s, member).Follower!.LeaderSlot);
        }
        foreach (var position in new[] { new MapPosition(42, 10), new(41, 14), new(35, 17) })
        {
            Assert.Equal(position, Actor(s, 138).Position);
            var token = s.Current.Story.Wait!.Token;
            Complete(s, until: state => state.Story.Wait?.Token != token);
        }
        Complete(s, until: state => state.Story.Warp is not null);
        Assert.Equal(new MapPosition(29, 1), Actor(s, 138).Position);
        Assert.Equal(new OrdinaryWarp(Castle, new(26, 30), 1, MapLoadMode.Rebuild, true), s.Current.Story.Warp);

        Complete(s, until: state => state.Story.Cursor?.Program == "cs-62d06" && state.Story.Wait is EntitySpriteWait);
        var rohde = Actor(s, 11);
        Assert.Equal(170, rohde.Sprite);
        var council = Send(s, new EntitySpriteReady(rohde.Slot, rohde.SpriteRequest));
        Assert.Equal("program-opcode", council.Failure?.Code);
        Assert.Contains("cs_62D0E", council.Failure!.Field);
        Assert.Equal(new ProgramLocation("cs-62d0e", 0), s.Current.Story.Cursor);
        Assert.False(s.Current.CanWaitAtInput);
        var field = s.Current.Exploration!;
        Assert.Equal((Castle, new MapPosition(26, 30), (byte)1),
            (field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Assert.Equal("ms-map19-flag543", field.Definition.Body.Setup!.Value);
        Assert.Equal(20, field.Definition.Entities.Count);
        foreach (int member in new[] { 25, 8, 27 })
        {
            var actor = Actor(s, member);
            Assert.Equal(before.Story.Flags.Contains(member), actor.Visible);
            Assert.Equal(actor.Slot, field.Aliases[Id(member)]);
        }
        Assert.Equal(before.Story.Flags.Append(981).Order(), s.Current.Story.Flags.Order());
        Assert.Equal(before.Story.PartyLists!.Joined, s.Current.Story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, s.Current.Story.PartyLists.Active);
        Assert.Equal(Refuge, s.Current.Story.EgressMap);
        Assert.Equal(before.Exploration!.Party.Actors, field.Party.Actors);
        Assert.Equal(before.Exploration.Party.Gold, field.Party.Gold);
        Assert.Equal(before.Exploration.Party.ItemCustody, field.Party.ItemCustody);
    }
}
