using Godot;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Entry;

internal sealed partial class SaveSlotView : Control
{
    internal GameInput? Input { get; init; }
    private Label _message = null!;
    private Label _title = null!;
    private Label _detail = null!;
    private Label _coverage = null!;
    private ModalWindowShell? _shell;
    private VBoxContainer _column = null!;
    private VBoxContainer _confirmationActions = null!;
    private ScrollContainer? _reading;
    private readonly List<Button> _buttons = [];
    private readonly List<Action> _actions = [];
    private readonly MenuInteraction _interaction = new();
    private int _selected;
    private HBoxContainer? _pager;
    private Label? _position;
    private Button? _previous, _next;
    private Action<int>? _turn;
    private Func<int, string>? _positionText;
    private bool _revealSelection;
    private Func<int, string>? _describeChoice;
    private bool _loading;
    private Action? _loadingBack;
    internal Action? Cancel;
    internal bool OverEntry { get; init; }
    internal string State { get; private set; } = "slots";

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = StoryTheme.CreateEntry(journey: true);
        int gap = OverEntry ? 24 : 12;
        VBoxContainer layout;
        if (OverEntry)
        {
            var panel = new PanelContainer { Name = "SlotWindow", Position = EntryLayout.Window.Position, Size = EntryLayout.Window.Size };
            AddChild(panel);
            layout = new VBoxContainer();
            layout.AddThemeConstantOverride("separation", gap);
            panel.AddChild(layout);
        }
        else
        {
            _shell = UiPrimitives.CreateModalShell(this, "SlotWindow", StoryTheme.ShadeModal,
                shadeName: "GameShade", shadeFilter: MouseFilterEnum.Stop, separation: gap);
            layout = _shell.Value.Body;
        }
        _column = new VBoxContainer { Theme = StoryTheme.CreateEntry(journey: true, groupedRows: true), Alignment = BoxContainer.AlignmentMode.Center, SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _column.AddThemeConstantOverride("separation", gap);
        _reading = UiPrimitives.ReadingScroll("SlotReading");
        layout.AddChild(_reading); _reading.AddChild(_column);
        _confirmationActions = new VBoxContainer { Visible = false };
        _confirmationActions.AddThemeConstantOverride("separation", gap);
        layout.AddChild(_confirmationActions);
        _title = new Label { Name = "SlotTitle", HorizontalAlignment = HorizontalAlignment.Center, Visible = !OverEntry };
        _column.AddChild(_title);
        _message = UiPrimitives.WrappingLabel("SlotMessage", alignment: HorizontalAlignment.Center);
        _column.AddChild(_message);
        _detail = UiPrimitives.WrappingLabel("SlotDetail", alignment: HorizontalAlignment.Center);
        _detail.Visible = false;
        _detail.AddThemeColorOverride("font_color", new Color("a7b9cf")); _column.AddChild(_detail);
        _coverage = UiPrimitives.WrappingLabel("SlotCoverage", alignment: HorizontalAlignment.Center);
        _column.AddChild(_coverage);
        _interaction.Suspend();
        Resized += ArrangeWindow; ArrangeWindow();
        GetWindow().SizeChanged += SuspendPointer;
    }

    public override void _ExitTree() => GetWindow().SizeChanged -= SuspendPointer;

    private void ArrangeWindow()
    {
        if (_pager is not null) _revealSelection = true;
        if (_shell is { } shell)
        {
            _interaction.Suspend();
            shell.FitCentered(Size, maxWidth: 1040f, maxHeight: Cancel is null ? 420f : 860f);
        }
    }

    internal void RefreshInputHints()
    {
        foreach (var button in _buttons)
        {
            if (Input is null) button.TooltipText = "";
            else if (_loading || Cancel is null)
                button.TooltipText = GameText.Get("slot.action-tooltip", _loading ? Input.CancelBadge() : Input.ConfirmBadge(), button.Text);
            else
                button.TooltipText = GameText.Get("slot.tooltip", Input.CompactHint(GameAction.Confirm), Input.CompactHint(GameAction.Cancel));
        }
    }

    internal void ShowDetail(string detail, bool campaignMismatch = false)
    {
        if (campaignMismatch) _title.Text = GameText.Get("slot.matching");
        _detail.Text = detail; _detail.Show();
    }

    internal void ShowLoading(string message, Action? back, string? title = null)
    {
        _loading = true; _loadingBack = back;
        PresentChoices("entry-loading", title, message, back is null ? [] : [(GameText.Get("entry.cancel"), back)]);
    }
    internal void FinishLoading() { _loading = false; _loadingBack = null; }

