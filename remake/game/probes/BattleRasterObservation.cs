using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using Godot;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Content.Scenarios;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.GodotAdapter.Battles;
using Sf2.Remake.GodotAdapter.Input;

namespace Sf2.Remake.GodotAdapter.Probes;

public partial class BattleRasterObservation : Node
{
    private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;

    public override void _Ready()
    {
        try
        {
            if (OS.GetCmdlineUserArgs().Contains("--region-board"))
            {
                ObserveRegionBoard();
                GD.Print("REGION-BOARD-OBSERVATION PASS");
            }
            else
            {
                Observe(OS.GetCmdlineUserArgs().Contains("--native-scenery"));
                GD.Print("BATTLE-RASTER-OBSERVATION PASS");
            }
            GetTree().Quit();
        }
        catch (Exception error) { GD.PushError(error.ToString()); GetTree().Quit(1); }
    }

    private void Observe(bool nativeScenery)
    {
        var path = ProjectSettings.GlobalizePath("res://../content/authored/early-ranged.json");
        var authored = (ScenarioReadAccepted)new AuthoredScenarioPackageReader(path).Read();
        var originals = new Dictionary<string, ExplorationRaster>();
        var variants = new Dictionary<string, ExplorationRaster>();
        void Add(string key, int width, int height, int density = 0)
        {
            originals.Add(key, Raster(width, height, Colors.Red));
            if (density > 0)
                variants.Add(key, Raster(width * density, height * density, Colors.Blue, density));
        }

        Add("body/idle", 96, 96, 4);
        Add("body/strike", 192, 192, 2);
        int sceneryDensity = nativeScenery ? 1 : 2;
        Add("foe/idle", 128 * sceneryDensity, 96 * sceneryDensity, 2);
        Add("foe/strike", 128 * sceneryDensity, 96 * sceneryDensity);
        Add("weapon/idle", 64, 64, 4);
        Add("weapon/strike", 128, 128, 2);
        Add("backdrop", 256 * sceneryDensity, 96 * sceneryDensity, 2);
        Add("ground", 96 * sceneryDensity, 32 * sceneryDensity, 2);
        string[] exits = ["exit/down", "exit/side", "exit/up"];
        foreach (string exit in exits) Add(exit, 48, 24, 4);

        var idle = new BattleSceneWeaponFrame(0, 1, 4, 8);
        var strike = new BattleSceneWeaponFrame(49, 2, 7, 12);
        var sequences = new Dictionary<string, BattleSceneAnimation>
        {
            ["idle"] = new(0, 0, 0, false, idle, [new(0, 6, 0, 0, idle)]),
            ["attack"] = new(1, 0, 0, false, null, [new(0, 6, 0, 0, idle), new(1, 12, 3, 0, strike)]),
            ["dodge"] = new(2, 0, 0, false, null, [new(0, 6, 0, 0, null)]),
        };
        var lance = new BattleSceneActorVisual(0, 0, 72, ["body/idle", "body/strike"], ["weapon/idle", "weapon/strike"], sequences);
        var sentry = new BattleSceneActorVisual(1, 1, null, ["foe/idle", "foe/strike"], [],
            sequences.ToDictionary(row => row.Key, row => row.Value with
            { IdleWeapon = null, Frames = row.Value.Frames.Select(frame => frame with { Weapon = null }).ToArray() }));
        var content = new BattleSceneDefinition(authored.Start.Encounter, "backdrop", "ground", originals,
            new Dictionary<BattleClassRule, BattleSceneActorVisual> { [BattleClassRule.UnpromotedKnight] = lance },
            new Dictionary<ActorRef, BattleSceneActorVisual> { [new("sentinel")] = sentry },
            new Dictionary<int, string>(), [],
            FieldDeath: new(new Dictionary<int, int>(), new Dictionary<ActorRef, int>(), exits),
            HdRasters: variants);
        var definition = (ScenarioDefinition)Activator.CreateInstance(typeof(ScenarioDefinition), Private, null,
            ["battle-raster-observation", authored.Definition.Encounters.Values, null, null, content, null, null, null,
                BattleStartOrigin.Controlled], null)!;
        var session = ((SessionStarted)GameSession.Start(definition, authored.Start)).Session;
        var settings = new InputSettings { FormatVersion = 1, TextMode = "instant", ReducedFlash = true };
        var input = new GameInput(settings);
        var owner = new Control();
        AddChild(owner);
        var view = new BattleSceneView { PresentationRoot = owner };
        owner.AddChild(view);
        view.Configure(session, input, null);
        view.Present();
        ObserveEmptyPreparation(view, content, originals, variants, settings, session);

        Submit(session, new Confirm());
        Submit(session, new ChooseAction(SessionAction.PhysicalAttack));
        Submit(session, new SelectTarget(new("sentinel")));
        Submit(session, new Confirm());
        view.Present();
        Check(view.Error is null, view.Error ?? "");
        var ally = view.GetNode<Sprite2D>("SceneCanvas/Ally");
        var foe = view.GetNode<Sprite2D>("SceneCanvas/Enemy");
        var weapon = view.GetNode<Sprite2D>("SceneCanvas/Weapon");
        var clip = view.GetNode<Control>("SceneCanvas/BackdropClip");
        var background = clip.GetNode<Sprite2D>("Background");
        var wrap = clip.GetNode<Sprite2D>("BackgroundWrap");
        var ground = view.GetNode<Sprite2D>("SceneCanvas/Ground");
        var originalTexture = ally.Texture;
        var action = session.Current.BattleScene;
        Check(action is not null && weapon.Visible && weapon.ZIndex < ally.ZIndex, "ordinary input starts rear weapon scene");

        foreach (string mode in new[] { "original", "hd", "original" })
        {
            view.PrepareGraphics(mode, content);
            settings.GraphicsMode = mode;
            view.PublishGraphics();
            bool hd = mode == "hd";
            Expect(ally, 96, 96, hd ? 4 : 1, "native-size ally footprint");
            Expect(foe, 128, 96, sceneryDensity, "incomplete enemy group falls back as a whole");
            var enemyBounds = foe.Transform * foe.GetRect();
            Check(enemyBounds == new Rect2(16, 48, 128, 96), "enemy canvas retains its authored anchor");
            Expect(weapon, 64, 64, hd ? 4 : 1, "native-size weapon footprint");
            Expect(background, 256, 96, sceneryDensity * (hd ? 2 : 1), "scenery footprint");
            Expect(ground, 96, 32, sceneryDensity * (hd ? 2 : 1), "ground footprint");
            Rect2 first = background.Transform * background.GetRect();
            Rect2 repeat = wrap.Transform * wrap.GetRect();
            Check(background.Texture == wrap.Texture && first.End.X == repeat.Position.X &&
                first.Position.Y == repeat.Position.Y && first.Size == repeat.Size, "adjacent scenery rectangles");
            Check(clip.ClipContents && clip.Size == new Vector2(256, 224) && clip.Position == Vector2.Zero &&
                ground.GetParent() == clip.GetParent(), "clip confines only the backdrop to the logical canvas");
            Check(ReferenceEquals(session.Current.BattleScene, action), "mode publish leaves the wait token and state");
        }
        owner.RemoveChild(view);
        owner.AddChild(view);
        Check(ally.Texture == originalTexture && originalTexture.GetWidth() == 96, "borrow survives mode switch and reparent");

        variants["foe/strike"] = BrokenPng(256 * sceneryDensity, 192 * sceneryDensity);
        RejectHd("raster-decode");
        variants.Remove("foe/strike");
        originals.Add(AtlasEffectView.Resources[0], originals["body/idle"]);
        RejectHd("atlas-original-group-incomplete");
        originals.Remove(AtlasEffectView.Resources[0]);

        void RejectHd(string failure)
        {
            try
            {
                view.PrepareGraphics("hd", content);
                throw new Exception($"active scene expected {failure}");
            }
            catch (InvalidOperationException error) when (error.Message == failure)
            {
                Check(settings.GraphicsMode == "original" && ally.Texture == originalTexture &&
                    ReferenceEquals(session.Current.BattleScene, action) && session.Current.BattleScene?.Token == action!.Token,
                    "failed prepare keeps mode, binding and pending wait");
            }
        }

        for (int step = 0; session.Current.BattleScene is { } state; step++)
        {
            Check(step < 40, "physical close-up completes");
            if (state.Phase == BattleScenePhase.ActionAnimation)
            {
                view.PrepareGraphics("hd", content);
                settings.GraphicsMode = "hd";
                view.PublishGraphics();
                _ = view.Consume(0.06);
                Expect(ally, 96, 96, 4, "double-density ally strike footprint");
                Expect(weapon, 64, 64, 4, "double-density weapon strike footprint");
                Check(weapon.FlipH && weapon.FlipV && weapon.ZIndex > ally.ZIndex, "front weapon and both flip bits");
                settings.GraphicsMode = "original";
                view.PublishGraphics();
                Expect(weapon, 64, 64, 2, "original double-density weapon footprint");
            }
            Submit(session, state.RequiresAcknowledgement ? new Acknowledge(state.Token) :
                new CompletePresentation(state.Token, state.CompletionKind));
            view.Present();
            Check(view.Error is null, view.Error ?? "");
        }
        Check(ally.Texture is null && weapon.Texture is null, "return retires close-up borrowers");

        var map = new BattleMapViewport();
        owner.AddChild(map);
        typeof(BattleMapViewport).GetField("_sceneContent", Private)!.SetValue(map, content);
        var assign = typeof(BattleMapViewport).GetMethod("SetSpriteTexture", Private)!;
        var sprite = new Sprite2D();
        foreach (bool hd in new[] { false, true, false })
        {
            map.SelectTerrain(hd ? "hd" : "original");
            assign.Invoke(map, [sprite, 63, 1, 1]);
            int size = hd ? 96 : 24;
            Check(sprite.Texture.GetWidth() == size && sprite.Texture.GetHeight() == size, "exit direction crops one half");
            Check(sprite.Texture.GetWidth() * sprite.Scale.X == Maps.WorldViewportLayout.CellSize, "exit logical footprint");
            using var image = sprite.Texture.GetImage();
            int density = hd ? 4 : 1;
            Check(image.GetPixel(0, 0) == Colors.Transparent && image.GetPixel(density, density) == Colors.Black &&
                image.GetPixel(size - 1, size - 1) == (hd ? Colors.Blue : Colors.Red), "exit crop keeps alpha and opaque black");
        }
        sprite.Free();
        owner.Free();
        ObserveEffectRegions();
    }

