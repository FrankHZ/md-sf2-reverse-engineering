using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class NazcaPreparedShipTests
{
    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void PreparedShipRetainsItsIndexedPartsAcrossSceneLoadAndReleasesThemOnFieldReturn()
    {
        var admitted = ReadSelected();
        var source = admitted.Definition.Exploration!;
        var resource = Assert.IsType<NazcaShipVisual>(source.Visuals!.Sprites[253].Composite);
        var target = resource.Colors.ToArray();
        target[8] = 0x222; // Controlled change to the opaque black shadow slot.
        EntityRef ship = new("entity-128");
        StoryProgram caller = new("controlled-ship-presentation", [
            new LoadSceneEntities(new(30, 128, 0, []), new(10, 10), 1,
                [new(ship, new(11, 10), 1, 96, Sprite: 253)]),
            new SetEntityLayer(ship, 24), new ReplaceSpecialPalette(ship, target, false),
            new WaitProgramTicks(32), new LoadSceneMap(new("map-75"), new(48, 16)), new WaitProgramTicks(1),
            new QueueMapWarp(new("map-55"), new(7, 7), 1), new EndProgram()]);

        // Add only the controlled caller to the field content admitted by OpeningNewGameReader.
        var world = new ExplorationDefinition(source.Maps.Values, source.Programs.Values.Append(caller),
            source.Texts, source.Provenance, source.PartyFlags, source.Visuals, source.MemberNames,
            source.TextTokens, source.TextFont) { GameplayRevision = source.GameplayRevision };
        var definition = new ScenarioDefinition(admitted.Definition.Package, admitted.Definition.Encounters.Values,
            admitted.Definition.PrivateDefinitions, world, encounterStarts: admitted.Definition.EncounterStarts.Values,
            encounterScenes: admitted.Definition.EncounterScenes.Values);
        MapId deck = new("map-37");
        int[] flags = [0, 7, 22, 24, 32, 39, 67, 70, 76, 80, 484, 532, 533, 534, 830, 833, 836];
        var start = new ExplorationStartInput(deck, new("entity-0"), new(10, 10), 1, 32, flags,
            admitted.Start.Party, new(caller.Id, 0), textSettings: new(2, 0, 0), stepCounter: 0,
            display: new(3, world.Maps[deck].BasePalette!, new(0, 0), FullFadeVisibility.Black),
            egressMap: new("map-31"));
        var started = Assert.IsType<SessionStarted>(GameSession.Start(definition, start));
        Assert.Null(started.Result.Failure);
        var session = started.Session;
        ExplorationEntity Ship() => session.Current.Exploration!.Entities[ship];
        Assert.IsType<EntitySetSpriteWait>(session.Current.Story.Wait);
        Assert.True(Ship().WaitingForSprite);
        Complete(session, until: s => s.Story.Wait is TickWait);
        var actor = Ship();
        Assert.Equal((47, 253, 24), (actor.Slot, actor.Sprite!.Value, (int)actor.Motion.Layer));
        Assert.Equal(actor.SpriteRequest, actor.SpriteReady);
        var bank = Assert.IsType<SpecialPaletteState>(session.Current.Story.Display!.Special);
        Assert.Same(resource, bank.Resource);

        // Corresponding hull/shadow pixels come from distinct tiles. Slot 8 and transparent 0
        // have the same base word; the live palette must still be able to address them separately.
        byte Pixel(int part, int x, int y) =>
            resource.Index(resource.Parts[part].SourceX + x, resource.Parts[part].SourceY + y);
        Assert.Equal((0, 3, 8), ((int)Pixel(0, 0, 0), (int)Pixel(1, 22, 0), (int)Pixel(10, 22, 0)));
        Assert.Equal((0, 0xEEE, 0), ((int)bank.Copy[0], (int)bank.Copy[3], (int)bank.Copy[8]));
        var odd = resource.Project(actor.Motion.Layer, 1);
        var even = resource.Project(actor.Motion.Layer, 2);
        (int X, int Y)[] anchors = [(-24, -16), (-24, 8), (-24, 32), (0, -16), (0, 8),
            (0, 32), (24, 32), (24, 8), (24, 32)];
        Assert.Equal(anchors.Select(p => (p.X, p.Y - 24)), odd.Take(9).Select(p => (p.X, p.Y)));
        Assert.Equal(anchors.Select(p => (p.X - 24, p.Y)), odd.Skip(9).Select(p => (p.X, p.Y)));
        Assert.All(odd, p => { Assert.False(p.Hidden); Assert.Equal((24, 24), (p.Part.Width, p.Part.Height)); });
        Assert.All(even.Take(9), p => Assert.False(p.Hidden));
        Assert.All(even.Skip(9), p => Assert.True(p.Hidden));

        Accept(session, new AdvanceSimulation(session.Current.Story.Wait!.Token, 32));
        Assert.Equal(new MapId("map-75"), session.Current.Exploration!.Map);
        Assert.Equal((actor.Slot, actor.Position, actor.SpriteRequest, actor.Motion.Layer),
            (Ship().Slot, Ship().Position, Ship().SpriteRequest, Ship().Motion.Layer));
        Assert.Same(bank, session.Current.Story.Display!.Special);
        var colors = bank.ColorsAt(session.Current.Story.SimulationTick);
        Assert.Equal((0, 0x222), ((int)colors[Pixel(0, 0, 0)], (int)colors[Pixel(10, 22, 0)]));

        Complete(session);
        Assert.Equal(new MapId("map-55"), session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(7, 7), session.Current.Exploration.PlayerEntity.Position);
        Assert.DoesNotContain(session.Current.Exploration.AllEntities, e => e.Sprite == 253);
        Assert.Null(session.Current.Story.Display!.Special);
        Accept(session, new Move(ExplorationDirection.South));
        Complete(session);
        Assert.Equal(new MapPosition(7, 8), session.Current.Exploration!.PlayerEntity.Position);
    }
}
