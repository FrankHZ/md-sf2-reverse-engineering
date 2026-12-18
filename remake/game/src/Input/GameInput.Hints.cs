using Godot;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter.Input;

internal enum InputParadigm { KeyboardMouse, KeyboardOnly, Gamepad }

internal sealed partial class GameInput
{
    // Display state only. Observation never resolves, consumes or manufactures an action.
    internal event Action? HintsChanged;
    private int? _hintPad;
    private string _hintLayout = "position";
    private InputParadigm _pcParadigm = InputParadigm.KeyboardMouse;
    private InputParadigm? _previewParadigm;
    private readonly Dictionary<(int Device, JoyAxis Axis), int> _hintAxes = [];
    private readonly HashSet<(int Device, JoyButton Button)> _hintButtons = [];
    private Vector2? _hintMouse;
    private Vector2? _hintMouseAnchor;
    private bool _hintFocused = true;

    internal InputParadigm Paradigm => _previewParadigm ?? (_hintPad is not null ? InputParadigm.Gamepad : _pcParadigm);
    internal bool KeyboardMouseHints => Paradigm != InputParadigm.Gamepad;
    internal bool UsingMouseHints => Paradigm == InputParadigm.KeyboardMouse;

    internal void SetPreviewParadigm(InputParadigm? paradigm)
    {
        if (_previewParadigm == paradigm) return;
        _previewParadigm = paradigm;
        HintsChanged?.Invoke();
    }

    internal void HintFocus(bool focused, Vector2? mousePosition = null)
    {
        _hintFocused = focused; _hintMouse = focused ? mousePosition : null;
        _hintMouseAnchor = focused ? mousePosition : null;
        if (!focused) return;
        _hintButtons.Clear(); _hintAxes.Clear();
        // Restoring focus is not a device choice. Existing holds need a new edge.
        foreach (int device in Godot.Input.GetConnectedJoypads())
        {
            foreach (JoyButton button in Enum.GetValues<JoyButton>().Where(b => b >= 0 && b < JoyButton.Max))
                if (Godot.Input.IsJoyButtonPressed(device, button)) _hintButtons.Add((device, button));
            foreach (JoyAxis axis in new[] { JoyAxis.LeftX, JoyAxis.LeftY, JoyAxis.RightX, JoyAxis.RightY, JoyAxis.TriggerLeft, JoyAxis.TriggerRight })
                _hintAxes[(device, axis)] = Deflection(Godot.Input.GetJoyAxis(device, axis));
        }
    }

    internal void HintDeviceChanged(int device, bool connected)
    {
        foreach (var key in _hintAxes.Keys.Where(key => key.Device == device).ToArray()) _hintAxes.Remove(key);
        _hintButtons.RemoveWhere(key => key.Device == device);
        if (!connected && _hintPad == device) ChooseHintDevice(null, _pcParadigm);
    }

    internal void ObserveHintInput(InputEvent input, bool focused)
    {
        bool valid = false;
        int? pad = null;
        InputParadigm nextPc = _pcParadigm;
        switch (input)
        {
            case InputEventKey { Pressed: true, Echo: false } keyEvent:
                valid = true;
                nextPc = keyEvent.Keycode switch
                {
                    Key.W or Key.A or Key.S or Key.D => InputParadigm.KeyboardMouse,
                    Key.Up or Key.Right or Key.Down or Key.Left or Key.Z or Key.X or Key.Enter or Key.KpEnter => InputParadigm.KeyboardOnly,
                    _ => _pcParadigm,
                };
                break;
            // Switch on button release (or deliberate hover motion) so a click never shifts
            // hint line count mid-gesture and cancels its own target row before release.
            case InputEventMouseButton { Pressed: false, DoubleClick: false, Device: >= 0 }:
                valid = true; nextPc = InputParadigm.KeyboardMouse; break;
            case InputEventMouseMotion { Device: >= 0 } mouse:
                if (_hintMouse is not { } previous || mouse.Relative == Vector2.Zero)
                {
                    _hintMouse = mouse.Position;
                    _hintMouseAnchor = mouse.Position;
                }
                else if (mouse.Position != previous)
                {
                    _hintMouse = mouse.Position;
                    var anchor = _hintMouseAnchor ?? previous;
                    _hintMouseAnchor ??= previous;
                    if (mouse.Relative.Length() >= MenuPointer.HoverThreshold ||
                        (mouse.Position - anchor).Length() >= MenuPointer.HoverThreshold)
                    {
                        valid = true;
                        nextPc = InputParadigm.KeyboardMouse;
                        _hintMouseAnchor = mouse.Position;
                    }
                }
                break;
            case InputEventJoypadButton button:
                var identity = (button.Device, button.ButtonIndex);
                if (!button.Pressed) _hintButtons.Remove(identity);
                else valid = _hintButtons.Add(identity);
                pad = button.Device; break;
            case InputEventJoypadMotion motion:
                var key = (motion.Device, motion.Axis);
                int direction = Deflection(motion.AxisValue);
                int previousDirection = _hintAxes.GetValueOrDefault(key);
                // Neutral hysteresis excludes drift and threshold chatter.
                if (Math.Abs(motion.AxisValue) < 0.35f) _hintAxes[key] = 0;
                else if (direction != 0)
                { _hintAxes[key] = direction; valid = direction != previousDirection; }
                pad = motion.Device; break;
        }
        if (valid && focused && _hintFocused) ChooseHintDevice(pad, nextPc);
    }

