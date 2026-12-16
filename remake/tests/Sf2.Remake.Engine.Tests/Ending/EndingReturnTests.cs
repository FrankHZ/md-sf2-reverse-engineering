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

public sealed class EndingReturnTests
{
    private const string Bundle = "SF2_PRIVATE_ENDING_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate =
        new(() => Battle42OutcomeTests.ReadWorld(Bundle));
    private static readonly MapId Gate = new("map-59"), Town = new("map-3"), Refuge = new("map-56");

    private static GameSession Start(MapId map, params int[] extraFlags)
    {
        var world = Candidate.Value.World;
        var carried = world.Start.Party;
        var members = carried.Actors.Select(a => a.Actor.Value switch
        {
            "ally-0" => a with { Hp = 3, Mp = 0, Exp = 17, Kills = 9, Progress = a.Progress! with { MaxMp = 8 } },
            "ally-1" when map == Gate => a with
            {
                Hp = 0, Mp = 0, Status = 0x302,
                Progress = a.Progress! with { Agility = 100, CurrentStats = new(null, 102, null) },
            },
            "ally-28" => a with { Hp = 1 },
            "ally-7" => FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)),
            _ => a,
        });
        var party = new BattleStartInput(carried.Encounter, members, carried.MainSeed, carried.ThinkingSeed, 61,
            carried.NewBattle, carried.ActiveAllies, itemCustody: new([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 1)])));
        int[] flags = [0, 7, 28, 32, 39, 80, 399, 491, 492, 493, 541, 542, 543,
            902, 903, 904, 910, 930, 999, .. extraFlags];
        var palette = world.Definition.Exploration!.Maps[map].BasePalette!;
        var start = new ExplorationStartInput(map, new("entity-0"), map == Gate ? new(12, 11) : new(56, 3),
            map == Gate ? (byte)1 : (byte)3, 32, flags, party,
            display: map == Gate ? new(3, palette, new(0, 0), FullFadeVisibility.Black) :
                new(3, palette, palette, FullFadeVisibility.BaseRestored), textSettings: new(2, 0, 0),
            stepCounter: 0, egressMap: Refuge);
        var result = GameSession.Start(world.Definition, start);
        Assert.True(result is SessionStarted, (result as SessionStartFailed)?.Failure.ToString());
        var started = (SessionStarted)result;
        Assert.Null(started.Result.Failure);
        return started.Session;
    }

    private static ExplorationEntity Actor(ExplorationState field, int id)
    {
        Assert.True(field.TryResolveEntity(new($"entity-{id}"), out var actor), $"missing entity {id}");
        return actor;
    }

    private static void CheckTowerCopy(WorkingMapLayout source, WorkingMapLayout field, int sourceX)
    {
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 7; x++)
                Assert.Equal(source[sourceX + x, 39 + y], field[10 + x, 3 + y]);
    }

    private static void WalkInTown(GameSession session)
    {
        Complete(session);
        var field = session.Current.Exploration!;
        Assert.Equal(Town, field.Map);
        Assert.Equal("ms-map3-flag543", field.Definition.Body.Setup!.Value);
        Assert.Equal(new MapPosition(56, 3), field.PlayerEntity.Position);
        Assert.Equal(3, field.PlayerEntity.Motion.Facing);
        Assert.Equal(15, field.Definition.Entities.Count);
        Assert.Equal((194, new MapPosition(23, 27)), (Actor(field, 136).Sprite, Actor(field, 136).Position));
        Assert.Equal((209, new MapPosition(42, 9)), (Actor(field, 138).Sprite, Actor(field, 138).Position));
        foreach (int member in Enumerable.Range(1, 4)) Assert.True(Actor(field, member).Visible);
        Accept(session, new Move(ExplorationDirection.South));
        Complete(session);
        Assert.Equal(new MapPosition(56, 4), session.Current.Exploration!.PlayerEntity.Position);
    }

    [PrivateInputFact(Bundle)]
    public void EndingSetupWinsOverBothEarlierGransealPopulations()
    {
        var s = Start(Town, 609, 506);
        WalkInTown(s);
        Assert.Contains(609, s.Current.Story.Flags);
        Assert.Contains(506, s.Current.Story.Flags);
    }

    [PrivateInputFact(Bundle)]
    public void SealingZeonAndCarryingElisLeadsBackToOrdinaryGranseal()
    {
        var s = Start(Gate, 1, 384, 385);
        var before = s.Current;
        var initial = before.Exploration!;
        var town = s.Definition.Exploration!.Maps[Town];
        var audio = s.Definition.Exploration.Visuals!.Audio;
        Assert.Equal("ms-map59-flag543", initial.Definition.Body.Setup!.Value);
        Assert.Equal(11, initial.Definition.Entities.Count);
        int woman = Actor(initial, 136).Slot;
        var sounds = new HashSet<(int Command, int Timer)>();

        void ObserveSound(SessionSnapshot state)
        {
            if (state.Story.Wait is not PresentationWait { Cue.Kind: PresentationCueKind.Sound } sound) return;
            string cue = sound.Cue.Resource!;
            int command = audio.TryGetValue(cue, out var exact) ? exact.Command :
                Assert.Single(audio.Where(pair => pair.Key == $"{cue}_TIMER_{pair.Value.TimerB:X2}")
                    .Select(pair => pair.Value.Command).Distinct());
            int? timer = state.Story.Music is { } music ? audio[music.Cue].TimerB : null;
            var binding = audio[ExplorationAudio.SelectCue(audio, command, timer)];
            Assert.True(binding.SampleFrames > 0);
            sounds.Add((binding.Command, binding.TimerB));
        }

        const int bowieId = 0, peter = 7, lemon = 28, elisId = 132, astral = 133, galam = 134,
            mitula = 135, womanId = 136, narrator = -1;
        int[] speakers =
        [
            galam, galam, galam, lemon, lemon, galam, galam, elisId, galam, galam, // 3760
            elisId, galam, elisId, narrator, lemon, lemon, galam, galam, peter, lemon, // 3770
            galam, galam, galam, astral, astral, lemon, galam, lemon, galam, peter, // 3780
            galam, galam, peter, narrator, // 3790
            galam, galam, peter, galam, peter, narrator, peter, narrator, peter, peter, // 3794
            galam, peter, narrator, galam, narrator, galam, astral, astral, galam, galam, // 3804
            elisId, narrator, elisId, lemon, galam, lemon, galam, peter, narrator, galam, // 3814
            bowieId, narrator, galam, // 3824
            lemon, astral, galam, galam, lemon, lemon, galam, lemon, galam, lemon, // 3827
            galam, galam, galam, lemon, galam, galam, galam, // 3837
            peter, astral, astral, peter, peter, narrator, astral, peter, narrator, elisId, // 3844
            peter, peter, astral, narrator, astral, astral, // 3854
            mitula, astral, mitula, peter, mitula, peter, mitula, peter, mitula, peter, // 3860
            mitula, mitula, peter, mitula, mitula, mitula, mitula, astral, astral, mitula, // 3870
            mitula, mitula, narrator, mitula, narrator, mitula, mitula, astral, mitula, astral, // 3880
            mitula, mitula, astral, mitula, mitula, astral, mitula, mitula, mitula, // 3890
            peter, astral, peter, peter, astral, astral, astral, peter, astral, narrator, // 3899
            womanId, // 3909
        ];
        for (int id = 3760; id <= 3909; id++)
        {
            Complete(s, until: state =>
            {
                ObserveSound(state);
                return state.Story.Wait is FieldTextWait line && line.Text != id - 1;
            });
            Assert.Equal(id, Assert.IsType<FieldTextWait>(s.Current.Story.Wait).Text);
            var field = s.Current.Exploration!;
            int speaker = speakers[id - 3760];
            var window = Assert.IsType<OpenTextWindow>(s.Current.Story.TextWindow);
            Assert.Equal(speaker < 0 ? null : new EntityRef($"entity-{speaker}"), window.Speaker);
            NazcaPostCrashContentTests.ReadLine(s, Candidate.Value.Catalog, id);
            switch (id)
            {
                case 3760:
                    Assert.Equal(214, Actor(field, 134).Sprite);
                    CheckTowerCopy(initial.Layout, field.Layout, 12);
                    break;
                case 3764:
                    Assert.Equal(186, Actor(field, lemon).Sprite);
                    break;
                case 3772:
                    Assert.Equal(177, Actor(field, elisId).Sprite);
                    break;
                case 3773:
                    Assert.Equal(204, Actor(field, 132).Sprite);
                    break;
                case 3794:
                    Assert.Equal(163, Actor(field, 134).Sprite);
                    break;
                case 3817:
                    Assert.False(field.TryResolveEntity(new("entity-131"), out _));
                    Assert.Equal(Actor(initial, lemon).Sprite, Actor(field, lemon).Sprite);
                    break;
                case 3844:
                    Assert.Equal(new MapPosition(63, 63), Actor(field, 28).Position);
                    CheckTowerCopy(initial.Layout, field.Layout, 20);
                    break;
                case 3853:
                    var portrait = Assert.IsType<OpenPortraitWindow>(s.Current.Story.PortraitWindow);
                    Assert.Equal(s.Definition.Exploration.Visuals.Sprites[204].Portrait, portrait.Portrait);
                    Assert.True(portrait.Work!.EyesClosed && portrait.Work.Registered);
                    Assert.False(portrait.Work.AutomaticAnimation || portrait.Work.MouthOpen);
                    break;
                case 3860:
                    Assert.Equal(215, Actor(field, 135).Sprite);
                    break;
                case 3861:
                    Assert.Equal(new MapPosition(13, 7), Actor(field, mitula).Position);
                    break;
                case 3884:
                    Assert.False(field.TryResolveEntity(new("entity-129"), out _));
                    break;
                case 3905:
                    Assert.Equal(174, field.PlayerEntity.Sprite);
                    Assert.False(field.TryResolveEntity(new("entity-132"), out var elis) && elis.Visible);
                    break;
                case 3907:
                    Complete(s, until: state => state.Story.Cursor?.Program == "cs-62658");
                    var flee = s.Current.Exploration!;
                    Assert.Equal(flee.PlayerEntity.Slot, Actor(flee, 7).Follower!.LeaderSlot);
                    Assert.Equal(Actor(flee, 7).Slot, Actor(flee, 133).Follower!.LeaderSlot);
                    Assert.Equal(5, flee.Quake);
                    Assert.Equal(50, Assert.IsType<TickWait>(s.Current.Story.Wait).Remaining);
                    Complete(s, until: state => state.Exploration?.Map == Town);
                    Assert.Equal(town.Layout.Words, s.Current.Exploration!.Layout.Words);
                    Assert.Equal(woman, Actor(s.Current.Exploration, 136).Slot);
                    Complete(s, until: state => state.Exploration!.Layout.BlankBlockZero);
                    Assert.All(s.Current.Exploration!.Layout.Words, word => Assert.Equal(0, word));
                    break;
                case 3908 or 3909:
                    Assert.True(field.Layout.BlankBlockZero);
                    Assert.Equal((woman, 195), (Actor(field, 136).Slot, Actor(field, 136).Sprite));
                    Assert.Equal(174, field.PlayerEntity.Sprite);
                    Assert.Contains(384, s.Current.Story.Flags);
                    Assert.Contains(385, s.Current.Story.Flags);
                    break;
            }
        }

        Complete(s, until: state => state.Story.Wait is TickWait { Remaining: 10 } &&
            state.Story.Cursor?.Program == "cs-62658");
        var tail = Accept(s, new AdvanceSimulation(s.Current.Story.Wait!.Token, 10));
        var ops = tail.Observations.Where(e => e.Program?.Program == "cs-62658" &&
            e.Detail is nameof(WriteFlag) or nameof(ResetPartyBattleStats) or nameof(QueueMapWarp));
        Assert.Equal<StoryInstruction>([new WriteFlag(384, false), new WriteFlag(385, false),
            new ResetPartyBattleStats(), new QueueMapWarp(Town, new(56, 3), 3)],
            ops.Select(e => s.Definition.Programs["cs-62658"].Instructions[e.Program!.Value.Instruction]));
        WalkInTown(s);
        var returned = s.Current.Exploration!;
        Assert.Equal(initial.PlayerEntity.Sprite, returned.PlayerEntity.Sprite);
        Assert.False(returned.Layout.BlankBlockZero);
        Assert.Equal(before.Story.Flags.Except([384, 385]).Order(), s.Current.Story.Flags.Order());
        Assert.Equal(before.Story.PartyLists!.Joined, s.Current.Story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, s.Current.Story.PartyLists.Active);
        Assert.Equal(Refuge, s.Current.Story.EgressMap);
        Assert.Equal(new[] { 0, 1, 7, 28 }, s.Current.Story.PartyLists.Joined);
        Assert.Equal(new[] { 0, 7 }, s.Current.Story.PartyLists.Active);
        Assert.Equal(30, returned.Party.Actors.Count);
        Assert.Equal(initial.Party.Gold, returned.Party.Gold);
        Assert.Equal(initial.Party.ItemCustody, returned.Party.ItemCustody);
        foreach (var actor in initial.Party.Actors)
        {
            var after = returned.Party.Actors.Single(a => a.Actor == actor.Actor);
            Assert.Equal((actor.Exp, actor.Kills, actor.Defeats), (after.Exp, after.Kills, after.Defeats));
            Assert.Equal(actor.SourceLoadout?.Items, after.SourceLoadout?.Items);
        }
        var bowie = returned.Party.Actors.Single(a => a.Actor.Value == "ally-0");
        Assert.Equal((bowie.Progress!.MaxHp, bowie.Progress.MaxMp), (bowie.Hp, bowie.Mp));
        var sarah = returned.Party.Actors.Single(a => a.Actor.Value == "ally-1");
        Assert.True(sarah.Hp > 0 && sarah.Mp > 0);
        Assert.Equal(2, sarah.Status);
        var reserve = returned.Party.Actors.Single(a => a.Actor.Value == "ally-28");
        Assert.Equal(reserve.Progress!.MaxHp, reserve.Hp);
        Assert.Equal(100, sarah.Progress!.Agility);
        Assert.Null(sarah.Progress.CurrentStats);
        Assert.Equal(new[] { (6, 0xCC), (7, 0xCA), (14, 0xCF), (15, 0xC0), (36, 0xCD), (77, 0xC6),
            (82, 0xBD), (88, 0xBD), (93, 0xBD), (108, 0xCB), (114, 0xCB) }, sounds.Order());
    }
}
