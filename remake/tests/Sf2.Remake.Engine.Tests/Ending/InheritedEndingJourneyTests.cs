using System.Text.Json;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Localization;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.TestSupport;
using Xunit;
using static Sf2.Remake.Domain.Maps.ExplorationDirection;
using static Sf2.Remake.Engine.Tests.Battle32ContentTests;
using static Sf2.Remake.Engine.Tests.EngineTestContent;
using static Sf2.Remake.Engine.Tests.MitulaReturnTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class InheritedEndingJourneyTests
{
    private const string Media = "SF2_PRIVATE_INHERITED_ENDING";
    private const string Campaign = "campaign-ending-tunnel-original-v1";
    private static readonly int[] Joined = [0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 18, 19, 22, 23, 24, 28];
    private static readonly int[] Active = [0, 2, 3, 4, 5, 7, 8, 9, 10, 11, 13, 19];

    private static ExplorationReadAccepted ReadCampaign()
    {
        var media = PrivateInputFactAttribute.RequireInput(Media);
        string Input(string key) => PrivateInputFactAttribute.RequireInput("SF2_PRIVATE_" + key);
        var world = Input("EXPLORATION_CONTENT");
        var pins = JsonElement.Parse(File.ReadAllBytes(Path.Combine(media, "reviews", Campaign, "pins.json")));
        var selection = new FrozenCampaignSelection(world, world, pins.GetProperty("baseSha256").GetString()!,
            Path.Combine(media, "mods", "continuous-voyage-1"), pins.GetProperty("modSha256").GetString()!, []);
        var read = new OpeningNewGameReader(world, Input("BATTLE01_DATA"), Input("BATTLE01_SCENE"),
            Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"), Input("ENEMY_GOLD"),
            123, 456, Input("BATTLE_SCENE_CONTENT"), selection).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var admitted = (ExplorationReadAccepted)read;
        var identity = admitted.Definition.Exploration!.Provenance!.Composition;
        Assert.NotNull(identity);
        Assert.Equal(Campaign, identity.Base);
        Assert.Empty(identity.Mods);
        var path = PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG");
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(path), admitted.Definition);
        Assert.Null(catalog.Error);
        Assert.Empty(catalog.Catalog!.Diagnostics);
        Assert.Equal("zh-CN", catalog.Catalog.Resolve(4014, admitted.Definition.Exploration, [], reflow: true).EffectiveLocale);
        return admitted;
    }

    private static ExplorationStartInput Tower(ExplorationReadAccepted world)
    {
        var map = world.Definition.Exploration!.Maps[new("map-60")];
        var party = world.Start.Party;
        var actors = party.Actors.Select(a => a.Actor.Value switch
        {
            "ally-0" => a with { Hp = 63, Mp = 2, Exp = 17, Kills = 9,
                Progress = a.Progress! with { MaxHp = 80, MaxMp = 8, Defense = 100, Agility = 100 } },
            "ally-1" => a with { Hp = 0, Mp = 0, Status = 2, Exp = 37 },
            "ally-7" => FieldInventory.WithLoadout(a, BattleInventory.Add(a.SourceLoadout!, 67)),
            "ally-28" => FieldInventory.WithLoadout(a with { Hp = 1 }, BattleInventory.Add(a.SourceLoadout!, 113)),
            _ => a,
        });
        var carried = party.WithActiveAllies(Active.Select(i => new ActorRef($"ally-{i}")))
            .WithResources(actors, 1778, new([18], new Dictionary<byte, byte> { [97] = 1 }, new([new(0, 2)])));
        // The crash arms both battles. Zynk has left at the drawbridge. Both jewels still belong to Bowie.
        int[] flags = [.. Joined, .. Active.Select(i => i + 32), 65, 67, 70, 71, 80, 384, 385, 399, 442, 443,
            490, 491, 506, 530, 534, 538, 539, 540, 541, 609, 787, 830, 833, 836, 901, 902, 903, 904, 910, 920, 921, 930, 999];
        return new(map.Map, new("entity-0"), new(8, 52), 1, 32, flags, carried,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-56"));
    }

    [PrivateInputFact(Media)]
    public void TheTowerPartyReturnsFromCreditsToTheCastleFinale()
    {
        var world = ReadCampaign();
        var start = Tower(world);
        var opened = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(opened.Result.Failure);
        var s = opened.Session;
        Complete(s);
        At(s, 60, 8, 52);
        CheckCarry(s.Current, start, start.Flags, Recovery.None);
        Assert.Contains((ushort)67, s.Current.Exploration!.Party.Actors.Single(a => a.Actor.Value == "ally-7").SourceLoadout!.Items);
        Assert.Contains((ushort)113, s.Current.Exploration.Party.Actors.Single(a => a.Actor.Value == "ally-28").SourceLoadout!.Items);

        Accept(s, new Move(North));
        var galam = start.Flags.Append(492);
        GalamScene(s, 3088, 18, x => x.CanDebugWinBattle);
        Win(s, start, galam, "battle-42");
        GalamScene(s, 3106, 41, x => x.Story.Wait is NodWait { Entity.Value: "entity-0" });
        // F443 was already armed. Observe the script writing it again before settlement.
        var nod = Assert.IsType<NodWait>(s.Current.Story.Wait);
        Accept(s, new AdvanceSimulation(nod.Token, 40));
        var tail = Accept(s, new CompletePresentation(nod.Token, PresentationCueKind.Gesture));
        var write = Assert.Single(tail.Observations, e => e.Detail == nameof(WriteFlag));
        var source = write.Program!.Value;
        Assert.Equal(new WriteFlag(443, true), s.Definition.Programs[source.Program].Instructions[source.Instruction]);
        Assert.True(write.Sequence < Assert.Single(tail.Observations, e => e.Kind == "battle-completed-set").Sequence);
        var settled = galam.Except([442]).Append(542);
        CheckCarry(s.Current, start, settled, Recovery.Living);

        var fade = Assert.IsType<FullFadeWait>(s.Current.Story.Wait);
        Accept(s, new AdvanceSimulation(fade.Token, 600));
        var handoff = Accept(s, new CompletePresentation(fade.Token, fade.Kind));
        var warp = Assert.Single(handoff.Observations, e => e.Detail == nameof(QueueMapWarp));
        var battle = Assert.Single(handoff.Observations, e => e.Kind == "battle-selected" && e.Detail == "battle-43");
        Assert.True(warp.Sequence < battle.Sequence);
        Complete(s, until: x => x.CanDebugWinBattle);
        var zeon = settled.Append(493);
        Win(s, start, zeon, "battle-43");
        Complete(s, until: x => x.Story.Flags.Contains(543));
        var ending = zeon.Except([443, 67, 70, 71]).Append(543);
        CheckCarry(s.Current, start, ending, Recovery.Living);
        Assert.Equal(new OrdinaryWarp(new("map-59"), new(12, 11), 1, MapLoadMode.Rebuild), s.Current.Story.ScriptWarp);

        Complete(s, until: x => x.Story.Wait is FieldTextWait { Text: 3760 });
        At(s, 59, 12, 11);
        Assert.Equal("ms-map59-flag543", s.Current.Exploration!.Definition.Body.Setup!.Value);
        foreach (int line in Enumerable.Range(3761, 149))
            Complete(s, until: x => x.Story.Wait is FieldTextWait text && text.Text == line);
        CheckCarry(s.Current, start, ending, Recovery.Living);
        Complete(s);
        At(s, 3, 56, 3);
        Assert.Equal("ms-map3-flag543", s.Current.Exploration!.Definition.Body.Setup!.Value);
        var town = ending.Except([384, 385]);
        CheckCarry(s.Current, start, town, Recovery.All);

        VisitAstral(s);
        Complete(s, until: x => x.Exploration?.Map.Value == "map-19");
        At(s, 19, 26, 30);
        CheckCarry(s.Current, start, town.Append(981), Recovery.All);
        Complete(s, until: x => x.Story.Wait is FieldTextWait { Text: 3967 });
        Complete(s);
        At(s, 19, 29, 10);
        var council = town.Concat([981, 982]);
        CheckCarry(s.Current, start, council, Recovery.All);
        Assert.Equal(new EntityRef("entity-129"), s.QueryExplorationInteraction());

        VisitChamber(s);
        var chamber = council.Concat([983, 984]);
        CheckCarry(s.Current, start, chamber, Recovery.All);
        Accept(s, new Move(North));
        Yes(s, 4014);
        PictureAndCredits(s);
        CheckCarry(s.Current, start, chamber, Recovery.All);
    }

    private static void GalamScene(GameSession s, int first, int count, Func<SessionSnapshot, bool> done)
    {
        var lines = new List<(int Id, int? Speaker)>();
        do
        {
            Complete(s, lines, x => done(x) || x.Story.Wait is ScenePaletteWait { LogicalDone: true });
            if (s.Current.Story.Wait is ScenePaletteWait palette)
                Accept(s, new CompletePresentation(palette.Token, PresentationCueKind.ScenePalette));
        } while (!done(s.Current));
        Assert.Equal(Enumerable.Range(first, count), lines.Select(line => line.Id).Distinct());
    }

    private static void Win(GameSession s, ExplorationStartInput start, IEnumerable<int> flags, string encounter)
    {
        var battle = s.Current.Battle;
        Assert.Equal(encounter, battle.Definition.Encounter);
        Assert.True(s.Current.CanDebugWinBattle);
        Assert.Equal(Active.Select(i => new ActorRef($"ally-{i}")),
            battle.Actors.Where(a => a.IsAlly && a.Position is not null).Select(a => a.Actor));
        CheckCarry(s.Current, start, flags, Recovery.Living);
        var win = Accept(s, new DebugWinBattle());
        Assert.Contains(win.Observations, e => e.Kind == "outcome-program-started" && e.Detail == "Victory");
        if (encounter == "battle-43")
            Assert.Contains(win.Observations, e => e.Kind == "enemy-defeated-program-finished");
    }

    private enum Recovery { None, Living, All }

    private static void CheckCarry(SessionSnapshot state, ExplorationStartInput start, IEnumerable<int> flags, Recovery recovery)
    {
        Assert.Equal(flags.Order(), state.Story.Flags.Order());
        Assert.Equal(start.EgressMap, state.Story.EgressMap);
        Assert.Equal(Joined, state.Story.PartyLists!.Joined);
        Assert.Equal(Active, state.Story.PartyLists.Active);
        Assert.Equal(Joined.Except(Active), state.Story.PartyLists.Reserve);
        var field = state.Exploration?.Party;
        Assert.Equal(start.Party.Gold, field is null ? state.Battle.Gold : field.Gold);
        var custody = field is null ? state.Battle.ItemCustody : field.ItemCustody;
        Assert.Equal(start.Party.ItemCustody!.OnceFlags, custody!.OnceFlags);
        Assert.Equal(start.Party.ItemCustody.Deals, custody.Deals);
        Assert.Equal(start.Party.ItemCustody.Depot, custody.Depot);

        foreach (var before in start.Party.Actors)
        {
            // Map59 refreshes living allies before Galam. Only the sealing reset revives Sarah.
            bool heal = recovery == Recovery.All || (recovery == Recovery.Living && before.Hp > 0);
            var hp = heal ? before.Progress!.MaxHp : before.Hp;
            var mp = heal ? before.Progress!.MaxMp : before.Mp;
            var expected = (hp, mp, before.Status, before.Exp, before.Kills, before.Defeats, before.Progress);
            BattleSourceLoadout? loadout;
            if (field is null)
            {
                var a = state.Battle.GetActor(before.Actor);
                Assert.Equal(expected, (a.Hp, a.Mp, a.Status, a.Exp, a.Kills, a.Defeats, a.Progress));
                loadout = a.SourceLoadout;
            }
            else
            {
                var a = field.Actors.Single(a => a.Actor == before.Actor);
                Assert.Equal(expected, (a.Hp, a.Mp, a.Status, a.Exp, a.Kills, a.Defeats, a.Progress));
                loadout = a.SourceLoadout;
            }
            Assert.Equal(before.SourceLoadout!.Items, loadout!.Items);
            Assert.Equal(before.SourceLoadout.Spells, loadout.Spells);
        }
    }

    private static void At(GameSession s, int map, int x, int y)
    {
        var field = s.Current.Exploration!;
        Assert.Equal((new MapId($"map-{map}"), new MapPosition(x, y)), (field.Map, field.PlayerEntity.Position));
    }

    private static void VisitAstral(GameSession s)
    {
        Walk(s, West, 2);
        At(s, 3, 3, 3);
        Walk(s, East);
        Walk(s, South, 5); // Open the house door.
        Walk(s, East, 2);
        Walk(s, South, 5);
        Walk(s, East, 20);
        Walk(s, South);
        Walk(s, East, 3);
        Walk(s, South);
        Walk(s, East, 3);
        Walk(s, South);
        Walk(s, East, 8);
        Walk(s, North, 3);
        Walk(s, East);
        At(s, 3, 41, 14);
        Walk(s, North, 3); // Enter the school.
        Walk(s, East);
        Walk(s, North);
        At(s, 3, 42, 10);
        var astral = new EntityRef("entity-138");
        Assert.Equal(astral, s.QueryExplorationInteraction());
        Accept(s, new Interact(astral));
        Yes(s, 3933);
    }

    private static void VisitChamber(GameSession s)
    {
        Walk(s, South);
        Walk(s, West, 2);
        Walk(s, North);
        Walk(s, West, 2);
        Walk(s, South, 3);
        Walk(s, West, 5);
        Walk(s, North, 6);
        Walk(s, East, 3);
        At(s, 20, 23, 37);
        Walk(s, South, 2);
        Walk(s, East, 4);
        Walk(s, North, 3);
        Walk(s, West, 2);
        At(s, 20, 25, 50);
        Walk(s, South);
        Walk(s, East, 2);
        Walk(s, South, 2);
        Walk(s, West, 8);
        At(s, 20, 19, 53);
    }

    private static void Yes(GameSession s, int prompt)
    {
        Complete(s, until: x => x.Story.Wait is ChoiceWait);
        Assert.Equal(prompt, Assert.IsType<OpenTextWindow>(s.Current.Story.TextWindow).Text);
        var token = s.Current.Story.Wait!.Token;
        Accept(s, new ChoiceHeldInput(token, false));
        Complete(s, until: x => x.CanWaitForChoice);
        Accept(s, new PollChoice(token, ChoiceInput.ConfirmC));
    }

    private static void PictureAndCredits(GameSession s)
    {
        Complete(s, until: x => x.Story.Wait is EndingKissWait);
        var picture = Assert.IsType<EndingKissWait>(s.Current.Story.Wait);
        Assert.Equal(EndingKissPhase.AwaitMount, picture.Phase);
        Accept(s, new CompletePresentation(picture.Token, PresentationCueKind.EndingKiss));
        Complete(s, until: x => x.Story.Wait is EndingKissWait { Phase: EndingKissPhase.AwaitRemoval });
        var last = Assert.IsType<EndingKissWait>(s.Current.Story.Wait);
        Assert.Equal((EndingKissPhase.AwaitRemoval, 64), (last.Phase, last.FillPass));
        Accept(s, new CompletePresentation(last.Token, PresentationCueKind.EndingKiss));

        var joined = s.Current.Story.PartyLists!.Joined;
        Assert.Equal(Joined, joined);
        var caller = Assert.Single(s.Current.Story.Callers);
        Assert.Equal(new ProgramLocation("map20-21f-zoneevent0", 8), caller);
        var mount = Assert.IsType<EndingCreditsWait>(s.Current.Story.Wait);
        Assert.Equal(EndingCreditsPhase.AwaitMount, mount.Phase);
        Accept(s, new CompletePresentation(mount.Token, PresentationCueKind.EndingCredits));
        var seen = new List<int>();
        Complete(s, until: x =>
        {
            var roll = Assert.IsType<EndingCreditsWait>(x.Story.Wait);
            if (roll.Portrait is { } portrait && roll.MemberIndex == seen.Count)
                seen.Add(portrait.Member);
            return !roll.Running;
        });
        var end = Assert.IsType<EndingCreditsWait>(s.Current.Story.Wait);
        Assert.Equal((EndingCreditsPhase.AwaitRemoval, 222), (end.Phase, end.StaffCursor));
        Assert.Equal(joined, end.Members.Select(m => m.Member));
        Assert.Equal(joined, seen);
        Accept(s, new CompletePresentation(end.Token, PresentationCueKind.EndingCredits));
        Assert.Equal(new ProgramLocation("playintroorendcutscene-end", 1), s.Current.Story.Cursor);
        Assert.Equal(caller with { Instruction = 9 }, Assert.Single(s.Current.Story.Callers));
        Assert.Equal("MUSIC_PIANO_THEME", s.Current.Story.Music!.Cue);
        Assert.False(s.Current.CanWaitAtInput);
    }
}
