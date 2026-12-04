using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;

namespace Sf2.Remake.GodotAdapter.Exploration;

public sealed partial class ExplorationSessionView
{
    private EndingWitchView? _witch;
    private object? _endingWhite, _endingRemoval;
    private bool EndingOwnsView => _session?.Current.Story is { Ending.Mounted: true } or { Wait: BonusBattleRequested };

    private void DetachEnding()
    {
        if (_witch is null) return;
        _witch.GetParent()?.RemoveChild(_witch);
        _witch.QueueFree();
        _witch = null;
    }

    private bool UpdateEnding()
    {
        var current = _session!.Current;
        if (current.Story.Ending is not { Mounted: true } state) return false;
        if (current.Story.Wait is PresentationWait { Cue.Kind: Sf2.Remake.Application.Content.Scenarios.PresentationCueKind.SoundFade } fade)
        {
            _audio!.BeginSceneEnd();
            Send(new CompletePresentation(fade.Token, fade.Cue.Kind));
            return true;
        }
        if (state.Phase == EndingPhase.LongHold) _audio!.FadeOut(state.Age / 30.0);
        if (_witch is null)
        {
            Modulate = Colors.White;
            var ui = _dialogueView.GetParent();
            _witch = new() { Name = "EndingWitch", Session = current.SessionId,
                Art = _session.Definition.Exploration!.Visuals!.EndingWitch!, MouseFilter = MouseFilterEnum.Ignore,
                TextureFilter = TextureFilterEnum.Nearest };
            ui.AddChild(_witch);
            ui.MoveChild(_witch, _dialogueView.GetIndex());
            _witch.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            _movementHold.Clear(_input); CancelFieldWait();
        }
        _witch.Project(current, _dialogueView.EffectiveLocale);
        if (!state.AwaitDraw || current.Story.Wait is not EndingServiceWait wait ||
            _witch.Session != current.SessionId || _witch.Drawn != (wait.Token, state.Phase)) return false;
        if (state.Phase == EndingPhase.WhiteDraw) _endingWhite = _witch.Submitted;
        if (state.Phase == EndingPhase.BlackDraw)
        {
            _endingRemoval = _witch.Submitted;
            DetachEnding();
        }
        Send(new SubmitEndingDraw(wait.Token, state.Phase));
        _tickTime = 0;
        return true;
    }

    internal bool DeliverCompletion(Guid session, long revision, WaitToken token, CompletionResult result) =>
        _session?.Current.SessionId == session && Send(new DeliverEndingCompletion(token, result), revision, recoverable: true).Failure is null;

    private void PresentEnding()
    {
        var current = _session!.Current;
        _fieldMenu.HideMenu(); _guidance.Hide(); _partyStatus.Hide();
        _dialogueView.Visible = current.Story.TextWindow is OpenTextWindow && PresentationFailure is null;
        if (current.Story.Wait is not BonusBattleRequested)
        {
            _dialogueView.Present(_session, _input, WorldViewport, false, TextRevealed, false, false, false);
            _dialogueView.HideContextHint();
        }
        _failurePanel.Visible = PresentationFailure is not null;
        if (_failurePanel.Visible)
        {
            DetachEnding();
            _failureLabel.Text = current.Story.Wait is BonusBattleRequested ? GameText.Get("ending.bonus-frontier") : PresentationFailure!.Message;
            _failureHint.Text = GameText.Get("entry.quit-menu");
        }
        QueueRedraw();
    }
}
