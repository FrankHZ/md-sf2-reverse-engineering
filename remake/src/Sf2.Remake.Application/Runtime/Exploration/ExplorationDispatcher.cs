using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime.Battles;
using Sf2.Remake.Domain.Battles;
using Sf2.Remake.Domain.Maps;

namespace Sf2.Remake.Application.Runtime.Exploration;

internal static class ExplorationDispatcher
{
    internal static SessionResult Start(ScenarioDefinition definition, ExplorationStartInput start) =>
        Start(definition, start, Gameplay.RuleCompositions.Sf2());

    internal static SessionResult Start(ScenarioDefinition definition, ExplorationStartInput start, SessionRules rules)
        => ProgramRunner.Run(definition, Initialize(definition, start), [], rules);

    // Initial-save capture stops here, before on-load work, waits or presentation are executed.
    internal static SessionSnapshot Initialize(ScenarioDefinition definition, ExplorationStartInput start)
    {
        if (definition.Exploration is null || !definition.Exploration.Maps.TryGetValue(start.Map, out var map))
            throw new BattleRuleException("missing-map", "start.map");
        if (start.Facing > 3 || start.Speed is 0 or > 384 || start.Flags.Any(flag => flag is < 0 or > 65535))
            throw new BattleRuleException("exploration-start", "start");
        var world = MapTransfer.Build(map, start.Player, start.Position, start.Facing, start.Speed, start.Party, start.Flags);
        if (start.EntityPhases.Count > 0)
        {
            var phased = new Dictionary<int, ExplorationEntity>();
            foreach (var phase in start.EntityPhases)
            {
                if (!world.TryResolveEntity(phase.Entity, out var entity) || entity.Entity != phase.Entity ||
                    entity.Slot != phase.Slot || entity.Actions is not { } actions ||
                    phase.ActionCursor < 0 || phase.ActionCursor >= actions.Actions.Count ||
                    actions.Actions[phase.ActionCursor] is not WaitEntityTicks wait || wait.Ticks != phase.NextWaitTicks ||
                    (phase.WaitingForMotion && (phase.ActionCursor == 0 ||
                        actions.Actions[phase.ActionCursor - 1] is not RandomWalkEntity)) ||
                    !phased.TryAdd(entity.Slot, entity with { Motion = phase.Motion, ActionCursor = phase.ActionCursor,
                        WaitingForMotion = phase.WaitingForMotion }))
                    throw new BattleRuleException("entity-start-phase", "start.entityPhases");
            }
            world = world.WithEntities(world.AllEntities.Select(entity =>
                phased.TryGetValue(entity.Slot, out var replacement) ? replacement : entity));
        }
        if (start.EntryProgram is { } entry && (entry.Instruction != 0 || !definition.Exploration.Programs.ContainsKey(entry.Program)))
            throw new BattleRuleException("program-entry", "start.program");
        if (start.Display is not null) MapTransfer.ValidateDisplay(start.Display);
        var story = new StoryState(start.Flags, start.EntryProgram ?? world.Definition.OnLoad,
            continuation: start.EntryProgram is null ? ProgramContinuation.MapLoaded : ProgramContinuation.FieldInput,
            partyLists: definition.Exploration.PartyFlags is { } partyFlags ? MapPartyMembership.Rebuild(start.Flags, partyFlags) : null,
            display: start.Display, textSettings: start.TextSettings, stepCounter: start.StepCounter ?? map.Caravan?.InitialStepCounter,
            egressMap: start.EgressMap, names: start.Names,
            mapMusicReturnDepth: start.EntryProgram is null && start.Display is { Visibility: FullFadeVisibility.Black } &&
                definition.Exploration.Visuals is { Audio.Count: > 0 } ? -1 : null);
        story = ExplorationTextRunner.Initialize(world, story);
        return new(Guid.NewGuid(), 0, 0, new ActiveExploration(world), story, SessionStopReason.SimulationWait);
    }

    internal static SessionResult Submit(ScenarioDefinition definition, SessionSnapshot current, SessionCommand command) =>
        Submit(definition, current, command, Gameplay.RuleCompositions.Sf2());

