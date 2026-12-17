using System.Text.Json;
using Sf2.Remake.GodotAdapter.Observation;
using Godot;
using Sf2.Remake.GodotAdapter.Maps;
using Sf2.Remake.GodotAdapter.Audio;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.Domain.Maps;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter.Exploration;

public sealed partial class ExplorationSessionView
{
    public string ReadObservationJson()
    {
        _legacyCamera = true;
        _presentation?.ObserveCamera(true);
        return JsonSerializer.Serialize(ObservationFacts(true, true));
    }

    public Godot.Collections.Dictionary ReadCaptureClock() => new()
    {
        ["simulationTick"] = _session!.Current.Story.SimulationTick,
        ["token"] = _session.Current.Story.Wait is { } wait ? Variant.From(wait.Token.Value) : default,
        ["revision"] = _session.Current.Revision,
        ["presentation"] = new Godot.Collections.Dictionary { ["cameraX"] = _presentation?.Camera.X ?? 0, ["cameraY"] = _presentation?.Camera.Y ?? 0 },
    };

    public bool CaptureHasConsumerWait() => _session?.Current.Story.Wait is EntityWait or NodWait or FullFadeWait;
    public bool CaptureNeedsPostDraw(bool rawText, bool choice, bool white, bool battleEntry)
    {
        var current = _session?.Current;
        if (current is null) return false;
        if (CaptureHasConsumerWait() || current.Story.Wait is PresentationWait { Cue.Resource: "nod" or "shiver" or "mosaic-in" or "mosaic-out" or "black" or "white" }) return true;
        if (rawText && current.Story.TextWindow is OpenTextWindow { Text: 447 } || choice && current.Story.Wait is ChoiceWait) return true;
        return !white || current.CanWaitForText || battleEntry && _presentation?.ActiveCue is "EntityEffect" or "Gesture" or "BattleLoad" or "FadeIn" or "FadeOut";
    }
    public Godot.Collections.Dictionary ReadCapturePrefix()
    {
        var current = _session!.Current;
        return ObservationCapture.ToDictionary(new
        {
            sessionId = current.SessionId, revision = current.Revision, simulationTick = current.Story.SimulationTick,
            observationSequence = current.ObservationSequence, map = current.Exploration?.Map.Value, mode = current.Mode.ToString(),
            stop = current.StopReason.ToString(), wait = current.Story.Wait?.GetType().Name, token = current.Story.Wait?.Token.Value,
            cursor = current.Story.Cursor, mainSeed = current.Exploration?.Party.MainSeed, failure = PresentationFailure?.Code,
            focused = GetWindow().HasFocus(), tickDebt = _tickTime,
        });
    }

    public Godot.Collections.Dictionary ReadCaptureState(bool full = false, bool resources = false) =>
        ObservationCapture.ToDictionary(ObservationFacts(full, resources));

    private static Rect2I LayoutRegion(int x, int y, int width, int height)
    {
        if (x < 0 || y < 0 || width < 1 || height < 1 || width > 64 || height > 64 ||
            x > 64 - width || y > 64 - height || width * height > 256)
            throw new ArgumentOutOfRangeException(nameof(width), "A layout observation must fit the map and contain at most 256 cells.");
        return new(x, y, width, height);
    }

    public int ObserveLayoutRegion(int x, int y, int width, int height)
    {
        var region = LayoutRegion(x, y, width, height);
        int request = _presentation!.ObserveLayoutRegion(region);
        QueueRedraw();
        return request;
    }

    public void StopLayoutObservation() => _presentation?.ObserveLayoutRegion(null);

