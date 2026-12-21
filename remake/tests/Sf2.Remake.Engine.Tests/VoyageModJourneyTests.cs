using System.Text.Json;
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
using static Sf2.Remake.Engine.Tests.Battle32ContentTests;

namespace Sf2.Remake.Engine.Tests;

public sealed class VoyageModJourneyTests
{
    internal const string Media = "SF2_PRIVATE_VOYAGE_MEDIA";
    private const string Campaign = "campaign-ending-epilogue-caravan-icons-v1";

    [PrivateInputFact(Media)]
    public void OriginalWithKiwi() => Sail(false, true);

    [PrivateInputFact(Media)]
    public void OriginalWithoutKiwi() => Sail(false, false);

    [PrivateInputFact(Media)]
    public void ContinuousWithKiwi() => Sail(true, true);

    [PrivateInputFact(Media)]
    public void ContinuousWithoutKiwi() => Sail(true, false);

    internal static (ExplorationReadAccepted World, DisplayCatalog Catalog) Read(bool enabled, string mediaVariable = Media)
    {
        var media = PrivateInputFactAttribute.RequireInput(mediaVariable);
        media = Directory.ResolveLinkTarget(media, true)?.FullName ?? media;
        string Input(string key) => PrivateInputFactAttribute.RequireInput("SF2_PRIVATE_" + key);
        var world = Input("EXPLORATION_CONTENT");
        const string hd = "campaign-ending-hd-v1";
        string role = Path.GetFileName(Path.GetDirectoryName(world)) == hd ? hd : Campaign;
        var pins = JsonElement.Parse(File.ReadAllBytes(Path.Combine(media, "reviews", role, "pins.json")));
        var selection = new FrozenCampaignSelection(world, world, pins.GetProperty("baseSha256").GetString()!,
            Path.Combine(media, "mods", "continuous-voyage-4"), pins.GetProperty("modSha256").GetString()!,
            enabled ? [new("continuous-voyage", 4)] : []);
        var source = new OpeningNewGameReader(world, Input("BATTLE01_DATA"), Input("BATTLE01_SCENE"),
            Input("BATTLE01_TERRAIN"), Input("STATIC_DATA"), Input("ENEMY_DATA"), Input("ENEMY_GOLD"),
            123, 456, Input("BATTLE_SCENE_CONTENT"), selection);
        var read = source.Read();
        Assert.True(read is ExplorationReadAccepted, (read as ScenarioReadRejected)?.Failure.ToString());
        var admitted = (ExplorationReadAccepted)read;
        var identity = admitted.Definition.Exploration!.Provenance!.Composition;
        Assert.NotNull(identity);
        Assert.Equal(Campaign, identity.Base);
        if (enabled)
        {
            var mod = Assert.Single(identity.Mods);
            Assert.Equal(("continuous-voyage", 4), (mod.Id, mod.Version));
            Assert.Equal(pins.GetProperty("modSha256").GetString(), mod.Sha256, ignoreCase: true);
        }
        else Assert.Empty(identity.Mods);
        var path = PrivateInputFactAttribute.RequireInput("SF2_DISPLAY_CATALOG");
        var catalog = DisplayCatalogReader.Read(File.ReadAllBytes(path), admitted.Definition);
        Assert.Null(catalog.Error);
        Assert.Empty(catalog.Catalog!.Diagnostics);
        return (admitted, catalog.Catalog);
    }

    private static GameSession Dock(ExplorationReadAccepted admitted, int[] members)
    {
        var map = admitted.Definition.Exploration!.Maps[new("map-44")];
        // Keep New Game provenance for settled saves. CampaignStart marks its party as Controlled.
        var party = admitted.Start.Party;
        // Sarah enters wounded, out of MP, silenced and poisoned.
        var carried = party.WithActiveAllies(members.Select(i => new ActorRef($"ally-{i}")))
            .WithResources(party.Actors.Select(a => a.Actor.Value == "ally-1"
                ? a with { Hp = 1, Mp = 0, Status = 0x102, Exp = 37 } : a), 1778);
        var start = new ExplorationStartInput(map.Map, new("entity-0"), new(12, 14), 1, 32,
            [.. members, .. members.Select(i => i + 32), 74, 80, 385, 507, 622, 623, 624, 640], carried,
            display: new(3, map.BasePalette!, map.BasePalette!, FullFadeVisibility.BaseRestored),
            textSettings: new(2, 0, 0), stepCounter: 0, egressMap: new("map-16"));
        var outcome = GameSession.Start(admitted.Definition, start);
        Assert.True(outcome is SessionStarted, (outcome as SessionStartFailed)?.Failure.ToString());
        var started = (SessionStarted)outcome;
        Assert.Null(started.Result.Failure);
        Complete(started.Session);
        return started.Session;
    }