    internal static SessionResult Submit(ScenarioDefinition definition, SessionSnapshot current, SessionCommand command, SessionRules rules, bool skippedDelivery = false)
    {
        if (current.StopReason is SessionStopReason.Unsupported or SessionStopReason.Faulted)
            return Reject(current, "session-stopped", "command");
        if (current.Story.Wait is MandatoryItemWait || command is MandatoryItemCommand)
            return MandatoryItemReceipt.Submit(definition, current, command, rules);
        if (current.Story.Wait is ChurchWait or ShopWait or SmithWait or CaravanWait) return Reject(current, "service-owns-control", "command");
        List<SessionObservation> observations = [];
        try
        {
            if (current.CanWaitAtInput && command is (Sf2.Remake.Application.Runtime.Move or Sf2.Remake.Application.Runtime.Interact or WaitAtInput))
                current = ExplorationMusicRunner.AtFieldInput(definition.Exploration!, current, observations);
            bool playerWait = command is WaitAtInput or WaitForText;
            if (command is WaitAtInput)
            {
                if (!current.CanWaitAtInput)
                    return Reject(current, "field-input-unavailable", "command");
                // A deliberate input owns exactly one opportunity; use the existing update path.
                command = new AdvanceSimulation();
            }
            else if (command is WaitForText textWait)
            {
                if (!current.CanWaitForText) return Reject(current, "text-input-unavailable", "command");
                if (textWait.Wait != current.Story.Wait!.Token) return Reject(current, "stale-or-wrong-wait", "wait");
                if (current.Story.Wait is FieldTextWait)
                    return ProgramRunner.Result(PollFieldText(definition, current, observations, false), observations);
                if (current.Story.Wait is W1TextWait)
                    return ProgramRunner.Result(PollW1(current, observations, false), observations);
                command = new AdvanceSimulation(textWait.Wait);
            }
            switch (command)
            {
                case Acknowledge ack:
                    if (current.Story.Wait is FieldSearchWait searchWait)
                    {
                        if (searchWait.Token != ack.Wait) return Reject(current, "stale-or-wrong-wait", "wait");
                        return ProgramRunner.Run(definition, ProgramRunner.Commit(current, current.Active,
                            current.Story.Copy(null), observations, "field-search-closed"), observations, rules);
                    }
                    if (current.Story.Wait is FieldTextWait fieldText)
                    {
                        if (fieldText.Token != ack.Wait) return Reject(current, "stale-or-wrong-wait", "wait");
                        if (!current.CanWaitForText) return Reject(current, "text-input-unavailable", "command");
                        current = PollFieldText(definition, current, observations, true);
                        current = ProgramRunner.Commit(current, current.Active,
                            ExplorationTextRunner.Accepted(current.Story, new(current.ObservationSequence + 1)), observations,
                            fieldText.Wait2 ? "text-w2-accepted" : "text-w1-accepted");
                        break;
                    }
                    if (current.Story.Wait is W1TextWait w1)
                    {
                        if (w1.Token != ack.Wait) return Reject(current, "stale-or-wrong-wait", "wait");
                        if (!current.CanWaitForText) return Reject(current, "text-input-unavailable", "command");
                        current = PollW1(current, observations, true);
                        var tokens = definition.Exploration!.TextTokens[w1.Text];
                        var next = w1.EndToken + 1;
                        current = ProgramRunner.Commit(current, current.Active, next == tokens.Count ? FinishWait(current.Story) :
                            current.Story.Copy(current.Story.Cursor, ProgramRunner.TextSpan(tokens,
                                new(current.ObservationSequence + 1), w1.Text, next)), observations, "text-w1-accepted");
                        break;
                    }
                    if (current.Story.Wait is not DialogueWait || current.Story.Wait.Token != ack.Wait)
                        return Reject(current, "stale-or-wrong-wait", "wait");
                    current = ProgramRunner.Commit(current, current.Active, FinishWait(current.Story), observations, skippedDelivery ? "text-acknowledgement-skipped" : "presentation-acknowledged");
                    break;
                case SubmitEndingDraw drawn:
                    if (current.Story.Wait is not EndingServiceWait barrier || barrier.Token != drawn.Wait ||
                        current.Story.Ending is not { AwaitDraw: true } ending || ending.Phase != drawn.Phase)
                        return Reject(current, "stale-ending-draw", "wait");
                    current = ProgramRunner.Commit(current, current.Active, EndingWitchRunner.Drawn(current.Story,
                        new(current.ObservationSequence + 1)), observations, "ending-draw-submitted");
                    break;
                case DeliverEndingCompletion delivery:
                    if (current.Story.Wait is not EndingServiceWait write || write.Token != delivery.Wait ||
                        current.Story.Ending?.Phase != EndingPhase.Completion || delivery.Result == CompletionResult.Pending)
                        return Reject(current, "stale-ending-completion", "wait");
                    current = ProgramRunner.Commit(current, current.Active, EndingWitchRunner.CompletionDelivered(current.Story,
                        delivery.Result), observations, "ending-completion", delivery.Result.ToString());
                    break;
                case InterruptTextDelay interrupt:
                    if (current.Story.Wait is not FieldTextWait { Phase: FieldTextPhase.TextPause } delay ||
                        delay.Token != interrupt.Wait || delay.AutomaticDelay || !(delay.InterruptibleDelay || interrupt.FromReadingConfirm))
                        return Reject(current, "text-delay-unavailable", "wait");
                    var resumed = current.Story.Copy(current.Story.Cursor, delay with { Phase = FieldTextPhase.Tokens, Remaining = 0 },
                        typewriting: delay.SavedTypewriting);
                    current = ProgramRunner.Commit(current, current.Active, ExplorationTextRunner.Normalize(resumed),
                        observations, "text-delay-interrupted");
                    break;
                case CompleteTextReveal reveal:
                    if (current.Story.Wait is FieldTextWait fieldDelivery)
                    {
                        if (fieldDelivery.Token != reveal.Wait || fieldDelivery.Revealed)
                            return Reject(current, "stale-or-wrong-text-delivery", "wait");
                        current = ProgramRunner.Commit(current, current.Active, ExplorationTextRunner.FinishDelivery(
                            current.Story.Copy(current.Story.Cursor, fieldDelivery with { Revealed = true, DeliverySkipped = skippedDelivery })), observations, skippedDelivery ? "text-delivery-skipped" : "text-revealed");
                        break;
                    }
                    if (current.Story.Wait is not W1TextWait delivering || delivering.Token != reveal.Wait || delivering.Revealed)
                        return Reject(current, "stale-or-wrong-text-delivery", "wait");
                    current = ProgramRunner.Commit(current, current.Active, delivering.AtInput ?
                        current.Story.Copy(current.Story.Cursor, delivering with { Revealed = true, DeliverySkipped = skippedDelivery }) : FinishWait(current.Story),
                        observations, skippedDelivery ? "text-delivery-skipped" : "text-revealed");
                    break;
                case CompleteMusic completedMusic:
                    if (current.Story.Music is not { EndStep: not null, ActualDone: false } playing ||
                        playing.DeliverySkipped || playing.Generation != completedMusic.Generation || playing.Cue != completedMusic.Cue)
                        return Reject(current, "stale-or-wrong-music", "music");
                    current = ProgramRunner.Commit(current, current.Active, current.Story.Copy(current.Story.Cursor, current.Story.Wait,
                        music: playing with { ActualDone = !skippedDelivery, DeliverySkipped = skippedDelivery }), observations, skippedDelivery ? "music-delivery-skipped" : "music-actual-completed", playing.Cue);
                    current = ExplorationMusicRunner.Finish(current, observations);
                    break;
                case CompleteJoinMusicWait join:
                    if (current.Story.Wait is not MusicWait { LogicalDone: true } joinWait || joinWait.Token != join.Wait ||
                        current.Story.Music is not { ActualDone: false } recruitment ||
                        !CompleteJoinMusicWait.CanConfirm(current, definition.Exploration!))
                        return Reject(current, "join-music-confirm-unavailable", "wait");
                    current = ProgramRunner.Commit(current, current.Active, current.Story.Copy(current.Story.Cursor, joinWait,
                        music: recruitment with { DeliverySkipped = true }), observations, "music-delivery-skipped", recruitment.Cue);
                    current = ExplorationMusicRunner.Finish(current, observations);
                    break;
                case CompletePresentation completion:
                    if (completion.Kind == PresentationCueKind.EndingCredits || current.Story.Wait is EndingCreditsWait)
                    {
                        if (skippedDelivery || completion.Kind != PresentationCueKind.EndingCredits ||
                            current.Story.Wait is not EndingCreditsWait credits || credits.Token != completion.Wait || credits.Running)
                            return Reject(current, "stale-or-wrong-presentation", "presentation");
                        bool mount = credits.Phase == EndingCreditsPhase.AwaitMount;
                        var delivered = mount ? current.Story.Copy(current.Story.Cursor, credits with {
                            Phase = EndingCreditsPhase.EntryFade, Token = new(current.ObservationSequence + 1) }) : FinishWait(current.Story);
                        current = ProgramRunner.Commit(current, current.Active, delivered, observations,
                            mount ? "ending-credits-mounted" : "ending-credits-removed");
                        break;
                    }
                    if (completion.Kind == PresentationCueKind.EndingKiss || current.Story.Wait is EndingKissWait)
                    {
                        if (skippedDelivery || completion.Kind != PresentationCueKind.EndingKiss ||
                            current.Story.Wait is not EndingKissWait kiss || kiss.Token != completion.Wait ||
                            kiss.Phase == EndingKissPhase.Running)
                            return Reject(current, "stale-or-wrong-presentation", "presentation");
                        bool mount = kiss.Phase == EndingKissPhase.AwaitMount;
                        var delivered = mount ? current.Story.Copy(current.Story.Cursor,
                            new EndingKissWait(new(current.ObservationSequence + 1), EndingKissPhase.Running, 0)) : FinishWait(current.Story);
                        current = ProgramRunner.Commit(current, current.Active, delivered, observations,
                            mount ? "ending-kiss-mounted" : "ending-kiss-removed");
                        break;
                    }
                    if (current.Story.Wait is ScenePaletteWait scenePalette)
                    {
                        if (scenePalette.Token != completion.Wait || completion.Kind != PresentationCueKind.ScenePalette || scenePalette.ActualDone || !scenePalette.LogicalDone)
                            return Reject(current, "stale-or-wrong-presentation", "presentation");
                        current = current.WithStory(current.Story.Copy(current.Story.Cursor, scenePalette with { ActualDone = true }));
                        current = ScenePaletteRunner.Finish(current, observations);
                        break;
                    }
                    if (current.Story.Wait is NodWait nodCompletion)
                    {
                        if (nodCompletion.Token != completion.Wait || completion.Kind != PresentationCueKind.Gesture || (nodCompletion.ActualDone || nodCompletion.DeliverySkipped))
                            return Reject(current, "stale-or-wrong-presentation", "presentation");
                        current = ProgramRunner.Commit(current, current.Active, current.Story.Copy(current.Story.Cursor,
                            nodCompletion with { ActualDone = !skippedDelivery, DeliverySkipped = skippedDelivery }), observations, skippedDelivery ? "nod-delivery-skipped" : "nod-presentation-completed");
                        current = FinishNod(current, observations);
                        break;
                    }
                    if (current.Story.Wait is FullFadeWait fade)
                    {
                        if (fade.Token != completion.Wait || fade.Kind != completion.Kind || (fade.ActualDone || fade.DeliverySkipped))
                            return Reject(current, "stale-or-wrong-presentation", "presentation");
                        current = ProgramRunner.Commit(current, current.Active,
                            current.Story.Copy(current.Story.Cursor, fade with { ActualDone = !skippedDelivery, DeliverySkipped = skippedDelivery }), observations,
                            skippedDelivery ? "presentation-delivery-skipped" : "presentation-completed", completion.Kind.ToString());
                        current = MapTransfer.FinishFade(current, observations);
                        break;
                    }
                    if (current.Story.Wait is not PresentationWait presenting || presenting.Token != completion.Wait || presenting.Cue.Kind != completion.Kind)
                        return Reject(current, "stale-or-wrong-presentation", "presentation");
                    var completedActive = current.Active;
                    if (presenting.Cue is { Kind: PresentationCueKind.Gesture, Resource: "nod" or "shake-head", Entity: { } nodded })
                    {
                        var entity = ProgramRunner.Entity(current, nodded);
                        completedActive = new ActiveExploration(current.Exploration!.WithEntity(entity with { Motion = entity.Motion with { AnimationCounter = 0 } }));
                    }
                    if (presenting is { Cue: { Kind: PresentationCueKind.Gesture, Resource: "shiver", Entity: { } shivered }, Restore: { } restore })
                    {
                        var entity = ProgramRunner.Entity(current, shivered);
                        completedActive = new ActiveExploration(current.Exploration!.WithEntities(current.Exploration.AllEntities.Select(row => row.Slot == entity.Slot
                            ? row with { Motion = row.Motion with { AnimationCounter = restore.AnimationCounter, FlagsB = (byte)(row.Motion.FlagsB & ~8) } } : row), restore.SpriteSize));
                    }
                    current = ProgramRunner.Commit(current, completedActive, FinishWait(current.Story), observations, skippedDelivery ? "presentation-delivery-skipped" : "presentation-completed", completion.Kind.ToString());
                    break;
                case EntitySpriteReady sprite:
                    var spriteWorld = current.Exploration;
                    var spriteEntity = spriteWorld?.AllEntities.FirstOrDefault(entity => entity.Slot == sprite.Slot);
                    if (spriteEntity is null || !spriteEntity.WaitingForSprite || spriteEntity.SpriteRequest != sprite.Request || spriteEntity.SpriteReady == sprite.Request)
                        return Reject(current, "stale-or-wrong-sprite", "sprite");
                    bool facingReady = current.Story.Wait is EntitySpriteWait facingWait && facingWait.Slot == sprite.Slot && facingWait.Request == sprite.Request;
                    bool setReady = current.Story.Wait is EntitySetSpriteWait;
                    var mountedWorld = spriteWorld!.WithEntity(spriteEntity with
                        { SpriteReady = sprite.Request, WaitingForSprite = !(facingReady || setReady) });
                    current = ProgramRunner.Commit(current, new ActiveExploration(mountedWorld),
                        facingReady || (setReady && !mountedWorld.AllEntities.Any(entity => entity.WaitingForSprite)) ? FinishWait(current.Story) : current.Story,
                        observations, "entity-sprite-ready", sprite.Slot.ToString(System.Globalization.CultureInfo.InvariantCulture));
                    break;
                case NameMember name:
                    if (current.Story.Wait is not NameWait named || named.Token != name.Wait)
                        return Reject(current, "stale-or-wrong-wait", "wait");
                    if (NewGameName.Error(name.Name) is { } nameError) return Reject(current, nameError, "name");
                    var names = current.Story.Names.ToDictionary(pair => pair.Key, pair => pair.Value);
                    string nameKey = CharacterNames.Binding(definition, named.Member).Value;
                    if (name.Name.Length == 0) names.Remove(nameKey); else names[nameKey] = name.Name;
                    current = ProgramRunner.Commit(current, current.Active,
                        FinishWait(current.Story).Copy(NextCursor(current.Story), names: names), observations, "member-named", nameKey);
                    break;
                case ChooseDialogue choice:
                    if (current.Story.Wait is ChoiceWait { Work.Phase: ChoicePhase.Input } sourceChoice && sourceChoice.Token == choice.Wait)
                    {
                        current = ExplorationChoiceRunner.Answer(definition, current, choice.Yes, observations);
                        break;
                    }
                    if (current.Story.Wait is not ChoiceWait { Work: null } waiting || waiting.Token != choice.Wait)
                        return Reject(current, "stale-or-wrong-wait", "wait");
                    current = ProgramRunner.Commit(current, current.Active,
                        FinishWait(current.Story).Copy(!choice.Yes && waiting.NoTarget is { } noTarget ? noTarget : NextCursor(current.Story),
                            flags: waiting.ResultFlag is { } resultFlag ? ProgramRunner.Flags(current.Story, resultFlag, choice.Yes) : null), observations,
                        "dialogue-chosen", choice.Yes ? "yes" : "no");
                    break;
                case ChoiceHeldInput held:
                    if (current.Story.Wait is not ChoiceWait { Work.Phase: ChoicePhase.Entry or ChoicePhase.Release } heldWait || heldWait.Token != held.Wait)
                        return Reject(current, "choice-held-unavailable", "wait");
                    current = ExplorationChoiceRunner.Held(current, held.Held, observations);
                    break;
                case PollChoice poll:
                    if (!current.CanWaitForChoice || current.Story.Wait!.Token != poll.Wait || ((int)poll.Input & ~127) != 0)
                        return Reject(current, "choice-input-unavailable", "wait");
                    current = ExplorationChoiceRunner.Poll(definition, current, poll.Input, observations);
                    break;
                case AdvanceSimulation advance:
                    if (current.Story.Wait is ChoiceWait { Work: { Automatic: false } })
                        return Reject(current, "explicit-choice-input-required", "command");
                    if (!current.NeedsFieldWindowService &&
                        (current.Story.Wait is W1TextWait or FieldTextWait { LogicalDone: true } || current.CanWaitForText && !playerWait))
                        return Reject(current, "explicit-text-wait-required", "command");
                    if (advance.Ticks is < 1 or > 600 || advance.Wait != current.Story.Wait?.Token)
                        return Reject(current, "stale-or-wrong-wait", "wait");
                    if (current.Story.Wait is FieldSearchWait || current.NeedsFieldWindowService)
                    {
                        // Run the common view/window stage without an entity update or text poll.
                        for (int tick = 0; tick < advance.Ticks && current.NeedsFieldWindowService; tick++)
                        {
                            var story = ExplorationTextRunner.AfterEntities(current.Exploration!, current.Story);
                            current = ProgramRunner.Commit(current, current.Active, story.Copy(story.Cursor, story.Wait,
                                simulationTick: checked(story.SimulationTick + 1)), observations, "field-window-service");
                        }
                        return ProgramRunner.Result(current, observations);
                    }
                    if (current.Story.Wait is null && current.Story.Continuation is
                            ProgramContinuation.VictoryProgramFinished or ProgramContinuation.DefeatProgramFinished)
                        return ProgramRunner.Run(definition, current, observations, rules);
                    if (current.Story.Wait is EndingServiceWait && current.Story.Ending is { Running: false })
                        return Reject(current, "ending-awaiting-delivery", "wait");
                    if (current.Story.Wait is EndingCreditsWait { Running: false })
                        return Reject(current, "credits-awaiting-presentation", "wait");
                    if (current.Story.Wait is EndingKissWait { Phase: not EndingKissPhase.Running })
                        return Reject(current, "kiss-awaiting-presentation", "wait");
                    if (current.Story.Wait is NodWait { LogicalDone: true })
                        return Reject(current, "nod-awaiting-presentation", "wait");
                    if (current.Story.Wait is SceneEndWait or ScenePaletteWait { LogicalDone: true })
                        return Reject(current, "scene-palette-awaiting-presentation", "wait");
                    if (current.Story.Wait is FullFadeWait { LogicalDone: true })
                        return Reject(current, "fade-awaiting-presentation", "wait");
                    if (current.Story.Wait is MusicWait { LogicalDone: true })
                        return Reject(current, "music-awaiting-presentation", "wait");
                    if (current.Story.TextSettings is not null && current.Story.Wait is PresentationWait
                        { Cue.Kind: PresentationCueKind.Sound or PresentationCueKind.PreviousMusic or PresentationCueKind.SoundFade or PresentationCueKind.SoundCut })
                        return Reject(current, "audio-delivery-only", "wait");
                    bool existingFieldInput = current.StopReason == SessionStopReason.PlayerInput &&
                        current.Story.Cursor is null && current.Story.Wait is null;
                    for (int tick = 0; tick < advance.Ticks; tick++)
                    {
                        if (current.Story.Wait is EndingServiceWait endingStep)
                        {
                            current = EndingWitchRunner.Tick(definition, current, observations);
                            if (current.Story.Wait?.Token != endingStep.Token)
                                return ProgramRunner.Run(definition, current, observations, rules);
                            continue;
                        }
                        if (current.Story.Wait is EndingCreditsWait creditsStep)
                        {
                            current = EndingCreditsRunner.Tick(definition, current, creditsStep, observations);
                            if (current.Story.Wait?.Token != creditsStep.Token) break;
                            continue;
                        }
                        if (current.Story.Wait is EndingKissWait kissStep)
                        {
                            current = EndingKissRunner.Tick(definition, current, kissStep, observations);
                            if (current.Story.Wait?.Token != kissStep.Token) break;
                            continue;
                        }
                        if (current.Story.Wait is ScenePaletteWait)
                        {
                            current = ScenePaletteRunner.Tick(definition, current, observations);
                            if (current.Story.Wait is null) return ProgramRunner.Run(definition, current, observations, rules);
                            if (current.Story.Wait is ScenePaletteWait { LogicalDone: true }) break;
                            continue;
                        }
                        if (current.Story.Wait is MusicWait helper)
                        {
                            current = Service(definition, current, observations, "music-helper-service");
                            current = ExplorationMusicRunner.Finish(current, observations);
                            if (current.Story.Wait?.Token != helper.Token) return ProgramRunner.Run(definition, current, observations, rules);
                            if (current.Story.Wait is MusicWait { LogicalDone: true }) return ProgramRunner.Result(current, observations);
                            continue;
                        }
                        if (current.Story.Wait is ChoiceWait { Work: { Automatic: true } } boundChoice)
                        {
                            current = Service(definition, current, observations, "choice-mandatory-service");
                            current = ExplorationChoiceRunner.Advance(current, observations);
                            if (current.Story.Wait?.Token != boundChoice.Token) return ProgramRunner.Run(definition, current, observations, rules);
                            if (current.Story.Wait is ChoiceWait { Work.Automatic: false }) return ProgramRunner.Result(current, observations);
                            continue;
                        }
                        if (current.Story.Wait is NodWait nod)
                        {
                            current = Service(definition, current, observations, "nod-service");
                            var progressed = nod with { Elapsed = nod.Elapsed + 1 };
                            current = ProgramRunner.Commit(current, current.Active, current.Story.Copy(current.Story.Cursor, progressed),
                                observations, progressed.Elapsed == 10 ? "nod-lowered" : progressed.Elapsed == 30 ? "nod-restored" : "nod-progress");
                            current = FinishNod(current, observations);
                            if (current.Story.Wait?.Token != nod.Token) return ProgramRunner.Run(definition, current, observations, rules);
                            if (progressed.LogicalDone) return ProgramRunner.Result(current, observations);
                            continue;
                        }
                        if (current.Story.Wait is ZoneArrivalWait)
                        {
                            string caller = current.Story.EventCaller is ItemEventContext ? "item-event" : "zone";
                            current = Service(definition, current, observations, caller + "-return-service");
                            var player = current.Exploration!.PlayerEntity;
                            var motion = player.Motion;
                            // The arrival service can issue the zone init's sprite request on
                            // its last movement tick. Keep the action alive to consume its receipt
                            // before the field handoff replaces the player's script.
                            if (!player.WaitingForSprite && motion.X == motion.XDestination && motion.Y == motion.YDestination)
                            {
                                current = ProgramRunner.Commit(current, current.Active, current.Story.Copy(null,
                                    clearEventCaller: true, entityServices: current.Story.EventCaller is ItemEventContext ? true : null),
                                    observations, caller + "-finished");
                                return ProgramRunner.Run(definition, current, observations, rules);
                            }
                            continue;
                        }
                        if (current.Story.Wait is PortraitMovementWait portraitWait)
                        {
                            current = Service(definition, current, observations, "portrait-window-service");
                            current = ExplorationPortraitRunner.Advance(current, observations);
                            if (current.Story.Wait?.Token != portraitWait.Token) return ProgramRunner.Run(definition, current, observations, rules);
                            continue;
                        }
                        if (current.Story.Wait is PortraitPoseWait)
                        {
                            current = Service(definition, current, observations, "portrait-pose-service");
                            current = ProgramRunner.Commit(current, current.Active, ExplorationPortraitRunner.FinishClosedPose(current.Story),
                                observations, "portrait-pose-held");
                            return ProgramRunner.Run(definition, current, observations, rules);
                        }
                        if (current.Story.Wait is FieldTextWait or ViewWait or TextCloseWait)
                        {
                            var token = current.Story.Wait.Token;
                            current = current.WithStory(ExplorationTextRunner.BeforeService(current.Story));
                            if (current.Story.Ending is { Mounted: true })
                            {
                                current = EndingWitchRunner.Service(definition, current, observations, true);
                                if (current.Story.Wait?.Token != token) return ProgramRunner.Run(definition, current, observations, rules);
                                if (current.Story.Wait is FieldTextWait { LogicalDone: true }) return ProgramRunner.Result(current, observations);
                                continue;
                            }
                            current = Service(definition, current, observations, "text-mandatory-service");
                            var returningScript = current.Story.Wait is ViewWait { ScriptReturn: true, FinalService: true };
                            var returnSource = current.Story.Cursor;
                            var callersBefore = current.Story.Callers;
                            var servicedStory = ExplorationTextRunner.AfterService(current.Story);
                            current = ProgramRunner.Commit(current, current.Active, servicedStory,
                                observations, "text-work-advanced");
                            if (current.Story.Wait?.Token != token) return ProgramRunner.Run(definition, current, observations, rules,
                                returningScript ? [ProgramRunner.ControlRead(current, returnSource!.Value, "ScriptReturn", callersBefore)] : null);
                            if (current.Story.Wait is FieldTextWait { LogicalDone: true }) return ProgramRunner.Result(current, observations);
                            continue;
                        }
                        if (current.Story.Wait is FullFadeWait or WarpLoadWait)
                        {
                            var token = current.Story.Wait.Token;
                            current = ExplorationMusicRunner.BeforeService(current, observations);
                            current = current.Story.Wait is FullFadeWait
                                ? MapTransfer.FadeTick(definition, current, observations)
                                : MapTransfer.LoadTick(definition, current, observations, rules);
                            if (current.Story.Wait?.Token != token)
                                return ProgramRunner.Run(definition, current, observations, rules);
                            if (current.Story.Wait is FullFadeWait { LogicalDone: true })
                                return ProgramRunner.Result(current, observations);
                            continue;
                        }
                        current = ExplorationMusicRunner.BeforeService(current, observations);
                        bool entityUpdates = current.Story.EntityServices ?? (current.Story.Wait is DialogueWait { InputFirstEntityService: { } enabled }
                            ? enabled : current.Story.Wait is EntityEventFacingWait || current.Story.Cursor is not { } location ||
                                definition.Programs[location.Program].EntitiesRunning);
                        var pendingMove = (current.Story.Wait as EntityWait)?.PendingMove;
                        bool ordinarySprites = current.HasOrdinaryFieldTime;
                        EntityActionTickResult? tickResult = entityUpdates && current.Exploration is { } world
                            ? EntityActionRunner.Tick(world, pendingMove, current.Story.Flags,
                                fieldControl: existingFieldInput || pendingMove is not null, ordinarySprites: ordinarySprites, inBattle: current.Story.EnteringBattle is not null) : null;
                        var active = tickResult is not null ? new ActiveExploration(MapEventDispatcher.FieldRoof(tickResult.World, current.Story)) : current.Active;
                        if (ordinarySprites && active is ActiveExploration ordinary && tickResult?.Failure is null)
                            active = new ActiveExploration(OrdinaryFieldService.Sprites(ordinary.World));
                        var story = active is ActiveExploration serviced ? ExplorationTextRunner.AfterEntities(serviced.World, current.Story) : current.Story;
                        foreach (int sound in tickResult?.Sounds ?? [])
                            current = ProgramRunner.Commit(current, active, story, observations, "entity-sound", sound.ToString(System.Globalization.CultureInfo.InvariantCulture));
                        if (tickResult?.Failure is { } failure)
                        {
                            story = story.Copy(story.Cursor, story.Wait, simulationTick: checked(story.SimulationTick + 1));
                            current = ProgramRunner.Commit(current, active, story, observations, "entity-action-stopped", failure.Field);
                            return ProgramRunner.Failure(current, observations, failure);
                        }
                        if (story.Wait is EntityWait { PendingMove: not null } fieldMove && tickResult?.FieldMove is { } field)
                        {
                            if (field.Moved && tickResult.World.TravelMode == FieldTravelMode.Walking && story.StepCounter is > 0)
                                story = story.Copy(story.Cursor, story.Wait, stepCounter: (short)(story.StepCounter.Value - 1));
                            story = story.Copy(null, field.Moved && field.Event?.Kind != ExplorationEventKind.Warp
                                ? new EntityWait(fieldMove.Token, tickResult.World.Player, field.Event?.Program) : null,
                                simulationTick: checked(story.SimulationTick + 1));
                            current = ProgramRunner.Commit(current, active, story, observations, "simulation-tick");
                            if (field.Moved && tickResult.World.TravelMode == FieldTravelMode.Walking &&
                                PartyDetailsQuery.LeaderMovementSound(definition, tickResult.World.Party) is { } stepSound)
                                current = ProgramRunner.Commit(current, active, story, observations, "entity-sound",
                                    stepSound.ToString(System.Globalization.CultureInfo.InvariantCulture));
                            if (field.VehicleEvent == 5)
                            {
                                var motion = tickResult.World.PlayerEntity.Motion;
                                var berth = new RaftBerth(tickResult.World.Map, new(motion.XDestination / 384, motion.YDestination / 384));
                                current = ProgramRunner.Commit(current, active, story.Copy(new(RaftRuntime.Landing, 0), raft: berth),
                                    observations, "raft-landing-started");
                                return ProgramRunner.Run(definition, current, observations, rules);
                            }
                            if (field.VehicleEvent == 3)
                            {
                                bool aligned = RaftRuntime.Aligned(tickResult.World);
                                current = ProgramRunner.Commit(current, active,
                                    aligned ? story.Copy(new(RaftRuntime.Boarding, 0)) : story,
                                    observations, aligned ? "raft-boarding-started" : "raft-boarding-missed");
                                return ProgramRunner.Run(definition, current, observations, rules);
                            }
                            if (field.VehicleEvent is 2 or 4)
                            {
                                current = ProgramRunner.Commit(current, active,
                                    story.Copy(new(field.VehicleEvent == 2 ? CaravanPrograms.Boarding : CaravanPrograms.Landing, 0)),
                                    observations, field.VehicleEvent == 2 ? "caravan-boarding-requested" : "caravan-landing-requested");
                                return ProgramRunner.Run(definition, current, observations, rules);
                            }
                            if (field.DoorOpened)
                                current = ProgramRunner.Commit(current, active, story, observations, "door-opened");
                            if (field.Event is { Kind: ExplorationEventKind.Warp } warp)
                            {
                                if (warp.Program is { } frontier)
                                    current = ProgramRunner.Commit(current, active, story.Copy(frontier), observations, "warp-program");
                                else
                                {
                                    current = ProgramRunner.Commit(current, active, story, observations, "warp-started");
                                    current = MapTransfer.BeginWarp(definition, current, warp, observations, rules);
                                }
                                return ProgramRunner.Run(definition, current, observations, rules);
                            }
                            current = ProgramRunner.Commit(current, active, story, observations,
                                field.Moved ? "movement-started" : "movement-blocked");
                            if (field.Event is { Kind: ExplorationEventKind.SourceZone } zone)
                            {
                                current = MapEventDispatcher.EnterZone(current, zone, entityUpdates, observations);
                                return ProgramRunner.Run(definition, current, observations, rules,
                                    fieldMoveToken: field.Moved ? fieldMove.Token : null);
                            }
                            if (!field.Moved) return ProgramRunner.Run(definition, current, observations, rules);
                            continue;
                        }
                        EntityWaitRelease? releasedEntityWait = null;
                        if (story.Wait is EntityEventFacingWait)
                        { active = MapEventDispatcher.Face(current, active); story = story.Copy(story.Cursor,
                            entityServices: story.TextSettings is not null ? false : null); }
                        else if (story.Wait is PositionFlashWait pulse && active is ActiveExploration flashing)
                        {
                            if (pulse.Remaining > 1)
                                story = story.Copy(story.Cursor, pulse with { Remaining = pulse.Remaining - 1 });
                            else if (!pulse.Hidden && pulse.Counter == 0)
                                story = FinishWait(story);
                            else
                            {
                                if (!flashing.World.TryResolveEntity(pulse.Entity, out var entity))
                                    throw new BattleRuleException("program-entity", "program.entity", true);
                                active = new ActiveExploration(flashing.World.WithEntity(entity with { Visible = pulse.Hidden && pulse.OriginallyVisible }));
                                story = story.Copy(story.Cursor, pulse.Hidden
                                    ? pulse with { Hidden = false, Remaining = 2 * Math.Max(1, pulse.Counter - 15) }
                                    : pulse with { Hidden = true, Remaining = 2, Counter = pulse.Counter - 1 });
                            }
                        }
                        else if (story.Wait is TickWait timer)
                            story = timer.Remaining <= 1 ? FinishWait(story) : story.Copy(story.Cursor, timer with { Remaining = timer.Remaining - 1 });
                        else if (story.Wait is PhysicalEntityWait physical && active is ActiveExploration physicalWorld &&
                            Completed(CaravanRuntime.Physical(physicalWorld.World, physical.Slot), physical.Completion))
                            story = FinishWait(story);
                        else if (story.Wait is EntityWait entityWait && active is ActiveExploration explored &&
                            explored.World.TryResolveEntity(entityWait.Entity, out var awaitedEntity) &&
                            Completed(awaitedEntity, entityWait.Completion))
                        {
                            releasedEntityWait = new(entityWait.Token, entityWait.Entity, entityWait.Completion,
                                awaitedEntity.IsScriptIdle, awaitedEntity.Busy, awaitedEntity.Motion.IsMoving,
                                awaitedEntity.ActionCursor, story.Cursor, entityWait.AfterMotion);
                            story = story.Cursor is null ? story.Copy(entityWait.AfterMotion) : FinishWait(story);
                        }
                        story = story.Copy(story.Cursor, story.Wait, simulationTick: checked(story.SimulationTick + 1));
                        current = ProgramRunner.Commit(current, active, story, observations, playerWait ? "gameplay-wait" : "simulation-tick");
                        if (releasedEntityWait is not null)
                            observations[^1] = observations[^1] with { EntityWaitRelease = releasedEntityWait };
                        current = ExplorationPortraitRunner.Service(current, observations);
                        // Existing field input does not interrupt background ticks. Completing a
                        // wait or resuming a program still yields at its next control boundary.
                        if (story.Wait is null && !existingFieldInput)
                            return ProgramRunner.Run(definition, current, observations, rules);
                    }
                    return existingFieldInput ? ProgramRunner.Run(definition, current, observations, rules)
                        : ProgramRunner.Result(current, observations);
                default:
                    if (current.Story.Wait is not null || current.Story.Cursor is not null || current.Exploration is null)
                        return Reject(current, "program-owns-control", "command");
                    if ((command is Sf2.Remake.Application.Runtime.Move or Sf2.Remake.Application.Runtime.Interact) && current.Exploration.Definition.InputProgram is { } inputProgram)
                    {
                        current = ProgramRunner.Commit(current, current.Active, current.Story.Copy(inputProgram), observations, "map-input-program");
                        return ProgramRunner.Run(definition, current, observations, rules);
                    }
                    if (command is Move move) return Move(definition, current, move, observations, rules);
                    if (command is Interact interact) return Interact(definition, current, interact, observations, rules);
                    return Reject(current, "exploration-command", "command");
            }
            return ProgramRunner.Run(definition, current, observations, rules);
        }
        catch (MapTransfer.FadeServiceFailure error) { return ProgramRunner.Failure(error.Snapshot, observations, error.Failure); }
        catch (BattlePolicyFault error) { return ProgramRunner.Failure(current, observations, error); }
        catch (BattleRuleException error) { return ProgramRunner.Failure(current, observations, error); }
    }