    private void ObserveRegionBoard()
    {
        var path = ProjectSettings.GlobalizePath("res://../content/authored/jaro-conversion.json");
        var document = JsonNode.Parse(System.IO.File.ReadAllBytes(path))!;
        var actors = document["start"]!["actors"]!.AsArray();
        actors[0]!["positionOverride"] = new JsonObject { ["x"] = 0, ["y"] = 5 };
        actors[3]!["hp"] = 0; // Unrelated casualty with a retained physical slot.
        ObserveConversion(absent: false);
        actors[3]!["hp"] = 100;
        actors[1]!["hp"] = 0; // Even at zero HP, a copied position still gives a normal projection.
        ObserveConversion(absent: false);
        actors[2]!["hp"] = 0;
        actors[2]!["positionOverride"] = null;
        ObserveConversion(absent: true);
        document["battleStory"]!["programs"]![0]!["instructions"]![1]!["entity"] = "leader";
        ObserveConversion(absent: true, speakerOnly: true);

        void ObserveConversion(bool absent, bool speakerOnly = false)
        {
            var reader = AuthoredScenarioPackageReader.FromDocumentBytes(JsonSerializer.SerializeToUtf8Bytes(document));
            var authored = (ScenarioReadAccepted)reader.Read();
            var started = (SessionStarted)GameSession.Start(authored.Definition, authored.Start);
            var session = started.Session;
            var map = new BattleMapViewport { Size = new(960, 800) };
            var labels = new BattleMapViewport { Size = map.Size };
            AddChild(map);
            AddChild(labels);
            map.Build(session.Current.Battle, RegionSprites(authored), "original");
            labels.Build(session.Current.Battle, authored.Definition, "original");

            var result = started.Result;
            int x = absent ? 4 : 3;
            for (int step = 0; step <= 3; step++)
            {
                Check(result.Failure is null, result.Failure?.Code ?? "");
                var current = result.Snapshot;
                var ally = current.Battle.GetActor(new("ally-jaro"));
                Check(ally.Hp == actors[1]!["hp"]!.GetValue<int>() && (ally.Position is null) == absent &&
                    current.Battle.Visuals!.Resolve(ally.Actor).Appearance.Value == "enemy-jaro", "143 to 23 alias and vitals");
                var projection = BattleSnapshotProjection.Project(result, null, authored.Origin, null);
                foreach (var board in new[] { map, labels })
                {
                    board.Present(projection, current, false, null);
                    board.AdvanceCamera(0.6);
                    var focus = step < 3 && !speakerOnly ? new MapPosition(x, 2) : new MapPosition(0, 5);
                    Check(board.CameraFocus.LastOrDefault() == focus, "region camera and player focus");
                }
                bool requested = step < 3 && (!speakerOnly || step > 0);
                ExpectActor(map, labels, "leader", 0, 5, true);
                ExpectActor(map, labels, "enemy-jaro", x, 2, !absent, absent && requested);
                ExpectActor(map, labels, "ally-jaro", 0, 0, false);
                ExpectActor(map, labels, "sentry", 6, 2, actors[3]!["hp"]!.GetValue<int>() > 0);
                if (step == 0)
                    Check((int)map.GetNode<Sprite2D>("Board/MapSprite_leader").GetMeta("walkingFrame") == 1,
                        "live sprite advances during the camera wait");
                if (step == 3)
                {
                    Check(current.BattleRound is null && current.Selection?.Actor.Value == "leader" &&
                        ally.ActivationWord == 4 && current.Story.CameraEntitySlot is null, "return to player control");
                    break;
                }
                SessionCommand command = current.Story.Wait switch
                {
                    PresentationWait wait when step == 0 => new CompletePresentation(wait.Token, wait.Cue.Kind),
                    DialogueWait dialogue when step > 0 => new Acknowledge(dialogue.Token),
                    _ => throw new InvalidOperationException("expected camera then two dialogue waits"),
                };
                result = session.Submit(new(current.SessionId, current.Revision, null, command));
            }
            map.Free();
            labels.Free();
        }
    }