    private static void Sail(bool enabled, bool kiwi)
    {
        var (admitted, _) = Read(enabled);
        int[] members = Enumerable.Range(0, kiwi ? 7 : 6).ToArray();
        var s = Dock(admitted, members);
        Walk(s, ExplorationDirection.West);
        var dock = s.Current.Exploration!;
        Assert.Equal("ms-map44-flag507", dock.Definition.Body.Setup!.Value);
        Assert.Equal(new MapPosition(11, 14), dock.PlayerEntity.Position);
        Assert.Equal(new[] { 1, 2, 3 }, new[] { 31, 30, 159 }.Select(id => dock.Aliases[new($"entity-{id}")]));
        var flags = s.Current.Story.Flags;
        var save = s.CaptureFieldSnapshot(s.Current.SessionId, s.Current.Revision);
        Assert.Null(save.Error);
        Assert.Equal(admitted.Definition.Exploration!.Provenance!.Composition, save.Data!.Snapshot.Compatibility.Composition);

        foreach (bool? answer in new bool?[] { false, null })
        {
            Answer(s, answer);
            Complete(s);
            Assert.Equal(flags, s.Current.Story.Flags);
            Assert.Equal(dock.Party.Actors, s.Current.Exploration!.Party.Actors);
            Assert.Equal(dock.PlayerEntity.Position, s.Current.Exploration.PlayerEntity.Position);
        }
        Answer(s, true);
        Cross(s, enabled, kiwi);

        var hold = s.Current.Exploration!;
        Assert.Equal("map-14", hold.Map.Value);
        Assert.Equal(new MapPosition(40, 8), hold.PlayerEntity.Position);
        Assert.Equal(2, hold.PlayerEntity.Motion.Facing);
        var kiwiRef = new EntityRef("entity-6");
        Assert.Equal(kiwi, Assert.Single(hold.AllEntities, e => e.Entity == kiwiRef).Visible);
        Assert.Equal(kiwi, hold.Aliases.ContainsKey(kiwiRef));
        Assert.DoesNotContain(hold.AllEntities, e => e.Follower is not null);
        Assert.Equal(flags.Except([74, 640]).Append(700), s.Current.Story.Flags);
        Assert.Equal(members, s.Current.Story.PartyLists!.Joined);
        Assert.Equal(members, s.Current.Story.PartyLists.Active);
        Assert.Equal(dock.Party.ActiveAllies, hold.Party.ActiveAllies);
        Assert.Equal(dock.Party.Gold, hold.Party.Gold);
        Assert.Equal(dock.Party.ItemCustody!.Depot, hold.Party.ItemCustody!.Depot);
        Assert.Equal(dock.Party.ItemCustody.Deals, hold.Party.ItemCustody.Deals);
        Assert.Equal(dock.Party.ItemCustody.OnceFlags, hold.Party.ItemCustody.OnceFlags);
        // The full initialized records include packed inventory and equipment. Only poison and earned EXP carry over here.
        Assert.Equal(admitted.Start.Party.Actors.Select(a => a.Actor.Value == "ally-1"
            ? a with { Status = 2, Exp = 37 } : a), hold.Party.Actors);

        var resumed = ColdRestore(s);
        Walk(resumed, ExplorationDirection.South);
        Assert.Equal(new MapPosition(40, 9), resumed.Current.Exploration!.PlayerEntity.Position);
        Walk(resumed, ExplorationDirection.North);
        Walk(resumed, ExplorationDirection.East);
        Walk(resumed, ExplorationDirection.North, 3);
        Walk(resumed, ExplorationDirection.East, 3);
        Accept(resumed, new Move(ExplorationDirection.East));
        Complete(resumed, until: c => c.Story.Wait is ChoiceWait);
        Assert.Equal(new MapPosition(45, 5), resumed.Current.Exploration!.PlayerEntity.Position);
        Assert.Equal(2261, Assert.IsType<OpenTextWindow>(resumed.Current.Story.TextWindow).Text);
        Assert.DoesNotContain(89, resumed.Current.Story.Flags);
    }