    private static SessionResult Move(ScenarioDefinition definition, SessionSnapshot current, Move move, List<SessionObservation> observations, SessionRules rules)
    {
        if (!Enum.IsDefined(move.Direction)) return Reject(current, "invalid-direction", "direction");
        var world = current.Exploration!;
        var player = world.PlayerEntity;
        if (player.Busy) return Reject(current, "entity-busy", "player");
        // Admission sees the same control policy as the later player service, without
        // publishing setup or advancing motion/entities before that service.
        var controlled = world.Population is null && world.Definition.Caravan is null ? world : world.WithEntity(player with
            { Motion = EntityActionRunner.ControlledMotion(player.Motion) });
        var preview = MapEventDispatcher.Move(controlled, move.Direction, current.Story.Flags);
        if (preview.Outcome.Event is { Kind: ExplorationEventKind.Warp } warp)
        {
            if (warp.Unavailable is { } unavailable)
            {
                // OpenDoor precedes the warp lookup. Keep its working-layout copy even
                // when the new marker leads to a frontier and travel stops on this side.
                if (preview.Outcome.DoorOpened)
                    current = ProgramRunner.Commit(current, new ActiveExploration(world.WithLayout(preview.World.Layout)),
                        current.Story, observations, "door-opened");
                return FieldSearch.Feedback(current, new(FieldSearchKind.Unavailable, [], Message: unavailable), prior: observations);
            }
            if (warp.LoadMode == MapLoadMode.Rebuild && warp.DestinationMap is { } target &&
                definition.Exploration!.Maps[target].Battles.Any(candidate => candidate.Unavailable) &&
                BattleEntry.First(definition, current.Story, definition.Exploration.Maps[target], rules,
                    MapTransfer.Destination(warp, preview.World.PlayerEntity.Position))
                    is { Unavailable: true } route)
            {
                current = ProgramRunner.Commit(current, current.Active, current.Story, observations, "battle-entry-unavailable", route.Encounter);
                return FieldSearch.Feedback(current, new(FieldSearchKind.Unavailable, []), prior: observations);
            }
            if (warp.Program is null)
            {
                try { MapTransfer.Validate(definition, current, preview.World, warp, rules); }
                catch (BattleRuleException error) when (error.Code is "board-only-map" or "unsupported-field-bonus")
                {
                    return Reject(current, error.Code, error.Field);
                }
            }
        }
        else if (!preview.Outcome.Moved && !preview.Outcome.DoorOpened && preview.Outcome.VehicleEvent is null && preview.Outcome.Event?.Kind != ExplorationEventKind.SourceZone)
            return ProgramRunner.Result(ProgramRunner.Stop(ProgramRunner.Commit(current,
                new ActiveExploration(world.WithEntity(player with { Motion = player.Motion with
                    { Facing = preview.World.PlayerEntity.Motion.Facing } })), current.Story, observations, "movement-blocked"),
                SessionStopReason.PlayerInput), observations);
        var wait = new EntityWait(new(current.ObservationSequence + 1), world.Player, PendingMove: move.Direction);
        return ProgramRunner.Result(ProgramRunner.Commit(current, current.Active, current.Story.Copy(null, wait),
            observations, "movement-requested"), observations);
    }