    internal ActionHintSpec ReadActionHintSpec()
    {
        if (!IsVisibleInTree() || Input is null) return new(false, []);
        if (_loading)
        {
            if (_loadingBack is null) return new(false, []);
            var cancelLoad = new ActionBarButtonSpec(Input.CancelBadge(), GameText.Get("entry.cancel"),
                Visible: true, Enabled: true, OnPressed: _loadingBack);
            return new(true, [], SecondaryAction: cancelLoad);
        }
        List<ActionHintItem> items = [];
        if (_buttons.Count > 1) items.Add(new(Input.VerticalMoveBadge(), GameText.Get("actionbar.select")));
        if (_buttons.Count > 0)
            items.Add(new(Input.ConfirmBadge(), Cancel is null ? _buttons[_selected].Text : GameText.Get("actionbar.confirm")));
        if (_turn is not null)
            items.Add(new(Input.HorizontalMoveBadge(), GameText.Get("actionbar.page")));
        else if (_reading?.GetVScrollBar().Visible == true)
            items.Add(new(Input.HorizontalMoveBadge(), GameText.Get("actionbar.scroll")));
        ActionBarButtonSpec? back = Cancel is null ? null
            : new ActionBarButtonSpec(Input.CancelBadge(), GameText.Get("actionbar.back"),
                Visible: true, Enabled: true, OnPressed: Cancel);
        return new(items.Count > 0 || back is not null, items, SecondaryAction: back);
    }

    internal void ShowPage(int page, int count, int selected, Func<int, string> describe, Action<int> turn)
    {
        // Keep the current destination in view even when its long summary needs scrolling.
        // Arrow buttons have no selection marker. Use the symmetric action padding.
        _pager = new HBoxContainer { Name = "SlotPager", Theme = StoryTheme.CreateEntry() };
        _reading!.GetParent().AddChild(_pager);
        _previous = Arrow("SlotPrevious", "←", "slot.previous", -1, page == 0);
        _position = UiPrimitives.WrappingLabel("SlotPosition", alignment: HorizontalAlignment.Center, expandHorizontal: true);
        _position.SizeFlagsVertical = SizeFlags.ShrinkCenter;
        _pager.AddChild(_position);
        _next = Arrow("SlotNext", "→", "slot.next", 1, page + 1 == count);
        _turn = count > 1 ? turn : null;
        _positionText = i => $"{page + 1}/{count}   ·   {describe(i)}";
        Select(selected);

        Button Arrow(string name, string symbol, string hint, int step, bool disabled)
        {
            var button = UiPrimitives.ActionButton(name, symbol);
            button.CustomMinimumSize = new(84, 76);
            button.TooltipText = GameText.Get(hint);
            button.Visible = count > 1;
            button.Disabled = disabled;
            button.Pressed += () => Handle(step < 0 ? GameAction.Left : GameAction.Right);
            _pager.AddChild(button);
            return button;
        }
    }

    internal void ShowChoices(string state, string message, params (string Label, Action Action)[] choices)
    {
        FinishLoading();
        PresentChoices(state, null, message, choices);
    }

    internal void ShowTerminalChoices(string state, string title, string message, params (string Label, Action Action)[] choices)
    {
        Cancel = null;
        FinishLoading();
        PresentChoices(state, title, message, choices);
    }

    private void PresentChoices(string state, string? title, string message, (string Label, Action Action)[] choices)
    {
        _interaction.Suspend();
        if (Cancel is null)
        {
            _column.SizeFlagsVertical = SizeFlags.ExpandFill;
            ArrangeWindow();
        }
        if (_pager is not null)
        {
            _pager.GetParent().RemoveChild(_pager);
            _pager.QueueFree();
            _pager = null; _position = null; _previous = _next = null;
            _turn = null; _positionText = null;
        }
        _describeChoice = null;
        State = state; _message.Text = message;
        _detail.Hide(); _detail.Text = "";
        _coverage.Text = string.Join("\n", new[] { GameText.Fallback("slot.", includeKey: true), GameText.Fallback("save.", includeKey: true),
            GameText.Fallback("new.", includeKey: true), GameText.Fallback("entry.", includeKey: true) }.Where(text => text != ""));
        _coverage.Visible = _coverage.Text != "";
        bool targeting = state is "enemy-targeting" or "confirm-enemy-targeting";
        _title.Visible = !OverEntry || targeting;
        _title.Text = title ?? GameText.Get(state switch
        {
            _ when targeting => "system.strategy",
            "save-slots" => "slot.title.save",
            "confirm-save" => "slot.title.confirm",
            "saved" => "slot.title.saved",
            "confirm-quit" => "slot.title.quit",
            "error" => "slot.title.error",
            "recover-backup" => "slot.title.recover",
            _ => "slot.title.default",
        });
        _message.AddThemeColorOverride("font_color", state.Contains("error") || state.Contains("uncertain")
            ? new Color("ffc4ad") : Colors.White);
        foreach (var button in _buttons) { button.GetParent().RemoveChild(button); button.QueueFree(); }
        _buttons.Clear(); _actions.Clear(); _selected = 0;
        _confirmationActions.Visible = targeting || state is "error" or "recover-backup" or "confirm-save";
        var actions = _confirmationActions.Visible ? _confirmationActions : _column;
        if (_confirmationActions.Visible && _reading is not null) _reading.ScrollVertical = 0;
        foreach (var (label, action) in choices)
        {
            int index = _buttons.Count;
            var button = UiPrimitives.ChoiceButton("SlotChoice" + index, label, minHeight: 76f);
            button.Pressed += () => { if (_loading) { _loadingBack?.Invoke(); return; } Select(index); action(); };
            actions.AddChild(button); _buttons.Add(button); _actions.Add(action);
        }
        RefreshInputHints();
        _column.MoveChild(_detail, _column.GetChildCount() - 1);
        _column.MoveChild(_coverage, _column.GetChildCount() - 1);
        Select(0);
    }

