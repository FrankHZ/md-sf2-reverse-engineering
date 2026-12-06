using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;
using Sf2.Remake.Application.Content.Scenarios;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Exploration;

namespace Sf2.Remake.GodotAdapter.Battles;

// Finite authored text/camera delivery. Gameplay PC, aliases and control stay in GameSession.
internal sealed partial class BattleStoryView : Control
{
    private StoryDialoguePanel _panel = null!;
    private Label _text => _panel.Body;
    private GameInput _input = null!;
    private double _revealed;
    private Rect2 _subject;
    private Audio.SessionAudio? _audio;
    private ColorRect _black = null!;
    private GameSession _session = null!;
    private BattleMapViewport _map = null!;
    private ProgramWait? _wait;
    private ulong _mountedFrame;
    private bool _delivered;
    private ImageTexture? _portrait;
    private (int Id, byte Flags, bool Hd, bool Eyes, bool Mouth)? _portraitKey;
    private bool _subscribed;
    private string _effectiveLocale = "en";
    private string? _fallbackReason;
    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); MouseFilter = MouseFilterEnum.Ignore;
        _black = new ColorRect { Color = Colors.Black, MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        AddChild(_black); _black.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _panel = new StoryDialoguePanel { Name = "DialoguePanel" };
        AddChild(_panel); _panel.Choices.Hide(); _text.AutoTranslateMode = AutoTranslateModeEnum.Disabled;
        Hide();
    }
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || !CanProcess()) return;
        if (_text.VisibleCharacters >= 0)
        {
            _revealed = Math.Min(_text.GetTotalCharacterCount(), _revealed + delta * _input.Settings.CharactersPerSecond);
            _text.VisibleCharacters = (int)_revealed;
        }
        Hint();
    }
    internal bool CanRequestSkip => _wait is DialogueWait && _text.IsVisibleInTree() &&
        CanProcess() && GetWindow().HasFocus() && DialogueSegmentSkip.Eligible(_session.Current);

    private void Hint()
    {
        string hint = _wait is DialogueWait || _wait is FieldTextWait && _session.Current.CanWaitForText
            ? GameText.Get(Revealed ? _panel.MoreBelow ? "field.more" : "story.continue" : "field.reveal",
                _input.CompactHint(GameAction.Confirm)) : GameText.Get("story.in-progress");
        if (_session.Current.Story.SegmentSkip is not null) hint = GameText.Get("story.skipping-segment");
        else if (CanRequestSkip) hint += "    " + GameText.Get("story.skip-segment", _input.CompactHint(GameAction.Cancel));
        if (_input.Settings.ShowDebugDiagnostics && _wait is DialogueWait && _text.IsVisibleInTree() &&
            GameText.Language == "zh-CN" && _fallbackReason is { } reason)
            hint += "\n" + GameText.Get("localization.fallback", reason);
        _panel.SetHint(hint);
    }
    private bool Revealed => _text.VisibleCharacters < 0 || _text.VisibleCharacters >= _text.GetTotalCharacterCount();
    internal void Configure(GameSession session, BattleMapViewport map, GameInput input, Audio.SessionAudio? audio)
    {
        Unsubscribe(); ReleasePortrait(); _wait = null; _subject = default;
        _effectiveLocale = "en"; _fallbackReason = null;
        _audio = audio; _session = session; _map = map; _input = input;
        Subscribe();
    }
    private void Subscribe()
    { if (_map is not null && !_subscribed) { _map.SubjectChanged += ObserveSubject; _subscribed = true; } }
    private void Unsubscribe()
    { if (_map is not null && _subscribed) { _map.SubjectChanged -= ObserveSubject; _subscribed = false; } }
    private void ReleasePortrait()
    {
        if (_panel is not null) _panel.Portrait.Texture = null;
        _portrait?.Dispose(); _portrait = null; _portraitKey = null;
    }
    public override void _EnterTree() => Subscribe();
    public override void _Notification(int what)
    {
        if (what != NotificationVisibilityChanged) return;
        if (IsVisibleInTree()) Subscribe();
        else { ReleasePortrait(); Unsubscribe(); }
    }
    public override void _ExitTree()
    { Unsubscribe(); ReleasePortrait(); }
    private void ObserveSubject(Rect2 subject) => _subject = PresentationCanvas.WorldRectToUi(GetViewportRect(), subject);
    internal void Present()
    {
        var current = _session.Current;
        if (!SessionPresentationOwner.BattleStory(current)) { Hide(); _panel.Present(false, false, false, default, "", false); _wait = null; return; }
        Show(); Subscribe();
        if (_wait?.Token != current.Story.Wait?.Token)
        { _mountedFrame = Engine.GetProcessFrames(); _delivered = false; _revealed = 0; _panel.ResetReading();
            _text.VisibleCharacters = _input.Settings.TextMode == "instant" ? -1 : 0; }
        _wait = current.Story.Wait;
        _black.Visible = current.Story.EnteringBattle?.ResetAfterBonus is not null &&
            _wait is PresentationWait { Cue.Kind: PresentationCueKind.FadeOut or PresentationCueKind.BattleLoad };
        _effectiveLocale = "en"; _fallbackReason = null;
        if (_wait is DialogueWait dialogue && _session.Definition.Exploration is not null)
        {
            var display = GameText.Dialogue(dialogue, _session);
            _text.Text = display.Text; _effectiveLocale = display.EffectiveLocale; _fallbackReason = display.Reason;
        }
        else if (_wait is FieldTextWait field && _session.Definition.Exploration is { } world)
        {
            var display = GameText.Field(field, world);
            _text.Text = display.Text; _effectiveLocale = display.EffectiveLocale; _fallbackReason = display.Reason;
        }
        else
        {
            _text.Text = _wait is DialogueWait authored ? _session.Definition.Texts[authored.Text] : "";
            if (_wait is DialogueWait) _fallbackReason = "unmigrated-consumer";
        }
        _map.PresentStoryCamera(current);
        var portrait = current.Story.PortraitWindow as OpenPortraitWindow;
        if (portrait is not null && _session.Definition.Exploration?.Visuals is { } visuals)
        {
            var visual = visuals.Portraits[portrait.Portrait];
            var key = (portrait.Portrait, portrait.Flags, _input.Settings.GraphicsMode == "hd" && visual.HdRaster is not null,
                portrait.Work?.EyesClosed == true, portrait.Work?.MouthOpen == true);
            if (_portraitKey != key)
            {
                ReleasePortrait();
                var tiles = Enumerable.Range(0, 64).ToArray();
                foreach (var change in key.Item4 ? visual.Eyes! : [])
                    tiles[change.Y * 8 + change.X] = change.AlternateY * 8 + change.AlternateX;
                foreach (var change in key.Item5 ? visual.Mouth! : [])
                    tiles[change.Y * 8 + change.X] = change.AlternateY * 8 + change.AlternateX;
                _portrait = ExplorationRasterImages.Portrait(visual, tiles, mirror: (portrait.Flags & 0x40) != 0, hd: key.Item3);
                _portraitKey = key;
            }
            _panel.MountPortrait(_portrait!, portrait.Work?.Y ?? 0);
        }
        else ReleasePortrait();
        bool open = _wait is DialogueWait || current.Story.TextWindow is OpenTextWindow || portrait is not null;
        _panel.Present(_wait is DialogueWait or FieldTextWait, _portrait is not null, ((portrait?.Flags ?? 0) & 0x80) != 0,
            _subject, "", open);
        Hint();
    }
    private bool DeliveryReady => !_delivered && IsVisibleInTree() && CanProcess() && Engine.GetProcessFrames() > _mountedFrame;
    internal SessionCommand? Consume()
    {
        if (!DeliveryReady) return null;
        if (_wait is FieldTextWait field)
        {
            if (!field.Revealed && Revealed && _text.IsVisibleInTree()) return new CompleteTextReveal(field.Token);
            return field.LogicalDone || _session.Current.CanWaitForText ? null : new AdvanceSimulation(field.Token);
        }
        if (_wait is TextCloseWait close) return new AdvanceSimulation(close.Token);
        if (_wait is PresentationWait { Cue.Kind: PresentationCueKind.Sound } sound &&
            _session.Current.Story.ReturningFromBonus)
        {
            if (_audio?.MusicCue != sound.Cue.Resource) return null;
            _delivered = true; return new CompletePresentation(sound.Token, sound.Cue.Kind);
        }
        if (_wait is PresentationWait camera && _map.CameraSettled)
        { _delivered = true; return new CompletePresentation(camera.Token, camera.Cue.Kind); }
        if (_wait is TickWait ticks) return new AdvanceSimulation(ticks.Token);
        if (_wait is null && _session.Current.StopReason == SessionStopReason.SimulationWait) return new AdvanceSimulation();
        return null;
    }
    internal SessionCommand? Acknowledge(GameAction action)
    {
        if (DeliveryReady && action == GameAction.Confirm && _wait is FieldTextWait field && _text.IsVisibleInTree())
        {
            if (!Revealed) { _text.VisibleCharacters = -1; return null; }
            if (!field.Revealed) return new CompleteTextReveal(field.Token);
            if (_panel.ReadMore() || !_session.Current.CanWaitForText) return null;
            return new Acknowledge(field.Token);
        }
        if (!DeliveryReady || action != GameAction.Confirm || _wait is not DialogueWait dialogue || !_text.IsVisibleInTree()) return null;
        if (!Revealed) { _revealed = _text.GetTotalCharacterCount(); _text.VisibleCharacters = (int)_revealed; Hint(); return null; }
        if (_panel.ReadMore()) return null;
        _delivered = true; return new Acknowledge(dialogue.Token);
    }
    internal object Observe() => new { active = SessionPresentationOwner.BattleStory(_session.Current),
        cursor = _session.Current.Story.Cursor, callers = _session.Current.Story.Callers, token = _wait?.Token.Value,
        kind = _wait?.GetType().Name, text = _text.Text, visible = _text.IsVisibleInTree(),
        effectiveLocale = _effectiveLocale, fallbackReason = _fallbackReason,
        portrait = _portraitKey is { } portrait ? new { id = portrait.Id, flags = portrait.Flags,
            side = (portrait.Flags & 0x80) != 0 ? "right" : "left", resource = portrait.Hd ? "hd" : "original",
            visible = _panel.Portrait.IsVisibleInTree() } : null,
        delivered = _delivered, presented = Engine.GetProcessFrames() > _mountedFrame, suspended = !CanProcess(),
        panel = _panel.Observe(), visibleCharacters = _text.VisibleCharacters, totalCharacters = _text.GetTotalCharacterCount(),
        cameraSlot = _session.Current.Story.CameraEntitySlot, lists = _session.Current.Story.PartyLists };
}
