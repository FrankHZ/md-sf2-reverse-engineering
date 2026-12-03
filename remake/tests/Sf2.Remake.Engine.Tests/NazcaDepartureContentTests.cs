using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Gameplay.Sf2;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class NazcaDepartureContentTests
{
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(ReadSelected);
    private static readonly ActorRef Bowie = new("ally-0");
    private static readonly EntityRef Astral = new("entity-128");
    private static readonly MapId Deck = new("map-37"), Exterior = new("map-75");

    private static GameSession OnDeck(bool ready, bool carriesOrb = true, int x = 8)
    {
        var candidate = Candidate.Value;
        var party = candidate.Start.Party;
        var bowie = party.Actors.Single(actor => actor.Actor == Bowie);
        if (carriesOrb)
            party = FieldInventory.Replace(party, [FieldInventory.WithLoadout(bowie, BattleInventory.Add(bowie.SourceLoadout!, 113))]);
        // Peter has joined. Zynk can operate the ship before he joins the force.
        int[] flags = [0, 7, 22, 24, 32, 39, 67, 70, 80, 484, 532, 533, 534, 830, 833,
            .. ready ? new[] { 76, 836 } : []];
        var palette = candidate.Definition.Exploration!.Maps[Deck].BasePalette!;
        var start = new ExplorationStartInput(Deck, new("entity-0"), new(x, 11), 2, 32, flags, party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-31"));
        var started = Assert.IsType<SessionStarted>(GameSession.Start(candidate.Definition, start));
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        var player = started.Session.Current.Exploration!.PlayerEntity;
        Assert.Equal(new MapPosition(x, 11), player.Position);
        Assert.Equal((byte)2, player.Motion.Facing);
        return started.Session;
    }

    private static FieldUseItem HeldOrb(GameSession session)
    {
        var pack = session.Current.Exploration!.Party.Actors.Single(actor => actor.Actor == Bowie).SourceLoadout!.Items;
        int slot = Array.IndexOf(pack.ToArray(), (ushort)113);
        Assert.InRange(slot, 0, 3);
        return new(Bowie, slot, 113);
    }

    private static DisplayCatalog PairedCatalog(GameSession session)
    {
        var read = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), session.Definition);
        Assert.Null(read.Error);
        return read.Catalog!;
    }

    private static void ReadLine(GameSession session, DisplayCatalog catalog, int id)
    {
        Complete(session, until: state => state.Story.Wait is FieldTextWait wait && wait.Text == id);
        var text = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        var display = catalog.Resolve(id, session.Definition.Exploration!, text.DisplayNames!, reflow: true);
        Assert.Equal("zh-CN", display.EffectiveLocale);
        Assert.Null(display.Reason);
        Assert.Empty(display.NameDiagnostics ?? []);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void AstralAdvisesTheCarrierAndTheCockpitReturnsToFieldInput()
    {
        var session = OnDeck(ready: false);
        var party = session.Current.Exploration!.Party;
        var flags = session.Current.Story.Flags;
        var catalog = PairedCatalog(session);
        Accept(session, HeldOrb(session));
        ReadLine(session, catalog, 3373);
        ReadLine(session, catalog, 3374);
        var actor = session.Current.Exploration.Entities[Astral];
        Assert.Equal(30, actor.Slot);
        Assert.Equal(session.Definition.Exploration!.Visuals!.Sprites[actor.Sprite!.Value].Portrait,
            Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow).Portrait);
        Complete(session);
        Assert.Null(session.Current.Story.EventCaller);
        Assert.IsType<ClosedPortraitWindow>(session.Current.Story.PortraitWindow);
        Assert.IsType<ClosedTextWindow>(session.Current.Story.TextWindow);
        Accept(session, new Move(ExplorationDirection.East));
        Complete(session);
        Assert.Equal(Deck, session.Current.Exploration.Map);
        Assert.Equal(new MapPosition(9, 11), session.Current.Exploration.PlayerEntity.Position);
        Assert.Equal(flags.Order(), session.Current.Story.Flags.Order());
        Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void TheOrbRequiresBothItsCarriedSlotAndTheCockpitTile()
    {
        var nearby = OnDeck(ready: true, x: 9);
        var result = Accept(nearby, HeldOrb(nearby));
        Assert.Contains(result.Observations, obs => obs.Kind == "field-no-effect");
        Assert.True(nearby.Current.CanWaitAtInput);
        var empty = OnDeck(ready: true, carriesOrb: false);
        Assert.Equal("field-stale-item", Send(empty, new FieldUseItem(Bowie, 0, 113)).Failure?.Code);
        Assert.True(empty.Current.CanWaitAtInput);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void CockpitDepartureFliesBothExteriorsAndHandsOffTheOriginalMap59Warp()
    {
        var session = OnDeck(ready: true);
        var catalog = PairedCatalog(session);
        var visuals = session.Definition.Exploration!.Visuals!;
        var resource = Assert.IsType<NazcaShipVisual>(visuals.Sprites[253].Composite);
        var party = session.Current.Exploration!.Party;
        var flags = session.Current.Story.Flags;
        Accept(session, HeldOrb(session));
        ReadLine(session, catalog, 3375);

        void Sound(int expected, int timer)
        {
            Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.Sound });
            var request = Assert.IsType<PresentationWait>(session.Current.Story.Wait);
            int command = visuals.Audio[request.Cue.Resource!].Command;
            var deckMusic = visuals.Maps[Deck].Music.Single().Field;
            string music = session.Current.Story.Music?.Cue ?? ExplorationAudio.SelectCue(visuals.Audio, deckMusic, null);
            var activeMusic = visuals.Audio[music];
            string selected = ExplorationAudio.SelectCue(visuals.Audio, command, activeMusic.TimerB);
            Assert.Equal((expected, timer), (command, visuals.Audio[selected].TimerB));
        }

        Sound(93, 0xBD);
        ReadLine(session, catalog, 3377);
        Assert.Equal(1, session.Current.Exploration.Quake);
        Assert.Equal(11 * 384, session.Current.Story.LogicalView!.AX.Position);
        ReadLine(session, catalog, 3378);
        ReadLine(session, catalog, 3379);
        Assert.Equal(new MapPosition(16, 10), session.Current.Exploration.Entities[new("entity-26")].Position);
        ReadLine(session, catalog, 3380);
        Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.SoundCut });
        Sound(93, 0xBD);
        Complete(session, until: s => s.Exploration!.Quake == 3);
        Sound(40, 0xC5);
        ReadLine(session, catalog, 3381);
        ReadLine(session, catalog, 3382);

        ExplorationEntity Ship() => session.Current.Exploration!.Entities[new("entity-128")];
        Complete(session, until: s => s.Exploration!.Map == Exterior && s.Story.Display!.Special is { Return: true });
        var bank = session.Current.Story.Display!.Special!;
        Assert.Same(resource, bank.Resource);
        Assert.Equal((47, 253, 1), (Ship().Slot, Ship().Sprite, (int)Ship().Motion.Layer));
        Assert.Equal(resource.Colors, bank.ColorsAt(session.Current.Story.SimulationTick));
        Complete(session, until: s => s.Story.SimulationTick == bank.StartedAt + 32);
        Assert.Equal(bank.Target, bank.ColorsAt(session.Current.Story.SimulationTick));
        Assert.NotEqual(bank.Copy[3], bank.Target[3]);
        ReadLine(session, catalog, 3383);
        Assert.Equal(24, Ship().Motion.Layer);
        Assert.Equal(new MapPosition(45, 17), Ship().Position);
        Assert.Equal(Exterior, session.Current.Exploration.Map);

        ReadLine(session, catalog, 3384);
        Assert.Equal(Deck, session.Current.Exploration.Map);
        Assert.Equal(new MapPosition(9, 12), session.Current.Exploration.Entities[Astral].Position);
        Assert.Equal(new MapPosition(10, 12), session.Current.Exploration.Entities[new("entity-7")].Position);
        for (int id = 3385; id <= 3387; id++) ReadLine(session, catalog, id);
        Complete(session, until: s => s.Exploration!.Map == Exterior && Ship().Sprite == 253 && Ship().Motion.Layer == 24);
        Assert.Equal(47, Ship().Slot);
        Assert.Same(resource, session.Current.Story.Display!.Special!.Resource);
        Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 120 });
        Assert.True(Ship().Position.X < 45);
        var area = session.Current.Story.LogicalView!.Area;
        Assert.Equal((-12, -12), (area.AutoscrollAX, area.AutoscrollBX));
        Complete(session, until: s => s.Story.Wait is TickWait { Remaining: 1 });
        var tail = Send(session, new AdvanceSimulation(session.Current.Story.Wait!.Token));
        Assert.True(tail.Failure is null,
            $"{tail.Failure} on {tail.Snapshot.Exploration!.Map}, script warp {tail.Snapshot.Story.ScriptWarp}, transition {tail.Snapshot.Story.Warp}");
        Complete(session, until: s => s.Story.Wait is FullFadeWait { Purpose: FullFadePurpose.WarpOut });
        Assert.Equal(new OrdinaryWarp(new("map-59"), new(63, 63), 0, MapLoadMode.Rebuild, SourcePlacement: true),
            session.Current.Story.Warp);
        Complete(session, until: s => s.Story.Wait is WarpLoadWait);
        Assert.Equal(Exterior, session.Current.Exploration.Map);
        Assert.False(session.Current.CanWaitAtInput);
        Assert.Equal(flags.Order(), session.Current.Story.Flags.Order());
        Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
    }
}
