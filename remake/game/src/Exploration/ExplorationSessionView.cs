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

public sealed partial class ExplorationSessionView : Control
{
    [Signal]
    public delegate void SessionResultObservedEventHandler(string resultJson);

    // User signal connections identify the external capture itself, without a managed event bridge.
    private static readonly StringName ResourceDrawSignal = "ResourceDrawObserved";
    private static readonly StringName FactsSignal = "SessionFactsObserved";
    internal WorldViewportLayout WorldViewport { get; set; } = new();
    private bool _legacyCamera;
    public ExplorationSessionView()
    {
        AddUserSignal(ResourceDrawSignal);
        AddUserSignal(FactsSignal, [new Godot.Collections.Dictionary { ["name"] = "facts", ["type"] = (int)Variant.Type.Dictionary }]);
    }

    private void PublishResult(string boundary, CompletePresentation? completion = null)
    {
        if (!HasConnections(SignalName.SessionResultObserved) && !HasConnections(FactsSignal)) return;
        var result = _result!;
        var facts = new
        {
            boundary, sessionId = result.Snapshot.SessionId, revision = result.Snapshot.Revision,
            observationSequence = result.Snapshot.ObservationSequence, mode = result.Snapshot.Mode.ToString(),
            stopReason = result.StopReason.ToString(), failure = result.Failure,
            observations = completion is null ? result.Observations : Array.Empty<SessionObservation>(),
            programControlReads = completion is null ? result.ProgramControlReads ?? [] : [],
            completion = completion is null ? null : new
            {
                token = completion.Wait.Value, kind = completion.Kind.ToString(), processFrame = Engine.GetProcessFrames(),
            },
        };
        if (HasConnections(FactsSignal) && ObservationCapture.Find(this)?.IsAccepting() != false) EmitSignal(FactsSignal, ObservationCapture.ToDictionary(facts));
        if (HasConnections(SignalName.SessionResultObserved))
            EmitSignal(SignalName.SessionResultObserved, JsonSerializer.Serialize(facts));
    }

