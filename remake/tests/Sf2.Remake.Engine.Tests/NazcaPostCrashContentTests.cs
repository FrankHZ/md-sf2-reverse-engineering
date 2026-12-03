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

public sealed class NazcaPostCrashContentTests
{
    private static readonly Lazy<ExplorationReadAccepted> Candidate = new(ReadSelected);
    private static readonly int[] CrashFlags =
        [0, 7, 22, 24, 32, 39, 65, 67, 70, 76, 80, 436, 440, 442, 443, 484, 532, 533, 534, 830, 833, 836, 999];

    private static (GameSession Session, DisplayCatalog Catalog, BattleStartInput Party) OnShip(
        MapPosition position, bool initialized)
    {
        var admitted = Candidate.Value;
        var party = admitted.Start.Party;
        var bowie = party.Actors.Single(actor => actor.Actor == new ActorRef("ally-0"));
        party = FieldInventory.Replace(party,
            [FieldInventory.WithLoadout(bowie, BattleInventory.Add(bowie.SourceLoadout!, 113))]);
        var map = admitted.Definition.Exploration!.Maps[new("map-37")];
        var palette = map.BasePalette!;
        var start = new ExplorationStartInput(map.Map, new("entity-0"), position, 3, 32,
            initialized ? [.. CrashFlags, 256] : CrashFlags, party,
            display: initialized ? new(3, palette, palette, FullFadeVisibility.BaseRestored)
                : new(3, palette, new(0, 0), FullFadeVisibility.Black),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-45"));
        var launch = GameSession.Start(admitted.Definition, start);
        Assert.True(launch is SessionStarted, (launch as SessionStartFailed)?.Failure.ToString());
        var started = (SessionStarted)launch;
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        Assert.Contains(256, started.Session.Current.Story.Flags);
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), admitted.Definition);
        Assert.Null(catalog.Error);
        return (started.Session, catalog.Catalog!, party);
    }

    internal static void ReadLine(GameSession session, DisplayCatalog catalog, int id, EntityRef? speaker = null)
    {
        Complete(session, until: s => s.Story.Wait is FieldTextWait text && text.Text == id);
        var wait = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        if (speaker is not null)
            Assert.Equal(speaker, Assert.IsType<OpenTextWindow>(session.Current.Story.TextWindow).Speaker);
        var display = catalog.Resolve(wait, session.Definition.Exploration!, reflow: true);
        Assert.Equal("zh-CN", display.EffectiveLocale);
        Assert.Null(display.Reason);
        Assert.Empty(display.NameDiagnostics ?? []);
    }

    private static void Walk(GameSession session, ExplorationDirection direction)
    {
        Accept(session, new Move(direction));
        Complete(session);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void AstralWalksOutAfterTalkingAndPeterRespondsToHisDeparture()
    {
        var (session, catalog, party) = OnShip(new(8, 12), initialized: false);
        EntityRef astral = new("entity-128"), peter = new("entity-7");
        Walk(session, ExplorationDirection.East);
        Walk(session, ExplorationDirection.North);
        Walk(session, ExplorationDirection.East);
        Assert.Equal(astral, session.QueryExplorationInteraction());
        Accept(session, new Interact(astral));
        for (int id = 3365; id <= 3369; id++) ReadLine(session, catalog, id, astral);
        Complete(session, until: s => s.Story.Wait is EntityWait && s.Exploration!.Entities[astral].Motion
            is { XDestination: 18 * 384, YDestination: 10 * 384, IsMoving: true });
        Assert.DoesNotContain(257, session.Current.Story.Flags);
        Complete(session);
        Assert.Contains(257, session.Current.Story.Flags);
        var deck = session.Current.Exploration!;
        Assert.False(deck.Aliases.ContainsKey(astral));
        var hidden = deck.AllEntities.Single(entity => entity.Entity == astral);
        Assert.False(hidden.Visible);
        Assert.Equal(0x7000, (int)hidden.Motion.X);
        Walk(session, ExplorationDirection.South);
        Walk(session, ExplorationDirection.East);
        Assert.Equal(peter, session.QueryExplorationInteraction());
        Accept(session, new Interact(peter));
        ReadLine(session, catalog, 3370);
        Complete(session);
        Assert.Equal(CrashFlags.Concat([256, 257]).Order(), session.Current.Story.Flags.Order());
        Assert.Equal(party.Actors, session.Current.Exploration!.Party.Actors);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void ShipExitBeforeTalkingToAstralReturnsControlOnTheChangedNazcaOverworld()
    {
        var (session, catalog, party) = OnShip(new(28, 9), initialized: true);
        Assert.Equal(new MapPosition(28, 9), session.Current.Exploration!.PlayerEntity.Position);
        Assert.DoesNotContain(257, session.Current.Story.Flags);
        Accept(session, new Move(ExplorationDirection.East));
        Complete(session, until: s => s.Story.Wait is WarpLoadWait);
        Assert.Equal(new MapPosition(29, 8), session.Current.Exploration.PlayerEntity.Position);
        Assert.Equal(new OrdinaryWarp(new("map-55"), new(7, 7), 1, MapLoadMode.Rebuild), session.Current.Story.Warp);
        var transfer = Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, 2));
        Assert.Contains(transfer.Observations, o => o.Kind == "map-transferred" && o.Detail == "map-55");
        Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.Sound });
        Assert.Equal("MUSIC_MAIN_THEME", session.Current.Story.Music!.Cue);
        var field = session.Current.Exploration!;
        Assert.Equal(new MapId("map-75"), field.Map);
        Assert.Equal((new MapPosition(12, 19), 3), (field.PlayerEntity.Position, (int)field.PlayerEntity.Motion.Facing));
        EntityRef astral = new("entity-31");
        ReadLine(session, catalog, 3371, astral);
        ReadLine(session, catalog, 3372, astral);
        Complete(session);
        field = session.Current.Exploration!;
        Assert.Equal((new MapPosition(10, 19), 0), (field.PlayerEntity.Position, (int)field.PlayerEntity.Motion.Facing));
        Assert.Equal(CrashFlags.Order(), session.Current.Story.Flags.Order());
        Assert.Equal(party.Actors, field.Party.Actors);
        Assert.Equal(new MapId("map-45"), session.Current.Story.EgressMap);
        Walk(session, ExplorationDirection.West);
        Assert.Equal(new MapPosition(9, 19), session.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(new[] { 30, 7, 31, 26 }.Select(id => new EntityRef($"entity-{id}")),
            field.CurrentEntities.Skip(1).Select(slot => field.AllEntities.Single(e => e.Slot == slot).Entity));
        foreach (var (sx, sy, dx, dy) in new[] { (56, 59, 12, 17), (60, 59, 44, 15) })
            for (int y = 0; y < 5; y++)
                for (int x = 0; x < 4; x++)
                    Assert.Equal(field.Definition.Layout[sx + x, sy + y], field.Layout[dx + x, dy + y]);
    }
}