    private static void Answer(GameSession s, bool? yes)
    {
        var captain = new EntityRef("entity-138");
        Assert.Equal(captain, s.QueryExplorationInteraction());
        Accept(s, new Interact(captain));
        Complete(s, until: c => c.Story.Wait is ChoiceWait);
        var token = s.Current.Story.Wait!.Token;
        Assert.Equal(new ProgramLocation("map44-1fb-entityevent7", 7), s.Current.Story.Cursor);
        Accept(s, new ChoiceHeldInput(token, false));
        Complete(s, until: c => c.CanWaitForChoice);
        Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
        if (yes == false) Accept(s, new PollChoice(token, ChoiceInput.Right));
        Accept(s, new PollChoice(token, yes is null ? ChoiceInput.Cancel : ChoiceInput.ConfirmC));
    }

    private static void Cross(GameSession s, bool enabled, bool kiwi)
    {
        Complete(s, until: c => c.Story.Wait is not ChoiceWait);
        Assert.Equal(enabled ? "grans-to-parmecia" : "cs-54578", s.Current.Story.Cursor!.Value.Program);
        Assert.Equal(new ProgramLocation("map44-1fb-entityevent7", 9), Assert.Single(s.Current.Story.Callers));
        Complete(s, until: c => c.Exploration!.Map.Value != "map-44");
        Assert.Equal(enabled ? "voyage-sea" : "map-66", s.Current.Exploration!.Map.Value);
        Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);

        Complete(s, until: c => c.Story.Wait is FieldTextWait { Text: 2220 });
        Assert.Equal(enabled ? "voyage-sea" : "map-73", s.Current.Exploration!.Map.Value);
        Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
        if (enabled) Assert.Null(s.Current.Story.Warp);
        else
        {
            Assert.True(s.Current.Story.Warp is { Map.Value: "map-73", Position: { X: 26, Y: 13 }, Facing: 0 });
            Assert.Equal("cs-503a6", s.Current.Story.Cursor!.Value.Program);
            Assert.Equal(new ProgramLocation("ms-map73-initfunction", 2), Assert.Single(s.Current.Story.Callers));
        }
        // Observe each actual window once, including the jump over the optional exchange.
        var speakers = new List<(int Text, string? Speaker)>();
        Complete(s, until: c =>
        {
            if (c.Story.TextWindow is OpenTextWindow { Text: >= 2220 and <= 2229 } w &&
                (speakers.Count == 0 || speakers[^1].Text != w.Text))
                speakers.Add((w.Text, w.Speaker?.Value));
            return c.Exploration!.Map.Value == "map-14";
        });
        (int, string?)[] exchange = kiwi
            ? [(2221, "entity-6"), (2222, "entity-1"), (2223, "entity-6"), (2224, "entity-1"),
               (2225, "entity-6"), (2226, "entity-1"), (2227, "entity-128"), (2228, "entity-130")]
            : [];
        Assert.Equal([(2220, "entity-1"), .. exchange, (2229, "entity-128")], speakers);
        Assert.DoesNotContain(700, s.Current.Story.Flags);
        Assert.Equal("field-snapshot-busy", s.QueryFieldSnapshot().Error);
        Complete(s, until: c => c.Story.Wait is FieldTextWait { Text: 2254 });
        Assert.Equal("cs-50624", s.Current.Story.Cursor!.Value.Program);
        Assert.DoesNotContain(700, s.Current.Story.Flags);
        Complete(s);
    }
}