    private GameSession? _session;
    private SessionResult? _result;
    private Action<SessionResult>? _enterBattle;
    private bool _handedOff;
    private bool _battleMounted;
    private Action? _suspendEntryBattle;
    internal bool CanOpenHostMenu => _session?.Current.CanWaitAtInput == true && !PartyMenuOpen && !_battleMounted;
    internal bool PartyMenuOpen => _partyStatus?.Open == true || _fieldMenuActive;
    internal void RefreshInputHints()
    {
        _partyStatus?.RefreshInputHints();
        _mandatory?.RefreshInputHints();
    }
    private Action? _releaseBattle;
    private ExplorationDialogueView _dialogueView = null!;
    private PartyStatusView _partyStatus = null!;
    internal Action? RequestServiceSave { get; set; }
    private readonly FieldReturnFeedback _returnFeedback = new();
    private Label _dialogue => _dialogueView.Panel.Body;
    private Label _help => _dialogueView.ActiveHint;
    private UI.StoryChoiceRow _choice => _dialogueView.Panel.Choices;
    private Label _choiceYes => _choice.Yes;
    private Label _choiceNo => _choice.No;
    private bool _choiceRequiresRelease;
    private PanelContainer _failurePanel = null!;
    private Label _failureLabel = null!, _failureHint = null!;
    private GameInput _input = null!;
    private readonly ExplorationMovementHold _movementHold = new();
    private double _revealed { get => _dialogueView.Revealed; set => _dialogueView.Revealed = value; }
    private WaitToken? _textDeliveryToken;
    private ulong _textDeliveryFrame;
    private bool _speechSoundToggle;
    private double _tickTime;
    private bool _resumeAutomatic;
    private bool _waitingAtInput;
    private ulong _nextWaitMicros;
    private ulong _lastWaitFrame;
    private ExplorationState? _lastWorld;
    private ExplorationPresentation? _presentation;
    private EndingCreditsWindow? _creditsView;
    private EndingKissWindow? _kissView;
    private sealed record AuthoredEntityDraw(int Slot, int? Sprite, float X, float Y, float Radius,
        ushort Size, bool Visible, long Request, ulong Frame);
    private readonly Dictionary<int, AuthoredEntityDraw> _authoredDraws = [];
    private Rect2 _authoredGround;
    private SessionAudio? _audio;
    private SessionFailure? PresentationFailure => _result?.Failure ??
        (_fieldMenu?.AssetError is { } fieldError ? new SessionFailure(SessionFailureKind.AdapterError,
            "field-menu-resource-invalid", "presentation.fieldMenu", fieldError) : null) ??
        (_mandatory?.AssetError is { } mandatoryError ? new SessionFailure(SessionFailureKind.AdapterError,
            "mandatory-item-resource-invalid", "presentation.mandatoryItem", mandatoryError) : null) ??
        (_smith?.AssetError is { } smithError ? new SessionFailure(SessionFailureKind.AdapterError,
            "smith-resource-invalid", "presentation.smith", smithError) : null) ??
        (_church?.AssetError is { } churchError ? new SessionFailure(SessionFailureKind.AdapterError,
            "church-menu-resource-invalid", "presentation.churchMenu", churchError) : null) ??
        (_presentation?.Error is { } error ? new(SessionFailureKind.AdapterError,
            "presentation-unavailable", "presentation", error) :
            _dialogueView?.FallbackReason == "display-operands" ? new(SessionFailureKind.AdapterError,
                "display-operands", "presentation.text", "Text display operands are unavailable; delivery is retained.") : null);

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        MouseFilter = MouseFilterEnum.Ignore;
        var ui = UI.PresentationCanvas.Mount(this, "FieldUi", UI.PresentationCanvas.Field);
        _creditsView = new(ui);
        _kissView = new EndingKissWindow(ui);
        _dialogueView = new ExplorationDialogueView { Name = "StoryDialogue" };
        _dialogueView.Panel.Choices.InvalidatePointer = _choicePointer.Cancel;
        ui.AddChild(_dialogueView);
        _partyStatus = new PartyStatusView { Name = "PartyStatus" };
        _partyStatus.SubmitField = (command, revision) =>
        {
            var current = _session!.Current;
            var result = _session.Submit(new(current.SessionId, revision, null, command));
            // An illegal/stale preparation stays a readable menu result, not a stopped presentation.
            if (result.Failure is null) { _result = result; PublishResult("submit"); Present(); }
            return result;
        };
        ui.AddChild(_partyStatus);
        _fieldMenu = new FieldMenuView { Name = "FieldMenu" }; ui.AddChild(_fieldMenu);
        _guidance = new FieldGuidanceView { Name = "FieldGuidance" }; ui.AddChild(_guidance);
        // Member/preparation pages cover the root diamond and retain their existing consumers.
        ui.MoveChild(_partyStatus, -1);
        MountServices(ui);
        // Keep a stopped presentation readable even when the world is held black.
        _failurePanel = new PanelContainer { Name = "FailurePanel", Position = new(240, 32),
            Size = new(1440, 140), Theme = UI.StoryTheme.Create(), MouseFilter = MouseFilterEnum.Ignore };
        _failureLabel = new Label { Name = "TransitionFailure", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        var failureCopy = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        ui.AddChild(_failurePanel); _failurePanel.AddChild(failureCopy); failureCopy.AddChild(_failureLabel);
        _failureHint = new Label { Name = "FailureHint", ThemeTypeVariation = UI.StoryTheme.HintRole,
            MouseFilter = MouseFilterEnum.Ignore };
        failureCopy.AddChild(_failureHint);
        _failurePanel.Hide();
        GetViewport().SizeChanged += RefreshViewport;
        GetWindow().FocusExited += SuspendPhysicalClock;
        VisibilityChanged += SuspendClock;
    }
    public override void _ExitTree()
    {
        SuspendPacing();
        ObservationCapture.Find(this)?.ViewDetached("exploration");
        _movementHold.Clear(_input);
        CancelFieldWait();
        GetViewport().SizeChanged -= RefreshViewport;
        GetWindow().FocusExited -= SuspendPhysicalClock;
        VisibilityChanged -= SuspendClock;
        DetachEnding(); _endingWhite = _endingRemoval = null;
        _creditsView?.Reset();
        _kissView?.Reset();
        _presentation?.Dispose();
    }

    public override void _Notification(int what)
    {
        if (what == NotificationPaused || what == NotificationUnpaused) SuspendClockCore(keepDirectReading: true);
        if (what == NotificationPaused || what == NotificationUnpaused ||
            what == NotificationDisabled || what == NotificationEnabled)
            QueueRedraw();
    }

    private void SuspendPhysicalClock() => SuspendClockCore(keepDirectReading: true);
    private void SuspendClock() => SuspendClockCore(keepDirectReading: false);

    private void SuspendClockCore(bool keepDirectReading)
    {
        SuspendPacing();
        CancelMenuEntry("save-entry-paused");
        if (!keepDirectReading || _readingConfirmation is not { Direct: true }) _readingConfirmation = null;
        if (!keepDirectReading || _joinMusicConfirmation is not { Direct: true }) _joinMusicConfirmation = null;
        _choicePointer.Suspend();
        if (_input is not null) _movementHold.Clear(_input);
        _partyStatus?.Suspend();
        _fieldMenu?.Suspend();
        SuspendServices();
        if (PresentationFailure is not null) HideServices();
        SuspendEntrySkip();
        SuspendDialogueSkip();
        CancelFieldWait();
        _tickTime = 0;
        _resumeAutomatic = true;
        _choiceRequiresRelease = true;
    }