    private static SessionResult Interact(ScenarioDefinition definition, SessionSnapshot current, Interact command,
        List<SessionObservation> observations, SessionRules rules)
    {
        var world = current.Exploration!;
        if (definition.Exploration!.Programs.ContainsKey(CaravanPrograms.Service) &&
            CaravanRuntime.ServiceTarget(current) == command.Entity)
        {
            current = ProgramRunner.Commit(current, current.Active, current.Story.Copy(new(CaravanPrograms.Service, 0),
                eventCaller: new CaravanEntryContext()),
                observations, "caravan-service-requested");
            return ProgramRunner.Run(definition, current, observations, rules);
        }
        if (!world.Entities.TryGetValue(command.Entity, out var entity) || !entity.Visible)
            return Reject(current, "missing-interaction-entity", "entity");
        if (!ExplorationInteractionQuery.InReach(current, command.Entity))
            return Reject(current, "interaction-range-or-facing", "entity");
        var entry = ExplorationInteractionQuery.Event(definition, current, command.Entity);
        if (entry?.Program is not { } program) return Reject(current, "no-interaction", "entity");
        if (entry.Unavailable is { } unavailable)
            return FieldSearch.Feedback(current, new(FieldSearchKind.Unavailable, [], Message: unavailable), prior: observations);
        current = MapEventDispatcher.Interact(definition, current, entry, command.Entity, observations);
        return ProgramRunner.Run(definition, current, observations, rules);
    }

