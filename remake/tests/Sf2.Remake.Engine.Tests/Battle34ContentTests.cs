using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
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

// Authored prowess, independent Battle34 admission, and the assembled field approach.
public sealed class Battle34ContentTests
{
    private static readonly ActorRef Player = new("ally-0"), Enemy = new("enemy-0");
    private const string Ordinary = "CRITICAL125_1IN16|DOUBLE_1IN32|COUNTER_1IN32";
    private const string Cameela = "CRITICAL125_1IN4|DOUBLE_1IN4|COUNTER_1IN4";
    private static readonly Lazy<ExplorationReadAccepted> Approach = new(ReadSelected);
    // Bowie and Peter are active. Frayja and Gyan have joined and are in reserve.
    private static readonly int[] ApproachFlags = [0, 7, 22, 24, 32, 39, 67, 74, 76, 434, 532, 533, 830, 833, 836];

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void NazcaApproachScrollsWestAndReturnsWithOrdinaryFieldControl()
    {
        var session = StartApproach(74, new(1, 25), 2);
        var start = session.Current.Exploration!;
        var entities = start.AllEntities.Select(entity => (entity.Slot, entity.Sprite, entity.Follower?.LeaderSlot));
        var party = start.Party.Actors.Select(actor => actor.Actor);
        Assert.Contains(start.AllEntities, entity => entity.Follower is not null);

        Accept(session, new Move(ExplorationDirection.West)); Complete(session);
        var west = session.Current.Exploration!;
        Assert.Equal(new MapId("map-75"), west.Map);
        Assert.Equal(new MapPosition(62, 25), west.PlayerEntity.Position);
        Assert.Equal((byte)2, west.PlayerEntity.Motion.Facing);
        Assert.Equal(entities, west.AllEntities.Select(entity => (entity.Slot, entity.Sprite, entity.Follower?.LeaderSlot)));
        Assert.Equal(party, west.Party.Actors.Select(actor => actor.Actor));
        Assert.True(session.Current.CanWaitAtInput);

        Accept(session, new Move(ExplorationDirection.East)); Complete(session);
        var east = session.Current.Exploration!;
        Assert.Equal(new MapId("map-74"), east.Map);
        Assert.Equal(new MapPosition(1, 25), east.PlayerEntity.Position);
        Assert.Equal((byte)0, east.PlayerEntity.Motion.Facing);
        Assert.Equal(entities, east.AllEntities.Select(entity => (entity.Slot, entity.Sprite, entity.Follower?.LeaderSlot)));
        Assert.Contains(434, session.Current.Story.Flags);
        Accept(session, new Move(ExplorationDirection.East)); Complete(session);
        Assert.Equal(new MapPosition(2, 25), session.Current.Exploration!.PlayerEntity.Position);
        Assert.True(session.Current.CanWaitAtInput);
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void NazcaEntrancePlaysTheFirstBeforeSceneAndAcceptsAnOrdinaryBattleAction()
    {
        var session = StartApproach(75, new(48, 16), 2);
        var world = session.Definition.Exploration!;
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), session.Definition);
        Assert.Null(catalog.Error);
        Assert.DoesNotContain(484, session.Current.Story.Flags);
        Assert.DoesNotContain(534, session.Current.Story.Flags);
        Accept(session, new Move(ExplorationDirection.West));

        for (int text = 2895; text <= 2910; text++)
        {
            // Tint and flicker use the indexed Map55 terrain and the normal presentation handshake.
            if (text is 2905 or 2907)
            {
                Complete(session, until: current => current.Story.Wait is ScenePaletteWait { LogicalDone: true });
                var fade = Assert.IsType<ScenePaletteWait>(session.Current.Story.Wait);
                Assert.Equal(text == 2905 ? [-1, -2] : new[] { -1, 0 },
                    Assert.IsType<FadeScenePalette>(fade.Operation).Offsets);
                Assert.Same(world.Visuals!.Maps[new("map-55")].ScenePalette,
                    session.Current.Story.Display!.Scene!.Resource);
                Accept(session, new CompletePresentation(fade.Token, PresentationCueKind.ScenePalette));
            }
            Complete(session, until: current => current.Story.Wait is FieldTextWait wait && wait.Text == text);
            Assert.Equal(new MapId("map-55"), session.Current.Exploration!.Map);
            Assert.DoesNotContain(484, session.Current.Story.Flags);
            var wait = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
            var display = catalog.Catalog!.Resolve(wait, world, reflow: true);
            Assert.Equal("zh-CN", display.EffectiveLocale);
            Assert.Null(display.Reason);
            if (text == 2895)
                Assert.Equal("MUSIC_BATTLE_THEME_1", session.Current.Story.Music?.Cue);
            if (text is 2895 or 2898)
                Assert.Equal(text == 2895 ? 44 : 45,
                    Assert.IsType<OpenPortraitWindow>(session.Current.Story.PortraitWindow).Portrait);
        }
        Complete(session, until: current => current.HasBattleControl && current.StopReason == SessionStopReason.PlayerInput);
        var battle = session.Current.Battle;
        Assert.Equal("battle-34", battle.Definition.Encounter);
        Assert.Equal((32, 32), (battle.Definition.Width, battle.Definition.Height));
        Assert.Equal(17, battle.Actors.Count(actor => !actor.IsAlly && actor.Hp > 0 && actor.Position is not null));
        Assert.Equal(new[] { "ally-0", "ally-7" }, battle.Actors.Where(actor => actor.IsAlly && actor.Position is not null)
            .Select(actor => actor.Actor.Value).Order());
        Assert.Contains(434, session.Current.Story.Flags);
        Assert.Contains(484, session.Current.Story.Flags);
        Assert.DoesNotContain(534, session.Current.Story.Flags);
        Assert.Contains(22, session.Current.Story.Flags);
        Assert.Contains(24, session.Current.Story.Flags);
        Assert.DoesNotContain(26, session.Current.Story.Flags);
        Assert.DoesNotContain(58, session.Current.Story.Flags);
        Assert.Equal(BattleSelectionStage.Movement, session.Current.Selection!.Stage);