    public Godot.Collections.Dictionary ReadLayoutRegion(int x, int y, int width, int height)
    {
        _ = LayoutRegion(x, y, width, height);
        var current = _session!.Current;
        var world = current.Exploration ?? throw new InvalidOperationException("Layout observation requires active exploration.");
        var words = new List<ushort>(width * height);
        var saved = new List<object>();
        var roof = world.RoofState as MapBlockCopyLifecycleActiveState;
        for (int row = y; row < y + height; row++)
            for (int column = x; column < x + width; column++)
            {
                words.Add(world.Layout[column, row]);
                if (roof is not null && column >= roof.DestinationX && column < roof.DestinationX + roof.Width &&
                    row >= roof.DestinationY && row < roof.DestinationY + roof.Height)
                    saved.Add(new { x = column, y = row, word = roof.SavedWords[(row - roof.DestinationY) * roof.Width + column - roof.DestinationX] });
            }
        return ObservationCapture.ToDictionary(new { sessionId = current.SessionId, revision = current.Revision,
            observationSequence = current.ObservationSequence, map = world.Map.Value, x, y, width, height, words,
            flags = current.Story.Flags, roof = roof is null ? null : new { roof.RecordOrdinal, roof.DestinationX,
                roof.DestinationY, roof.Width, roof.Height, saved }, draw = _presentation?.LayoutDrawObservation });
    }

    // Only callback control operands cross into GDScript. Full evidence is captured
    // below at the same synchronous boundary, without a CLR/Variant/CLR round trip.
    public Godot.Collections.Dictionary ReadCaptureWitness(bool route = false)
    {
        // Route control needs the same actual draw clock as the full observation,
        // without pulling unused resource evidence into each readiness poll.
        if (route) { _legacyCamera = true; _presentation?.ObserveCamera(true); }
        var state = ObservationCapture.FactFields(ObservationFacts(false,false));
        string[] names = ["sessionId","revision","observationSequence","simulationTick","mainSeed","map","mode",
            "stop","wait","token","cursor","failure","focused","tickDebt","canWaitAtInput","canWaitForText",
            "visibleCharacters","totalCharacters","textId","entityWait","nod","fade","presentationWait",
            "presentation","choice","choiceProjection","logicalView"];
        var witness = names.ToDictionary(name=>name,name=>state[name]);
        var projection = ObservationCapture.FactFields(state["cameraProjection"]);
        witness["cameraProjection"] = state["cameraProjection"] is null ? null :
            new[] { "drawSequence","processFrame","sessionId","revision","observationSequence","simulationTick","token" }
                .ToDictionary(name=>name,name=>projection[name]);
        if (route)
        {
            witness["portraitId"] = state["portraitId"];
            witness["portraitWork"] = state["portraitWork"];
            witness["entities"] = _session?.Current.Exploration?.AllEntities.Select(entity => new
            {
                id = entity.Entity.Value, x = entity.Motion.X, y = entity.Motion.Y,
                facing = entity.Motion.Facing, busy = entity.Busy,
            });
        }
        return ObservationCapture.ToDictionary(witness);
    }

    public bool RecordCaptureConsumer(Godot.Collections.Dictionary envelope, Godot.Collections.Dictionary context,
        Godot.Collections.Dictionary fieldLabel)
    {
        var capture = ObservationCapture.Find(this);
        if (capture?.IsAccepting() != true) return false;
        var state = ObservationCapture.FactFields(ObservationFacts(false,false));
        return capture.RecordSnapshotFacts("consumerBoundaries",CaptureConsumerFacts(state,envelope,context,fieldLabel));
    }

    private static object CaptureConsumerFacts(Dictionary<string,object?> state, Godot.Collections.Dictionary envelope,
        Godot.Collections.Dictionary context, Godot.Collections.Dictionary fieldLabel)
    {
        string[] names = ["entityWait","entities","callers","continuation","stop","nod","nodProjection",
            "fade","display","presentation","cameraProjection","presentationWait","presentationCue",
            "canWaitForChoice","waitingAtInput","eventCaller","callerReturning"];
        var consumer = names.ToDictionary(name=>name,name=>state[name]);
        foreach (var pair in context) consumer[pair.Key.AsString()] = pair.Value;
        consumer["fieldLabel"] = fieldLabel;
        var row = envelope.ToDictionary(pair=>pair.Key.AsString(),pair=>(object?)pair.Value);
        row["state"] = consumer;
        row["drawDelivery"] = CaptureDrawDelivery(state);
        return row;
    }

