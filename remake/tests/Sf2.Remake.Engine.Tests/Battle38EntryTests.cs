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

public sealed class Battle38EntryTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE38_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate = new(() =>
    {
        var root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        var world = Assert.IsType<ExplorationReadAccepted>(read);
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), world.Definition);
        Assert.Null(catalog.Error);
        return (world, catalog.Catalog!);
    });

    private static GameSession At(int map, int x, int y, params int[] flags) =>
        StartAt(Candidate.Value.World, map, new(x, y), [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80,
            399, 440, 442, 443, 484, 485, 486, 487, 508, 532, 533, 534, 535, 536, 611, 830,
            833, 836, 999, .. flags], facing: 3, egress: 38);

    private static void Walk(GameSession session, ExplorationDirection direction, int map, int x, int y)
    {
        Accept(session, new Move(direction));
        Complete(session);
        var field = session.Current.Exploration!;
        Assert.Equal((new MapId($"map-{map}"), new MapPosition(x, y)), (field.Map, field.PlayerEntity.Position));
    }

    [PrivateInputFact(Bundle)]
    public void SouthernAndNorthernScrollKeepTheSamePartyAndFollowerSlots()
    {
        var session = At(77, 31, 62, 537);
        var original = session.Current.Exploration!;
        var flags = session.Current.Story.Flags;
        Assert.NotNull(original.Entities[new("entity-26")].Follower);
        void CheckScroll(byte facing)
        {
            var field = session.Current.Exploration!;
            Assert.Equal(facing, field.PlayerEntity.Motion.Facing);
            Assert.Equal(original.Aliases.OrderBy(a => a.Key.Value), field.Aliases.OrderBy(a => a.Key.Value));
            Assert.Equal(original.AllEntities.Select(e => (e.Entity, e.Slot, e.Sprite, e.Follower?.LeaderSlot)),
                field.AllEntities.Select(e => (e.Entity, e.Slot, e.Sprite, e.Follower?.LeaderSlot)));
            Assert.Equal(original.Party.Actors, field.Party.Actors);
            Assert.Equal(original.Party.Gold, field.Party.Gold);
            Assert.Same(original.Party.ItemCustody, field.Party.ItemCustody);
            Assert.Equal(flags, session.Current.Story.Flags);
            Assert.Equal(new MapId("map-38"), session.Current.Story.EgressMap);
            Assert.Null(session.Current.Story.EnteringBattle);
        }

        Walk(session, South, 66, 31, 1);
        CheckScroll(3);
        Walk(session, North, 77, 31, 62);
        CheckScroll(1);
        Walk(session, North, 77, 31, 61);
    }

    private static void ConfirmFirstTurn(GameSession session, BattleStartInput carried)
    {
        var state = session.Current;
        Assert.True(state.HasBattleControl);
        Assert.Equal(SessionStopReason.PlayerInput, state.StopReason);
        var battle = state.Battle;
        Assert.Equal("battle-38", battle.Definition.Encounter);
        Assert.Equal(new MapId("map-66"), battle.Definition.SourceMapRegion!.Map);
        Assert.Equal((byte)95, battle.GetActor(battle.Definition.Initialization!.SourceCombatants[128]).Deployment.SourceEnemy);
        Assert.Equal(new[] { 0, 7, 22, 24 }, state.Story.PartyLists!.Joined);
        Assert.Equal(new[] { 0, 7 }, state.Story.PartyLists.Active);
        foreach (var flag in new[] { 65, 76, 438, 487, 488, 537 }) Assert.Contains(flag, state.Story.Flags);
        foreach (var flag in new[] { 26, 58, 538 }) Assert.DoesNotContain(flag, state.Story.Flags);
        Assert.Equal(new MapId("map-38"), state.Story.EgressMap);
        Assert.Equal(carried.Gold, battle.Gold);
        Assert.Equal(carried.ItemCustody!.Depot, battle.ItemCustody!.Depot);
        Assert.Equal(carried.ItemCustody.Deals, battle.ItemCustody.Deals);
        Assert.Equal(carried.ItemCustody.OnceFlags, battle.ItemCustody.OnceFlags);
        var scene = session.Definition.ScenesFor(battle.Definition)!;
        var visuals = session.Definition.Exploration!.Visuals!;
        foreach (var sprite in scene.FieldDeath!.EnemySprites.Values.Distinct())
            Assert.NotEmpty(visuals.Sprites[sprite].Directions);
        foreach (int member in state.Story.PartyLists.Joined)
        {
            var actor = battle.GetActor(new($"ally-{member}"));
            var input = carried.Actors.Single(a => a.Actor == actor.Actor);
            Assert.Equal((input.Hp, input.Mp), (actor.Hp, actor.Mp));
            Assert.Equal(input.SourceLoadout!.Items, actor.SourceLoadout!.Items);
            Assert.Equal(state.Story.PartyLists.Active.Contains(member), actor.Position is not null);
        }
        Assert.Equal(BattleSelectionStage.Movement, state.Selection!.Stage);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void MarkedSouthernStepArmsGeshpAndPlaysTheOpeningBeforeFirstControl()
    {
        var session = At(66, 30, 8, 537);
        var party = session.Current.Exploration!.Party;
        Accept(session, new Move(South));
        Complete(session, until: s => s.Story.BattleRequest);
        Assert.Contains(438, session.Current.Story.Flags);
        Complete(session, until: s => s.Story.EnteringBattle?.Encounter == "battle-38");
        Assert.False(session.Current.Story.BattleRequest);
        Assert.Equal(new MapPosition(30, 9), session.Current.Exploration!.PlayerEntity.Position);

        int[] speakers = [128, 128, 128, 128, 31, 31, 128, 128, 128];
        for (int i = 0; i < speakers.Length; i++)
        {
            int id = 3003 + i;
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, new($"entity-{speakers[i]}"));
            Assert.DoesNotContain(488, session.Current.Story.Flags);
            var field = session.Current.Exploration!;
            var view = session.Current.Story.LogicalView!;
            var geshp = field.Entities[new("entity-128")];
            switch (id)
            {
                case 3003:
                    Assert.Equal((9 * 384, 6 * 384), (view.AX.Position, view.AY.Position));
                    Assert.Equal(48, (int)session.Current.Story.TextSettings!.ViewSpeed);
                    Assert.Equal(new MapPosition(14, 11), field.PlayerEntity.Position);
                    Assert.Equal(new MapPosition(13, 10), field.Entities[new("entity-7")].Position);
                    var caravan = field.Entities[new("entity-30")];
                    Assert.Equal((62, new MapPosition(14, 10)), (caravan.Sprite, caravan.Position));
                    Assert.Equal(new MapPosition(15, 10), field.Entities[new("entity-31")].Position);
                    Assert.Equal(new MapPosition(63, 63), field.Entities[new("entity-26")].Position);
                    Assert.Equal((159, new MapPosition(13, 23)), (geshp.Sprite, geshp.Position));
                    Assert.Equal("MUSIC_BATTLE_THEME_1", session.Current.Story.Music!.Cue);
                    break;
                case 3004:
                    Assert.Equal((9 * 384, 19 * 384), (view.AX.Position, view.AY.Position));
                    break;
                case 3006:
                    Assert.Equal(new MapPosition(13, 21), geshp.Position);
                    break;
                case 3008:
                    Assert.Equal(0, Assert.Single(Assert.IsType<FieldTextWait>(session.Current.Story.Wait).DisplayNames!).Member);
                    break;
            }
        }

        var audio = session.Definition.Exploration!.Visuals!.Audio;
        var music = audio[session.Current.Story.Music!.Cue];
        Assert.Equal((34, 0xBD), (music.Command, music.TimerB));
        foreach (var (resource, command, timer, ticks) in new[] {
            ("SFX_BOLT_SPELL", 119, 0xCB, 30), ("SFX_BATTLEFIELD_DEATH", 116, 0xBD, 56) })
        {
            Complete(session, until: s => s.Story.Wait is PresentationWait);
            var sound = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
            Assert.Equal(PresentationCueKind.Sound, sound.Cue.Kind);
            Assert.Equal(resource, sound.Cue.Resource);
            var binding = audio[$"{resource}_TIMER_{timer:X2}"];
            Assert.Equal(command, binding.Command);
            Assert.Same(binding, audio[ExplorationAudio.SelectCue(audio, binding.Command, music.TimerB)]);
            Assert.True(binding.SampleFrames > 0);
            Accept(session, new CompletePresentation(sound.Token, sound.Cue.Kind));
            Complete(session, until: s => s.Story.Wait is PresentationWait);
            var flash = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
            Assert.Equal(PresentationCueKind.FlashWhite, flash.Cue.Kind);
            Assert.Equal(ticks, flash.Cue.DurationTicks);
            Assert.Equal(4, session.Current.Exploration!.Quake);
            Accept(session, new CompletePresentation(flash.Token, flash.Cue.Kind));
        }
        Complete(session, until: s => s.Story.Continuation == ProgramContinuation.BattleLoadFinished);
        Assert.DoesNotContain(488, session.Current.Story.Flags);
        Complete(session, until: s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        ConfirmFirstTurn(session, party);
    }

    [PrivateInputFact(Bundle)]
    public void ZoneGuardsLeaveWalkingAvailableWithoutArmingGeshp()
    {
        foreach (int[] flags in new int[][] { [], [537, 538] })
        {
            var session = At(66, 30, 8, flags);
            Walk(session, South, 66, 30, 9);
            Assert.DoesNotContain(438, session.Current.Story.Flags);
            Assert.Null(session.Current.Story.EnteringBattle);
            Walk(session, South, 66, 30, 10);
        }
    }

    [PrivateInputFact(Bundle)]
    public void SeenOpeningStillAdmitsTheBattleOnTheZoneRequest()
    {
        var session = At(66, 30, 8, 488, 537);
        var party = session.Current.Exploration!.Party;
        var texts = new List<(int Id, int? Speaker)>();
        Accept(session, new Move(South));
        Complete(session, texts, s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        Assert.Empty(texts);
        ConfirmFirstTurn(session, party);
    }
}