    private void CancelFieldWait()
    {
        _waitingAtInput = false; _nextWaitMicros = 0;
        _input?.DisarmWait();
    }

    private void SubmitFieldWait()
    {
        _lastWaitFrame = Engine.GetProcessFrames();
        _nextWaitMicros = Time.GetTicksUsec() + 16667;
        Send(_session!.Current.CanWaitForChoice ? new PollChoice(_session.Current.Story.Wait!.Token) :
            _session.Current.CanWaitForText ? new WaitForText(_session.Current.Story.Wait!.Token) : new WaitAtInput());
    }

    private bool TextRevealed => _dialogue.VisibleCharacters < 0 || _dialogue.VisibleCharacters >= _dialogue.GetTotalCharacterCount();
    private bool CanSubmitWait => _session is { } session && !session.Current.NeedsFieldWindowService &&
        (session.Current.CanWaitAtInput || session.Current.CanWaitForText && TextRevealed || session.Current.CanWaitForChoice && !_choiceRequiresRelease);

    internal void Begin(GameSession session, SessionResult result, GameInput input, SessionAudio audio, Action<SessionResult> enterBattle,
        Action<SessionResult> prepareBattle, Action? releaseBattle = null, bool preparing = false, Action? suspendEntryBattle = null)
    {
        _session = session; _result = result; _input = input; _enterBattle = enterBattle; _churchSaveRequested = false;
        _returnFeedback.Begin(result);
        _movementHold.Clear(input);
        if (session.Current.Story.Display?.Visibility == Sf2.Remake.Application.Content.Scenarios.FullFadeVisibility.Black)
            Modulate = Colors.Black;
        if (!preparing) PublishAttachment();
        _audio = audio; audio.Observe(result);
        _releaseBattle = releaseBattle;
        _battleMounted = releaseBattle is not null;
        _suspendEntryBattle = suspendEntryBattle;
        DetachEnding(); _endingWhite = _endingRemoval = null;
        _creditsView?.Reset();
        _kissView?.Reset();
        _presentation = new(this, session.Definition.Exploration!, input.Settings, () =>
        {
            prepareBattle(_result!);
            _battleMounted = true;
            _lastWorld = null;
            _dialogueView.Hide();
            QueueRedraw();
        }, audio, WorldViewport);
        _presentation.ResetTerrainPhase(session.Current.Story.SimulationTick);
        _presentation.DialoguePanel = _dialogueView.Panel;
        TextureFilter = TextureFilterEnum.Nearest;
        Present();
    }

    internal void PublishAttachment() => PublishResult("attach");

    internal string? PrepareSettledAttachment()
    {
        _presentation!.PrepareSettledField(_session!.Current);
        return PresentationFailure?.Message;
    }