    private static void ExpectActor(BattleMapViewport map, BattleMapViewport labels, string key,
        int x, int y, bool projected, bool retained = false)
    {
        const int cell = Maps.WorldViewportLayout.CellSize;
        var sprite = map.GetNode<Sprite2D>("Board/MapSprite_" + key);
        Check(sprite.Visible == projected && sprite.IsVisibleInTree() == projected &&
            (!projected || sprite.Texture is not null && sprite.Position == new Vector2((x + .5f) * cell, (y + .5f) * cell)),
            key + " sprite");
        CheckLabel(map, retained);
        CheckLabel(labels, projected || retained);

        void CheckLabel(BattleMapViewport board, bool visible)
        {
            var label = board.GetNode<Label>("Board/Actor_" + key);
            Check(label.Visible == visible && label.IsVisibleInTree() == visible &&
                (!visible || label.Position == new Vector2(x * cell + 2, y * cell + 4)), key + " label");
        }
    }

    private static ScenarioDefinition RegionSprites(ScenarioReadAccepted authored)
    {
        var idle = Raster(48, 24, Colors.Red);
        var animated = Raster(96, 48, Colors.Blue);
        var visuals = new ExplorationVisuals(new Dictionary<MapId, ExplorationMapVisual>(),
            new Dictionary<int, ExplorationSpriteVisual>
            {
                [0] = new(0, [idle, idle, idle], null, 0),
                [255] = new(255, [animated, animated, animated], null, 0),
            }, new Dictionary<int, ExplorationPortraitVisual>(), new Dictionary<string, ExplorationAudio>());
        var world = (ExplorationDefinition)Activator.CreateInstance(typeof(ExplorationDefinition), Private, null,
            [Array.Empty<ExplorationMapDefinition>(), Array.Empty<StoryProgram>(), null, null, null, visuals, null, null, null], null)!;
        var sprites = new BattleSceneDefinition(authored.Start.Encounter, "", "", new Dictionary<string, ExplorationRaster>(),
            new Dictionary<BattleClassRule, BattleSceneActorVisual>(), new Dictionary<ActorRef, BattleSceneActorVisual>(),
            new Dictionary<int, string>(), [], FieldDeath: new(
                new Dictionary<int, int> { [0] = 255, [23] = 0 },
                new Dictionary<ActorRef, int> { [new("enemy-jaro")] = 0, [new("sentry")] = 0 }, []));
        return (ScenarioDefinition)Activator.CreateInstance(typeof(ScenarioDefinition), Private, null,
            [authored.Definition.Package, authored.Definition.Encounters.Values, null, world, sprites, null, null, null,
                BattleStartOrigin.Controlled], null)!;
    }