    private static SessionSnapshot FinishNod(SessionSnapshot current, List<SessionObservation> observations)
    {
        if (current.Story.Wait is not NodWait { LogicalDone: true } nod || !(nod.ActualDone || nod.DeliverySkipped)) return current;
        var entity = ProgramRunner.Entity(current, nod.Entity);
        var world = current.Exploration!.WithEntity(entity with { Motion = entity.Motion with { AnimationCounter = 0 } });
        current = ProgramRunner.Commit(current, new ActiveExploration(world), FinishWait(current.Story), observations, "nod-returned", nod.Entity.Value);
        observations[^1] = observations[^1] with { Entity = nod.Entity, Before = entity.Motion.AnimationCounter, After = 0 };
        return current;
    }

    private static ProgramLocation? NextCursor(StoryState story) => story.Cursor is { } cursor ? ProgramRunner.Next(cursor) : null;
    internal static SessionSnapshot Service(ScenarioDefinition definition, SessionSnapshot current,
        List<SessionObservation> observations, string kind, bool musicServiced = false, bool? entityEnabled = null, string? detail = null)
    {
        if (current.Story.Ending is { Mounted: true }) return EndingWitchRunner.Service(definition, current, observations, false);
        if (!musicServiced) current = ExplorationMusicRunner.BeforeService(current, observations);
        if (current.Story.ReturningFromBonus)
        {
            var stopped = current.Story;
            return ProgramRunner.Commit(current, current.Active, stopped.Copy(stopped.Cursor, stopped.Wait,
                logicalText: ExplorationTextRunner.ServiceWindow(stopped.LogicalText),
                simulationTick: checked(stopped.SimulationTick + 1)), observations, kind, detail);
        }
        bool enabled = entityEnabled ?? current.Story.EntityServices ?? (current.Story.Wait is not TextCloseWait { CallerReturn: true } &&
            (current.Story.Cursor is not { } cursor || definition.Exploration!.Programs[cursor.Program].EntitiesRunning));
        var tick = enabled ? EntityActionRunner.Tick(current.Exploration!, storyFlags: current.Story.Flags, inBattle: current.Story.EnteringBattle is not null) : null;
        var world = tick is null ? current.Exploration! : MapEventDispatcher.FieldRoof(tick.World, current.Story);
        var story = ExplorationTextRunner.AfterEntities(world, current.Story);
        story = story.Copy(story.Cursor, story.Wait, simulationTick: checked(story.SimulationTick + 1));
        current = ProgramRunner.Commit(current, new ActiveExploration(world), story, observations, kind, detail);
        if (tick?.Failure is { } failure) throw new MapTransfer.FadeServiceFailure(current, failure);
        return ExplorationPortraitRunner.Service(current, observations);
    }