    private static int Deflection(float value) => Math.Abs(value) > 0.5f ? Math.Sign(value) : 0;
    private void ChooseHintDevice(int? device, InputParadigm pcParadigm)
    {
        if (device is not null) _hintMouseAnchor = _hintMouse;
        string layout = device is { } pad ? PadLayout(pad) : "position";
        if (_hintPad == device && _hintLayout == layout && _pcParadigm == pcParadigm) return;
        _hintPad = device; _hintLayout = layout; _pcParadigm = pcParadigm;
        HintsChanged?.Invoke();
    }
    private static string PadLayout(int device)
    {
        if (!Godot.Input.IsJoyKnown(device)) return "position";
        string name = Godot.Input.GetJoyName(device).ToLowerInvariant();
        if (name.Contains("xbox 360")) return "xbox360";
        if (name.Contains("xbox") || name.Contains("xinput")) return "xbox";
        if (name.Contains("ps3")) return "ps3";
        if (name.Contains("ps5") || name.Contains("dualsense")) return "ps5";
        if (name.Contains("ps4") || name.Contains("dualshock")) return "ps4";
        if (name.Contains("switch pro")) return "nintendo";
        return "position";
    }

    private string EffectivePadLayout => _hintPad is not null ? _hintLayout
        : _previewParadigm == InputParadigm.Gamepad ? "xbox" : _hintLayout;

    internal object ObserveHints() => new
    {
        device = Paradigm == InputParadigm.Gamepad ? "pad" : "keyboard-mouse",
        paradigm = Paradigm switch
        {
            InputParadigm.Gamepad => "pad",
            InputParadigm.KeyboardOnly => "keyboard-only",
            _ => "keyboard-mouse",
        },
        pad = _hintPad,
        layout = EffectivePadLayout,
        focused = _hintFocused,
        badges = new
        {
            move = MoveBadge(),
            confirm = ConfirmBadge(),
            cancel = CancelBadge(),
            gameplayCancel = CancelBadge(gameplayEntry: true),
            menu = MenuBadge(),
        },
        compact = Enum.GetValues<GameAction>().ToDictionary(action => action.ToString(), CompactHint),
        gameplayCancel = GameplayCancelHint(),
    };

    internal string Hint(GameAction action) => Hint(_bindings[action]);
    internal string CompactHint(GameAction action) => CompactHint(_bindings[action]);
    internal string GameplayCancelHint() => CompactHint(GameplayCancelBindings(_bindings));
    internal string GameplayCancelBindingsHint() => Hint(GameplayCancelBindings(_bindings));

    internal static string ShortKeyBadge(string key) => key switch
    {
        "Escape" => "Esc",
        "Kp Enter" or "KpEnter" => "Enter",
        _ => key,
    };