    private static void ObserveEffectRegions()
    {
        using var originalImage = Image.CreateEmpty(24, 16, false, Image.Format.Rgba8);
        using var hdImage = Image.CreateEmpty(96, 64, false, Image.Format.Rgba8);
        originalImage.Fill(Colors.Green); hdImage.Fill(Colors.Yellow);
        using var originalTexture = ImageTexture.CreateFromImage(originalImage);
        using var hdTexture = ImageTexture.CreateFromImage(hdImage);
        bool hd = false;
        BattleSceneRaster Frame(int _) => new(hd ? hdTexture : originalTexture, new(24, 16), hd);
        var fire = new BlazeMeteorEffect(Frame, false, true, 2);
        var wind = new BlastEffect(Frame, true, true);
        foreach (Func<double, object> observe in new Func<double, object>[] { fire.Observe, wind.Observe })
        {
            hd = false;
            var baseline = JsonSerializer.SerializeToElement(observe(0.24));
            hd = true;
            var upgraded = JsonSerializer.SerializeToElement(observe(0.24));
            var left = baseline.GetProperty("sprites").EnumerateArray().ToArray();
            var right = upgraded.GetProperty("sprites").EnumerateArray().ToArray();
            Check(left.Length > 0 && left.Length == right.Length &&
                baseline.GetProperty("duration").GetDouble() == upgraded.GetProperty("duration").GetDouble(),
                "effect count and duration across densities");
            for (int index = 0; index < left.Length; index++)
            {
                Check(right[index].GetProperty("textureWidth").GetInt32() == 96 &&
                    right[index].GetProperty("textureHeight").GetInt32() == 64, "effect uses dense texture");
                foreach (var property in left[index].EnumerateObject())
                    if (property.Name is not ("textureWidth" or "textureHeight" or "hd"))
                        Check(property.Value.GetRawText() == right[index].GetProperty(property.Name).GetRawText(),
                            "effect logical geometry, frame, flip and opacity across densities");
            }
        }
    }