    public override void _Process(double delta)
    {
        _choicePointer.ReleaseIfNeutral();
        _worldPointer.ReleaseIfNeutral();
        if (_session is null) return;
        _input.AllowAcceleration(CanAccelerate);
        if (!IsVisibleInTree() || !CanProcess() || PresentationFailure is not null)
        { SuspendClock(); return; }
        ReleaseDialogueSkipInput();
        if (!_input.GameplayHeld) _skipRequiresRelease = false;
        if (ServiceActive)
        {
            PresentServices(); _tickTime = 0; return;
        }
        if (_partyStatus.Open)
        { _partyStatus.Present(_session, _input); PresentFieldMenu(); _tickTime = 0; return; }
        if (!EndingOwnsView) PresentFieldMenu();
        if (_fieldMenuActive) { _tickTime = 0; return; }
        if (FinishEntryHandoff()) return;
        if (_handedOff || _session.Current.StopReason is SessionStopReason.Unsupported or SessionStopReason.Faulted) return;
        if (_resumeAutomatic) { delta = 0; _resumeAutomatic = false; }
        double gameplayDelta = GameplayDelta(delta);
        if (!ChoiceButtonsHeld) _choiceRequiresRelease = false;
        if (_session.Current.Story.Wait is ChoiceWait { Work.Phase: ChoicePhase.Entry } entry)
        { Send(new ChoiceHeldInput(entry.Token, ChoiceButtonsHeld)); return; }
        if (_session.Current.Story.Wait is ChoiceWait { Work.Phase: ChoicePhase.Release } release)
        {
            _tickTime = 0;
            if (!ChoiceButtonsHeld) Send(new ChoiceHeldInput(release.Token, false));
            return;
        }
        if (_session.Current.Story is { EntrySkip: null, SegmentSkip: null } && _dialogue.VisibleCharacters >= 0)
        {
            int before = _dialogue.VisibleCharacters;
            double revealDelta = AutomaticOpeningPlayback ? gameplayDelta : delta;
            _revealed = Math.Min(_dialogue.GetTotalCharacterCount(), _revealed + revealDelta * _input.Settings.CharactersPerSecond);
            _dialogue.VisibleCharacters = (int)_revealed;
            SpeakRevealedCharacters(before, _dialogue.VisibleCharacters);
        }
        _dialogueView.RefreshHint(_session, _input, _battleMounted, TextRevealed, CanAccelerate, AutomaticOpeningPlayback, CanRequestDialogueSkip);
        if (_session.Current.Exploration is { Definition.Caravan: not null } authored &&
            _session.Definition.Exploration!.Visuals is null)
            foreach (var entity in authored.AllEntities.Where(actor => actor.WaitingForSprite && actor.SpriteReady != actor.SpriteRequest))
                if (_authoredDraws.TryGetValue(entity.Slot, out var draw) && draw.Request == entity.SpriteRequest &&
                    draw.Sprite == entity.Sprite && draw.Size == entity.RenderSize)
                    Send(new EntitySpriteReady(entity.Slot, entity.SpriteRequest));
        if (UpdateEnding()) return;
        if (_creditsView?.Update(_session.Current, _session.Definition.Exploration!.Visuals) is { } creditsReceipt)
        {
            Send(creditsReceipt);
            _tickTime = 0;
            return;
        }
        if (_kissView?.Update(_session.Current, _session.Definition.Exploration!.Visuals?.EndingKiss) is { } receipt)
        {
            Send(receipt);
            _tickTime = 0;
            return;
        }
        if (!EndingOwnsView && _presentation is { } presentation)
        {
            var beforePresentation = _session.Current.Story.Wait?.Token;
            foreach (var completion in presentation.Update(gameplayDelta, _session.Current))
            {
                Send(completion);
                if (_handedOff || _battleHandoffPending || _result?.Failure is not null) return;
            }
            QueueRedraw();
            if (presentation.Error is not null) { SuspendEntrySkip(); SuspendDialogueSkip(); Present(); return; }
            if (beforePresentation != _session.Current.Story.Wait?.Token) { _tickTime = 0; return; }
        }
        if (_session.Current.Story.EntrySkip is not null)
        {
            Send(new AdvanceBattleEntrySkip());
            _tickTime = 0;
            return;
        }
        if (DriveDialogueSkip(gameplayDelta)) return;
        if (_session.Current.Story.Wait is FieldTextWait { InterruptibleDelay: true } delay && GetWindow().HasFocus() && _input.TextDelayInputHeld)
        { InterruptDelay(delay); return; }
        if (_session.Current.NeedsFieldWindowService)
        {
            _readingConfirmation = null;
            if (_waitingAtInput) CancelFieldWait();
            AdvanceProgramTime(gameplayDelta);
            return;
        }
        if (ContinueJoinMusicConfirmation() || ContinueReadingConfirmation()) return;
        WaitToken? deliveryToken = _session.Current.Story.Wait switch
        {
            W1TextWait { Revealed: false } delivery => delivery.Token,
            FieldTextWait { Revealed: false } delivery when _dialogueView.Panel.IsVisibleInTree() => delivery.Token,
            _ => null,
        };
        if (deliveryToken is { } deliveredToken && TextRevealed && !_dialogueView.Panel.MoreBelow)
        {
            _tickTime = 0;
            // Leave the completed projection mounted for a frame before a tail can close it.
            // This is delivery latency only, never a simulation opportunity.
            if (_textDeliveryToken != deliveredToken)
            { _textDeliveryToken = deliveredToken; _textDeliveryFrame = Engine.GetProcessFrames(); }
            else if (Engine.GetProcessFrames() > _textDeliveryFrame)
                Send(new CompleteTextReveal(deliveredToken));
            return;
        }
        CheckMenuEntry();
        if (!CanProcess()) return;
        if (UsesWalkingClock(_session.Current))
        { AdvanceOrdinaryTime(gameplayDelta); return; }
        if (_session.Current.CanWaitAtInput || _session.Current.CanWaitForText || _session.Current.CanWaitForChoice || _session.Current.Story.Wait is W1TextWait or FieldTextWait { LogicalDone: true })
        {
            // Text/choice input retains its explicit service contract.
            _tickTime = 0;
            if (!CanSubmitWait || !GetWindow().HasFocus() || !IsVisibleInTree() || !_input.WaitHeld || PresentationFailure is not null)
                CancelFieldWait();
            else if (_waitingAtInput && Engine.GetProcessFrames() != _lastWaitFrame && Time.GetTicksUsec() >= _nextWaitMicros)
                SubmitFieldWait(); // No batch or catch-up for missed repeat deadlines.
            return;
        }
        if (_waitingAtInput) CancelFieldWait();
        if (NeedsTicks(_session.Current)) AdvanceProgramTime(gameplayDelta);
        else _tickTime = 0;
    }