    internal string MoveBadge()
    {
        var up = _bindings[GameAction.Up];
        var left = _bindings[GameAction.Left];
        var down = _bindings[GameAction.Down];
        var right = _bindings[GameAction.Right];
        if (Paradigm == InputParadigm.Gamepad)
        {
            bool defaultPad = up.Buttons.Contains("DpadUp") && down.Buttons.Contains("DpadDown") &&
                left.Buttons.Contains("DpadLeft") && right.Buttons.Contains("DpadRight") &&
                up.Axes.Contains("LeftY-") && down.Axes.Contains("LeftY+") &&
                left.Axes.Contains("LeftX-") && right.Axes.Contains("LeftX+");
            return defaultPad ? GameText.Get("input.badge.pad-move")
                : $"{CompactHint(GameAction.Up)}/{CompactHint(GameAction.Down)}/{CompactHint(GameAction.Left)}/{CompactHint(GameAction.Right)}";
        }
        if (Paradigm == InputParadigm.KeyboardMouse &&
            up.Keys.Contains("W") && left.Keys.Contains("A") && down.Keys.Contains("S") && right.Keys.Contains("D"))
            return "WASD";
        if (Paradigm == InputParadigm.KeyboardOnly &&
            up.Keys.Contains("Up") && left.Keys.Contains("Left") && down.Keys.Contains("Down") && right.Keys.Contains("Right"))
            return GameText.Get("input.badge.arrows");
        return $"{ShortKeyBadge(CompactHint(GameAction.Up))}/{ShortKeyBadge(CompactHint(GameAction.Down))}/{ShortKeyBadge(CompactHint(GameAction.Left))}/{ShortKeyBadge(CompactHint(GameAction.Right))}";
    }

    internal string ConfirmBadge(bool allowMouse = true)
    {
        if (Paradigm == InputParadigm.Gamepad) return CompactHint(GameAction.Confirm);
        if (Paradigm == InputParadigm.KeyboardMouse && allowMouse) return GameText.Get("input.badge.left-click");
        var row = _bindings[GameAction.Confirm];
        if (Paradigm == InputParadigm.KeyboardOnly)
        {
            if (row.Keys.Contains("Z") && row.Keys.Contains("Enter"))
                return ShortKeyBadge(DescribeBinding("Z", true));
            if (row.Keys.Contains("X") && row.Keys.Contains("Escape"))
                return ShortKeyBadge(DescribeBinding("X", true));
        }
        return ShortKeyBadge(CompactHint(GameAction.Confirm));
    }

    internal string CancelBadge(bool gameplayEntry = false, bool allowMouse = true)
    {
        if (Paradigm == InputParadigm.Gamepad) return gameplayEntry ? GameplayCancelHint() : CompactHint(GameAction.Cancel);
        if (Paradigm == InputParadigm.KeyboardMouse && allowMouse) return GameText.Get("input.badge.right-click");
        var row = gameplayEntry ? GameplayCancelBindings(_bindings) : _bindings[GameAction.Cancel];
        if (Paradigm == InputParadigm.KeyboardOnly)
        {
            if (row.Keys.Contains("X") && row.Keys.Contains("Escape"))
                return ShortKeyBadge(DescribeBinding("X", true));
            if (row.Keys.Contains("Z") && row.Keys.Contains("Enter"))
                return ShortKeyBadge(DescribeBinding("Z", true));
        }
        return ShortKeyBadge(gameplayEntry ? GameplayCancelHint() : CompactHint(GameAction.Cancel));
    }

    internal string MenuBadge() => Paradigm == InputParadigm.Gamepad
        ? CompactHint(GameAction.Menu)
        : ShortKeyBadge(CompactHint(GameAction.Menu));

    internal string ActionBadge(GameAction action) => Paradigm == InputParadigm.Gamepad
        ? CompactHint(action)
        : ShortKeyBadge(CompactHint(action));

    internal string VerticalMoveBadge()
    {
        var up = _bindings[GameAction.Up];
        var down = _bindings[GameAction.Down];
        if (Paradigm == InputParadigm.Gamepad)
            return up.Buttons.Contains("DpadUp") && down.Buttons.Contains("DpadDown")
                ? "↑/↓" : $"{CompactHint(GameAction.Up)}/{CompactHint(GameAction.Down)}";
        if (Paradigm == InputParadigm.KeyboardMouse && up.Keys.Contains("W") && down.Keys.Contains("S"))
            return "W/S";
        if (Paradigm == InputParadigm.KeyboardOnly && up.Keys.Contains("Up") && down.Keys.Contains("Down"))
            return "↑/↓";
        return $"{ShortKeyBadge(CompactHint(GameAction.Up))}/{ShortKeyBadge(CompactHint(GameAction.Down))}";
    }

