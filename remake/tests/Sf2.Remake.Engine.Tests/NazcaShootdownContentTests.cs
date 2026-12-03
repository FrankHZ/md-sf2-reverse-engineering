using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class NazcaShootdownContentTests
{
    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void FirstArrivalPlaysTheAudienceDeploymentShipCutawaysAndFivePrismVolleys()
    {
        var admitted = ReadSelected();
        var world = admitted.Definition.Exploration!;
        var visuals = world.Visuals!;
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), admitted.Definition);
        Assert.Null(catalog.Error);
        // Use the final warp of the mounted cockpit script as the controlled entry point.
        var departure = world.Programs["cs-5fb6a"];
        int warp = departure.Instructions.Count - 2;
        MapId exterior = new("map-75"), chamber = new("map-59"), prism = new("map-53"), sky = new("map-73");
        Assert.Equal(new QueueMapWarp(chamber, new(63, 63), 0), departure.Instructions[warp]);
        StoryProgram entry = new("controlled-departure-tail", [new JumpProgram(new(departure.Id, warp))]);
        var field = new ExplorationDefinition(world.Maps.Values, world.Programs.Values.Append(entry),
            world.Texts, world.Provenance, world.PartyFlags, visuals, world.MemberNames, world.TextTokens,
            world.TextFont) { GameplayRevision = world.GameplayRevision };
        var definition = new ScenarioDefinition(admitted.Definition.Package, admitted.Definition.Encounters.Values,
            admitted.Definition.PrivateDefinitions, field, admitted.Definition.BattleScenes,
            admitted.Definition.EncounterStarts.Values, admitted.Definition.EncounterScenes.Values);
        int[] flags = [0, 7, 22, 24, 32, 39, 67, 70, 76, 80, 484, 532, 533, 534, 830, 833, 836];
        var party = admitted.Start.Party;
        var bowie = party.Actors.Single(a => a.Actor == new ActorRef("ally-0"));
        party = FieldInventory.Replace(party,
            [FieldInventory.WithLoadout(bowie, BattleInventory.Add(bowie.SourceLoadout!, 113))]);
        var palette = world.Maps[exterior].BasePalette!;
        var start = new ExplorationStartInput(exterior, new("entity-0"), new(45, 17), 1, 32, flags, party,
            new(entry.Id, 0), display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-31"));
        var launch = GameSession.Start(definition, start);
        Assert.True(launch is SessionStarted, (launch as SessionStartFailed)?.Failure.ToString());
        var started = (SessionStarted)launch;
        Assert.Null(started.Result.Failure);
        var session = started.Session;
        Complete(session, until: s => s.Story.Wait is WarpLoadWait);
        Assert.Equal(new OrdinaryWarp(chamber, new(63, 63), 0, MapLoadMode.Rebuild, SourcePlacement: true),
            session.Current.Story.Warp);

        ExplorationEntity Actor(int id) => session.Current.Exploration!.Entities[new($"entity-{id}")];
        void Music(MapId map, int command, int timer)
        {
            Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.Sound });
            var request = Assert.IsType<PresentationWait>(session.Current.Story.Wait).Cue;
            Assert.Equal(map, session.Current.Exploration!.Map);
            var audio = visuals.Audio[request.Resource!];
            Assert.Equal((command, timer), (audio.Command, audio.TimerB));
            Assert.Equal(request.Resource, session.Current.Story.Music!.Cue);
        }
        void Lines(int first, int last)
        {
            for (int id = first; id <= last; id++)
            {
                Complete(session, until: s => s.Story.Wait is FieldTextWait text && text.Text == id);
                var text = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
                var display = catalog.Catalog!.Resolve(text, world, reflow: true);
                Assert.Equal("zh-CN", display.EffectiveLocale);
                Assert.Null(display.Reason);
                Assert.Empty(display.NameDiagnostics ?? []);
            }
        }
        void Mosaic(string effect, int entity)
        {
            Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.EntityEffect });
            var cue = Assert.IsType<PresentationWait>(session.Current.Story.Wait).Cue;
            Assert.Equal(effect, cue.Resource);
            Assert.Equal(new EntityRef($"entity-{entity}"), cue.Entity);
        }
        void Portrait(int expected) =>
            Assert.Equal(expected, Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow).Portrait);

        Music(chamber, 10, 0xC1);
        Complete(session, until: s => s.Story.Wait is ScenePaletteWait { LogicalDone: true });
        var half = Assert.IsType<ScenePaletteWait>(session.Current.Story.Wait);
        var fade = Assert.IsType<FadeScenePalette>(half.Operation);
        Assert.Equal((15, 6), (fade.Banks, fade.Period));
        Assert.Equal(-2, session.Current.Story.Display!.Scene!.ActorOffset);
        Assert.Same(visuals.Maps[chamber].ScenePalette, session.Current.Story.Display!.Scene!.Resource);
        Accept(session, new CompletePresentation(half.Token, PresentationCueKind.ScenePalette));
        Lines(3699, 3699);
        Assert.Equal((251, new MapPosition(13, 4)), (Actor(128).Sprite, Actor(128).Position));
        Assert.Equal(0x80, Actor(128).Motion.FlagsB & 0x80);
        var zeon = visuals.Sprites[251];
        Assert.All(zeon.Directions, sheet => Assert.Equal((96, 48), (sheet.Width, sheet.Height)));
        Assert.Equal((46, 117), (zeon.Portrait, zeon.Speech));
        Portrait(46);
        Lines(3700, 3700);
        Portrait(45);
        Lines(3701, 3714);
        Mosaic("mosaic-out", 129);
        Lines(3715, 3715);
        Mosaic("mosaic-in", 130);
        Lines(3716, 3717);
        Assert.Equal((160, new MapPosition(13, 8)), (Actor(130).Sprite, Actor(130).Position));
        Portrait(41);
        Lines(3718, 3722);

        Music(prism, 34, 0xBD);
        Lines(3723, 3723);
        Assert.Equal(92, Actor(128).Sprite);
        var deployment = Actor(130);
        Assert.Equal((157, 4, 12 * 384), (deployment.Sprite, (int)deployment.Motion.XSpeed,
            (int)deployment.Motion.XDestination));
        Assert.InRange((int)deployment.Motion.X, 9 * 384 + 1, deployment.Motion.XDestination - 1);
        Mosaic("mosaic-in", 129);
        Lines(3724, 3728);
        Assert.Equal(new MapPosition(12, 16), Actor(130).Position);
        Assert.Equal((159, new MapPosition(17, 14)), (Actor(129).Sprite, Actor(129).Position));
        Assert.Equal(Actor(129).Slot, session.Current.Story.LogicalView!.TargetSlot);

        void FlyingShip()
        {
            Music(sky, 40, 0xC5);
            var ship = Actor(128);
            Assert.Equal((253, 47, new MapPosition(5, 5), 24),
                (ship.Sprite, ship.Slot, ship.Position, (int)ship.Motion.Layer));
            Assert.Equal(-16, session.Current.Story.LogicalView!.Area.AutoscrollBX);
        }
        FlyingShip();
        Complete(session, until: s => s.Story.Display!.Special is { Return: true });
        var bank = session.Current.Story.Display!.Special!;
        Assert.Same(visuals.Sprites[253].Composite, bank.Resource);
        Assert.Equal(bank.Copy, bank.ColorsAt(session.Current.Story.SimulationTick));
        Lines(3729, 3729);
        Complete(session, until: s => s.Story.SimulationTick == bank.StartedAt + 32);
        Assert.Equal(bank.Target, bank.ColorsAt(session.Current.Story.SimulationTick));
        Assert.NotEqual(bank.Copy[3], bank.Target[3]);
        Lines(3730, 3731);
        Music(prism, 34, 0xBD);
        Lines(3732, 3732);
        Assert.Equal((157, new MapPosition(12, 16)), (Actor(128).Sprite, Actor(128).Position));
        FlyingShip();
        Lines(3733, 3736);
        Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 1 });
        Assert.Equal("cs-5ed06", session.Current.Story.Cursor!.Value.Program);
        Music(prism, 5, 0xCC);
        Lines(3737, 3737);
        Assert.Equal((159, new MapPosition(16, 18)), (Actor(129).Sprite, Actor(129).Position));
        Portrait(45);
        Assert.Equal((90, 138, 157), (Actor(128).Sprite, Actor(130).Sprite, Actor(141).Sprite));
        Assert.All(Enumerable.Range(133, 8), id => Assert.Equal(186, Actor(id).Sprite));
        Lines(3738, 3738);
        Assert.Equal(new MapPosition(17, 18), Actor(129).Position);
        PlayVolleys(session, visuals);
    }

    private static void PlayVolleys(GameSession session, ExplorationVisuals visuals)
    {
        PresentationWait NextCue(PresentationCueKind kind)
        {
            Complete(session, until: s => s.Story.Wait is PresentationWait);
            var wait = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
            Assert.Equal(kind, wait.Cue.Kind);
            Assert.Equal("cs-5edb8", session.Current.Story.Cursor!.Value.Program);
            return wait;
        }
        void Sound(int command)
        {
            var wait = NextCue(PresentationCueKind.Sound);
            int requested = Assert.IsType<int>(wait.Cue.SoundCommand);
            Assert.Equal(command, requested);
            var music = visuals.Audio[session.Current.Story.Music!.Cue];
            var binding = visuals.Audio[ExplorationAudio.SelectCue(visuals.Audio, requested, music.TimerB)];
            Assert.Equal((command, 0xCC), (binding.Command, binding.TimerB));
            Accept(session, new CompletePresentation(wait.Token, wait.Cue.Kind));
        }
        foreach (var (beam, origin) in new (int, MapPosition)[] {
            (133, new(13, 15)), (135, new(14, 16)), (137, new(15, 18)),
            (139, new(16, 19)), (139, new(13, 15)) })
        {
            Sound(116);
            Sound(111);
            var flash = NextCue(PresentationCueKind.FlashWhite);
            Assert.Equal(("white-pulses", 8), (flash.Cue.Resource, flash.Cue.DurationTicks));
            var first = session.Current.Exploration!.Entities[new($"entity-{beam}")];
            Assert.Equal((186, origin), (first.Sprite, first.Position));
            Accept(session, new CompletePresentation(flash.Token, flash.Cue.Kind));
        }

        EntityRef last = new("entity-140");
        Complete(session, until: s => s.Story.Wait is EntityWait { Completion: EntityWaitCompletion.ScriptIdle } wait
            && wait.Entity == last && s.Exploration!.Entities[last].Motion.X > 13 * 384);
        var motion = session.Current.Exploration!.Entities[last].Motion;
        Assert.InRange((int)motion.X, 13 * 384 + 1, 23 * 384 - 1);
        Assert.InRange((int)motion.Y, 5 * 384 + 1, 15 * 384 - 1);
        Assert.Equal((23 * 384, 5 * 384), ((int)motion.XDestination, (int)motion.YDestination));
        var boundary = Send(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, 120));
        var release = Assert.Single(boundary.Observations, row => row.EntityWaitRelease is not null).EntityWaitRelease!;
        Assert.Equal((last, true, false), (release.Subject, release.IsScriptIdle, release.Moving));
        Assert.Equal(new MapPosition(23, 5), boundary.Snapshot.Exploration!.Entities[last].Position);
        Assert.Equal(SessionFailureKind.UnsupportedCapability, boundary.Failure?.Kind);
        Assert.Equal("program-opcode", boundary.Failure!.Code);
        Assert.EndsWith("map59/mapsetups/s6_initfunction.asm:cs_5EF60:cs_5EF60", boundary.Failure.Field);
        Assert.Contains(boundary.ProgramControlReads!, read =>
            read.Source.Program == "ms-map59-initfunction" && read.Cursor?.Program == "cs-5ef60");
        Assert.False(boundary.Snapshot.CanWaitAtInput);
        Assert.Empty(boundary.Snapshot.Story.Flags.Intersect([999, 436, 440, 442, 443]));
        Assert.Equal(new MapId("map-31"), boundary.Snapshot.Story.EgressMap);
    }
}