    internal bool HandleAction(GameAction action, bool repeating = false, bool direct = false)
    {
        if (MenuEntryPending) return false;
        _choicePointer.Cancel();
        _choicePointer.ResetHover();
        if ((!direct && !GetWindow().HasFocus()) || !CanProcess()) { SuspendClock(); return false; }
        bool direction = action is GameAction.Up or GameAction.Right or GameAction.Down or GameAction.Left;
        if (!direction) _movementHold.Clear(_input);
        if (action != GameAction.Wait) CancelFieldWait();
        if (EndingOwnsView && action is not (GameAction.Confirm or GameAction.Wait)) return false;
        if (_handedOff || !IsVisibleInTree() || _session is null || SessionPresentationOwner.IsBattle(_session.Current) || PresentationFailure is not null) return false;
        var current = _session.Current;
        if (current.Story.Wait is EndingCreditsWait || BlocksDialogueSkipInput) return false;
        if (current.Story.Wait is ChurchWait) { _church.Handle(action); return true; }
        if (current.Story.Wait is SmithWait) { _smith.Handle(action); return true; }
        if (current.Story.Wait is ShopWait) { _shop.Handle(action); return true; }
        if (current.Story.Wait is CaravanWait) { _caravan.Handle(action); return true; }
        if (current.Story.Wait is MandatoryItemWait) { _mandatory.Handle(action); return true; }
        if (_partyStatus.Open)
        {
            _movementHold.Clear(_input); CancelFieldWait();
            _partyStatus.Handle(action, _session, _input);
            Present(); return true;
        }
        if (_fieldMenuActive) { _fieldMenu.Handle(action); Present(); return true; }
        if (action == GameAction.Cancel && CanOpenFieldMenu && !_skipRequiresRelease)
        { BeginFieldMenu(); return true; }
        if (action == GameAction.Equipment && current.CanWaitAtInput && !_battleMounted)
        {
            SuspendPacing();
            _movementHold.Clear(_input); CancelFieldWait(); _returnFeedback.Dismiss();
            _partyStatus.Begin(_session, _input); Present(); return true;
        }
        if (current.CanWaitAtInput) _returnFeedback.Dismiss();
        if (direction && !direct)
        {
            if (!_movementHold.CanContinue(current)) _movementHold.Clear(_input);
            else if (!repeating) _movementHold.Pressed(Time.GetTicksUsec());
            // Direction changes during our own step take effect at its next input boundary.
            if (!current.CanWaitAtInput && _movementHold.CanContinue(current)) return false;
        }
        if ((!direct && _skipRequiresRelease) || _battleHandoffPending || current.Story.EntrySkip is not null) return false;
        if (!direct && action == GameAction.Cancel && BattleEntrySkip.Eligible(current) && GetWindow().HasFocus())
        {
            _skipRequiresRelease = true; _choiceRequiresRelease = true;
            return Send(new SkipBattleEntry()).Failure is null;
        }
        if (!direct && !repeating && action == GameAction.Cancel && CanRequestDialogueSkip && _dialogueView.Panel.IsVisibleInTree())
        { BeginDialogueSkip(current.Story.Wait!.Token); return true; }
        if (action == GameAction.Wait)
        {
            if (current.HasOrdinaryFieldTime) return false;
            if (!CanSubmitWait || !GetWindow().HasFocus() || !CanProcess()) { CancelFieldWait(); return false; }
            _waitingAtInput = true;
            SubmitFieldWait();
            return true;
        }
        SessionCommand? command = null;
        if (current.Story.Wait is ChoiceWait choice)
        {
            if (action == GameAction.Confirm && RevealText()) return true;
            if (choice.Work is not null)
            {
                if (!current.CanWaitForChoice || !direct && (_choiceRequiresRelease || !GetWindow().HasFocus()) || !CanProcess()) return false;
                ChoiceInput? input = action switch
                {
                    GameAction.Left => ChoiceInput.Left, GameAction.Right => ChoiceInput.Right,
                    GameAction.Up => ChoiceInput.Up, GameAction.Down => ChoiceInput.Down,
                    GameAction.Confirm => ChoiceInput.ConfirmC, GameAction.Cancel => ChoiceInput.Cancel, _ => null,
                };
                if (input is null) return false;
                command = new PollChoice(choice.Token, input.Value);
            }
            else
            {
                if (action is GameAction.Left or GameAction.Up or GameAction.Right or GameAction.Down)
                {
                    _dialogueView.Panel.Choices.Focus(action is GameAction.Left or GameAction.Up);
                    Present(); return true;
                }
                if (action is not (GameAction.Confirm or GameAction.Cancel) || !direct && _choiceRequiresRelease) return false;
                if (RevealText()) return true;
                command = new ChooseDialogue(choice.Token, action == GameAction.Confirm && _dialogueView.Panel.Choices.SelectedYes);
            }
        }
        else if (current.Story.Wait is FieldTextWait or W1TextWait)
        {
            if (current.Story.Wait is FieldTextWait { InterruptibleDelay: true } delay && GameInput.InterruptsTextDelay(action))
            {
                if (action == GameAction.Confirm) RevealText();
                InterruptDelay(delay);
            }
            else if (action == GameAction.Confirm) return ConfirmReading(direct);
            else return false;
            return true;
        }
        else if (current.Story.Wait is FieldSearchWait search)
        {
            if (action == GameAction.Confirm && _dialogueView.Panel.IsVisibleInTree() && RevealText()) return true;
            if (action == GameAction.Cancel || action == GameAction.Confirm && _dialogueView.Panel.IsVisibleInTree())
                command = new Acknowledge(search.Token);
        }
        else if (current.Story.Wait is DialogueWait)
        {
            return action == GameAction.Confirm && ConfirmReading(direct);
        }
        else if (action == GameAction.Confirm && current.Story.Wait is MusicWait join &&
            CompleteJoinMusicWait.CanConfirm(current, _session.Definition.Exploration!))
        {
            return ConfirmJoinMusic(join, direct);
        }
        else if (current.CanWaitAtInput)
        {
            command = action switch
            {
                GameAction.Up => new Move(ExplorationDirection.North), GameAction.Right => new Move(ExplorationDirection.East),
                GameAction.Down => new Move(ExplorationDirection.South), GameAction.Left => new Move(ExplorationDirection.West),
                _ => null,
            };
            if (action == GameAction.Confirm)
            {
                if (_session.QueryExplorationInteraction() is { } target) command = new Interact(target);
                else if (_session.CanSearch) command = new Search();
            }
        }
        if (command is null) return false;
        return Send(command).Failure is null;
    }