        var action = Stay(session);
        Assert.Contains(action.Observations, observation => observation.Kind == "action-committed");
    }

    private static GameSession StartApproach(int id, MapPosition position, byte facing, int[]? flags = null,
        BattleStartInput? party = null, ExplorationReadAccepted? admitted = null, MapId? refuge = null)
    {
        admitted ??= Approach.Value;
        var map = admitted.Definition.Exploration!.Maps[new($"map-{id}")];
        var palette = map.BasePalette!;
        var start = new ExplorationStartInput(map.Map, new("entity-0"), position, facing, 32, flags ?? ApproachFlags,
            party ?? admitted.Start.Party, display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: refuge ?? new("map-31"));
        var outcome = GameSession.Start(admitted.Definition, start);
        Assert.True(outcome is SessionStarted, (outcome as SessionStartFailed)?.Failure.ToString());
        var started = Assert.IsType<SessionStarted>(outcome);
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        return started.Session;
    }

    [PrivateInputFact(VoyageModJourneyTests.Media)]
    public void NazcaEgressReturnsToMounAndAllowsRetry() =>
        RetreatAndRetry(VoyageModJourneyTests.Read(false).World, wing: false, new("map-31"), new(20, 8));

    [PrivateInputFact(VoyageModJourneyTests.Media)]
    public void NazcaWingHonorsTheRecordedChurchAndAllowsRetry() =>
        RetreatAndRetry(VoyageModJourneyTests.Read(true).World, wing: true, new("map-2"), new(41, 10));

    private static void RetreatAndRetry(ExplorationReadAccepted admitted, bool wing, MapId refuge, MapPosition anchor)
    {
        var opening = admitted.Definition.Encounters["battle-1"];
        Assert.Empty(opening.RetreatSpells);
        Assert.Empty(opening.RetreatItems);
        var party = admitted.Start.Party;
        var bowie = party.Actors.Single(actor => actor.Actor == Player);
        var pack = BattleInventory.Add(bowie.SourceLoadout!, 4, out int slot);
        party = FieldInventory.Replace(party, [FieldInventory.WithLoadout(bowie, pack)], gold: 101);
        var session = Enter(party, [.. ApproachFlags, 399, 484, 530]);
        for (int turn = 0; session.Current.Selection!.Actor != Player; turn++)
        {
            Assert.True(turn < 12);
            Stay(session);
            Complete(session, until: state => state.HasBattleControl && state.StopReason == SessionStopReason.PlayerInput);
        }

        var spell = new SpellRef("egress", 1);
        var choices = session.QueryBattleChoices();
        Assert.True(choices.Spells.Single(choice => choice.Spell == spell).Enabled);
        Assert.True(choices.Items[slot].Enabled);
        var before = session.Current.Battle.GetActor(Player);
        Assert.Equal(8, before.Mp);
        Accept(session, new Confirm());
        var menu = session.Current;
        var poor = menu.Battle.With(actors: menu.Battle.Actors.Select(a => a.Actor == Player ? a.With(mp: 7) : a));
        var shortOfMp = new SessionSnapshot(menu.SessionId, menu.Revision, menu.ObservationSequence,
            new ActiveBattle(poor, menu.Selection), menu.Story, menu.StopReason);
        var rejected = BattleCommandDispatcher.Submit(shortOfMp, new SelectSpell(spell), session.Rules);
        Assert.Equal("insufficient-mp", rejected.Failure?.Code);
        Assert.Same(shortOfMp, rejected.Snapshot);
        Assert.Equal("empty-item-slot", Send(session, new SelectItem(3)).Failure?.Code);
        Assert.Same(menu, session.Current);

        SessionCommand action = wing ? new SelectItem(slot) : new SelectSpell(spell);
        Accept(session, action);
        Accept(session, new SelectTarget(Player));
        FinishMovement(session, Accept(session, new Cancel()));
        Assert.Equal(before.Mp, session.Current.Battle.GetActor(Player).Mp);
        Assert.Equal(pack.Items, session.Current.Battle.GetActor(Player).SourceLoadout!.Items);
        Accept(session, new Confirm());
        Accept(session, action);
        Accept(session, new SelectTarget(Player));
        var ready = session.Current;
        var commit = new CommandEnvelope(ready.SessionId, ready.Revision, Player, new Confirm());
        var paid = session.Submit(commit);
        Assert.Null(paid.Failure);
        Assert.Single(paid.Observations, row => row.Kind == (wing ? "retreat-item-paid" : "retreat-mp-paid"));
        Assert.Equal("stale-input", session.Submit(commit).Failure?.Code);
        Assert.Same(paid.Snapshot, session.Current);
        var items = wing ? bowie.SourceLoadout!.Items : pack.Items;
        Assert.Equal(wing ? 8 : 0, session.Current.Battle.GetActor(Player).Mp);
        Assert.Equal(items, session.Current.Battle.GetActor(Player).SourceLoadout!.Items);

        Complete(session);
        var field = session.Current.Exploration!;
        Assert.Equal(refuge, field.Map);
        Assert.Equal(refuge, session.Current.Story.EgressMap);
        Assert.Equal(anchor, field.PlayerEntity.Position);
        Assert.Equal(1, field.PlayerEntity.Motion.Facing);
        Assert.Equal(101u, field.Party.Gold);
        Assert.Contains(434, session.Current.Story.Flags);
        Assert.Contains(484, session.Current.Story.Flags);
        Assert.DoesNotContain(534, session.Current.Story.Flags);
        var returned = field.Party.Actors.Single(a => a.Actor == Player);
        Assert.Equal(before.MaxMp, returned.Mp);
        Assert.Equal(items, returned.SourceLoadout!.Items);
        var restored = ColdRestore(session);
        Accept(restored, new Move(ExplorationDirection.South));
        Complete(restored);
        Assert.NotEqual(anchor, restored.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(refuge, restored.Current.Story.EgressMap);

        // Carry the restored party and flags to the entrance without replaying the overworld walk.
        var retry = Enter(restored.Current.Exploration.Party, restored.Current.Story.Flags.ToArray());
        Assert.Equal(items, retry.Current.Battle.GetActor(Player).SourceLoadout!.Items);
        Assert.Contains(Stay(retry).Observations, row => row.Kind == "action-committed");

        GameSession Enter(BattleStartInput carried, int[] flags)
        {
            var start = StartApproach(75, new(48, 16), 2, flags, carried, admitted, refuge);
            Accept(start, new Move(ExplorationDirection.West));
            Complete(start, until: state => state.HasBattleControl && state.StopReason == SessionStopReason.PlayerInput);
            Assert.Equal("battle-34", start.Current.Battle.Definition.Encounter);
            return start;
        }
    }

    private static GameSession EnterSeenBattle(bool completed)
    {
        int[] flags = [.. ApproachFlags, 484, .. completed ? new[] { 534 } : []];
        var session = StartApproach(75, new(48, 16), 2, flags);
        Accept(session, new Move(ExplorationDirection.West));
        Complete(session, until: state => state.CanDebugWinBattle);
        Assert.Equal("battle-34", session.Current.Battle.Definition.Encounter);
        return session;
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void NazcaVictoryPresentsTheSkyOrbThenReturnsToTheFirstActiveMemberPosition()
    {
        var session = EnterSeenBattle(completed: false);
        var entry = session.Current;
        var first = entry.Battle.GetActor(Player);
        var anchor = new FieldReturnAnchor(new("map-55"), first.Position!, first.Facing);
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), session.Definition);
        Assert.Null(catalog.Error);
        Assert.Contains(434, entry.Story.Flags);
        Assert.Contains(484, entry.Story.Flags);
        Assert.Contains(76, entry.Story.Flags);
        Assert.DoesNotContain(999, entry.Story.Flags);
        Accept(session, new DebugWinBattle());
        Assert.Equal(anchor, session.Current.Story.OutcomeReturn);
        var before = session.Current.Exploration!.Party;
        Assert.All(before.Actors, actor => Assert.DoesNotContain((ushort)113, actor.SourceLoadout!.Items));

        PlayCameelaAfter(session, catalog.Catalog!);
        Complete(session, until: state => state.Story.Wait is MandatoryItemWait);
        var pending = session.Current;
        var receipt = Assert.IsType<MandatoryItemWait>(pending.Story.Wait);
        Assert.Equal(MandatoryItemPhase.Result, receipt.Phase);
        Assert.True(receipt.Received);
        Assert.Equal(Player, receipt.Member);
        Assert.Equal(new StoryItemReceipt(0, 113), pending.Story.ItemReceipt);
        var item = session.Definition.FieldPreparation!.Items[receipt.Item];
        var name = catalog.Catalog!.ResolveName("name.item", item.ItemId, item.Name);
        Assert.Equal("zh-CN", name.EffectiveLocale);
        Assert.Null(name.Reason);
        var field = pending.Exploration!;
        Assert.False(field.AllEntities.Single(entity => entity.Sprite == 172).Visible);
        Assert.Single(field.Party.Actors.Single(actor => actor.Actor == Player).SourceLoadout!.Items,
            word => word == 113);
        Assert.NotEqual(anchor.Position, field.PlayerEntity.Position);
        Assert.Equal(anchor, pending.Story.OutcomeReturn);
        Assert.Contains(434, pending.Story.Flags);
        Assert.DoesNotContain(534, pending.Story.Flags);
        Assert.False(pending.CanWaitAtInput);

        Accept(session, new Acknowledge(receipt.Token));
        Complete(session);
        var returned = session.Current.Exploration!;
        Assert.Equal(anchor, new(returned.Map, returned.PlayerEntity.Position, returned.PlayerEntity.Motion.Facing));
        Assert.True(returned.PlayerEntity.Visible);
        Assert.Equal(FullFadeVisibility.BaseRestored, session.Current.Story.Display!.Visibility);
        Assert.Null(session.Current.Story.Display.Scene);
        Assert.Null(session.Current.Story.EnteringBattle);
        // A rebuild applies the source Map55 entry flag 80 in addition to the outcome tail.
        Assert.Equal(entry.Story.Flags.Where(flag => flag != 434).Union([80, 534]).Order(),
            session.Current.Story.Flags.Order());
        Assert.Equal(before.Actors.Select(actor => actor.Actor), returned.Party.Actors.Select(actor => actor.Actor));
        foreach (var actor in before.Actors)
        {
            var expected = actor.SourceLoadout!.Items.ToArray();
            if (actor.Actor == Player) expected[Array.IndexOf(expected, (ushort)127)] = 113;
            Assert.Equal(expected, returned.Party.Actors.Single(row => row.Actor == actor.Actor).SourceLoadout!.Items);
        }
        Accept(session, new Move(ExplorationDirection.West)); Complete(session);
        Assert.Equal(new MapPosition(anchor.Position.X - 1, anchor.Position.Y), session.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(anchor.Map, session.Current.Exploration.Map);
        Assert.True(session.Current.CanWaitAtInput);
    }

    private static void PlayCameelaAfter(GameSession session, DisplayCatalog catalog)
    {
        var world = session.Definition.Exploration!;
        // F76 takes the Zynk lines before both paths resume at text cursor 2932.
        for (int id = 2911; id <= 2933; id++)
        {
            if (id is 2916 or 2917 or 2924)
            {
                Complete(session, until: state => state.Story.Wait is ScenePaletteWait { LogicalDone: true });
                var fade = Assert.IsType<ScenePaletteWait>(session.Current.Story.Wait);
                Assert.Equal(id == 2924 ? [-1, 0] : new[] { -1, -2 },
                    Assert.IsType<FadeScenePalette>(fade.Operation).Offsets);
                Assert.Same(world.Visuals!.Maps[new("map-55")].ScenePalette, session.Current.Story.Display!.Scene!.Resource);
                Accept(session, new CompletePresentation(fade.Token, PresentationCueKind.ScenePalette));
            }
            if (id == 2920) ObserveCameelaDeathSound(session);
            Complete(session, until: state => state.Story.Wait is FieldTextWait text && text.Text == id);
            var current = session.Current;
            var text = Assert.IsType<FieldTextWait>(current.Story.Wait);
            var display = catalog.Resolve(text, world, reflow: true);
            Assert.Equal("zh-CN", display.EffectiveLocale);
            Assert.Null(display.Reason);
            Assert.Empty(display.NameDiagnostics ?? []);
            if (id is 2911 or 2916)
                Assert.Equal(id == 2911 ? 44 : 45,
                    Assert.IsType<OpenPortraitWindow>(current.Story.PortraitWindow).Portrait);
            var scene = current.Exploration!;
            if (id == 2913)
            {
                var orb = scene.Entities[new("entity-131")];
                Assert.True(orb.Visible);
                Assert.Equal(new MapPosition(7, 10), orb.Position);
                Assert.Equal(172, orb.Sprite);
                Assert.Equal(62, scene.Entities[new("entity-130")].Sprite);
                Assert.Null(current.Story.ItemReceipt);
            }
            if (id == 2917) Assert.Equal(180, scene.Entities[new("entity-128")].Sprite);
        }
    }

    private static void ObserveCameelaDeathSound(GameSession session)
    {
        Complete(session, until: state => state.Exploration!.Entities[new("entity-128")].Actions?.Actions
            .OfType<EntitySound>().Any() == true);
        for (int tick = 0; tick < 300; tick++)
        {
            var current = session.Current;
            var sprite = current.Exploration!.AllEntities.FirstOrDefault(entity =>
                entity.WaitingForSprite && entity.SpriteReady != entity.SpriteRequest);
            var result = Accept(session, sprite is null ? new AdvanceSimulation(current.Story.Wait?.Token) :
                new EntitySpriteReady(sprite.Slot, sprite.SpriteRequest));
            var sound = result.Observations.FirstOrDefault(row => row.Kind == "entity-sound");
            if (sound is null) continue;
            Assert.Equal("116", sound.Detail);
            var audio = session.Definition.Exploration!.Visuals!.Audio;
            var cue = ExplorationAudio.SelectCue(audio, 116, audio[current.Story.Music!.Cue].TimerB);
            Assert.Equal((116, 0xBD), (audio[cue].Command, audio[cue].TimerB));
            return;
        }
        Assert.Fail("Cameela's entity action did not deliver its battlefield death sound.");
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void NazcaVictoryWithCompletionHeldReturnsWithoutAnotherAward()
    {
        var session = EnterSeenBattle(completed: true);
        var player = session.Current.Battle.GetActor(Player);
        Accept(session, new DebugWinBattle());
        Complete(session);
        Assert.Contains(534, session.Current.Story.Flags);
        Assert.DoesNotContain(434, session.Current.Story.Flags);
        Assert.Null(session.Current.Story.ItemReceipt);
        var field = session.Current.Exploration!;
        Assert.Equal(new MapId("map-55"), field.Map);
        Assert.Equal(player.Position, field.PlayerEntity.Position);
        Assert.All(field.Party.Actors, actor => Assert.DoesNotContain((ushort)113, actor.SourceLoadout!.Items));
    }

    [PrivateInputFact("SF2_PRIVATE_EXPLORATION_CONTENT", "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA",
        "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE",
        "SF2_PRIVATE_BATTLE01_TERRAIN", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_DISPLAY_CATALOG")]
    public void NazcaBoardingWaitsForTheFollowersThenRestoresCrewTalkAndTheOrdinaryExit()
    {
        var party = Approach.Value.Start.Party;
        var bowie = party.Actors.Single(actor => actor.Actor == Player);
        party = FieldInventory.Replace(party, [FieldInventory.WithLoadout(bowie, BattleInventory.Add(bowie.SourceLoadout!, 113))]);
        int[] flags = [0, 7, 22, 24, 32, 39, 67, 70, 76, 80, 484, 532, 533, 534, 830, 833, 836];
        var session = StartApproach(55, new(7, 10), 1, flags, party);
        void Walk(ExplorationDirection direction, int steps = 1)
        {
            for (int i = 0; i < steps; i++)
            {
                Accept(session, new Move(direction));
                Complete(session);
            }
        }
        Walk(ExplorationDirection.North, 2);
        Assert.Equal(new MapPosition(7, 8), session.Current.Exploration!.PlayerEntity.Position);
        Accept(session, new Move(ExplorationDirection.North));
        ObserveBoardingActors(session);
        Complete(session);

        var deck = session.Current.Exploration!;
        Assert.Equal(new MapId("map-37"), deck.Map);
        Assert.Equal(new MapPosition(29, 8), deck.PlayerEntity.Position);
        Assert.Equal((byte)2, deck.PlayerEntity.Motion.Facing);
        Assert.Equal("ms-map37", deck.Definition.Body.Setup!.Value);
        Assert.Equal("MUSIC_SHRINE", session.Current.Story.Music?.Cue);
        Assert.Equal(32, deck.AllEntities.Count);
        Assert.All(deck.AllEntities, entity => Assert.Null(entity.Follower));
        Assert.Equal(30, deck.Aliases[new("entity-128")]);
        Assert.Equal(31, deck.Aliases[new("entity-129")]);
        var peter = deck.Entities[new("entity-7")];
        Assert.Equal(new MapPosition(17, 12), peter.Position);
        Assert.Equal(7, deck.Aliases[peter.Entity]);
        var sarah = deck.Entities[new("entity-1")];
        Assert.Equal(1, deck.Aliases[sarah.Entity]);
        Assert.Equal(new MapPosition(63, 63), sarah.Position);
        Assert.True(sarah.IsScriptIdle);
        var zynk = deck.Entities[new("entity-26")];
        Assert.Equal(26, deck.Aliases[zynk.Entity]);
        Assert.True(zynk.Visible);
        Assert.Equal(new MapPosition(8, 10), zynk.Position);
        Assert.Equal((byte)0, zynk.Motion.Facing);
        Assert.DoesNotContain(26, session.Current.Story.Flags);
        Assert.DoesNotContain(58, session.Current.Story.Flags);
        Assert.Equal(party.Actors, deck.Party.Actors);

        // The western steps descend the entrance stair to the crew deck.
        Walk(ExplorationDirection.West, 12);
        Walk(ExplorationDirection.South);
        Assert.Equal(new MapPosition(17, 11), session.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(peter.Entity, session.QueryExplorationInteraction());
        Accept(session, new Interact(peter.Entity));
        Complete(session, until: state => state.CanWaitForText);
        var quote = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        Assert.Equal(3530, quote.Text);
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(
            PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG")), session.Definition);
        Assert.Null(catalog.Error);
        var display = catalog.Catalog!.Resolve(quote, session.Definition.Exploration!, reflow: true);
        Assert.Equal("zh-CN", display.EffectiveLocale);
        Assert.Null(display.Reason);
        Assert.Empty(display.NameDiagnostics ?? []);
        Accept(session, new Acknowledge(quote.Token));
        Complete(session);
        Walk(ExplorationDirection.North);
        Walk(ExplorationDirection.East, 12);
        var returned = session.Current.Exploration!;
        Assert.Equal(new MapId("map-55"), returned.Map);
        Assert.Equal(new MapPosition(7, 7), returned.PlayerEntity.Position);
        Assert.Equal((byte)1, returned.PlayerEntity.Motion.Facing);
        Walk(ExplorationDirection.South);
        Assert.Equal(new MapId("map-55"), session.Current.Exploration!.Map);
        Assert.Equal(new MapPosition(7, 8), session.Current.Exploration.PlayerEntity.Position);
        Assert.Equal(flags.Order(), session.Current.Story.Flags.Order());
        Assert.Equal(party.Actors, session.Current.Exploration.Party.Actors);
        Assert.Contains((ushort)113, session.Current.Exploration.Party.Actors.Single(a => a.Actor == Player).SourceLoadout!.Items);
    }

    private static void ObserveBoardingActors(GameSession session)
    {
        bool shrankDuringTravel = false;
        foreach (int member in new[] { 0, 7, 31, 26 })
        {
            var subject = new EntityRef($"entity-{member}");
            // Only the followers run eas_Init (including its full-size sprite refresh) first.
            int[] sizes = member == 0 ? [22, 20, 18, 16, 14, 12] : [24, 22, 20, 18, 16, 14, 12];
            foreach (int size in sizes)
            {
                Complete(session, until: state => state.Story.Wait is EntityWait { Completion: EntityWaitCompletion.ScriptIdle } wait
                    && wait.Entity == subject && state.Exploration!.Entities[subject] is { WaitingForSprite: true } actor
                    && actor.RenderSize == size);
                var actor = session.Current.Exploration!.Entities[subject];
                shrankDuringTravel |= size < 24 && actor.Motion.IsMoving;
            }
            Complete(session, until: state => state.Exploration!.Entities[subject] is { Sprite: 60, WaitingForSprite: true });
            var field = session.Current.Exploration!;
            Assert.Equal(new MapId("map-55"), field.Map);
            Assert.Equal(subject, Assert.IsType<EntityWait>(session.Current.Story.Wait).Entity);
            Assert.Equal(new MapPosition(7, 7), field.Entities[subject].Position);
            Assert.False(field.Entities[subject].Motion.IsMoving);
            Assert.Null(session.Current.Story.ScriptWarp);
        }
        Assert.True(shrankDuringTravel);
    }

    [PrivateInputFact("SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN",
        "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD", "SF2_PRIVATE_CONTROLLED_START")]
    public void ActualBattle34ControlledStartAdmitsItsRosterAndReturnsControlAfterAnOrdinaryTurn()
    {
        // Select prepare_encounter --battle 34 outputs and a one-member controlled-start v1.
        // This is independent battle entry, not the chapter's before/after or natural growth.
        var started = Assert.IsType<SessionStarted>(GameSession.Start(PrivateBattleScenarioTests.Selected()));
        var session = started.Session;
        var source = session.Definition.PrivateDefinitions!.Encounter;
        Assert.Empty(session.Definition.PrivateDefinitions.Allies);
        Assert.Equal(new EncounterIdentity(34, "VERSUS_CAMEELA"), source.Battle);
        Assert.Equal((byte)55, source.Area.MapId);
        Assert.Equal(32, session.Current.Battle.Definition.Width);
        Assert.Equal(32, session.Current.Battle.Definition.Height);
        Assert.Equal(12, source.AllyCount);
        Assert.Equal(17, source.EnemyCount);
        Assert.Equal(6, source.Regions.Count);
        Assert.Equal(3, source.Regions.Single(region => region.Id == 3).Vertices.Count);
        Assert.Single(source.AiPoints);
        FinishBattleScenes(session, started.Result);
        var battle = session.Current.Battle;
        var leader = battle.GetActor(Enemy);
        Assert.Equal((byte)92, leader.Deployment.SourceEnemy);
        Assert.Equal(4, leader.Definition.Physical!.Critical.ChanceDenominator);
        Assert.Equal(2, battle.TurnOrder.Count(turn => turn.Actor == Enemy));
        Assert.Equal(17, battle.Actors.Count(actor => actor.Faction == BattleFaction.Enemy));
        Assert.All(battle.Actors.Where(actor => actor.Faction == BattleFaction.Enemy), actor =>
        {
            Assert.True(actor.Hp > 0);
            Assert.NotNull(actor.Position);
        });
        Assert.True(session.Current.HasBattleControl);
        var actor = session.Current.Selection!.Actor;
        var origin = battle.GetActor(actor).Position;
        var round = battle.Round;
        var completed = FinishBattleScenes(session, Stay(session));
        Assert.Contains(completed.Observations, observation => observation.Kind == "action-committed");
        Assert.True(session.Current.HasBattleControl);
        Assert.Equal(actor, session.Current.Selection!.Actor);
        Assert.Equal(origin, session.Current.Battle.GetActor(actor).Position);
        Assert.True(session.Current.Battle.Round > round);
        Assert.True(session.Current.Battle.GetActor(actor).Hp > 0);
    }

    [PrivateInputFact("SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN",
        "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_CONTROLLED_START", "SF2_PRIVATE_BATTLE_SCENE_CONTENT", "SF2_PRIVATE_BATTLEFIELD_CONTENT")]
    public void ActualBattle34BattlefieldPresentationPreservesControlledBattle()
    {
        string Input(string key) => Environment.GetEnvironmentVariable("SF2_PRIVATE_" + key)!;
        var reader = new PrivateBattleScenarioReader(Input("BATTLE01_DATA"), Input("BATTLE01_SCENE"),
            Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"), Input("ENEMY_GOLD"),
            Input("CONTROLLED_START"), Input("BATTLE_SCENE_CONTENT"), Input("BATTLEFIELD_CONTENT"));
        var outcome = GameSession.Start(reader);
        Assert.True(outcome is SessionStarted, outcome.ToString());
        var started = Assert.IsType<SessionStarted>(outcome);
        var session = started.Session;
        Assert.Null(session.Definition.Exploration);
        Assert.Empty(session.Definition.PrivateDefinitions!.Allies);
        var presentation = Assert.IsType<BattlefieldPresentation>(session.Definition.Battlefield);
        var battle = session.Current.Battle;
        Assert.Equal("battle-34", battle.Definition.Encounter);
        var region = Assert.IsType<BattleMapRegion>(battle.Definition.SourceMapRegion);
        Assert.Equal(new MapId("map-55"), region.Map);
        Assert.Equal(new MapPosition(0, 0), region.Origin);
        Assert.Equal((32, 32), (battle.Definition.Width, battle.Definition.Height));
        Assert.Equal(region.Map, presentation.Map.Map);
        Assert.Equal(new OriginalMapTraversalArea(0, 0, 31, 31), Assert.Single(presentation.Map.Traversal.ActiveAreas));
        Assert.Equal(new MapOverlayOffset(0, 0), Assert.Single(presentation.Map.OverlayOffsets));
        Assert.Equal(70, presentation.Visuals.Maps[region.Map].Blocks.Count);
        Assert.Equal(new[] { 0, 44 }, presentation.Visuals.Portraits.Keys.Order());
        Assert.Equal(new[] { 0, 88, 89, 90, 112, 127, 137, 147, 156 }, presentation.Visuals.Sprites.Keys.Order());
        var player = Assert.Single(battle.Actors, actor => actor.IsAlly);
        Assert.Equal(Player, player.Actor);
        Assert.Null(player.Definition.Growth);
        Assert.Equal(100, player.Defense);
        Assert.Equal(185, player.SourceLoadout!.Items[0]);
        Assert.Equal(17, battle.Actors.Count(actor => !actor.IsAlly));
        FinishBattleScenes(session, started.Result);
        Assert.True(session.Current.HasBattleControl);
        Assert.Equal(Player, session.Current.Selection!.Actor);
    }

    [PrivateInputFact("SF2_PRIVATE_BATTLE01_DATA", "SF2_PRIVATE_BATTLE01_SCENE", "SF2_PRIVATE_BATTLE01_TERRAIN",
        "SF2_PRIVATE_STATIC_DATA", "SF2_PRIVATE_ENEMY_DATA", "SF2_PRIVATE_ENEMY_GOLD",
        "SF2_PRIVATE_CONTROLLED_START", "SF2_PRIVATE_BATTLE_SCENE_CONTENT")]
    public void ActualBattle34ScenesPresentAnOrdinaryAttackAndReturnControl()
    {
        string Input(string key) => Environment.GetEnvironmentVariable("SF2_PRIVATE_" + key)!;
        var reader = new PrivateBattleScenarioReader(Input("BATTLE01_DATA"), Input("BATTLE01_SCENE"),
            Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"), Input("ENEMY_GOLD"),
            Input("CONTROLLED_START"), Input("BATTLE_SCENE_CONTENT"));
        var outcome = GameSession.Start(reader);
        Assert.True(outcome is SessionStarted, outcome.ToString());
        var started = Assert.IsType<SessionStarted>(outcome);
        var session = started.Session;
        // Artwork identities must not become opening/growth inputs for controlled actors.
        Assert.Empty(session.Definition.PrivateDefinitions!.Allies);
        var scenes = session.Definition.ScenesFor(session.Current.Battle.Definition)!;
        Assert.Equal("battle-34", scenes.Encounter);
        Assert.Equal(17, scenes.Enemies.Count);
        Assert.Equal("background23", scenes.Background);
        Assert.Equal("ground23", scenes.Ground);
        Assert.True(scenes.Rasters.ContainsKey(scenes.Background));
        Assert.True(scenes.Rasters.ContainsKey(scenes.Ground));
        var cameela = scenes.Enemies[Enemy];
        Assert.Equal((48, 0), (cameela.Sprite, cameela.Palette));
        Assert.Equal(5, cameela.Frames.Count);
        Assert.Equal((48, 108), (cameela.Sequences["attack"].Index, cameela.Sequences["dodge"].Index));
        var drakes = scenes.EnemyNameIds!.Where(pair => pair.Value == 26).ToArray();
        Assert.Equal(4, drakes.Length);
        Assert.All(drakes, pair =>
        {
            var visual = scenes.Enemies[pair.Key];
            Assert.Equal((12, 1), (visual.Sprite, visual.Palette));
            Assert.Equal(5, visual.Frames.Count);
            Assert.Equal((12, 72), (visual.Sequences["attack"].Index, visual.Sequences["dodge"].Index));
        });
        Assert.All(scenes.Enemies.Values, visual =>
        {
            Assert.Null(visual.Item); Assert.Empty(visual.WeaponFrames);
            Assert.Contains("attack", visual.Sequences.Keys); Assert.Contains("dodge", visual.Sequences.Keys);
        });
        Assert.Equal(17, scenes.FieldDeath!.EnemySprites.Count);
        Assert.Equal(3, scenes.FieldDeath.ExitFrames.Count);
        Assert.NotEmpty(scenes.Equipment!);
        var player = Assert.Single(session.Current.Battle.Actors, actor => actor.IsAlly);
        Assert.Equal(Player, player.Actor);
        Assert.True(scenes.TryAllyVisual(player, out var playerVisual));
        Assert.Equal((int?)BattleEquipment.EquippedWeaponItem(player), playerVisual.Item);
        Assert.NotEmpty(playerVisual.WeaponFrames);
        FinishBattleScenes(session, started.Result);
        static int Distance(MapPosition a, MapPosition b) => Math.Abs(a.X - b.X) + Math.Abs(a.Y - b.Y);
        for (int turn = 0; turn < 12; turn++)
        {
            Assert.True(session.Current.HasBattleControl);
            var battle = session.Current.Battle;
            var actor = session.Current.Selection!.Actor;
            var range = session.QueryBattleMovementRange()!;
            var target = battle.Actors.Where(enemy => !enemy.IsAlly && enemy.Hp > 0 && enemy.Position is not null)
                .OrderBy(enemy => Distance(range.Origin, enemy.Position!)).ThenBy(enemy => enemy.ProcessingOrder).First();
            var destination = range.Destinations.OrderBy(cell => Distance(cell, target.Position!))
                .ThenBy(cell => Distance(cell, range.Origin)).ThenBy(cell => cell.Y).ThenBy(cell => cell.X).First();
            var path = BattleMovement.Preview(battle, actor, destination).Path;
            for (int step = 1; step < path.Count; step++)
            {
                var from = path[step - 1]; var to = path[step];
                FinishMovement(session, Accept(session, new Move(to.X > from.X ? ExplorationDirection.East :
                    to.X < from.X ? ExplorationDirection.West :
                    to.Y > from.Y ? ExplorationDirection.South : ExplorationDirection.North)));
            }
            Accept(session, new Confirm());
            var physical = session.QueryBattleChoices().Actions.First(choice => choice.Action.Kind == BattleActionKind.Physical);
            var victim = physical.Targets.FirstOrDefault(target => target.Enabled);
            if (!physical.Enabled || victim is null)
            {
                Accept(session, new ChooseAction(SessionAction.Stay));
                FinishBattleScenes(session, Accept(session, new Confirm()));
                continue;
            }
            Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
            Accept(session, new SelectTarget(victim.Actor));
            var action = Accept(session, new Confirm());
            Assert.NotNull(session.Current.BattleScene);
            Assert.False(session.Current.HasBattleControl);
            var completed = FinishBattleScenes(session, action);
            Assert.Contains(completed.Observations, observation => observation.Kind == "physical-first");
            Assert.Contains(completed.Observations, observation => observation.Kind == "action-committed");
            Assert.Null(session.Current.BattleScene);
            Assert.True(session.Current.HasBattleControl);
            Assert.True(session.Current.Battle.GetActor(Player).Hp > 0);
            return;
        }
        Assert.Fail("The controlled party did not reach an ordinary physical attack.");
    }

    private static ScenarioReadAccepted Authored(bool extraTurn = true, bool armed = true)
    {
        var source = new EncounterSource("authored", "authored", "authored", "authored");
        var range = new EncounterRange(0, 1, 1);
        var behavior = new EncounterBehavior("NONE", 15, "NONE", 15, 0, "STARTING");
        var encounter = new BattleEncounterDefinition(source, source, new(7, "AUTHORED_PROFILE"),
            range, new(1, 0, 0, 8, 8, 255, 255), new("NONE", false, false),
            [new(0, EncounterEntityKind.Ally, "HERO", new(2, 2), "ATTACKER1", "NOTHING", behavior),
             new(1, EncounterEntityKind.Enemy, "CAMEELA", new(3, 2), "ATTACKER1", "NOTHING", behavior)],
            [], [], range, "", "", Enumerable.Repeat((byte)2, 2304), new Dictionary<byte, int> { [2] = 2304 });
        SourceEnemyItem Item(string code, bool equipped = false) => new(code, code, equipped);
        var enemy = new SourceEnemyDefinition(92, "CAMEELA", "Authored opponent", "Authored opponent", 0, [], 0,
            "REGULAR", 2, 500, 0, 20, 10, extraTurn ? (byte)186 : (byte)58, 3, "0", Cameela,
            [Item(armed ? "IRON_BALL" : "NOTHING", armed), Item("NOTHING"), Item("NOTHING"), Item("NOTHING")],
            Enumerable.Repeat(new SourceEnemySpell("NOTHING", "NOTHING", 1), 4).ToArray(),
            "NONE", "REGULAR", "PRIORITYMOD_1");
        // Equipment strength, geometry and actor resources are authored. Only the
        // named prowess tuple, AGI high bit and cursed equipped identity are reused.
        var definitions = new PrivateBattleDefinitions(encounter, [source],
            [new(0, "SDMN", "Authored class", 4, "0", "REGULAR", Ordinary)],
            [new(127, "NOTHING", "", "", "NONE", [], 0, 0, 0, "NONE", "NOTHING", "NOTHING", 1, []),
             new(102, "IRON_BALL", "Authored weapon", "Authored weapon", "NONE", [], 1, 1, 1,
                 "WEAPON|CURSED", "NOTHING", "NOTHING", 1, [new("INCREASE_ATT", 5)])],
            [], [enemy], [new(92, 1, "authored", "authored", "authored", 0)]);
        var policy = new NewBattleStartPolicy("controlled", "engine behavior", "authored profile",
            0, true, true, true, false, false, 0);
        return PrivateBattleScenarioReader.Assemble(definitions, new(7, 0x03201234, 456, 0, policy,
            [new(0, 0, 1, 500, 500, 0, 0, 25, 10, 127, 4, 0,
                [127, 127, 127, 127], [63, 63, 63, 63], 0, 0, 0, 0)]));
    }

    private static GameSession StartProfile(bool extraTurn = true, bool armed = true)
    {
        var read = Authored(extraTurn, armed);
        return Assert.IsType<SessionStarted>(GameSession.Start(read.Definition, read.Start)).Session;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void QuarterCriticalUsesBoundProwessRegardlessOfAdditionalTurnRecord(bool extraTurn)
    {
        var session = StartProfile(extraTurn);
        var rule = session.Current.Battle.GetActor(Enemy).Definition.Physical!.Critical;
        var strike = PhysicalStrikeRules.Resolve(60, 20, 200, 256, 0x03200000, 32,
            rule.ChanceDenominator, rule.DamageBonusShift);
        Assert.True(strike.Critical); Assert.False(strike.Dodged);
        Assert.Equal(39, strike.Damage); Assert.Equal((ushort)161, strike.Hp);
        Assert.Equal(extraTurn ? 2 : 1, session.Current.Battle.TurnOrder.Count(turn => turn.Actor == Enemy));
        Assert.Equal(1, session.Current.Battle.TurnOrder.Count(turn => turn.Actor == Player));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EnemyAttackUsesQuarterDoubleRollAndWeaponWithoutAllyCurse(bool armed)
    {
        var session = StartProfile(armed: armed);
        var battle = session.Current.Battle;
        var enemy = battle.GetActor(Enemy);
        Assert.Equal(armed ? 30 : 25, enemy.Attack); // ordinary enemy refresh: floor(20*1.25), then weapon.
        Assert.Equal((ushort)0, enemy.Status);
        Assert.Equal(armed ? (ushort)(102 | 128) : (ushort)127, enemy.SourceLoadout!.Items[0]);
        var resolved = Sf2PhysicalAction.Resolve(battle, Enemy, enemy.Position!, Player);
        var twice = Assert.Single(resolved.Effects, effect => effect.Kind == "rng-double");
        Assert.Equal((ushort)4, twice.RandomRange);
        Assert.Contains(resolved.Effects, effect => effect.Kind == "rng-critical" && effect.RandomRange == 4);
        Assert.DoesNotContain(resolved.Effects, effect => effect.Kind.Contains("curse", StringComparison.Ordinal));
        Assert.True(resolved.Battle.GetActor(Player).Hp < battle.GetActor(Player).Hp);
        Assert.Equal(battle.Queue, resolved.Battle.Queue);
    }

    [Fact]
    public void OrdinaryPlayerAttackAndAiTurnsConsumeBoundCounterAndReturnControl()
    {
        var read = Authored();
        var started = Assert.IsType<SessionStarted>(GameSession.Start(read.Definition, read.Start));
        var session = started.Session;
        FinishBattleScenes(session, started.Result);
        Assert.Equal(Player, session.Current.Selection!.Actor);
        Accept(session, new Confirm());
        Accept(session, new ChooseAction(SessionAction.PhysicalAttack));
        Accept(session, new SelectTarget(Enemy));
        var action = Accept(session, new Confirm());
        Assert.NotNull(session.Current.BattleScene);
        Assert.False(session.Current.HasBattleControl);
        Assert.Contains(ConstructionRolls(action), roll => roll.Kind == "rng-counter" && roll.RandomRange == 4);
        var completed = FinishBattleScenes(session, action);
        Assert.Contains(completed.Observations, observation => observation.Kind == "physical-first");
        Assert.Contains(completed.Observations, observation => observation.Kind == "action-committed");
        Assert.DoesNotContain(completed.Observations, observation => observation.Kind.Contains("curse", StringComparison.Ordinal));
        Assert.True(session.Current.HasBattleControl);
        Assert.Equal(Player, session.Current.Selection!.Actor);
        Assert.True(session.Current.Battle.GetActor(Player).Hp > 0);
        Assert.True(session.Current.Battle.GetActor(Enemy).Hp > 0);
        FinishBattleScenes(session, Stay(session));
        Assert.True(session.Current.HasBattleControl);
    }
}
