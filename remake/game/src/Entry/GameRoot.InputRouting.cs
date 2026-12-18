using Godot;
using Sf2.Remake.GodotAdapter.Input;

namespace Sf2.Remake.GodotAdapter;

public sealed partial class GameRoot
{
    private enum InputLayer
    {
        WindowQuit,
        WindowRecovery,
        Opening,
        Settings,
        NameEntry,
        SaveSlots,
        Entry,
        SystemMenu,
        Members,
        Gameplay,
    }

    // Single authoritative top-down priority stack shared by input dispatch (and future global hint bar).
    private InputLayer ActiveInputLayer()
    {
        if (_windowQuit is not null) return InputLayer.WindowQuit;
        if (_windowRecovery is not null) return InputLayer.WindowRecovery;
        if (_opening is not null) return InputLayer.Opening;
        if (_settings is not null) return InputLayer.Settings;
        if (_nameEntry is not null) return InputLayer.NameEntry;
        if (_slots is not null) return InputLayer.SaveSlots;
        if (_entry is not null) return InputLayer.Entry;
        if (_systemMenu is not null) return InputLayer.SystemMenu;
        if (ActiveNativeMembers is not null) return InputLayer.Members;
        return InputLayer.Gameplay;
    }

    private UI.MemberPageView? ActiveNativeMembers =>
        _entry is null && _slots is null && _systemMenu is null
            ? _exploration?.NativeMembers ?? _battle?.NativeMembers
            : null;

    private void WithUiInput(InputEvent input, Action<InputEvent> handler) =>
        UI.PresentationCanvas.WithUiInput(GetViewport().GetVisibleRect(), input, handler);

    private bool WithUiInput(InputEvent input, Func<InputEvent, bool> handler) =>
        UI.PresentationCanvas.WithUiInput(GetViewport().GetVisibleRect(), input, handler);

    public override void _Input(InputEvent input)
    {
        CheckMenuPressSpace(input);
        bool focused = GetWindow().HasFocus();
        try
        {
            _input?.AllowAcceleration(!_releaseBarrier &&
                (_opening?.View?.CanAccelerate == true || _exploration?.CanAccelerate == true || _battle?.CanAccelerate == true));
            _input?.ObserveAccelerationInput(input);
            if (!focused)
            {
                DrainInactiveInput(input);
                return;
            }
            if (BlockSettingsRelease(input)) { GetViewport().SetInputAsHandled(); return; }
            if (_exploration?.BlocksDialogueSkipInput == true || _battle?.BlocksDialogueSkipInput == true)
            {
                DrainInactiveInput(input);
                _exploration?.ReleaseDialogueSkipInput();
                _battle?.ReleaseDialogueSkipInput();
                return;
            }
            if (_releaseBarrier && input is not InputEventMouse)
            {
                _input?.Resolve(input); _input?.DisarmMovement();
                if (_input?.GameplayHeld == false) _releaseBarrier = false;
                GetViewport().SetInputAsHandled();
                return;
            }
            if (RouteWindowInput(input)) return;
            if (RouteOpeningInput(input)) return;

            switch (ActiveInputLayer())
            {
                case InputLayer.Settings: RouteSettingsInput(input); break;
                case InputLayer.NameEntry: RouteNameEntryInput(input); break;
                case InputLayer.SaveSlots: RouteSaveSlotsInput(input); break;
                case InputLayer.Entry: RouteEntryInput(input); break;
                case InputLayer.SystemMenu: RouteSystemMenuInput(input); break;
                case InputLayer.Members: RouteMembersInput(input); break;
                case InputLayer.Gameplay: RouteGameplayInput(input); break;
            }
        }
        finally
        {
            // Observe active input device/paradigm after routing so hint refreshes never
            // relayout or suspend pointer gestures before the triggering event completes.
            _input?.ObserveHintInput(input, focused);
        }
    }

    private void DrainInactiveInput(InputEvent input)
    {
        _input?.Resolve(input);
        _input?.DisarmMovement();
        _input?.DisarmWait();
        GetViewport().SetInputAsHandled();
    }

    private bool ActionBarCoversMouse(InputEvent input) =>
        input is InputEventMouse mouse && _actionBar is { Visible: true } bar &&
        bar.Covers(UI.PresentationCanvas.ToUiPoint(GetViewport().GetVisibleRect(), mouse.Position));