    internal bool Handle(GameAction action)
    {
        _interaction.ResetForAction();
        if (_loading)
        {
            if (action != GameAction.Cancel || _loadingBack is null) return false;
            _loadingBack(); return true;
        }
        if (action == GameAction.Cancel) { if (Cancel is null) return false; Cancel(); return true; }
        if (_buttons.Count == 0) return false;
        if (action is GameAction.Left or GameAction.Right && _reading is not null)
        {
            int step = action == GameAction.Left ? -1 : 1;
            if (_turn is null) _reading.ScrollVertical += step * 112;
            else if (!(step < 0 ? _previous! : _next!).Disabled) _turn(step);
        }
        else if (action is GameAction.Up or GameAction.Down)
            Select(MenuInteraction.StepIndex(_selected, _buttons.Count, action == GameAction.Up ? -1 : 1));
        else if (action == GameAction.Confirm && _actions.Count > 0) _actions[_selected]();
        else return false;
        return true;
    }
    internal void SuspendPointer()
    {
        _interaction.Suspend();
        // Native buttons keep their own in-progress left click across viewport changes.
        foreach (var button in _buttons) Release(button);
        Release(_previous); Release(_next);
        static void Release(Button? button)
        {
            if (button is { ButtonPressed: true, Disabled: false }) { button.Disabled = true; button.Disabled = false; }
        }
    }
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || !GetWindow().HasFocus()) { _interaction.Suspend(); return; }
        _interaction.ReleaseIfNeutral();
        // A page rebuilt after loading has no final wrapped row heights until containers sort.
        if (_revealSelection && _pager is not null)
        {
            _reading!.EnsureControlVisible(_buttons[_selected]);
            _revealSelection = false;
        }
    }
    private void Hover(Vector2 position)
    {
        int hit = MenuInteraction.HitButton(_buttons, position,
            button => _reading is not null && _reading.IsAncestorOf(button) ? _reading : null,
            button => !button.Disabled);
        if (hit >= 0 && hit != _selected) Select(hit);
    }
    internal bool HandlePointerCancel(InputEvent input) => _interaction.RouteButtonOverlay(
        input,
        focused: GetWindow().HasFocus(),
        canHover: Input?.KeyboardMouseHints == true,
        backBounds: GetGlobalRect(),
        boundary: (State, _loading),
        onHover: Hover,
        onBack: () => Handle(GameAction.Cancel));
    internal void DescribeChoices(int initial, Func<int, string> describe)
    {
        _describeChoice = describe;
        Select(initial);
    }
    internal void Select(int index)
    {
        _selected = index;
        if (_positionText is not null)
        {
            _position!.Text = _positionText(index);
            _revealSelection = true;
        }
        if (_describeChoice is not null)
        {
            _message.Text = _describeChoice(index);
            _reading!.ScrollVertical = 0;
        }
        for (int i = 0; i < _buttons.Count; i++)
            StoryTheme.Select(_buttons[i], i == index);
        if (_pager is null && _reading is not null && !_confirmationActions.Visible)
            Callable.From(() =>
            {
                if (_pager is null && index < _buttons.Count && _reading.IsAncestorOf(_buttons[index]) && _buttons[index].IsVisibleInTree())
                    _reading.EnsureControlVisible(_buttons[index]);
            }).CallDeferred();
    }
    public string ReadSaveObservationJson() => System.Text.Json.JsonSerializer.Serialize(new
    { state = State, message = _message.Text, selected = _selected, choices = _buttons.Select(button => button.Text).ToArray() });
}
