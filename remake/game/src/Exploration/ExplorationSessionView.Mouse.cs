using Godot;
using Sf2.Remake.Application.Runtime;
using Sf2.Remake.Application.Runtime.Exploration;
using Sf2.Remake.GodotAdapter.Input;

namespace Sf2.Remake.GodotAdapter.Exploration;

public sealed partial class ExplorationSessionView
{
    internal UI.MemberPageView? NativeMembers => _mandatory?.NativeMembers ?? _partyStatus?.NativeMembers;
    private readonly MenuPointer _choicePointer = new();
    private readonly MenuPointer _worldPointer = new();
    private WaitToken? _pointerChoice;
    private bool ChoiceButtonsHeld => GetWindow().HasFocus() && (_input.GameplayHeld || Godot.Input.IsMouseButtonPressed(MouseButton.Left) ||
        Godot.Input.IsMouseButtonPressed(MouseButton.Right));

    private void RefreshChoicePointer()
    {
        var token = (_session?.Current.Story.Wait as ChoiceWait)?.Token;
        if (_pointerChoice == token) return;
        _pointerChoice = token;
        _choicePointer.Cancel();
        _choicePointer.ResetHover();
        _dialogueView.Panel.Choices.ResetFocus();
    }

    internal void HandlePointer(InputEvent input)
    {
        if (ServiceActive)
        {
            _worldPointer.Suspend();
            if (_handedOff || _battleHandoffPending || _skipRequiresRelease || !GetWindow().HasFocus() ||
                !CanProcess() || !IsVisibleInTree() || PresentationFailure is not null)
            { SuspendServices(); return; }
            if (_session!.Current.Story.Wait is MandatoryItemWait) _mandatory.HandlePointer(input);
            else if (_session.Current.Story.Wait is SmithWait) _smith.HandlePointer(input);
            else if (_session.Current.Story.Wait is ShopWait) _shop.HandlePointer(input);
            else if (_session.Current.Story.Wait is CaravanWait) _caravan.HandlePointer(input);
            else _church.HandlePointer(input); return;
        }
        if (_partyStatus.Open) { _worldPointer.Suspend(); _partyStatus.HandlePointer(input); return; }
        if (_session is null || _handedOff || _battleHandoffPending || _skipRequiresRelease ||
            !GetWindow().HasFocus() || !CanProcess() || !IsVisibleInTree() || PresentationFailure is not null ||
            _partyStatus.Open)
        { _choicePointer.Suspend(); _worldPointer.Suspend(); return; }
        bool menuWasOpen = _fieldMenuActive;
        _fieldMenu.HandlePointer(input);
        if (menuWasOpen || _fieldMenuActive) { _worldPointer.Suspend(); Present(); return; }
        if (_session.Current.Story.Wait is not (FieldSearchWait or ChoiceWait))
        {
            _choicePointer.Suspend();
            if (input is not InputEventMouseButton worldButton ||
                worldButton.ButtonIndex is not (MouseButton.Left or MouseButton.Right))
                return;
            var area = UI.PresentationCanvas.UiRect(this);
            if (_dialogueView.Panel.IsVisibleInTree())
            {
                bool skip = worldButton.ButtonIndex == MouseButton.Right &&
                    (CanRequestDialogueSkip || BattleEntrySkip.Eligible(_session.Current));
                string? dlgId = worldButton.ButtonIndex == MouseButton.Left ? "confirm" : skip ? "skip" : null;
                object dlgBoundary = (_session.Current.SessionId, _session.Current.Story.Wait?.Token, true);
                if (_worldPointer.Read(worldButton, dlgId, area, dlgBoundary) is { } dlgAction)
                    HandleAction(dlgAction == "skip" ? GameAction.Cancel : GameAction.Confirm);
                return;
            }
            if (BattleEntrySkip.Eligible(_session.Current) && _session.Current.Story.EntrySkip is null)
            {
                string? skipId = worldButton.ButtonIndex == MouseButton.Right ? "skip" : null;
                object skipBoundary = (_session.Current.SessionId, "entry-skip");
                if (_worldPointer.Read(worldButton, skipId, area, skipBoundary) is not null)
                    HandleAction(GameAction.Cancel);
                return;
            }
            if (_session.Current.CanWaitAtInput && _session.Current.Story.Wait is null)
            {
                string? fieldId = worldButton.ButtonIndex == MouseButton.Right && CanOpenFieldMenu
                    ? "field-menu"
                    : worldButton.ButtonIndex == MouseButton.Left &&
                        (_session.QueryExplorationInteraction() is not null || _session.CanSearch)
                        ? "interact" : null;
                // WaitAtInput ticks increment Revision while standing still; key the free-walk gesture on map/player state.
                var exploration = _session.Current.Exploration;
                var leader = exploration?.AllEntities.Count > 0 ? exploration.AllEntities[0] : null;
                object fieldBoundary = (_session.Current.SessionId, exploration?.Map,
                    leader?.Motion.X, leader?.Motion.Y, leader?.Motion.Facing, _fieldMenuActive, CanOpenFieldMenu);
                if (_worldPointer.Read(worldButton, fieldId, area, fieldBoundary) is { } fieldAction)
                {
                    if (fieldAction == "field-menu") BeginFieldMenu();
                    else HandleAction(GameAction.Confirm);
                }
            }
            return;
        }
        _worldPointer.Suspend();
        _movementHold.Clear(_input); CancelFieldWait();
        if (_session.Current.Story.Wait is FieldSearchWait search)
        {
            if (input is not InputEventMouseButton searchButton) return;
            bool cancel = searchButton.ButtonIndex == MouseButton.Right;
            if (!cancel && !_dialogueView.Panel.IsVisibleInTree()) return;
            var area = cancel ? UI.PresentationCanvas.UiRect(this) : _dialogueView.Panel.GetGlobalRect();
            if (_choicePointer.Read(searchButton, area.HasPoint(searchButton.Position) ? "search" : null, area,
                (_session.Current.SessionId, search.Token)) is not null && (cancel || !RevealText()))
                Send(new Acknowledge(search.Token));
            return;
        }
        if (_session.Current.Story.Wait is not ChoiceWait choice) { _choicePointer.Suspend(); return; }

        var row = _dialogueView.Panel.Choices;
        bool ready = !_choiceRequiresRelease && TextRevealed && !_dialogueView.Panel.MoreBelow &&
            row.IsVisibleInTree() && (choice.Work is null || _session.Current.CanWaitForChoice);
        var hit = ready ? row.Hit(((InputEventMouse)input).Position) : (null, default(Rect2));
        if (input is InputEventMouseMotion motion)
        {
            if (_choicePointer.Moved(motion) && hit.Item1 is { } hovered)
            {
                bool yes = hovered == "Yes";
                if (choice.Work is { } work && work.Yes != yes)
                    Send(new PollChoice(choice.Token, yes ? ChoiceInput.Left : ChoiceInput.Right));
                else { row.Focus(yes); Present(); }
            }
            return;
        }
        if (input is not InputEventMouseButton button) return;
        if (!ready)
        {
            if (button.ButtonIndex is not (MouseButton.Left or MouseButton.Right)) return;
            var uiArea = UI.PresentationCanvas.UiRect(this);
            bool canReveal = button.ButtonIndex == MouseButton.Left && _dialogueView.Panel.IsVisibleInTree() &&
                (!TextRevealed || _dialogueView.Panel.MoreBelow);
            bool canSkip = button.ButtonIndex == MouseButton.Right &&
                (CanRequestDialogueSkip || BattleEntrySkip.Eligible(_session.Current)) &&
                _session.Current.Story.SegmentSkip is null && _session.Current.Story.EntrySkip is null;
            string? pendingId = canReveal ? "reveal" : canSkip ? "skip" : null;
            object pendingBoundary = (_session.Current.SessionId, choice.Token, "pending");
            if (_choicePointer.Read(button, pendingId, uiArea, pendingBoundary) is { } pendingAction)
            {
                if (pendingAction == "skip") HandleAction(GameAction.Cancel);
                else if (RevealText()) Present();
            }
            return;
        }
        if (button.ButtonIndex == MouseButton.Right) hit = ("No", UI.PresentationCanvas.UiRect(this));
        // Source polling changes revision every logical service. The live token/phase owns this gesture.
        object boundary = (_session.Current.SessionId, choice.Token, choice.Work?.Phase);
        if (_choicePointer.Read(button, hit.Item1, hit.Item2, boundary) is { } answer)
        {
            _choiceRequiresRelease = true;
            Send(new ChooseDialogue(choice.Token, answer == "Yes"));
        }
    }
}