    private void RouteSettingsInput(InputEvent input)
    {
        var settings = _settings!;
        if (settings.CaptureInput(input))
        {
            DrainInactiveInput(input);
            return;
        }
        if (input is InputEventMouse)
        {
            if (ActionBarCoversMouse(input)) return;
            if (WithUiInput(input, settings.RoutePointer)) GetViewport().SetInputAsHandled();
            return;
        }
        if (_input?.Resolve(input, menuBack: true) is { } actionId) HandleSettingsAction(actionId, input);
        GetViewport().SetInputAsHandled();
    }

    private void RouteNameEntryInput(InputEvent input)
    {
        // Track pad button/axis releases and wait state without routing actions to
        // the name editor or the hidden slot/menu. Only keyboard and pointer GUI remain.
        _input?.Resolve(input); _input?.DisarmMovement(); _input?.DisarmWait();
        if (input is InputEventKey key) _nameEntry!.HandleKeyboard(key);
        else if (input is not InputEventMouse) GetViewport().SetInputAsHandled();
    }

    private void RouteSaveSlotsInput(InputEvent input)
    {
        var slots = _slots!;
        if (input is InputEventMouse)
        {
            if (ActionBarCoversMouse(input)) return;
            if (WithUiInput(input, slots.HandlePointerCancel)) GetViewport().SetInputAsHandled();
            return;
        }
        if (_input?.Resolve(input, menuBack: true) is { } action)
        {
            slots.Handle(action);
            GetViewport().SetInputAsHandled();
        }
    }

    private void RouteEntryInput(InputEvent input)
    {
        var entry = _entry!;
        if (input is InputEventMouse)
        {
            if (ActionBarCoversMouse(input)) return;
            if (WithUiInput(input, entry.HandlePointerCancel)) GetViewport().SetInputAsHandled();
            return;
        }
        if (_input?.Resolve(input, menuBack: true) is { } action)
        {
            entry.Handle(action);
            GetViewport().SetInputAsHandled();
        }
    }

    private void RouteSystemMenuInput(InputEvent input)
    {
        var systemMenu = _systemMenu!;
        if (input is InputEventMouse)
        {
            if (!systemMenu.Visible) return;
            if (ActionBarCoversMouse(input)) return;
            WithUiInput(input, systemMenu.HandlePointer);
            GetViewport().SetInputAsHandled();
            return;
        }
        if (_input?.Resolve(input, menuBack: true) is { } action)
        {
            systemMenu.Handle(action);
            GetViewport().SetInputAsHandled();
        }
    }

    private void RouteMembersInput(InputEvent input)
    {
        var members = ActiveNativeMembers!;
        if (input is InputEventMouse)
        {
            _input?.DisarmMovement();
            if (WithUiInput(input, members.RoutePointer)) GetViewport().SetInputAsHandled();
            return;
        }
        var action = _input?.Resolve(input,
            menuAtBase: _exploration?.SystemMenuBase == true || _battle?.SystemMenuBase == true,
            menuBack: _exploration?.MenuBack == true || _battle?.MenuBack == true);
        if (action is not null) DispatchGameplayAction(action.Value);
        GetViewport().SetInputAsHandled();
    }

    private void RouteGameplayInput(InputEvent input)
    {
        if (input is InputEventMouse)
        {
            if (ActionBarCoversMouse(input)) return;
            var rawViewport = GetViewport().GetVisibleRect();
            if (_exploration is { } field && GodotObject.IsInstanceValid(field) && field.IsVisibleInTree())
                UI.PresentationCanvas.WithUiInput(rawViewport, input, field.HandlePointer);
            else if (_battle?.IsVisibleInTree() == true) _battle.HandlePointer(input);
            GetViewport().SetInputAsHandled();
            return;
        }
        bool freshTargetNavigation = _battle?.NeedsFreshDirection == true;
        var action = _input?.Resolve(input, freshTargetNavigation,
            menuAtBase: _exploration?.SystemMenuBase == true || _battle?.SystemMenuBase == true,
            menuBack: _exploration?.MenuBack == true || _battle?.MenuBack == true);
        if (action is null) return;
        DispatchGameplayAction(action.Value);
        GetViewport().SetInputAsHandled();
    }

    private void DispatchGameplayAction(GameAction action)
    {
        if (_exploration?.MenuEntryPending == true)
        {
            if (action is GameAction.Cancel or GameAction.Menu) _exploration.CancelMenuEntry();
            return;
        }
        if (action == GameAction.Menu) ShowSystemMenu();
        else if (action == GameAction.Stay && _exploration?.CanRequestFieldSave == true) ShowSave();
        else if (_exploration is { } exploration && GodotObject.IsInstanceValid(exploration) && exploration.IsVisibleInTree())
            exploration.HandleAction(action);
        else if (_battle?.IsVisibleInTree() == true) _battle.HandleAction(action);
    }
}