    private static object CaptureDrawDelivery(Dictionary<string,object?> state)
    {
        var projection = ObservationCapture.FactFields(state["cameraProjection"]);
        var wait = state["entityWait"] ?? state["nod"];
        var subject = wait is not null ? ObservationCapture.FactFields(wait).GetValueOrDefault("Entity") :
            ObservationCapture.FactFields(ObservationCapture.FactFields(state["presentationWait"]).GetValueOrDefault("Cue")).GetValueOrDefault("Entity");
        var id = ObservationCapture.FactFields(subject).GetValueOrDefault("Value");
        object? actor = null, visible = null;
        foreach (var item in (System.Collections.IEnumerable?)state["entities"] ?? Array.Empty<object>())
        {
            var entity = ObservationCapture.FactFields(item);
            if (Equals(entity["id"],id)) { visible=entity["Visible"]; break; }
        }
        foreach (var item in (System.Collections.IEnumerable?)projection.GetValueOrDefault("actors") ?? Array.Empty<object>())
        {
            var candidate = ObservationCapture.FactFields(item);
            if (Equals(candidate["entity"],id)) { actor=item; break; }
        }
        return new { processFrame=Engine.GetProcessFrames(), subject=id,
            projectionAvailable=projection.Count!=0, drawSequence=projection.GetValueOrDefault("drawSequence"),
            projectionProcessFrame=projection.GetValueOrDefault("processFrame"), projectionToken=projection.GetValueOrDefault("token"),
            projectionTick=projection.GetValueOrDefault("simulationTick"), projectionSessionId=projection.GetValueOrDefault("sessionId"),
            logicalSubjectVisible=visible,
            sameToken=projection.Count!=0 && Equals(projection.GetValueOrDefault("token"),state["token"]),
            sameTick=projection.Count!=0 && Equals(projection.GetValueOrDefault("simulationTick"),state["simulationTick"]),
            actorStatus=id is null ? "no-subject" : actor is null ? "missing" :
                Equals(ObservationCapture.FactFields(actor)["visible"],true) ? "drawn" : "culled", actor };
    }

    public bool RecordCaptureCamera(Godot.Collections.Dictionary before, Godot.Collections.Dictionary after)
    {
        var capture = ObservationCapture.Find(this);
        if (capture?.IsAccepting() != true) return false;
        var state = ObservationCapture.FactFields(ObservationFacts(false,false));
        return capture.RecordSnapshotFacts("cameraDraws",new { projection=state["cameraProjection"],
            logicalView=state["logicalView"], entities=state["entities"], exposedBefore=before, exposedAfter=after });
    }

