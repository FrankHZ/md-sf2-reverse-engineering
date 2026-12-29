using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Application.Runtime.Persistence;
using Sf2.Remake.Content.Persistence;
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

public sealed class Battle42OutcomeTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE42_OUTCOME";
    private static readonly ActorRef Bowie = new("ally-0"), Peter = new("ally-7");
    private static readonly MapId Stairs = new("map-60"), Gate = new("map-59"), Church = new("map-56");
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate = new(() => ReadWorld(Bundle));
    internal static (ExplorationReadAccepted World, DisplayCatalog Catalog) ReadWorld(
        string variable, string? catalogPath = null)
    {
        var root = PrivateInputFactAttribute.RequireInput(variable);
        var bundled = Path.Combine(root, "world.zh-CN.json");
        if (catalogPath is not null)
        {
            Assert.True(Path.IsPathFullyQualified(catalogPath), "Expected an absolute display catalog file.");
            Assert.False(File.Exists(bundled), "Select either a closed bundle or separate roles.");
        }
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var world = (ExplorationReadAccepted)read;
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(catalogPath ?? bundled), world.Definition);
        Assert.Null(catalog.Error);
        if (catalogPath is not null) Assert.Empty(catalog.Catalog!.Diagnostics);
        return (world, catalog.Catalog!);
    }

    internal static GameSession AtStairs(ExplorationReadAccepted world, params int[] entryFlags)
    {
        var carried = world.Start.Party;
        var members = carried.Actors.Select(a => a.Actor == Bowie
            ? a with { Hp = 80, Progress = a.Progress! with { MaxHp = 80, Defense = 100 } }
            : a.Actor == Peter ? FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)) : a);
        var party = new BattleStartInput(carried.Encounter, members, carried.MainSeed, carried.ThinkingSeed, 61,
            carried.NewBattle, carried.ActiveAllies, itemCustody: new([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 1)])));
        return AtStairs(world, party, entryFlags);
    }

    private static GameSession AtStairs(ExplorationReadAccepted world, BattleStartInput party, int[] entryFlags)
    {
        var map = world.Definition.Exploration!.Maps[Stairs];
        int[] flags = [0, 7, 28, 32, 39, 67, 70, 71, 76, 80, 399, 491, 492, 541, 902, 903, 904, 910, 930, 999, .. entryFlags];
        var start = new ExplorationStartInput(Stairs, new("entity-0"), new(8, 52), 1, 32,
            flags, party,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: Church);
        var session = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start)).Session;
        Complete(session);
        return session;
    }

    private static GameSession Enter(bool completed = false, ExplorationReadAccepted? world = null)
    {
        var session = AtStairs(world ?? Candidate.Value.World, completed ? [442, 542] : [442]);
        Accept(session, new Move(North));
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-42", session.Current.Battle.Definition.Encounter);
        Assert.Equal(!completed, session.Current.Story.Flags.Contains(442));
        Assert.Equal(completed, session.Current.Story.Flags.Contains(542));
        Assert.Contains(492, session.Current.Story.Flags);
        Assert.DoesNotContain(443, session.Current.Story.Flags);
        Assert.DoesNotContain(543, session.Current.Story.Flags);
        return session;
    }

    private static void ReachBowie(GameSession session)
    {
        for (int turn = 0; session.Current.Selection!.Actor != Bowie; turn++)
        {
            Assert.True(turn < 12, "Bowie did not reach movement input");
            Stay(session);
            Complete(session, until: s => s.CanDebugWinBattle);
        }
    }

    private static FieldReturnAnchor Anchor(SessionSnapshot before)
    {
        var first = before.Battle.GetActor(new($"ally-{before.Story.PartyLists!.Active.First()}"));
        return new(Gate, first.Position!, first.Facing);
    }

    private static void CheckSettlement(GameSession session, SessionSnapshot before, bool first)
    {
        var story = session.Current.Story;
        var expected = before.Story.Flags.Where(f => f != 442).Append(542);
        if (first) expected = expected.Append(443);
        Assert.Equal(expected.Distinct().Order(), story.Flags.Order());
        Assert.Equal(before.Story.PartyLists!.Joined, story.PartyLists!.Joined);
        Assert.Equal(before.Story.PartyLists.Active, story.PartyLists.Active);
        Assert.Equal(Church, story.EgressMap);
        var party = session.Current.Exploration!.Party;
        Assert.Equal(before.Battle.Gold, party.Gold);
        foreach (var a in before.Battle.Actors.Where(a => a.IsAlly))
            Assert.Equal(a.SourceLoadout!.Items, party.Actors.Single(b => b.Actor == a.Actor).SourceLoadout!.Items);
        foreach (var a in before.Story.FieldPlayer!.RetainedAllies ?? [])
            Assert.Equal(a.SourceLoadout?.Items, party.Actors.Single(b => b.Actor == a.Actor).SourceLoadout?.Items);
        Assert.Contains((ushort)67, party.Actors.Single(a => a.Actor == Peter).SourceLoadout!.Items);
        Assert.Equal(before.Battle.ItemCustody!.OnceFlags, party.ItemCustody!.OnceFlags);
        Assert.Equal(before.Battle.ItemCustody.Deals, party.ItemCustody.Deals);
        Assert.Equal(before.Battle.ItemCustody.Depot, party.ItemCustody.Depot);
    }

    private static void CheckLayout(GameSession session, WorkingMapLayout actual, int sourceY)
    {
        var map = session.Definition.Exploration!.Maps[Gate];
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 7; x++)
                Assert.Equal(map.Layout[12 + x, sourceY + y], actual[10 + x, 3 + y]);
    }

    [PrivateInputFact("SF2_DISPLAY_CATALOG")]
    public void NextBattleSwitchFollowsTheQueuedWarpWithoutAFieldCommand()
    {
        var world = ReadSelected();
        var path = PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG");
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(path), world.Definition);
        Assert.Null(catalog.Error);
        var session = AtStairs(world with { Start = OpeningFixture.At(world.Start, world.Start.Map,
            world.Start.Position, world.Start.Facing, party: world.Start.Party.WithEnemyTargeting(EnemyTargeting.Focused)) }, 442);
        Accept(session, new Move(North));
        Complete(session, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-42", session.Current.Battle.Definition.Encounter);
        var active = session.Current.Battle;
        Assert.Equal(EnemyTargeting.Focused, session.QueryEnemyTargeting().NextBattle);
        Accept(session, new SetEnemyTargeting(EnemyTargeting.Super));
        Assert.Same(active, session.Current.Battle);
        Assert.Equal(EnemyTargeting.Focused, active.StartPolicy!.EnemyTargeting);
        ReachZeon(session, catalog.Catalog!);
        Assert.Equal(EnemyTargeting.Super, session.QueryEnemyTargeting().ThisBattle);
        Assert.Equal(EnemyTargeting.Super, session.QueryEnemyTargeting().NextBattle);
        Accept(session, new Cancel());
        var display = session.Current.Story.Display!;
        Assert.True(display.Base.Black && display.Current.Black);
        CheckZeonContinue(session);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void DirectZeonEntryKeepsShamanSuperBaseAndPendingHardOnContinue()
    {
        var session = AtStairs(ReadSelected(), 443, 493, 542);
        Accept(session, new SetEnemyTargeting(EnemyTargeting.Super));
        Accept(session, new Move(North));
        Complete(session, until: s => s.CanDebugWinBattle);
        CheckZeonContinue(session);
    }

    private static void CheckZeonContinue(GameSession session)
    {
        var before = session.Current;
        Assert.Equal(BattleSelectionStage.Movement, before.Selection!.Stage);
        Assert.Equal(FullFadeVisibility.BaseRestored, before.Story.Display!.Visibility);
        var battle = before.Battle;
        var shaman = battle.GetActor(battle.Definition.Initialization!.SourceCombatants[143]);
        Assert.Equal(129, shaman.Attack);
        var map = session.Current.Story.EnteringBattle!.Outcome!.BattleMap;
        var visuals = session.Definition.Exploration!.Visuals!;
        int music = visuals.Maps[map].Music[0].Battle;
        string cue = visuals.Audio.Single(row => row.Value.Command == music).Key;
        var observation = new ObserveBattleMusic(map, 0, new(cue, []));
        Assert.Null(session.QueryBattleSave(observation).Error);
        Assert.Same(before, session.Current);
        Accept(session, observation);
        Accept(session, new SetEnemyTargeting(EnemyTargeting.Hard));
        Assert.Same(battle, session.Current.Battle);
        Assert.Equal(EnemyTargeting.Super, session.QueryEnemyTargeting().ThisBattle);
        var capture = session.CaptureBattleSave(session.Current.SessionId, session.Current.Revision);
        Assert.Null(capture.Error);
        var data = capture.Data!;
        Assert.True(data.Story.Player.RetainedEnemy143!.Actor.SuperBase);
        Assert.True(data.Battle.Actors.Single(a => a.Actor == shaman.Actor.Value).SuperBase);
        var record = new BattleSaveRecord(1, 1, DateTimeOffset.UnixEpoch, data);
        var cold = Assert.IsType<SessionStarted>(SaveRecordRestore.Restore(session.Definition,
            OpeningSaveJson.ReadRecord(OpeningSaveJson.WriteRecord(record), 1), session.Rules)).Session;
        Assert.Equal(before.Story.Display, cold.Current.Story.Display);
        Assert.Equal(before.Selection.Actor, cold.Current.Selection!.Actor);
        Assert.Equal(EnemyTargeting.Super, cold.QueryEnemyTargeting().ThisBattle);
        Assert.Equal(129, cold.Current.Battle.GetActor(shaman.Actor).Attack);
        Assert.Equal(EnemyTargeting.Hard, cold.QueryEnemyTargeting().NextBattle);
        Accept(cold, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, cold.Current.Selection!.Stage);
    }

    [PrivateInputFact(Battle43EntryTests.Bundle)]
    public void GalamsAftermathSettlesTheMovedBattleAnchorAndHandsControlToZeon()
    {
        var world = Battle43EntryTests.Candidate.Value;
        ReachZeon(Enter(world: world.World), world.Catalog);
    }

    private static void ReachZeon(GameSession session, DisplayCatalog catalog)
    {
        ReachBowie(session);
        var from = session.Current.Battle.GetActor(Bowie).Position!;
        FinishMovement(session, Accept(session, new Move(North)));
        Stay(session);
        Complete(session, until: s => s.CanDebugWinBattle);
        var before = session.Current;
        var anchor = Anchor(before);
        Assert.Equal(new MapPosition(from.X, from.Y - 1), anchor.Position);
        var init = before.Battle.Definition.Initialization!;
        var galam = before.Battle.GetActor(init.SourceCombatants[128]);
        Assert.Contains((ushort)(0x80 + 101), galam.SourceLoadout!.Items);
        Assert.Equal((byte)85, before.Battle.GetActor(init.SourceCombatants[129]).Deployment.SourceEnemy);
        Assert.Empty(before.Battle.Definition.ItemDrops?.Rows ?? []);
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "outcome-program-started" && e.Detail == "Victory");
        Assert.Equal(anchor, session.Current.Story.OutcomeReturn);
        ReadAftermath(session, catalog);

        Complete(session, until: s => s.Story.Wait is NodWait { Entity.Value: "entity-0" });
        var nod = (NodWait)session.Current.Story.Wait!;
        Accept(session, new AdvanceSimulation(nod.Token, 40));
        Assert.DoesNotContain(443, session.Current.Story.Flags);
        Assert.DoesNotContain(542, session.Current.Story.Flags);
        Assert.Contains(442, session.Current.Story.Flags);
        var tail = Accept(session, new CompletePresentation(nod.Token, PresentationCueKind.Gesture));
        var writes = tail.Observations.Where(e => e.Detail == "WriteFlag" ||
            e.Kind is "after-battle-join" or "battle-unlock-cleared" or "battle-completed-set");
        Assert.Equal([("program-instruction", "WriteFlag"), ("after-battle-join", "0"),
            ("battle-unlock-cleared", "442"), ("battle-completed-set", "542")], writes.Select(e => (e.Kind, e.Detail)));
        Assert.Equal(anchor, tail.Snapshot.Story.OutcomeReturn);
        CheckSettlement(session, before, first: true);
        var fade = Assert.IsType<FullFadeWait>(tail.Snapshot.Story.Wait);
        Assert.Equal(PresentationCueKind.FadeOut, fade.Kind);
        Accept(session, new AdvanceSimulation(fade.Token, 600));
        var returned = Accept(session, new CompletePresentation(fade.Token, fade.Kind));
        var clear = Assert.Single(returned.Observations, e => e.Detail == nameof(ClearBasePalette));
        var warp = Assert.Single(returned.Observations, e => e.Detail == nameof(QueueMapWarp));
        Assert.True(clear.Sequence < warp.Sequence);
        Assert.Equal(new ProgramLocation("csub-5eb34", 0), clear.Program);
        Assert.Equal(new ProgramLocation("cs-5eb26", 1), warp.Program);
        Assert.DoesNotContain(returned.Observations, e => e.Kind == "full-fade-started");
        Assert.Equal(anchor, returned.Snapshot.Story.ReturnAnchor);
        Assert.Equal(new QueueMapWarp(Gate, new(13, 34), 1),
            session.Definition.Programs[warp.Program!.Value.Program].Instructions[warp.Program.Value.Instruction]);
        Assert.True(returned.Snapshot.Story.Display!.Base.Black);
        var retained = Assert.Single(returned.Observations, e => e.Kind == "field-map-music-retained");
        var selected = Assert.Single(returned.Observations, e => e.Kind == "battle-selected" && e.Detail == "battle-43");
        Assert.True(warp.Sequence < retained.Sequence && retained.Sequence < selected.Sequence);
        Assert.Contains(returned.Observations, e => e.Program?.Program == "ms-empty");
        Battle43EntryTests.FinishLoad(session, seen: false);
        Assert.DoesNotContain(442, session.Current.Story.Flags);
        Assert.Contains(542, session.Current.Story.Flags);
        Battle43EntryTests.ConfirmFirstMenu(session);
    }

    private static void ReadAftermath(GameSession s, DisplayCatalog catalog)
    {
        var visuals = s.Definition.Exploration!.Visuals!;
        ExplorationEntity Actor(int id) => s.Current.Exploration!.Entities[new($"entity-{id}")];
        void Camera(int y) => Assert.Equal((8 * 384, y * 384),
            (s.Current.Story.LogicalView!.AX.Position, s.Current.Story.LogicalView.AY.Position));
        void Lines(int first, params int[] speakers)
        {
            for (int i = 0; i < speakers.Length; i++)
            {
                int id = first + i;
                NazcaPostCrashContentTests.ReadLine(s, catalog, id, new($"entity-{speakers[i]}"));
                if (id is 3120 or 3121 or 3125 or 3139 or 3145)
                {
                    var wait = Assert.IsType<FieldTextWait>(s.Current.Story.Wait);
                    bool peter = id is 3120 or 3125;
                    Assert.Equal(peter ? 7 : 0, Assert.Single(wait.DisplayNames!).Member);
                    var display = catalog.Resolve(wait, s.Definition.Exploration!, reflow: true);
                    Assert.Contains(peter ? "彼得" : "鲍伊", display.Text);
                }
            }
        }
        Lines(3106, 128);
        Camera(13);
        Assert.Equal((164, new MapPosition(13, 19)), (Actor(128).Sprite, Actor(128).Position));
        Assert.Equal((204, new MapPosition(13, 15)), (Actor(129).Sprite, Actor(129).Position));
        Assert.Equal((251, new MapPosition(62, 62)), (Actor(130).Sprite, Actor(130).Position));
        var zeon = visuals.Sprites[Actor(130).Sprite!.Value];
        Assert.Equal((46, 117), (zeon.Portrait, zeon.Speech));
        Assert.All(zeon.Directions, sheet => Assert.Equal((96, 48), (sheet.Width, sheet.Height)));
        Assert.Equal(new MapPosition(63, 62), Actor(26).Position);
        Lines(3107, 128, 128, 28, 7, 129, 31, 129, 31);
        Assert.Equal(new MapPosition(12, 18), Actor(28).Position);
        Lines(3115, 129);
        Assert.Equal(216, Actor(129).Sprite);
        Lines(3116, 31, 129, 129, 7, 7, 7, 129);
        Complete(s, until: state => state.Story.Wait is EntityWait { Entity.Value: "entity-129" } &&
            Actor(129).Motion.Y > 15 * 384);
        Lines(3123, 0, 129, 31);
        Assert.Equal(new MapPosition(13, 16), Actor(129).Position);
        Lines(3126, 7, 28, 31, 0);
        Assert.Equal(2, s.Current.Exploration!.Quake);
        Lines(3130, 7);
        Camera(3);
        Assert.Equal(3, s.Current.Exploration.Quake);
        void Sound(string cue, int command, int musicCommand, int musicTimer, int selectedTimer)
        {
            Complete(s, until: state => state.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.Sound } wait &&
                wait.Cue.Resource == cue);
            var music = visuals.Audio[s.Current.Story.Music!.Cue];
            Assert.Equal((musicCommand, musicTimer), (music.Command, music.TimerB));
            var binding = visuals.Audio[ExplorationAudio.SelectCue(visuals.Audio, command, music.TimerB)];
            Assert.Equal((command, selectedTimer), (binding.Command, binding.TimerB));
            Assert.True(binding.SampleFrames > 0);
        }
        foreach (var (line, speaker, sourceY) in new[] { (3131, 28, 39), (3132, 31, 44), (3133, 129, 49) })
        {
            Sound("SFX_BATTLEFIELD_DEATH", 116, 36, 0xCD, 0xBD);
            Lines(line, speaker);
            CheckLayout(s, s.Current.Exploration.Layout, sourceY);
        }
        Lines(3134, 0);
        Sound("SFX_DEMON_BREATH", 117, 36, 0xCD, 0xBD);
        Sound("SFX_INTRO_LIGHTNING", 118, 36, 0xCD, 0xC2);
        void FlashAndTint(int quake)
        {
            Complete(s, until: state => state.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.FlashWhite });
            var flash = (PresentationWait)s.Current.Story.Wait!;
            Assert.Equal((30, quake), (flash.Cue.DurationTicks, (int)s.Current.Exploration!.Quake));
            CheckLayout(s, s.Current.Exploration.Layout, 54);
            Complete(s, until: state => state.Story.Wait is ScenePaletteWait { LogicalDone: true });
            var wait = (ScenePaletteWait)s.Current.Story.Wait!;
            var palette = s.Current.Story.Display!.Scene!;
            Assert.Same(visuals.Maps[Gate].ScenePalette, palette.Resource);
            Assert.Equal(palette.Resource.Base.Select(word => ScenePaletteState.Offset(word, -2)), palette.Terrain);
            Assert.Equal(1, Assert.IsType<FadeScenePalette>(wait.Operation).Banks);
            Accept(s, new CompletePresentation(wait.Token, PresentationCueKind.ScenePalette));
        }
        FlashAndTint(4);
        Assert.Equal(new MapPosition(13, 6), Actor(130).Position);
        Complete(s, until: state => state.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.SoundFade });
        Sound("MUSIC_ZEON_ATTACK", 7, 7, 0xCA, 0xCA);
        Assert.Equal(Actor(128).Slot, s.Current.Story.LogicalView!.TargetSlot);
        Complete(s, until: state => state.Story.Wait is PresentationWait { Cue.Resource: "mosaic-out" });
        Assert.Equal((178, new MapPosition(13, 6)), (Actor(128).Sprite, Actor(128).Position));
        Lines(3135, 130, 31, 130, 130);
        Sound("SFX_INTRO_LIGHTNING", 118, 7, 0xCA, 0xC2);
        FlashAndTint(3);
        Lines(3139, 31, 7, 31, 7, 31, 28, 31, 31);
        Camera(12);
        Assert.Equal((204, new MapPosition(12, 16), 255),
            (Actor(129).Sprite, Actor(129).Position, (int)Actor(129).Motion.AnimationCounter));
    }

    [PrivateInputFact(Bundle)]
    public void HeldCompletionSkipsTheSceneAndReturnsOrdinaryMap59Control()
    {
        var session = Enter(completed: true);
        var before = session.Current;
        CheckLayout(session, before.Battle.Layout!, 54);
        var anchor = Anchor(before);
        var win = Accept(session, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "after-battle-join" && e.Detail == "0");
        Assert.DoesNotContain(win.Observations, e => e.Program?.Program == "abcs-battle42");
        Assert.Equal(anchor, win.Snapshot.Story.OutcomeReturn);
        var fadeOut = Assert.IsType<FullFadeWait>(win.Snapshot.Story.Wait);
        Assert.Equal(PresentationCueKind.FadeOut, fadeOut.Kind);
        Accept(session, new AdvanceSimulation(fadeOut.Token, 600));
        var loaded = Accept(session, new CompletePresentation(fadeOut.Token, fadeOut.Kind));
        var music = Assert.Single(loaded.Observations, e => e.Kind == "field-map-music-selected");
        var reveal = Assert.Single(loaded.Observations, e => e.Kind == "full-fade-started");
        Assert.True(music.Sequence < reveal.Sequence);
        var fadeIn = Assert.IsType<FullFadeWait>(loaded.Snapshot.Story.Wait);
        Assert.Equal(PresentationCueKind.FadeIn, fadeIn.Kind);
        Assert.NotEqual(loaded.Snapshot.Story.Display!.Base, loaded.Snapshot.Story.Display.Current);
        Accept(session, new AdvanceSimulation(fadeIn.Token, 600));
        var returned = Accept(session, new CompletePresentation(fadeIn.Token, fadeIn.Kind));
        Assert.True(returned.Snapshot.CanWaitAtInput);
        Assert.Equal(returned.Snapshot.Story.Display!.Base, returned.Snapshot.Story.Display.Current);
        CheckSettlement(session, before, first: false);
        CheckLayout(session, session.Current.Exploration!.Layout, 54);
        Walk(session, anchor, North, new(anchor.Position.X, anchor.Position.Y - 1));
    }

    private static void Walk(GameSession session, FieldReturnAnchor anchor, ExplorationDirection direction, MapPosition next)
    {
        var field = session.Current.Exploration!;
        Assert.True(session.Current.CanWaitAtInput);
        Assert.Null(session.Current.Story.EnteringBattle);
        Assert.Equal(anchor, new(field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
        Accept(session, new Move(direction));
        Complete(session);
        Assert.Equal((anchor.Map, next), (session.Current.Exploration!.Map, session.Current.Exploration.PlayerEntity.Position));
    }

    [PrivateInputFact(Bundle)]
    public void UnfinishedEgressPaysEightMpAndReturnsToTheTowerChurch()
    {
        PayEgress(Enter());
    }

    [PrivateInputFact("SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_PRIVATE_EXPLORATION_CONTENT")]
    public void PaidEgressCarriesTheNextChoiceIntoAFreshRetry()
    {
        var world = ReadSelected();
        var session = Enter(world: world);
        Accept(session, new SetEnemyTargeting(EnemyTargeting.Hard));
        PayEgress(session);
        Assert.Equal(EnemyTargeting.Hard, session.QueryEnemyTargeting().NextBattle);
        // Relocate the actual returned party to the stairs for a short repeat admission.
        var retry = AtStairs(world, session.Current.Exploration!.Party, [442]);
        Accept(retry, new Move(North));
        Complete(retry, until: s => s.CanDebugWinBattle);
        Assert.Equal("battle-42", retry.Current.Battle.Definition.Encounter);
        Assert.Equal(EnemyTargeting.Hard, retry.QueryEnemyTargeting().ThisBattle);
    }

    private static void PayEgress(GameSession session)
    {
        ReachBowie(session);
        var before = session.Current;
        var spell = new SpellRef("egress", 1);
        Accept(session, new Confirm());
        Accept(session, new SelectSpell(spell));
        Accept(session, new SelectTarget(Bowie));
        Accept(session, new Confirm());
        var text = Assert.IsType<BattleRetreatState>(session.Current.BattleRetreat);
        Assert.Equal(new SpellRetreatPayment(spell, 8), text.Payment);
        Assert.Equal(before.Battle.GetActor(Bowie).Mp - 8, session.Current.Battle.GetActor(Bowie).Mp);
        Assert.False(text.Revealed);
        Accept(session, new CompleteTextReveal(text.Token));
        Assert.True(session.Current.BattleRetreat!.Revealed);
        Accept(session, new Acknowledge(text.Token));
        Complete(session);
        Assert.Equal(before.Story.Flags.Order(), session.Current.Story.Flags.Order());
        Assert.Equal(Church, session.Current.Story.EgressMap);
        Walk(session, new(Church, new(42, 38), 3), East, new(43, 38));
    }
}