    private static SessionSnapshot PollFieldText(ScenarioDefinition definition, SessionSnapshot current, List<SessionObservation> observations, bool accepting)
    {
        var wait = (FieldTextWait)current.Story.Wait!;
        var party = current.Exploration?.Party;
        var draw = BattleRandom.NextMain(party?.MainSeed ?? current.Battle.MainSeed, 256);
        string kind = wait.Wait2 ? "w2" : "w1";
        current = ProgramRunner.Commit(current, party is null ? ((ActiveBattle)current.Active) with
            { Battle = current.Battle.With(mainSeed: draw.After) } :
            new ActiveExploration(current.Exploration!.WithParty(party.WithSeeds(draw.After, party.ThinkingSeed))), current.Story,
            observations, "rng-text-" + kind);
        observations[^1] = observations[^1] with { Before = draw.Before, After = draw.After, RandomRange = draw.Range, RandomValue = draw.Value };
        var window = current.Story.LogicalText!;
        if (wait.Wait2)
        {
            int indicator = current.Story.LogicalView!.HideWindows ? 1 : window.Indicator;
            window = window with { IndicatorVisible = indicator >= 7, Indicator = indicator <= 1 ? 20 : indicator - 1 };
        }
        current = CopyTextSeed(current, current.Story.Copy(current.Story.Cursor, wait, logicalText: window),
            (byte)draw.Value, observations);
        current = Service(definition, current, observations, "text-" + kind + "-wait");
        return ProgramRunner.Commit(current, current.Active, current.Story, observations, "text-" + kind + "-input", accepting ? "accept" : "none");
    }