    private object ObservationFacts(bool full, bool resources)
    {
        _presentation?.ObserveResources(HasConnections(ResourceDrawSignal) && ObservationCapture.Find(this)?.IsAccepting() != false);
        _presentation?.ObserveCamera(_legacyCamera || HasConnections(ResourceDrawSignal) || HasConnections(FactsSignal));
        var current = _session?.Current;
        return new
        {
            sessionId = current?.SessionId, revision = current?.Revision, observationSequence = current?.ObservationSequence, mode = current?.Mode.ToString(),
            canWaitAtInput = current?.CanWaitAtInput, waitingAtInput = _waitingAtInput,
            ordinaryTime = current?.HasOrdinaryFieldTime, settledFieldEntry = current?.HasSettledFieldEntry,
            menuEntryPending = MenuEntryPending, menuEntrySteps = _menuSteps,
            canWaitForChoice = current?.CanWaitForChoice, choice = current?.Story.Wait as ChoiceWait,
            movementDirection = _input.MovementDirection?.ToString(),
            gameplayHeld = _input.GameplayHeld, choiceRequiresRelease = _choiceRequiresRelease,
            acceleration = _input.ObserveAccelerationState(),
            entrySkip = current?.Story.EntrySkip, skipRequiresRelease = _skipRequiresRelease, battleHandoffPending = _battleHandoffPending,
            dialogueSkip = current?.Story.SegmentSkip, dialogueSkipRequiresRelease = _dialogueSkipRequiresRelease,
            choiceProjection = new { tick = current?.Story.SimulationTick, token = (current?.Story.Wait as ChoiceWait)?.Token.Value,
                visible = _choice.Visible, x = _choice.Position.X, y = _choice.Position.Y, width = _choice.Size.X, height = _choice.Size.Y,
                yes = _choiceYes.Text, no = _choiceNo.Text, yesAlternate = _choiceYes.Modulate == UI.StoryTheme.Selected, noAlternate = _choiceNo.Modulate == UI.StoryTheme.Selected },
            canWaitForText = current?.CanWaitForText, inputFirstEntityService = (current?.Story.Wait as DialogueWait)?.InputFirstEntityService,
            displayLocale = _dialogueView.EffectiveLocale, displayFallback = _dialogueView.FallbackReason,
            fieldText = current?.Story.Wait as FieldTextWait, search = (current?.Story.Wait as FieldSearchWait)?.Result,
            searchBlock = current?.Story.Wait is FieldSearchWait { Result.Receipt: { } receipt } ? current.Exploration!.Layout[receipt.Position.X, receipt.Position.Y] : (ushort?)null,
            hint = _dialogueView.ActiveHint.Text, logicalText = current?.Story.LogicalText, logicalView = current?.Story.LogicalView,
            music = current?.Story.Music, musicWait = current?.Story.Wait as MusicWait,
            windowFixPending = current?.Story.WindowFixPending,
            endingWitch = new { draw = _witch?.Submitted, white = _endingWhite, removal = _endingRemoval,
                phase = current?.Story.Ending?.Phase.ToString(), completion = current?.Story.Ending?.Completion.ToString(),
                speech = current?.Story.Ending?.Speech, bonus = current?.Story.Wait as BonusBattleRequested },
            endingCredits = new { draw = _creditsView?.Draw, mount = _creditsView?.Mount, removal = _creditsView?.Removal },
            endingKiss = new { draw = _kissView?.DrawFacts, mount = _kissView?.MountFacts, field = _presentation?.KissFieldDraw },
            nod = current?.Story.Wait as NodWait, nodProjection = _presentation?.NodProjection,
            entityWait = current?.Story.Wait as EntityWait,
            presentationWait = current?.Story.Wait as PresentationWait, presentationCue = _presentation?.CueProjection,
            cameraProjection = resources ? _presentation?.CameraProjection : _presentation?.CameraCompactProjection,
            pickupGlints = _presentation?.PickupGlintProjection,
            portraitResourceProjection = _presentation?.PortraitResourceProjection,
            textSettings = current?.Story.TextSettings, w1 = current?.Story.Wait as W1TextWait,
            randomSeedCopy = current?.CurrentRandomSeedCopy, lastTextSeedCopy = current?.Story.RandomSeedCopy,
            entityEvent = current?.Story.EntityEvent,
            eventCaller = current?.Story.EventCaller?.GetType().Name,
            callerReturning = current?.Story.EventCaller?.Returning,
            entitiesRunning = current?.Story.EntityServices ?? (current?.Story.Cursor is { } location ? _session!.Definition.Exploration!.Programs[location.Program].EntitiesRunning : (bool?)null),
            typewriting = current?.Story.Typewriting,
            textWindow = current?.Story.TextWindow.GetType().Name,
            portraitWindow = current?.Story.PortraitWindow.GetType().Name,
            portraitId = (current?.Story.PortraitWindow as OpenPortraitWindow)?.Portrait,
            portraitFlags = (current?.Story.PortraitWindow as OpenPortraitWindow)?.Flags,
            portraitWork = (current?.Story.PortraitWindow as OpenPortraitWindow)?.Work,
            portraitProjection = HasMeta("portrait_projection") ? GetMeta("portrait_projection").AsGodotDictionary()
                .ToDictionary(pair => pair.Key.AsString(), pair => pair.Value.VariantType switch
                {
                    Variant.Type.Array => (object)pair.Value.AsGodotArray().Select(value => value.AsInt32()).ToArray(),
                    Variant.Type.Bool => pair.Value.AsBool(),
                    Variant.Type.Float => pair.Value.AsDouble(),
                    _ => pair.Value.AsInt32(),
                }) : null,
            waitHeld = _input.WaitHeld, focused = GetWindow().HasFocus(),
            viewport = Battles.BattleMapViewport.Rectangle(GetViewportRect()),
            mapViewport = _presentation is { } presented ? Battles.BattleMapViewport.Rectangle(GetViewportRect()) : null,
            worldGeometry = new { cellSize = WorldViewportLayout.CellSize, pixelScale = WorldViewportLayout.PixelScale,
                cameraX = WorldViewport.Origin.X, cameraY = WorldViewport.Origin.Y,
                cachedViewport = Battles.BattleMapViewport.Rectangle(new Rect2(Vector2.Zero, WorldViewport.ViewportSize)),
                bounds = Battles.BattleMapViewport.Rectangle(WorldViewport.Bounds),
                legalScreen = Battles.BattleMapViewport.Rectangle(WorldViewport.Screen) },
            battleMounted = _battleMounted, fieldMenu = _fieldMenu.Observe(), guidance = _guidance.Observe(), partyStatus = _partyStatus.Observe(), church = _church.Observe(), shop = _shop.Observe(), smith = _smith.Observe(), caravan = _caravan.Observe(), mandatoryItem = _mandatory.Observe(), returnNotice = _returnFeedback.Notice(_session!.Current),
            party = current?.Exploration?.Party.Actors, gold = current?.Exploration?.Party.Gold,
            itemCustody = current?.Exploration?.Party.ItemCustody,
            admittedParty = full && current?.Exploration is { } world ? new
            {
                package = _session!.Definition.Package, origin = _session.Definition.Origin,
                provenance = _session.Definition.Exploration?.Provenance,
                encounter = world.Party.Encounter,
                // Definition operands, not an instantiated battle at field startup.
                encounters = _session.Definition.Encounters.Select(pair => new
                {
                    encounter = pair.Key,
                    deployments = pair.Value.Deployments.Where(deployment =>
                        world.Party.Actors.Any(input => input.Actor == deployment.Actor)).Select(deployment => new
                    {
                        actor = deployment.Actor.Value, member = deployment.Initialization?.AllyPartyMember,
                        processingOrder = deployment.ProcessingOrder,
                        definition = new
                        {
                            classRule = deployment.Definition.ClassRule.ToString(),
                            level = deployment.Definition.Level, maxHp = deployment.Definition.MaxHp, maxMp = deployment.Definition.MaxMp,
                            attack = deployment.Definition.Attack, defense = deployment.Definition.Defense,
                            agility = deployment.Definition.Agility, extraRoundAction = deployment.Definition.ExtraRoundAction,
                            move = deployment.Definition.Move, spells = deployment.Definition.Spells,
                            sourceLoadout = deployment.Definition.SourceLoadout,
                        },
                    }),
                }),
            } : null,
            playerType = (int?)current?.Exploration?.TravelMode, raftBerth = current?.Story.Raft,
            travelMode = current?.Exploration?.TravelMode.ToString(), currentEntities = current?.Exploration?.CurrentEntities,
            authoredDraws = _authoredDraws.Values,
            authoredGround = Battles.BattleMapViewport.Rectangle(_authoredGround),
            map = current?.Exploration?.Map.Value, stop = current?.StopReason.ToString(),
            flags = current?.Story.Flags, simulationTick = current?.Story.SimulationTick, cursor = current?.Story.Cursor, wait = current?.Story.Wait?.GetType().Name,
            continuation = current?.Story.Continuation.ToString(), enteringBattle = current?.Story.EnteringBattle, callers = current?.Story.Callers,
            stepCounter = current?.Story.StepCounter, battleRequest = current?.Story.BattleRequest,
            egressMap = current?.Story.EgressMap?.Value, thinkingSeed = current?.Exploration?.Party.ThinkingSeed,
            display = current?.Story.Display, fade = current?.Story.Wait as FullFadeWait,
            scenePaletteWait = current?.Story.Wait is ScenePaletteWait scene ? new
            { token = scene.Token.Value, elapsed = scene.Elapsed, duration = scene.Duration,
                logicalDone = scene.LogicalDone, actualDone = scene.ActualDone,
                operation = scene.Operation.GetType().Name, previousTerrain = scene.Previous.Terrain } : null,
            warp = current?.Story.Warp, loadServices = (current?.Story.Wait as WarpLoadWait)?.Remaining,
            tickDebt = _tickTime, failureVisible = _failureLabel.IsVisibleInTree(),
            token = current?.Story.Wait?.Token.Value, failure = PresentationFailure?.Code, failureField = PresentationFailure?.Field, failureKind = PresentationFailure?.Kind.ToString(), spriteSize = current?.Exploration?.SpriteSize,
            dialoguePanel = _dialogueView.Panel.Observe(), dialogue = _dialogue.Text, help = _help.Text, helpVisible = _help.IsVisibleInTree(), visibleCharacters = _dialogue.VisibleCharacters,
            choicePointer = _dialogueView.Panel.Choices.Observe(),
            totalCharacters = _dialogue.GetTotalCharacterCount(), textMode = _input.Settings.TextMode,
            reducedFlash = _input.Settings.ReducedFlash,
            textId = (current?.Story.TextWindow as OpenTextWindow)?.Text,
            speaker = (current?.Story.TextWindow as OpenTextWindow)?.Speaker?.Value,
            speakerFlags = (current?.Story.TextWindow as OpenTextWindow)?.SpeakerFlags,
            partyLists = current?.Story.PartyLists, mainSeed = current?.Exploration?.Party.MainSeed,
            presentation = new { spriteMounts = _presentation?.SpriteMounts, gestureDraws = _presentation?.GestureDraws,
                nodDraws = _presentation?.NodDraws, restoredGestureDraws = _presentation?.RestoredGestureDraws,
                soundStarts = _presentation?.SoundStarts, soundFades = _presentation?.SoundFades,
                soundCompletions = _presentation?.SoundCompletions, soundStops = _presentation?.SoundStops,
                musicCue = _presentation?.MusicCue, musicPlaying = _presentation?.MusicPlaying,
                musicFinished = _presentation?.MusicFinished, musicPosition = _presentation?.MusicPosition,
                mosaicOutDraws = _presentation?.MosaicOutDraws,
                paletteFades = _presentation?.PaletteFades, paletteBrightness = _presentation?.PaletteBrightness,
                whiteOpacity = _presentation?.WhiteOpacity, suppressedWhiteCues = _presentation?.SuppressedWhiteCues,
                completedCueToken = _presentation?.CompletedCueToken, completedCueKind = _presentation?.CompletedCueKind,
                mosaicDraws = _presentation?.MosaicDraws,
                shiverDraws = _presentation?.ShiverDraws, battleLoads = _presentation?.BattleLoads,
                transition = _presentation?.TransitionEvidence,
                cameraX = _presentation?.Camera.X, cameraY = _presentation?.Camera.Y, activeCue = _presentation?.ActiveCue,
                error = _presentation?.Error },
            entities = current?.Exploration?.AllEntities.Select(entity => new
            {
                id = entity.Entity.Value, slot = entity.Slot, sprite = entity.Sprite, facing = entity.Motion.Facing,
                priority = entity.Priority, renderSize = entity.RenderSize,
                follower = entity.Follower, spriteRequest = entity.SpriteRequest, spriteReady = entity.SpriteReady, waitingForSprite = entity.WaitingForSprite,
                x = entity.Motion.X, y = entity.Motion.Y,
                targetX = entity.Motion.XDestination, targetY = entity.Motion.YDestination,
                velocityX = entity.Motion.XVelocity, velocityY = entity.Motion.YVelocity,
                travelX = entity.Motion.XTravel, travelY = entity.Motion.YTravel,
                speedY = entity.Motion.YSpeed, accelerationX = entity.Motion.XAcceleration, accelerationY = entity.Motion.YAcceleration,
                layer = entity.Motion.Layer, animationCounter = entity.Motion.AnimationCounter, waitTimer = entity.Motion.WaitTimer,
                moving = entity.Motion.IsMoving, busy = entity.Busy, isScriptIdle = entity.IsScriptIdle,
                entity.Visible, actionCursor = entity.ActionCursor, speedX = entity.Motion.XSpeed, flagsA = entity.Motion.FlagsA, flagsB = entity.Motion.FlagsB,
                waitingForMotion = entity.WaitingForMotion,
                actionProgram = entity.Actions?.Actions.Select(action => new
                {
                    kind = action.GetType().Name, operands = (object)action,
                }),
            }),
            observations = _result?.Observations,
            audio = full ? _audio?.ObservePlayback() : _audio?.ObserveState(),
        };
    }
}