    private static void Submit(GameSession session, SessionCommand command)
    {
        var before = session.Current;
        var result = session.Submit(new(before.SessionId, before.Revision, before.Selection?.Actor, command));
        Check(result.Failure is null, result.Failure?.Code ?? "");
    }

    private static void ObserveEmptyPreparation(BattleSceneView view, BattleSceneDefinition content,
        Dictionary<string, ExplorationRaster> originals, Dictionary<string, ExplorationRaster> variants,
        InputSettings settings, GameSession session)
    {
        var broken = BrokenPng(192, 192);
        var before = session.Current;
        var sprite = view.GetNode<Sprite2D>("SceneCanvas/Ally");
        Check(before.Selection?.Stage == BattleSelectionStage.Movement && sprite.Texture is null,
            "movement preparation has no close-up bindings");
        void Reject(string mode, string failure = "raster-decode", string? resource = null)
        {
            string previous = settings.GraphicsMode;
            try
            {
                view.PrepareGraphics(mode, content);
                throw new Exception($"movement preparation in {mode} expected {failure} for {resource}");
            }
            catch (InvalidOperationException error) when (error.Message == failure)
            {
                Check(settings.GraphicsMode == previous && sprite.Texture is null &&
                    ReferenceEquals(session.Current, before), "rejected prepare retains mode, display and state");
            }
        }
        var strike = originals["body/strike"];
        originals["body/strike"] = broken;
        settings.GraphicsMode = "hd";
        view.PrepareGraphics("hd", content);
        Reject("original");
        originals["body/strike"] = strike;
        var foe = originals["foe/strike"];
        originals["foe/strike"] = broken;
        settings.GraphicsMode = "original";
        Reject("hd");
        Reject("original");
        originals["foe/strike"] = foe;
        view.PrepareGraphics("original", content);

        view.PrepareGraphics("hd", content); // No summon groups installed.
        var frames = typeof(BattleSceneView).GetMethod("Frames", Private)!
            .CreateDelegate<Func<IReadOnlyList<string>, Func<int, BattleSceneRaster>>>(view);
        var original = Raster(8, 8, Colors.Red);
        var dense = Raster(16, 16, Colors.Blue, 2);
        foreach (var (name, keys) in new[] { ("dao", DaoEffectView.Resources), ("apollo", ApolloEffectView.Resources),
            ("neptun", NeptunEffectView.Resources), ("atlas", AtlasEffectView.Resources) })
        {
            foreach (string key in keys)
            {
                originals.Add(key, original);
                variants.Add(key, dense);
            }
            originals[keys[0]] = BrokenPng(8, 8);
            view.PrepareGraphics("hd", content);
            settings.GraphicsMode = "hd";
            Reject("original", resource: keys[0]);
            CheckFrames(true);

            // Missing the last variant must select Original even for the first frame.
            settings.GraphicsMode = "original";
            variants.Remove(keys[^1]);
            Reject("hd", resource: keys[0]);
            originals[keys[0]] = original;
            variants[keys[0]] = BrokenPng(16, 16);
            view.PrepareGraphics("original", content);
            Reject("hd", resource: keys[0]); // An incomplete HD group still has to validate its declarations.
            variants[keys[0]] = dense;
            view.PrepareGraphics("hd", content);
            settings.GraphicsMode = "hd";
            CheckFrames(false);

            originals.Remove(keys[^1]);
            Reject("original", $"{name}-original-group-incomplete");
            settings.GraphicsMode = "original";
            Reject("hd", $"{name}-original-group-incomplete");
            foreach (string key in keys)
            {
                originals.Remove(key);
                variants.Remove(key);
            }

            void CheckFrames(bool hd)
            {
                var frame = frames(keys);
                for (int i = 0; i < keys.Length; i++)
                    Check(frame(i).Hd == hd, $"{name} first binding selects the whole group");
                view.Present(); // Retire the borrowers before the next empty-view check.
            }
        }
    }

    private static void Expect(Sprite2D node, int width, int height, int density, string label)
    {
        Check(node.Texture.GetSize() == new Vector2(width, height) * density &&
            node.GetRect().Size * node.Scale == new Vector2(width, height), label);
    }

    private static ExplorationRaster Raster(int width, int height, Color color, int density = 1)
    {
        using var image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        image.Fill(color);
        image.FillRect(new(width / 2, 0, density, density), Colors.Transparent);
        image.FillRect(new(width / 2 + density, density, density, density), Colors.Black);
        return Encoded(width, height, "rgba8", image.GetData());
    }

    private static ExplorationRaster BrokenPng(int width, int height)
    {
        using var image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        return Encoded(width, height, "png", image.SavePngToBuffer()[..33]);
    }

    private static ExplorationRaster Encoded(int width, int height, string format, byte[] bytes) =>
        (ExplorationRaster)Activator.CreateInstance(typeof(ExplorationRaster), Private, null, [width, height, format, bytes], null)!;

    private static void Check(bool value, string label)
    {
        if (!value) throw new InvalidOperationException(label);
    }
}