    private static SessionSnapshot CopyTextSeed(SessionSnapshot current, StoryState story, byte value,
        List<SessionObservation> observations)
    {
        var party = current.Exploration?.Party;
        uint thinking = ((uint)value << 24) | ((party?.ThinkingSeed ?? current.Battle.ThinkingSeed) & 0x00FFFFFFu);
        current = ProgramRunner.Commit(current, party is null ? ((ActiveBattle)current.Active) with
            { Battle = current.Battle.With(thinkingSeed: thinking) } :
            new ActiveExploration(current.Exploration!.WithParty(party.WithSeeds(party.MainSeed, thinking))),
            story.Copy(story.Cursor, story.Wait, randomSeedCopy: value), observations, "text-seed-copy");
        observations[^1] = observations[^1] with { After = value };
        return current;
    }

    private static SessionSnapshot PollW1(SessionSnapshot current, List<SessionObservation> observations, bool accepting)
    {
        var world = current.Exploration!;
        var party = world.Party;
        var draw = BattleRandom.NextMain(party.MainSeed, 256);
        current = ProgramRunner.Commit(current, new ActiveExploration(world.WithParty(
            party.WithSeeds(draw.After, party.ThinkingSeed))),
            current.Story, observations, "rng-text-w1");
        observations[^1] = observations[^1] with { Before = draw.Before, After = draw.After, RandomRange = draw.Range, RandomValue = draw.Value };
        current = CopyTextSeed(current, current.Story, (byte)draw.Value, observations);
        // The admitted caller suppresses entity services and has a closed portrait.
        // This is the logical WaitForVInt opportunity preceding the input decision.
        current = ProgramRunner.Commit(current, current.Active, current.Story.Copy(current.Story.Cursor, current.Story.Wait,
            simulationTick: checked(current.Story.SimulationTick + 1)), observations, "text-w1-wait");
        return ProgramRunner.Commit(current, current.Active, current.Story, observations, "text-w1-input", accepting ? "accept" : "none");
    }

    private static bool Completed(ExplorationEntity entity, EntityWaitCompletion completion) => completion switch
    {
        EntityWaitCompletion.ScriptIdle => entity.IsScriptIdle,
        EntityWaitCompletion.MotionStopped => !entity.Motion.IsMoving,
        _ => !entity.Busy,
    };

    private static StoryState FinishWait(StoryState story)
    {
        bool legacyClose = story.Wait is DialogueWait { Mode: TextDisplayMode.Single, CloseOnAcknowledgement: true };
        return story.Copy(NextCursor(story), textWindow: legacyClose ? new ClosedTextWindow() : story.TextWindow,
            portraitWindow: legacyClose ? new UnknownPortraitWindow() : story.PortraitWindow);
    }
    private static SessionResult Reject(SessionSnapshot current, string code, string field) => BattleCommandDispatcher.Reject(current, code, field);

}