    private bool RevealText()
    {
        if (TextRevealed) return _dialogueView.Panel.ReadMore();
        _revealed = _dialogue.GetTotalCharacterCount();
        _dialogue.VisibleCharacters = (int)_revealed;
        return true;
    }

    private void SpeakRevealedCharacters(int before, int after)
    {
        if (_session?.Current is not { Story.TextWindow: OpenTextWindow } current) return;
        int speech;
        if (current.Story.Ending?.Speech is { } endingSpeech) speech = endingSpeech;
        else if (current is not { Exploration: { } world, Story.TextWindow: OpenTextWindow { Speaker: { } speaker } } ||
            !world.TryResolveEntity(speaker, out var entity) || entity.Sprite is not { } sprite ||
            _session.Definition.Exploration!.Visuals is not { } visuals ||
            !visuals.Sprites.TryGetValue(sprite, out var visual)) return;
        else speech = visual.Speech;
        // Source HandleDialogueTypewriting alternates non-space speech and resets at spaces.
        // Modern instant/reveal-all input deliberately skips incremental typewriting sounds.
        foreach (var character in _dialogue.Text.EnumerateRunes().Where(value => value.Value is not ('\r' or '\n'))
            .Skip(before).Take(after - before))
        {
            if (System.Text.Rune.IsWhiteSpace(character)) { _speechSoundToggle = false; continue; }
            _speechSoundToggle = !_speechSoundToggle;
            if (_speechSoundToggle) _audio?.PlayEffect(speech);
        }
    }

    private SessionResult Send(SessionCommand command, long? revision = null, bool recoverable = false)
    {
        var current = _session!.Current;
        return SendEnvelope(new(current.SessionId, revision ?? current.Revision, null, command), recoverable);
    }

