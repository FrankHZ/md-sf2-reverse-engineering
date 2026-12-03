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

public sealed class ForceSwordRouteTests
{
    private const string Bundle = "SF2_PRIVATE_FORCE_SWORD_ROUTE";
    private static readonly MapId SouthGrans = new("map-66"), Head = new("map-41"), Shrine = new("map-42");
    private static readonly Lazy<(ExplorationReadAccepted World, DisplayCatalog Catalog)> Candidate = new(() =>
    {
        var root = PrivateInputFactAttribute.RequireInput(Bundle);
        string Input(string key) => Path.Combine(root, "opening-inputs", $"SF2_PRIVATE_{key}.json");
        var read = new OpeningNewGameReader(Path.Combine(root, "world.json"), Input("BATTLE01_DATA"),
            Input("BATTLE01_SCENE"), Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"),
            Input("ENEMY_GOLD"), 123, 456, Path.Combine(root, "main-scenes.json")).Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var world = (ExplorationReadAccepted)read;
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(Path.Combine(root, "world.zh-CN.json")), world.Definition);
        Assert.Null(catalog.Error);
        return (world, catalog.Catalog!);
    });

    private static GameSession At(MapId map, int x, int y, byte facing, int[]? extra = null, BattleStartInput? party = null)
    {
        var world = Candidate.Value.World;
        var palette = world.Definition.Exploration!.Maps[map].BasePalette!;
        var start = new ExplorationStartInput(map, new("entity-0"), new(x, y), facing, 32,
            [0, 7, 32, 39, 67, 70, 80, .. extra ?? []], party ?? world.Start.Party,
            display: new(3, palette, palette, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-38"));
        var started = Assert.IsType<SessionStarted>(GameSession.Start(world.Definition, start));
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        return started.Session;
    }

    private static void Step(GameSession session, ExplorationDirection direction, MapId map, int x, int y, int facing)
    {
        Accept(session, new Move(direction));
        Complete(session);
        var field = session.Current.Exploration!;
        Assert.Equal((map, new MapPosition(x, y), (byte)facing), (field.Map, field.PlayerEntity.Position, field.PlayerEntity.Motion.Facing));
    }

    private static DisplayResult Line(GameSession session, int id)
    {
        Complete(session, until: s => s.Story.Wait is FieldTextWait wait && wait.Text == id);
        var text = Assert.IsType<FieldTextWait>(session.Current.Story.Wait);
        var rendered = Candidate.Value.Catalog.Resolve(text, session.Definition.Exploration!, reflow: true);
        Assert.Equal("zh-CN", rendered.EffectiveLocale);
        Assert.Null(rendered.Reason);
        Assert.Empty(rendered.NameDiagnostics ?? []);
        Assert.Contains(rendered.Text, c => c is >= '\u3400' and <= '\u9fff');
        return rendered;
    }

    private static void Sound(GameSession session, string expectedMusic, int command, int expectedTimer)
    {
        Complete(session, until: s => s.Story.Wait is PresentationWait { Cue.Kind: PresentationCueKind.Sound });
        var cue = Assert.IsType<PresentationWait>(session.Current.Story.Wait).Cue;
        var story = session.Current.Story;
        var field = session.Current.Exploration!;
        var visuals = session.Definition.Exploration!.Visuals!;
        var context = ExplorationViewContext.Resolve(field, story.LogicalView);
        var areaMusic = visuals.Maps[field.Map].Music[context.Area].Field;
        var music = story.Music?.Cue ?? ExplorationAudio.SelectCue(visuals.Audio, areaMusic, null);
        Assert.Equal(expectedMusic, music);
        string selected = ExplorationAudio.SelectCue(visuals.Audio, command, visuals.Audio[music].TimerB);
        var binding = visuals.Audio[selected];
        Assert.True(selected == cue.Resource || selected == $"{cue.Resource}_TIMER_{binding.TimerB:X2}",
            $"requested {cue.Resource}, selected {selected}");
        Assert.Equal((command, expectedTimer), (binding.Command, binding.TimerB));
        Assert.True(binding.SampleFrames > 0);
        Accept(session, new CompletePresentation(session.Current.Story.Wait!.Token, cue.Kind));
    }

    private static void Copied(GameSession session, int sx, int sy, int width, int height, int dx, int dy)
    {
        var field = session.Current.Exploration!;
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
                Assert.Equal(field.Definition.Layout[sx + x, sy + y], field.Layout[dx + x, dy + y]);
    }

    private static int Swords(GameSession s) => s.Current.Exploration!.Party.Actors.Sum(a =>
        a.SourceLoadout?.Items.Count(i => (i & 127) == 67) ?? 0);

    [PrivateInputFact(Bundle)]
    public void SouthernEntranceAndShrineDoorAllowWalkingBothWays()
    {
        var session = At(SouthGrans, 33, 44, 1);
        Step(session, North, Head, 23, 14, 1);
        for (int y = 13; y >= 5; y--) Step(session, North, Head, 23, y, 1);
        Step(session, North, Shrine, 7, 14, 1);
        Step(session, South, Head, 23, 5, 3);
        Step(session, South, Head, 23, 6, 3);
    }

    [PrivateInputFact(Bundle)]
    public void ThePartyCarriesTheExtractedSwordIntoTheHeadOpeningAndLemonsJoin()
    {
        var s = At(Shrine, 19, 20, 3, [999]);
        Accept(s, new Move(South));
        foreach (int id in new[] { 3337, 3338, 3339 }) Line(s, id);
        Sound(s, "MUSIC_INTRO", 116, 0xBD);
        Line(s, 3340);
        Assert.DoesNotContain(901, s.Current.Story.Flags);
        Copied(s, 33, 1, 1, 1, 26, 18);
        // The attraction only copies the passage. A fresh load with F901 also copies the entrance.
        var live = s.Current.Exploration!;
        Assert.NotEqual(live.Definition.Layout[4, 35], live.Layout[4, 3]);
        Assert.Equal(live.Definition.Layout[4, 3], live.Layout[4, 3]);
        Complete(s);
        Assert.Contains(901, s.Current.Story.Flags);
        Assert.DoesNotContain(902, s.Current.Story.Flags);
        Assert.Equal(new MapPosition(26, 19), s.Current.Exploration!.PlayerEntity.Position);
        Step(s, North, Shrine, 39, 8, 1);
        for (int y = 7; y >= 3; y--) Step(s, North, Shrine, 39, y, 1);
        Accept(s, new Search(false));
        Line(s, 3334);
        Complete(s);
        Assert.Equal(0, Swords(s));
        Assert.DoesNotContain(902, s.Current.Story.Flags);

        var recipient = Extract(s);
        Accept(s, new Search());
        Line(s, 424);
        Line(s, 434);
        Complete(s);
        Assert.Equal(1, Swords(s));
        Step(s, South, Shrine, 39, 4, 3);
        // Ordinary Give makes a different joined member the selected carrier.
        var holder = new ActorRef("ally-7");
        var sword = Assert.Single(s.QueryFieldActions(recipient).Items, i => i.Word == 67);
        Accept(s, new FieldGive(recipient, sword.Slot, sword.Word, holder));
        var carried = s.Current.Exploration!.Party;
        // Carry the very same party into a local head approach. Keep F902 and F539 clear here
        // so that only the selected held item and the head's own guard authorize this use.
        var head = At(Head, 6, 9, 0, [508], carried);
        Step(head, North, Head, 6, 8, 1);
        Accept(head, new Search(false));
        Line(head, 3511);
        Complete(head);
        Accept(head, new Search());
        Line(head, 3512);
        Complete(head);
        var selected = Assert.Single(head.QueryFieldActions(holder).Items, i => i.Word == 67);
        Accept(head, new FieldUseItem(holder, selected.Slot, selected.Word));
        for (int i = 0; i < 6; i++) Sound(head, "MUSIC_WITCH", 93, 0xC1);
        Copied(head, 13, 6, 3, 5, 5, 4);
        Assert.DoesNotContain(930, head.Current.Story.Flags);
        Sound(head, "MUSIC_WITCH", 114, 0xCB);
        Sound(head, "MUSIC_WITCH", 93, 0xC1);
        Sound(head, "MUSIC_WITCH", 114, 0xCB);
        Sound(head, "MUSIC_WITCH", 93, 0xC1);
        for (int id = 3513; id <= 3521; id++)
        {
            Line(head, id);
            Assert.Contains(930, head.Current.Story.Flags);
            Assert.DoesNotContain(28, head.Current.Story.Flags);
            Assert.DoesNotContain(71, head.Current.Story.Flags);
        }
        Copied(head, 13, 0, 3, 5, 5, 4);
        Sound(head, "MUSIC_JOIN", 19, 0xC0);
        var join = Line(head, 446);
        var names = Assert.IsType<FieldTextWait>(head.Current.Story.Wait).DisplayNames!;
        Assert.Contains(names, n => n.Member == 28 && n.ClassId is null);
        Assert.Contains(names, n => n.ClassId == 31);
        Assert.Contains(Candidate.Value.Catalog.ResolveName("name.ally", 28, "LEMON").Text, join.Text);
        Assert.Contains(Candidate.Value.Catalog.ResolveName("name.class", 31, "RDBN").Text, join.Text);
        Assert.Contains(28, head.Current.Story.PartyLists!.Joined);
        Assert.DoesNotContain(28, head.Current.Story.PartyLists.Active);
        Line(head, 3522);
        Assert.Contains(28, head.Current.Story.Flags);
        Assert.Contains(60, head.Current.Story.Flags);
        Assert.DoesNotContain(71, head.Current.Story.Flags);
        Complete(head);
        Assert.Contains(71, head.Current.Story.Flags);
        Assert.Equal(1, Swords(head));
        Assert.Contains((ushort)67, head.Current.Exploration!.Party.Actors.Single(a => a.Actor == holder).SourceLoadout!.Items);
        Step(head, West, Head, 5, 8, 2);
        Step(head, East, Head, 6, 8, 0);
        for (int y = 9; y <= 14; y++) Step(head, South, Head, 6, y, 3);
        Step(head, South, SouthGrans, 36, 28, 3);
        Step(head, West, Head, 6, 14, 1);
        Copied(head, 13, 0, 3, 5, 5, 4);
        Assert.Single(head.QueryPartyDetails()!.Members, member => member.Carried.Actor == new ActorRef("ally-28"));
        Assert.Equal(1, Swords(head));
    }

    private static ActorRef Extract(GameSession s)
    {
        Accept(s, new Search());
        Complete(s, until: state => state.Story.Wait is MandatoryItemWait);
        var receipt = Assert.IsType<MandatoryItemWait>(s.Current.Story.Wait);
        Assert.Equal((67, MandatoryItemPhase.Result, true), ((int)receipt.Item, receipt.Phase, receipt.Received));
        Assert.Equal(1, Swords(s));
        Assert.DoesNotContain(902, s.Current.Story.Flags);
        Copied(s, 33, 2, 1, 1, 39, 2);
        Accept(s, new Acknowledge(receipt.Token));
        Sound(s, "MUSIC_SHRINE", 116, 0xBD);
        Line(s, 3335);
        Line(s, 3336);
        Assert.DoesNotContain(902, s.Current.Story.Flags);
        Copied(s, 0, 32, 7, 6, 0, 0);
        Complete(s);
        Assert.Contains(902, s.Current.Story.Flags);
        return receipt.Member!.Value;
    }

    [PrivateInputFact(Bundle)]
    public void IndependentExtractionAndHeldFlagsRespectCustodyAndReentry()
    {
        var s = At(Shrine, 39, 3, 1);
        var holder = Extract(s);
        Assert.DoesNotContain(901, s.Current.Story.Flags);
        var party = s.Current.Exploration!.Party;
        var reload = At(Shrine, 39, 3, 1, [902], party);
        Copied(reload, 33, 2, 1, 1, 39, 2);
        var field = reload.Current.Exploration!;
        Assert.NotEqual(field.Definition.Layout[4, 35], field.Layout[4, 3]);
        Assert.Equal(field.Definition.Layout[4, 3], field.Layout[4, 3]);
        var firstCopy = At(Shrine, 19, 20, 3, [901, 999]);
        Copied(firstCopy, 0, 32, 7, 6, 0, 0);
        Step(firstCopy, South, Shrine, 19, 21, 3);
        Assert.DoesNotContain(902, firstCopy.Current.Story.Flags);
        var wrong = At(Head, 6, 8, 3, [28], party);
        var slot = Assert.Single(wrong.QueryFieldActions(holder).Items, i => i.Word == 67);
        var use = new FieldUseItem(holder, slot.Slot, slot.Word);
        Assert.Contains(Accept(wrong, use).Observations, o => o.Kind == "field-no-effect");
        Assert.DoesNotContain(930, wrong.Current.Story.Flags);
        Step(wrong, South, Head, 6, 9, 3);
        Step(wrong, North, Head, 6, 8, 1);
        Accept(wrong, use);
        var lines = new List<(int, int?)>();
        Complete(wrong, lines);
        Assert.Empty(lines);
        Assert.Contains(930, wrong.Current.Story.Flags);
        Assert.DoesNotContain(71, wrong.Current.Story.Flags);
        // F508 loads the Map66 block bearing the warp marker; the warp row has no flag gate.
        var early = At(SouthGrans, 36, 28, 2, [930], party);
        Step(early, West, SouthGrans, 35, 28, 2);
        var reopened = At(SouthGrans, 36, 28, 2, [508, 930], party);
        Step(reopened, West, Head, 6, 14, 1);
        Copied(reopened, 13, 0, 3, 5, 5, 4);
        Assert.DoesNotContain(28, reopened.Current.Story.Flags);
        Assert.DoesNotContain(71, reopened.Current.Story.Flags);
        Step(reopened, North, Head, 6, 13, 1);
    }
}
