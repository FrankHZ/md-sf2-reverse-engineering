using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class EndingFinaleTests
{
    private const string Bundle = "SF2_PRIVATE_ENDING_FINALE_WORLD";
    private const string StagedBundle = "SF2_PRIVATE_ENDING_FINALE_STAGED_WORLD";
    private const string StagedCatalog = "SF2_PRIVATE_ENDING_FINALE_STAGED_CATALOG";
    private const string Wrapper = "playintroorendcutscene-end", Scene = "endcutscene", Zone = "map20-21f-zoneevent0";
    private static readonly int[] Companions = [11, 2, 10, 3, 7];
    private static EntityRef Id(int id) => new($"entity-{id}");
    private static ExplorationEntity Actor(GameSession s, int id) => s.Current.Exploration!.Entities[Id(id)];
    private static void At(GameSession s, int index) =>
        Complete(s, until: state => state.Story.Cursor == new ProgramLocation(Scene, index));

    [Theory]
    [InlineData(95, false)]
    [InlineData(0, false)]
    [InlineData(0, true)]
    public void PositionReadsLiveHpAfterFlashAndSubsequentMotionStillRuns(int hp, bool missingAlias)
    {
        var doc = Document("ending-finale");
        doc["battle"]!["start"]!["actors"]![0]!["hp"] = hp;
        if (missingAlias) doc["world"]!["programs"]![0]!["instructions"]![1]!["entity"] = "missing";
        var world = Assert.IsType<ExplorationReadAccepted>(Reader(doc).Read());
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, world.Start));
        Assert.Null(opened.Result.Failure);
        var s = opened.Session;
        Assert.IsType<PositionFlashWait>(s.Current.Story.Wait);
        Assert.False(s.Current.Exploration!.PlayerEntity.Visible);
        var before = s.Current.Exploration.PlayerEntity;
        Complete(s, until: state => state.Story.Wait is TickWait);
        var placed = s.Current.Exploration.PlayerEntity;
        Assert.True(placed.Visible);
        Assert.Equal(hp == 0 ? (before.Position, before.Motion.Facing) : (new MapPosition(3, 2), (byte)3),
            (placed.Position, placed.Motion.Facing));
        Complete(s, until: state => state.Story.Wait is EntityWait);
        Assert.Equal(new ProgramEntityActions(new("arrival", 3)), s.Current.Exploration.PlayerEntity.ActionSource);
        Complete(s, until: state => state.Story.Wait is TickWait);
        Assert.Equal(new MapPosition(placed.Position.X, placed.Position.Y + 1), s.Current.Exploration.PlayerEntity.Position);
        Complete(s);
        var field = s.Current.Exploration;
        Assert.Equal((new MapPosition(5, 4), (byte)1), (field.Entities[new("steward")].Position, field.Entities[new("steward")].Motion.Facing));
        Assert.Equal((new MapPosition(1, 2), (byte)2), (field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Assert.Equal(hp, field.Party.Actors.Single(a => a.Actor.Value == "ally-0").Hp);
    }

    private static GameSession Visit(bool fallen, string bundle = Bundle, bool follower = true,
        bool fallenPeter = false)
    {
        var catalogPath = bundle == StagedBundle ? Environment.GetEnvironmentVariable(StagedCatalog) : null;
        var (world, catalog) = Battle42OutcomeTests.ReadWorld(bundle, catalogPath);
        var def = world.Definition.Exploration!;
        Assert.Equal("zh-CN", catalog.Resolve(4014, def, [], reflow: true).EffectiveLocale);
        var map = def.Maps[new("map-20")];
        var carried = world.Start.Party;
        var actors = carried.Actors.Select(a => a.Actor.Value switch
        {
            "ally-2" => a with { Progress = a.Progress! with { ClassId = 13, Level = 1 } },
            "ally-11" when fallen => a with { Hp = 0 },
            "ally-7" when fallenPeter => a with { Hp = 0 },
            "ally-1" => FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)),
            _ => a,
        });
        var party = new BattleStartInput(carried.Encounter, actors, carried.MainSeed, carried.ThinkingSeed,
            61, carried.NewBattle, carried.ActiveAllies, itemCustody: new([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 1, 2, 3, 4, 7, 8, 10, 11, 28, 32, 39, 67, 80, 89, 399, 543, 981, 982];
        if (!follower) flags = flags.Where(flag => flag != 67).ToArray();
        var start = new ExplorationStartInput(map.Map, Id(0), new(19, 53), 1, 32, flags, party,
            entryProgram: fallen ? new(Wrapper, 0) : null,
            display: new(3, map.BasePalette!, fallen ? new(0, 0) : map.BasePalette!,
                fallen ? FullFadeVisibility.Black : FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56"));
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(opened.Result.Failure);
        return opened.Session;
    }

    private static void PlayBedsideAndCredits(GameSession s)
    {
        Complete(s);
        Accept(s, new Move(ExplorationDirection.North));
        Complete(s, until: state => state.Story.Wait is ChoiceWait);
        Accept(s, new ChoiceHeldInput(s.Current.Story.Wait!.Token, false));
        Complete(s, until: state => state.CanWaitForChoice);
        Accept(s, new PollChoice(s.Current.Story.Wait!.Token, ChoiceInput.ConfirmC));
        Complete(s, until: state => state.Story.Wait is EndingKissWait);
        Accept(s, new CompletePresentation(s.Current.Story.Wait!.Token, PresentationCueKind.EndingKiss));
        while (s.Current.Story.Wait is EndingKissWait { Phase: EndingKissPhase.Running } kiss)
            Accept(s, new AdvanceSimulation(kiss.Token, 600));
        Accept(s, new CompletePresentation(s.Current.Story.Wait!.Token, PresentationCueKind.EndingKiss));
        var mount = Assert.IsType<EndingCreditsWait>(s.Current.Story.Wait);
        Assert.Equal(EndingCreditsPhase.AwaitMount, mount.Phase);
        Accept(s, new CompletePresentation(mount.Token, PresentationCueKind.EndingCredits));
        while (s.Current.Story.Wait is EndingCreditsWait { Running: true } roll)
            Accept(s, new AdvanceSimulation(roll.Token, 600));
        var last = Assert.IsType<EndingCreditsWait>(s.Current.Story.Wait);
        Assert.Equal((EndingCreditsPhase.AwaitRemoval, 222), (last.Phase, last.StaffCursor));
        Accept(s, new CompletePresentation(last.Token, PresentationCueKind.EndingCredits));
        Assert.Equal(new ProgramLocation(Zone, 9), Assert.Single(s.Current.Story.Callers));
    }

    private static void MountCastle(GameSession s)
    {
        var story = s.Current.Story;
        Assert.IsType<PresentationWait>(story.Wait);
        Assert.Equal(new ProgramLocation(Wrapper, 1), story.Cursor);
        Assert.True(story.EntityServices);
        Assert.Equal(FullFadeVisibility.Black, story.Display!.Visibility);
        Assert.IsType<ClosedTextWindow>(story.TextWindow);
        Assert.IsType<ClosedPortraitWindow>(story.PortraitWindow);
        var piano = s.Definition.Exploration!.Visuals!.Audio[story.Music!.Cue];
        Assert.Equal(("MUSIC_PIANO_THEME", 17, 201), (story.Music.Cue, piano.Command, piano.TimerB));
        var previous = s.Current.Exploration!;
        At(s, 2);
        var view = s.Current.Story.LogicalView!;
        Assert.Null(view.TargetSlot);
        Assert.Equal((19 * 384, 33 * 384), (view.AX.Position, view.AY.Position));
        Assert.Equal(previous.PlayerEntity.Position, s.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(previous.PopulationSource, s.Current.Exploration.PopulationSource);

        At(s, 3);
        var field = s.Current.Exploration;
        Assert.IsType<EntitySetSpriteWait>(s.Current.Story.Wait);
        Assert.Equal(new ProgramPopulationSource(new(Scene, 3)), field.PopulationSource);
        var declared = Assert.IsType<LoadSceneEntities>(s.Definition.Exploration.Programs[Scene].Instructions[3]);
        var positions = new (int Id, int X, int Y, byte Facing)[]
        {
            (11,63,63,3), (2,63,63,3), (10,63,63,3), (3,63,63,3), (7,63,63,3),
            (128,21,40,0), (129,21,39,0), (130,22,38,0), (131,63,63,3),
        };
        Assert.Equal(positions.Length, declared.Entities.Count);
        Assert.Equal((new MapPosition(63, 63), (byte)3), (field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        for (int i = 0; i < positions.Length; i++)
        {
            var (id, x, y, facing) = positions[i];
            var row = declared.Entities[i];
            Assert.Equal((Id(id), new MapPosition(x, y), facing), (row.Entity, row.Position, row.Facing));
            var live = Actor(s, id);
            Assert.Equal(live.Slot, field.Aliases[row.Entity]);
            Assert.Equal((row.Position, facing), (live.Position, live.Motion.Facing));
            int sprite = id < 30 ? declared.Population.AllySprites!.Single(a => a.Character == id)
                .ForClass(field.Party.Actors.Single(a => a.Actor.Value == $"ally-{id}").Progress?.ClassId)
                : new[] { 209, 203, 205, 204 }[i - 5];
            Assert.Equal(sprite, live.Sprite);
            if (id == 7)
            {
                Assert.IsType<FollowerEntityOrigin>(live.Origin);
                Assert.Single(field.AllEntities, e => e.Entity == row.Entity);
            }
            else Assert.Equal(new ResidentEntityOrigin(i), live.Origin);
        }
        Assert.Equal(6, Actor(s, 2).Sprite); // Chester as a Paladin.
        At(s, 11);
        Assert.Equal(170, Actor(s, 11).Sprite);
        foreach (int id in new[] { 0, 128, 129, 130, 131 }.Concat(Companions))
        {
            var motion = Actor(s, id).Motion;
            int speed = Companions.Contains(id) ? 32 : 20;
            Assert.Equal((speed, speed), ((int)motion.XSpeed, (int)motion.YSpeed));
        }
    }

    private static void RetainsParty(SessionSnapshot before, SessionSnapshot after)
    {
        Assert.Equal(before.Story.Flags.Order(), after.Story.Flags.Order());
        Assert.Equal(before.Story.PartyLists!.Joined, after.Story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, after.Story.PartyLists.Active);
        var party = before.Exploration!.Party;
        var result = after.Exploration!.Party;
        Assert.Equal(party.Actors, result.Actors);
        Assert.Equal(party.Gold, result.Gold);
        Assert.Equal(party.ItemCustody, result.ItemCustody);
        Assert.Equal(new MapId("map-56"), after.Story.EgressMap);
    }

    private static void Installed(GameSession s, int actor, int instruction) =>
        Assert.Equal(new ProgramEntityActions(new(Scene, instruction)), Actor(s, actor).ActionSource);

    [PrivateInputFact(StagedBundle, StagedCatalog)]
    public void StagedPeterPausesTheLiveFollowerUntilTheFifthEntrance() =>
        VisitStagedFinale(follower: true);

    [PrivateInputFact(StagedBundle, StagedCatalog)]
    public void StagedFinaleLeavesResidentPeterOnHisInitialActionsWithFollowerFlagClear() =>
        VisitStagedFinale(follower: false);

    private static void VisitStagedFinale(bool follower)
    {
        var s = Visit(false, StagedBundle, follower);
        var before = s.Current;
        PlayBedsideAndCredits(s);
        At(s, 3);
        var allocated = Actor(s, 7);
        if (follower)
        {
            Assert.IsType<FollowerEntityOrigin>(allocated.Origin);
            Assert.Equal(1, allocated.Slot);
            Assert.Equal(0, allocated.Follower!.LeaderSlot);
        }
        else
        {
            Assert.Equal(new ResidentEntityOrigin(4), allocated.Origin);
            Assert.Equal(5, allocated.Slot);
            Assert.IsType<InitialEntityActions>(allocated.ActionSource);
        }
        At(s, 6);
        Assert.Equal(FullFadeVisibility.Black, s.Current.Story.Display!.Visibility);
        if (follower) Installed(s, 7, 5);
        else Assert.IsType<InitialEntityActions>(Actor(s, 7).ActionSource);

        foreach (int seam in new[] { 13, 27, 41, 66 })
        {
            At(s, seam);
            var peter = Actor(s, 7);
            Assert.Equal(new MapPosition(63, 63), peter.Position);
            Assert.Null(peter.Follower);
            Assert.False(peter.Busy);
            Assert.Equal(allocated.Slot, s.Current.Exploration!.Aliases[Id(7)]);
            Assert.Single(s.Current.Exploration.AllEntities, entity => entity.Entity == Id(7));
            if (seam is 41 or 66) Assert.NotEqual(Actor(s, 131).Position, peter.Position);
        }

        long previousEntrance = 0;
        for (int i = 0; i < Companions.Length; i++)
        {
            int motion = 77 + 3 * i;
            // Peter's entrance is followed by a facing instruction before its wait.
            if (Companions[i] != 7) At(s, motion + 1);
            else At(s, 91);
            Installed(s, Companions[i], motion);
            Assert.Equal(new MapPosition(23, 37), Actor(s, Companions[i]).Position);
            if (Companions[i] == 3) Assert.Equal(new MapPosition(63, 63), Actor(s, 7).Position);
            if (i != 0) Assert.Equal(20, s.Current.Story.SimulationTick - previousEntrance);
            previousEntrance = s.Current.Story.SimulationTick;
        }
        At(s, 105);
        Assert.Equal(new MapPosition(23, 38), Actor(s, 7).Position);
        foreach (var (wait, firstJump) in new[] { (111, 106), (121, 116) })
        {
            At(s, wait);
            for (int i = 0; i < Companions.Length; i++) Installed(s, Companions[i], firstJump + i);
            short beforeJump = Actor(s, 7).Motion.Y;
            var token = s.Current.Story.Wait!.Token;
            for (int tick = 0; tick < 10 && Actor(s, 7).Motion.Y >= beforeJump; tick++)
                Accept(s, new AdvanceSimulation(token));
            Assert.True(Actor(s, 7).Motion.Y < beforeJump);
        }
        Complete(s, until: state => state.Story.Ending?.Phase == EndingPhase.CastleHold);
        Assert.Equal(new ProgramLocation("witchend", 0), s.Current.Story.Cursor);
        Assert.Empty(s.Current.Story.Callers);
        Assert.Equal(FullFadeVisibility.Black, s.Current.Story.Display!.Visibility);
        Assert.False(s.Current.CanWaitAtInput);
        RetainsParty(before, s.Current);
    }

    [PrivateInputFact(StagedBundle, StagedCatalog)]
    public void FallenStagedPeterSkipsPlacementButStillReceivesHisEntranceStream()
    {
        var s = Visit(false, StagedBundle, fallenPeter: true);
        var before = s.Current;
        PlayBedsideAndCredits(s);
        At(s, 87);
        var parked = Actor(s, 7);
        Assert.Equal(new MapPosition(63, 63), parked.Position);
        Assert.True(parked.IsScriptIdle);
        Installed(s, 7, 5);
        At(s, 91);
        var entering = Actor(s, 7);
        Assert.Equal((parked.Position, parked.Motion.Facing, parked.Slot),
            (entering.Position, entering.Motion.Facing, entering.Slot));
        Assert.Equal(1, s.Current.Exploration!.Aliases[Id(7)]);
        Installed(s, 7, 89);
        Complete(s, until: state => Actor(s, 7).Motion.Y > parked.Motion.Y);
        Assert.Equal(0, s.Current.Exploration.Party.Actors.Single(a => a.Actor.Value == "ally-7").Hp);
        RetainsParty(before, s.Current);
    }

    [PrivateInputFact(Bundle)]
    public void BedsideYesPlaysCourtProcessionAndFarewellsThenTailJumpsToWitchEnd()
    {
        var s = Visit(false);
        var before = s.Current;
        PlayBedsideAndCredits(s);
        MountCastle(s);
        At(s, 15);
        Assert.Equal(new MapPosition(27, 36), Actor(s, 0).Position);
        foreach (var (index, actor) in new[] { (21, 128), (22, 129), (23, 0) })
        {
            At(s, index);
            Assert.Equal(Id(actor), Assert.IsType<NodWait>(s.Current.Story.Wait).Entity);
        }
        At(s, 34);
        Installed(s, 0, 33);
        Installed(s, 131, 34);
        Assert.Equal(Id(131), Assert.IsType<EntityWait>(s.Current.Story.Wait).Entity);
        At(s, 39);
        for (int i = 0; i < 3; i++) Installed(s, 128 + i, 37 + i);
        Assert.Equal(Id(130), Assert.IsType<EntityWait>(s.Current.Story.Wait).Entity);
        At(s, 64);
        Installed(s, 0, 63);
        Installed(s, 131, 64);
        At(s, 72);
        Assert.Equal(Id(130), Assert.IsType<EntityWait>(s.Current.Story.Wait).Entity);
        long tick = 0;
        for (int i = 0; i < Companions.Length; i++)
        {
            int motion = 75 + 3 * i;
            At(s, motion + 1);
            var live = Actor(s, Companions[i]);
            Assert.Equal(new MapPosition(23, 37), live.Position);
            Installed(s, Companions[i], motion);
            if (i != 0) Assert.Equal(20, s.Current.Story.SimulationTick - tick);
            tick = s.Current.Story.SimulationTick;
        }
        At(s, 103);
        Assert.Equal(new MapPosition[] { new(21, 40), new(21, 39), new(21, 38), new(22, 38), new(23, 38) },
            Companions.Select(id => Actor(s, id).Position));
        At(s, 109);
        for (int i = 0; i < Companions.Length; i++) Installed(s, Companions[i], 104 + i);
        At(s, 113);
        Assert.Equal(Id(0), Assert.IsType<NodWait>(s.Current.Story.Wait).Entity);
        At(s, 119);
        for (int i = 0; i < Companions.Length; i++) Installed(s, Companions[i], 114 + i);
        var fade = Assert.IsType<FullFadeWait>(s.Current.Story.Wait);
        Assert.Equal(PresentationCueKind.FadeOut, fade.Kind);
        Assert.Equal(new ProgramLocation[] { new(Zone, 9), new(Wrapper, 3) }, s.Current.Story.Callers);
        Assert.False(s.Current.CanWaitAtInput);
        while (s.Current.Story.Wait is FullFadeWait { LogicalDone: false })
            Accept(s, new AdvanceSimulation(fade.Token));
        var stopped = Send(s, new CompletePresentation(fade.Token, fade.Kind));
        Assert.Equal("program-opcode", stopped.Failure?.Code);
        Assert.Contains("WitchEnd", stopped.Failure!.Field);
        Assert.Equal(new ProgramLocation("witchend", 0), s.Current.Story.Cursor);
        Assert.Empty(s.Current.Story.Callers);
        Assert.Equal(FullFadeVisibility.Black, s.Current.Story.Display!.Visibility);
        Assert.Equal("MUSIC_PIANO_THEME", s.Current.Story.Music!.Cue);
        Assert.False(s.Current.CanWaitAtInput);
        Assert.NotNull(Send(s, new Move(ExplorationDirection.South)).Failure);
        RetainsParty(before, s.Current);
    }

    [PrivateInputFact(Bundle)]
    public void FallenRohdeKeepsHisOldPlacementButStillReceivesTheProcessionStream()
    {
        var s = Visit(true);
        var before = s.Current;
        MountCastle(s);
        At(s, 76);
        Assert.Equal(new MapPosition(63, 63), Actor(s, 11).Position);
        Installed(s, 11, 75);
        At(s, 89);
        var live = Actor(s, 11);
        Assert.Equal(170, live.Sprite);
        // His unguarded first step carries him beyond the 0..63 placement grid.
        Assert.True(live.Motion.Y >= 64 * 384);
        Assert.NotEqual((byte)0, live.Motion.Facing);
        Assert.Equal(0, s.Current.Exploration!.Party.Actors.Single(a => a.Actor.Value == "ally-11").Hp);
        RetainsParty(before, s.Current);
    }
}