    private SessionResult SendEnvelope(CommandEnvelope envelope, bool recoverable)
    {
        var current = _session!.Current;
        var command = envelope.Command;
        // Observe the actual adapter handoff before Submit can resume its caller.
        // The last draw keeps its own identity; this signal neither draws nor completes anything.
        if (command is CompletePresentation completion) PublishResult("presentation-completion-before-submit", completion);
        var submitted = _session.Submit(envelope);
        if (recoverable && submitted.Failure is not null && ReferenceEquals(current, submitted.Snapshot)) return submitted;
        _result = submitted;
        if (!EndingOwnsView) _presentation?.ObserveTransition(current, submitted);
        ObserveDialogueSkipEnd(current, submitted.Snapshot);
        bool loadedMap = submitted.Observations.Any(row => row.Kind == "map-transferred" || row.Kind == "program-instruction" && row.Detail == "LoadSceneMap");
        if (loadedMap || current.Exploration?.Map != submitted.Snapshot.Exploration?.Map)
            _presentation?.ResetTerrainPhase(submitted.Snapshot.Story.SimulationTick);
        bool fieldChanged = loadedMap || current.Exploration?.Definition != submitted.Snapshot.Exploration?.Definition;
        if (current.SessionId != submitted.Snapshot.SessionId || SessionPresentationOwner.IsBattle(submitted.Snapshot) ||
            submitted.Failure is not null || fieldChanged && !IsOpeningSequence)
            _input.DisarmAcceleration();
        _ = GameplayDelta(0);
        if (command is LeaveChurch { Save: true } && submitted.Failure is null) _churchSaveRequested = true;
        _movementHold.Observe(_input, current, _result, command);
        bool ordinaryTransition = UsesWalkingClock(current) != UsesWalkingClock(_session.Current);
        if (ordinaryTransition || !UsesWalkingClock(current) && current.Story.Wait?.Token != _session.Current.Story.Wait?.Token)
        {
            _tickTime = 0;
            if (ordinaryTransition) _resumeAutomatic = true;
        }
        if (!CanSubmitWait || current.Story.Wait?.Token != _session.Current.Story.Wait?.Token || _result.Failure is not null) CancelFieldWait();
        else if (!UsesWalkingClock(current)) _tickTime = 0;
        PublishResult("submit");
        bool skipping = current.Story.EntrySkip is not null || command is SkipBattleEntry;
        _audio?.Observe(_result, skipping);
        _audio?.ReconcileEntry(_session.Current);
        if (!skipping && _result.Failure is null && (command is ChooseDialogue || command is Acknowledge && (current.Story.TextSettings is null && current.Story.Wait is not (W1TextWait or FieldTextWait) ||
                _result.Observations.Any(row => row.Kind == "text-w2-accepted"))))
            _audio?.PlayEffect(67);
        if (!skipping && _result.Failure is null)
            foreach (var sound in _result.Observations.Where(row => row.Kind is "choice-sound" or "entity-sound"))
                _audio?.PlayEffect(int.Parse(sound.Detail!, System.Globalization.CultureInfo.InvariantCulture));
        if (!skipping && _result.Failure is null)
            foreach (var window in _result.Observations.Where(row => row.Kind == "portrait-window-moving"))
                _audio?.PlayEffect(65);
        if (_releaseBattle is not null && loadedMap)
        {
            _releaseBattle(); _releaseBattle = null; _battleMounted = false;
        }
        if (SessionPresentationOwner.IsBattle(_session.Current))
        {
            if (skipping || _skipRequiresRelease)
            {
                _battleHandoffPending = true;
                FinishEntryHandoff();
            }
            else { _handedOff = true; _enterBattle!(_result); }
            return submitted;
        }
        Present();
        if (_session.Current.Story.Wait is ChoiceWait { Work.Phase: ChoicePhase.Entry } entry)
            Send(new ChoiceHeldInput(entry.Token, ChoiceButtonsHeld));
        return submitted;
    }

    internal void InvalidateMenuPointers()
    { _fieldMenu?.Suspend(); _worldPointer.Suspend(); _choicePointer.Suspend(); SuspendServices(); }

    private void RefreshViewport()
    {
        if (_session is null || !IsVisibleInTree()) return;
        InvalidateMenuPointers();
        // Size signals still arrive while a menu owns the clock. Reframe before
        // arranging overlays and drawing, without servicing the paused session.
        if (!EndingOwnsView && !_handedOff && !_battleHandoffPending && !_battleMounted &&
            WorldViewport.ViewportSize != GetViewportRect().Size)
            _presentation?.UpdateCamera(0, _session.Current, reframe: true);
        Present(layoutOnly: true);
    }