    internal string HorizontalMoveBadge()
    {
        var left = _bindings[GameAction.Left];
        var right = _bindings[GameAction.Right];
        if (Paradigm == InputParadigm.Gamepad)
            return left.Buttons.Contains("DpadLeft") && right.Buttons.Contains("DpadRight")
                ? "←/→" : $"{CompactHint(GameAction.Left)}/{CompactHint(GameAction.Right)}";
        if (Paradigm == InputParadigm.KeyboardMouse && left.Keys.Contains("A") && right.Keys.Contains("D"))
            return "A/D";
        if (Paradigm == InputParadigm.KeyboardOnly && left.Keys.Contains("Left") && right.Keys.Contains("Right"))
            return "←/→";
        return $"{ShortKeyBadge(CompactHint(GameAction.Left))}/{ShortKeyBadge(CompactHint(GameAction.Right))}";
    }

    private string Hint(ActionBinding row) => string.Join(" / ",
        row.Keys.Select(key => DescribeBinding(key, true)).Concat(
            row.Buttons.Concat(row.Axes).Select(code => DescribeBinding(code, false))));

    private string CompactHint(ActionBinding row)
    {
        if (Paradigm == InputParadigm.Gamepad)
        {
            string? pad = row.Buttons.FirstOrDefault() ?? row.Axes.FirstOrDefault();
            return pad is null ? GameText.Get("input.keyboard-only", DescribeBinding(row.Keys[0], true))
                : DescribeBinding(pad, false);
        }
        return DescribeBinding(row.Keys[0], true);
    }

    private static string DescribeAxis(JoyAxis axis, float sign) => GameText.Get(axis is JoyAxis.LeftX or JoyAxis.LeftY ? "input.left-stick" : "input.right-stick") + " " +
            (axis is JoyAxis.LeftX or JoyAxis.RightX ? sign < 0 ? "←" : "→" : sign < 0 ? "↑" : "↓");
    internal string DescribeBinding(string code, bool key) => key ? OS.GetKeycodeString(Enum.Parse<Key>(code)) :
        ButtonCode(code) is { } button ? DescribeButton(button) :
        AxisCode(code) is { } axis ? DescribeAxis(axis.Axis, axis.Sign) : code;

    private string DescribeButton(JoyButton button)
    {
        string layout = EffectivePadLayout;
        int face = Array.IndexOf(new[] { JoyButton.A, JoyButton.B, JoyButton.X, JoyButton.Y }, button);
        if (face >= 0) return layout switch
        {
            "xbox" or "xbox360" => new[] { "A", "B", "X", "Y" }[face],
            "ps3" or "ps4" or "ps5" => new[] { "×", "○", "□", "△" }[face],
            "nintendo" => new[] { "B", "A", "Y", "X" }[face],
            _ => GameText.Get("input.face") + " " + new[] { "↓", "→", "←", "↑" }[face],
        };
        return button switch
        {
            JoyButton.DpadUp => GameText.Get("input.dpad") + " ↑", JoyButton.DpadDown => GameText.Get("input.dpad") + " ↓",
            JoyButton.DpadLeft => GameText.Get("input.dpad") + " ←", JoyButton.DpadRight => GameText.Get("input.dpad") + " →",
            JoyButton.LeftShoulder => layout switch { "xbox" or "xbox360" => "LB", "ps3" or "ps4" or "ps5" => "L1", "nintendo" => "L", _ => GameText.Get("input.left-shoulder") },
            JoyButton.RightShoulder => layout switch { "xbox" or "xbox360" => "RB", "ps3" or "ps4" or "ps5" => "R1", "nintendo" => "R", _ => GameText.Get("input.right-shoulder") },
            JoyButton.Start => layout switch { "xbox" => "Menu", "xbox360" => "Start", "ps3" => "Start", "ps4" or "ps5" => "Options", "nintendo" => "+", _ => GameText.Get("input.menu-button") },
            JoyButton.Back => layout switch { "xbox" => "View", "xbox360" => "Back", "ps3" => "Select", "ps4" or "ps5" => "Share", "nintendo" => "−", _ => GameText.Get("input.view-button") },
            JoyButton.LeftStick => GameText.Get("input.left-stick-click"), JoyButton.RightStick => GameText.Get("input.right-stick-click"),
            _ => GameText.Get("input.button", (int)button + 1),
        };
    }
}
