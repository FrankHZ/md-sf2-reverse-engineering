using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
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

public sealed class Battle40EntryTests
{
    private const string Bundle = "SF2_PRIVATE_BATTLE40_WORLD";
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate = new(Read);

    private static (ExplorationReadAccepted, DisplayCatalog) Read()
    {
        string root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        string local = Path.GetTempFileName();
        try
        {
            File.WriteAllText(local, """
                {"formatVersion":1,"controlledBoundary":"Devil's Head north door after Lemon joins.",
                 "start":{"map":"map-28","player":"entity-0","position":{"x":16,"y":16},"facing":1,"speed":32,
                 "flags":[0,7,28,32,39,67,70,71,76,80,539,902,930],
                 "textSettings":{"messageSpeed":2,"mouthControl":0,"viewSpeed":0}}}
                """);
            var read = PrivateExplorationReader.CampaignStart(Path.Combine(root, "world.json"), local,
                Input("BATTLE01_DATA"), Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"),
                Input("ENEMY_DATA"), Input("ENEMY_GOLD"), Path.Combine(root, "main-scenes.json")).Read();
            Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
            var world = (ExplorationReadAccepted)read;
            var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), world.Definition);
            Assert.Null(catalog.Error);
            return (world, catalog.Catalog!);
        }
        finally { File.Delete(local); }
    }

    private static GameSession AtDoor(params int[] flags)
    {
        var world = Candidate.Value.World;
        var start = world.Start;
        var actors = start.Party.Actors.Select(actor => actor.Actor.Value == "ally-7"
            ? FieldInventory.WithLoadout(actor, BattleInventory.Add(actor.SourceLoadout!, 67)) : actor);
        var party = start.Party.WithResources(actors, start.Party.Gold);
        var input = new ExplorationStartInput(start.Map, start.Player, start.Position, start.Facing, start.Speed,
            [.. start.Flags, .. flags], party, display: start.Display, textSettings: start.TextSettings,
            stepCounter: start.StepCounter, egressMap: new("map-38"));
        var begun = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, input));
        Assert.Null(begun.Result.Failure);
        Complete(begun.Session);
        return begun.Session;
    }

    private static void OpenDoor(GameSession session)
    {
        Assert.Equal(0x400, session.Current.Exploration!.Layout[16, 15] & 0x3C00);
        Accept(session, new Move(North));
        var pending = Assert.IsType<EntityWait>(session.Current.Story.Wait);
        Assert.Equal(North, pending.PendingMove);
        var step = Accept(session, new AdvanceSimulation(pending.Token));
        Assert.Contains(step.Observations, o => o.Kind == "door-opened");
    }

    private static void FirstMenu(GameSession session, List<(int Id, int? Speaker)>? lines = null)
    {
        Complete(session, lines, s => s.HasBattleControl && s.StopReason == SessionStopReason.PlayerInput);
        var state = session.Current;
        Assert.Contains(490, state.Story.Flags);
        Assert.Equal("battle-40", state.Battle.Definition.Encounter);
        Assert.Equal(new MapId("map-54"), state.Battle.Definition.SourceMapRegion!.Map);
        Assert.Contains((ushort)67, state.Battle.GetActor(new("ally-7")).SourceLoadout!.Items);
        Assert.Equal(new[] { 0, 7, 28 }, state.Story.PartyLists!.Joined);
        Assert.Equal(new[] { 0, 7 }, state.Story.PartyLists.Active);
        Assert.Equal(BattleSelectionStage.Movement, state.Selection!.Stage);
        Accept(session, new Confirm());
        Assert.Equal(BattleSelectionStage.ActionChoice, session.Current.Selection!.Stage);
    }

    [PrivateInputFact(Bundle)]
    public void TheLabyrinthDoorPlaysOddEyesUltimatumAndHandsOverBattleControl()
    {
        var session = AtDoor(440);
        OpenDoor(session);
        Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Resource: "MUSIC_STOP" });
        var field = session.Current.Exploration!;
        Assert.Equal(new MapId("map-54"), field.Map);
        ExplorationEntity Actor(int alias) => session.Current.Exploration!.Entities[new($"entity-{alias}")];
        Assert.Equal(new MapPosition(16, 39), field.PlayerEntity.Position);
        Assert.Equal(new MapPosition(15, 40), Actor(7).Position);
        Assert.Equal(new MapPosition(15, 41), Actor(28).Position);
        Assert.Equal((209, new MapPosition(16, 40)), (Actor(31).Sprite, Actor(31).Position));
        Assert.Equal(new MapPosition(63, 62), Actor(26).Position);
        Assert.Equal((62, new MapPosition(16, 41)), (Actor(128).Sprite, Actor(128).Position));
        Assert.Equal((160, new MapPosition(16, 4)), (Actor(129).Sprite, Actor(129).Position));
        Assert.Equal((178, new MapPosition(63, 63)), (Actor(130).Sprite, Actor(130).Position));
        var layout = field.Definition.Layout;
        void Rectangle(int sx, int sy, int dx, int dy)
        {
            for (int y = 0; y < 29; y++)
                for (int x = 0; x < 11; x++)
                    Assert.Equal(layout[sx + x, sy + y], session.Current.Exploration!.Layout[dx + x, dy + y]);
        }
        Rectangle(11, 6, 44, 0);
        Rectangle(32, 0, 11, 6);
        var visuals = session.Definition.Exploration!.Visuals!;
        void Music(string cue, int command, int timer)
        {
            Assert.Equal(cue, session.Current.Story.Music!.Cue);
            var binding = visuals.Audio[cue];
            Assert.Equal((command, timer), (binding.Command, binding.TimerB));
            Assert.True(binding.SampleFrames > 0);
        }
        Music("MUSIC_STOP", 32, 0xC8);
        int[] speakers = [129, 7, 129, 7, 129, 31, 129, 31, 129, 7, 129, 7, 129, 129, 28,
            129, 129, 129, 7, 31, 129, 0, 7, 31, 129, 129, 7, 31, 31];
        for (int id = 3036; id <= 3064; id++)
        {
            if (id == 3061)
            {
                OpeningEffect(session);
                Rectangle(11, 6, 11, 6);
            }
            int speaker = speakers[id - 3036];
            NazcaPostCrashContentTests.ReadLine(session, Candidate.Value.Catalog, id, new($"entity-{speaker}"));
            var story = session.Current.Story;
            Assert.DoesNotContain(490, story.Flags);
            var window = Assert.IsType<OpenTextWindow>(story.TextWindow);
            Assert.Equal(id is 3051 or 3052 ? TextDisplayMode.Continued : TextDisplayMode.Single, window.Mode);
            Assert.Equal(speaker == 129 ? 192 : 0, window.SpeakerFlags);
            if (speaker == 129) Assert.Equal(41, Assert.IsType<OpenPortraitWindow>(story.PortraitWindow).Portrait);
            if (id is 3037 or 3062)
            {
                Music("MUSIC_BATTLE_THEME_3", 33, 0xC0);
                Assert.Equal(48, (int)story.TextSettings!.ViewSpeed);
                Assert.Equal((11 * 384, (id == 3037 ? 2 : 31) * 384),
                    (story.LogicalView!.AX.Position, story.LogicalView.AY.Position));
            }
        }
        Complete(session, until: s => s.Story.Continuation == ProgramContinuation.BattleLoadFinished);
        Assert.DoesNotContain(490, session.Current.Story.Flags);
        FirstMenu(session);
        Assert.Contains(440, session.Current.Story.Flags);
        Assert.DoesNotContain(540, session.Current.Story.Flags);
    }

    private static void OpeningEffect(GameSession session)
    {
        Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Resource: "flash-white" });
        var cue = Assert.IsType<PresentationWait>(session.Current.Story.Wait).Cue;
        Assert.Equal(new EntityRef("entity-129"), cue.Entity);
        Assert.Equal(32, cue.DurationTicks);
        foreach (int finalOffset in new[] { -2, 0, -2, 0 })
        {
            Complete(session, until: s => s.Story.Wait is ScenePaletteWait { LogicalDone: true });
            var wait = Assert.IsType<ScenePaletteWait>(session.Current.Story.Wait);
            var fade = Assert.IsType<FadeScenePalette>(wait.Operation);
            Assert.Equal((1, 6), (fade.Banks, fade.Period));
            Assert.Equal(new[] { -1, finalOffset }, fade.Offsets);
            Assert.Same(session.Definition.Exploration!.Visuals!.Maps[new("map-54")].ScenePalette,
                session.Current.Story.Display!.Scene!.Resource);
            Accept(session, new CompletePresentation(wait.Token, PresentationCueKind.ScenePalette));
        }
        WaitToken? previous = null;
        void Copies(int y, int delay, params int[] xs)
        {
            foreach (int x in xs)
            {
                Complete(session, until: s => s.Story.Wait is TickWait wait && wait.Token != previous);
                var wait = Assert.IsType<TickWait>(session.Current.Story.Wait);
                Assert.Equal(delay, wait.Remaining);
                previous = wait.Token;
                var layout = session.Current.Exploration!.Layout;
                Assert.Equal(layout[6, 15], layout[x, y]);
            }
        }
        Copies(6, 30, 16);
        var effect = session.Current.Exploration!.Entities[new("entity-130")];
        Assert.Equal(new MapPosition(63, 63), effect.Position);
        Assert.Equal(0, effect.Motion.FlagsB & 64);
        Copies(6, 20, 15);
        Copies(7, 10, 17);
        Assert.Equal(new MapPosition(17, 7), session.Current.Exploration!.Entities[effect.Entity].Position);
        Copies(7, 5, 16, 15, 14);
        Assert.False(session.Current.Exploration!.TryResolveEntity(new("entity-130"), out _));
        Copies(8, 4, 18, 17, 16, 15, 14, 13);
        Copies(9, 3, 19, 18, 17, 16, 15, 14, 13, 12);
        Copies(10, 2, 19, 18, 17, 16, 15, 14, 13, 12);
        Copies(11, 1, 21, 19, 18, 17, 16, 15, 14, 13, 12);
        Complete(session, until: s => s.Story.Wait is FieldTextWait { Text: 3061 });
    }

    [PrivateInputFact(Bundle)]
    public void CompletedAndSeenStillEntersWithoutRepeatingTheOpening()
    {
        var session = AtDoor(440, 490, 540, 387);
        OpenDoor(session);
        var lines = new List<(int Id, int? Speaker)>();
        FirstMenu(session, lines);
        Assert.Empty(lines);
        Assert.DoesNotContain(440, session.Current.Story.Flags);
        Assert.Contains(540, session.Current.Story.Flags);
        var rows = session.Current.Battle.Definition.Initialization!.RegionPrograms;
        Assert.Equal(new BattleRegionProgramRow[] { new(0, 387, "rbcs-battle40-1"), new(1, 388, "rbcs-battle40-2") }, rows);
        var programs = session.Definition.Exploration!.Programs;
        foreach (var row in rows)
            Assert.EndsWith($"/cs_regiontriggered_{row.Region + 1}.asm:rbcs_battle40_{row.Region + 1}",
                programs[row.Program].Source);

        // Use the settled party and actual connected program table with a legal local
        // placement at the south edge of the second polygon. The first scene is held.
        var live = session.Current.Battle;
        var actors = live.Actors.Where(a => a.Position is not null).ToArray();
        var encounter = live.Definition.WithDeployments(actors.Select(a => a.Deployment));
        var inputs = actors.Select(a => new BattleActorStartInput(a.Actor, a.Hp, a.Mp, a.Exp ?? 0,
            a.Kills ?? 0, a.Defeats ?? 0, a.Status, a.Actor.Value == "ally-0" ? new(15, 23) : a.Position,
            a.Progress, a.SourceLoadout, a.ActivationWord ?? 0, a.Initialized));
        var content = new ScenarioDefinition(session.Definition.Package, [encounter], session.Definition.PrivateDefinitions,
            session.Definition.Exploration, encounterScenes: session.Definition.EncounterScenes.Values);
        var start = new BattleStartInput(encounter.Encounter, inputs, live.MainSeed, live.ThinkingSeed,
            live.Gold ?? 0, storyFlags: session.Current.Story.Flags, itemCustody: live.ItemCustody, deathCredit: live.DeathCredit);
        var opened = GameSession.Start(content, start);
        Assert.True(opened is SessionStarted, opened.ToString());
        var placed = ((SessionStarted)opened).Session;
        Assert.Equal(new MapPosition(15, 23), placed.Current.Battle.GetActor(new("ally-0")).Position);
        Battle40ContentTests.CheckRegion(placed, programs[rows[1].Program], 2);
    }

    [PrivateInputFact(Bundle)]
    public void WithoutTheBattleUnlockThePartyCanWalkBackThroughTheSouthExit()
    {
        var session = AtDoor();
        OpenDoor(session);
        Complete(session);
        void At(int map, int y, int facing)
        {
            var field = session.Current.Exploration!;
            Assert.Equal((new MapId($"map-{map}"), new MapPosition(16, y), (byte)facing),
                (field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
            Assert.True(session.Current.CanWaitAtInput);
        }
        At(54, 41, 1);
        Assert.DoesNotContain(490, session.Current.Story.Flags);
        Accept(session, new Move(South));
        Complete(session);
        At(28, 16, 3);
    }

    [PrivateInputFact(Bundle)]
    public void SuspendedEntryStopsBeforeTheOddEyeScene()
    {
        var session = AtDoor(440, 88);
        var result = Send(session, new Move(North));
        Assert.Equal("suspended-battle-entry", result.Failure?.Code);
        Assert.Equal(SessionFailureKind.UnsupportedCapability, result.Failure!.Kind);
        Assert.DoesNotContain(490, session.Current.Story.Flags);
    }
}