    private void Present(bool layoutOnly = false)
    {
        if (_session is null) return;
        if (EndingOwnsView) { PresentEnding(); return; }
        RefreshChoicePointer();
        if (!layoutOnly && _battleMounted && _session.Current.Story.IsBattleEntryScene)
        { _suspendEntryBattle?.Invoke(); _battleMounted = false; }
        if (!layoutOnly && _session.Current.CanWaitAtInput && _releaseBattle is not null)
        { _releaseBattle(); _releaseBattle = null; _battleMounted = false; }
        if (!_battleMounted) _lastWorld = _session.Current.Exploration ?? _lastWorld;
        _dialogueView.Visible = PresentationFailure is null && !PartyMenuOpen && !ServiceActive &&
            _session.Current.Story.Wait is not (EndingKissWait or EndingCreditsWait);
        PresentServices(layoutOnly);
        _dialogueView.ReturnNotice = _returnFeedback.Notice(_session.Current);
        if (PresentationFailure is not null) _partyStatus.Hide();
        _partyStatus.Present(_session, _input);
        PresentFieldMenu();
        _dialogueView.Present(_session, _input, WorldViewport, _battleMounted, TextRevealed, CanAccelerate, AutomaticOpeningPlayback, CanRequestDialogueSkip);
        _failurePanel.Visible = PresentationFailure is not null;
        _failureLabel.Text = PresentationFailure is { } failure
            ? $"The scene has stopped.\n{failure.Message} ({failure.Code})" : "";
        if (_failurePanel.Visible) _creditsView?.Detach();
        if (_failurePanel.Visible) _failureHint.Text = $"{GameText.Get("system.entry")} → {GameText.Get("entry.quit-menu")}";
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (EndingOwnsView) { DrawRect(new(Vector2.Zero, Size), Colors.Black); return; }
        if (_lastWorld is not { } world) return;
        _presentation?.ObserveResources(HasConnections(ResourceDrawSignal) && ObservationCapture.Find(this)?.IsAccepting() != false);
        _presentation?.ObserveCamera(_legacyCamera || HasConnections(ResourceDrawSignal) || HasConnections(FactsSignal));
        var pickups = _session!.Current.Story.Wait is not (EndingKissWait or EndingCreditsWait) && _input.Settings.ModernGuidance && CanProcess() && !PartyMenuOpen && !MenuEntryPending &&
            !_battleMounted && !_handedOff && !_battleHandoffPending && PresentationFailure is null
            ? _session!.QueryUnclaimedFieldItems() : [];
        if (_presentation?.Draw(world, _session!.Current, pickups) == true)
        {
            if (HasConnections(ResourceDrawSignal)) EmitSignal(ResourceDrawSignal);
            return;
        }
        var bounds = WorldViewportLayout.FieldBounds(world);
        int left = (int)(bounds.Position.X / 24), top = (int)(bounds.Position.Y / 24);
        int right = (int)(bounds.End.X / 24) - 1, bottom = (int)(bounds.End.Y / 24) - 1;
        float cell = WorldViewportLayout.CellSize;
        Vector2 origin = (bounds.Position - WorldViewport.Origin) * WorldViewportLayout.PixelScale;
        var screen = WorldViewport.Screen;
        _authoredGround = screen;
        for (int y = top; y <= bottom; y++)
            for (int x = left; x <= right; x++)
            {
                var rectangle = new Rect2(origin + new Vector2((x - left) * cell, (y - top) * cell), new(cell - 1, cell - 1));
                if (!rectangle.Intersects(screen)) continue;
                rectangle = rectangle.Intersection(screen);
                bool blocked = (world.Layout[x, y] & 0xC000) == 0xC000;
                DrawRect(rectangle, world.Definition.Caravan is not null && (world.Layout[x, y] & 0x3C00) == 0x3800
                    ? new Color(0.12f, 0.34f, 0.55f) : (world.Layout[x, y] & 0x3C00) == 0x1400
                    ? new Color(0.3f, 0.55f, 0.25f) : blocked ? new Color(0.12f, 0.17f, 0.22f) : new Color(0.24f, 0.33f, 0.32f));
            }
        if (PresentationFailure is null)
            _presentation?.DrawPickupGlints(pickups, WorldViewport.Origin, screen);
        _authoredDraws.Clear();
        foreach (var entity in world.AllEntities)
        {
            var center = origin + new Vector2((entity.Motion.X / 384f - left + 0.5f) * cell,
                (entity.Motion.Y / 384f - top + 0.5f) * cell);
            float radius = cell * 0.28f * entity.RenderSize / 24f;
            bool visible = entity.Visible && entity.Motion.X >= left * 384 && entity.Motion.X <= right * 384 &&
                entity.Motion.Y >= top * 384 && entity.Motion.Y <= bottom * 384 &&
                screen.Encloses(new Rect2(center - Vector2.One * radius, Vector2.One * radius * 2));
            _authoredDraws[entity.Slot] = new(entity.Slot, entity.Sprite, center.X, center.Y, radius,
                entity.RenderSize, visible, entity.SpriteRequest, Engine.GetProcessFrames());
            if (!visible) continue;
            var color = entity.Entity == world.Player ? new Color(0.9f, 0.76f, 0.36f) : new Color(0.44f, 0.7f, 0.9f);
            if (entity.Sprite == 62) DrawRect(new(center - new Vector2(radius, radius * 0.7f), new Vector2(radius * 2, radius * 1.4f)), new Color(0.65f, 0.4f, 0.2f));
            else DrawCircle(center, radius, color);
            var facing = entity.Motion.Facing switch { 0 => Vector2.Right, 1 => Vector2.Up, 2 => Vector2.Left, _ => Vector2.Down };
            DrawLine(center, center + facing * radius, Colors.White, 2);
        }
    }

}
