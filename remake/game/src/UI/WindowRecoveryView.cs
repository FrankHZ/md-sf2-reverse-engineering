using Godot;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;

namespace Sf2.Remake.GodotAdapter.UI;

// Disposable recovery controls; native client admission and modal lifetime belong to GameRoot.
internal sealed partial class WindowRecoveryView : Control
{
    internal GameInput Input { get; init; } = null!;
    internal Action RestoreWindow { get; init; } = null!;
    internal Action Fullscreen { get; init; } = null!;
    internal Action Quit { get; init; } = null!;
    private readonly MenuInteraction _interaction = new();
    private readonly List<Button> _buttons = [];
    private readonly object _boundary = new();
    private ModalWindowShell _shell;
    private ScrollContainer _scroll = null!;
    private Label _message = null!, _title = null!;
    private int _selected;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.CreateEntry(journey: true);
        _shell = UiPrimitives.CreateModalShell(this, "WindowRecoveryPanel", StoryTheme.ShadeOpaque,
            shadeFilter: MouseFilterEnum.Stop, marginX: 10, marginY: 8, separation: 12);
        _title = UiPrimitives.WrappingLabel("RecoveryTitle", alignment: HorizontalAlignment.Center);
        _title.Text = GameText.Get("host.window-title");
        _shell.Body.AddChild(_title);
        _scroll = UiPrimitives.ReadingScroll("RecoveryReading");
        _shell.Body.AddChild(_scroll);
        _message = UiPrimitives.WrappingLabel("RecoveryMessage", expandHorizontal: true);
        _scroll.AddChild(_message);
        var actions = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        actions.AddThemeConstantOverride("separation", 12);
        _shell.Body.AddChild(actions);
        foreach (string title in new[] { "host.window-restore", "host.window-fullscreen", "entry.quit-menu" })
        {
            var button = UiPrimitives.ChoiceButton("Recovery" + _buttons.Count, GameText.Get(title),
                minHeight: 64f, ignoreMouse: true);
            _buttons.Add(button); actions.AddChild(button);
        }
        Theme.SetFontSize("font_size", "TooltipLabel", StoryTheme.BodySize);
        Resized += Arrange; Arrange();
    }

    internal ActionHintSpec ReadActionHintSpec()
    {
        if (!IsVisibleInTree() || Input is null) return new(false, []);
        List<ActionHintItem> items =
        [
            new(Input.VerticalMoveBadge(), GameText.Get("actionbar.select")),
            new(Input.ConfirmBadge(), GameText.Get("actionbar.confirm")),
        ];
        if (_scroll.GetVScrollBar().Visible)
            items.Add(new(Input.HorizontalMoveBadge(), GameText.Get("actionbar.scroll")));
        var quit = new ActionBarButtonSpec(Input.CancelBadge(allowMouse: false), GameText.Get("actionbar.quit"),
            Visible: true, Enabled: true, OnPressed: Quit);
        return new(true, items, SecondaryAction: quit);
    }

    private void Arrange()
    {
        _interaction.Suspend();
        _shell.FitCentered(Size, maxWidth: 960f, maxHeight: 640f);
    }

    internal void Present(Vector2I client, bool windowAvailable, bool fullscreenAvailable, string? reason)
    {
        string unavailable = (windowAvailable ? "" : GameText.Get("host.window-no-window")) +
            (fullscreenAvailable ? "" : GameText.Get("host.window-no-fullscreen"));
        _message.Text = GameText.Get("host.window-message", client.X, client.Y,
            reason ?? GameText.Get("host.window-default"), unavailable);
        _buttons[0].Disabled = !windowAvailable; _buttons[1].Disabled = !fullscreenAvailable;
        _buttons[0].TooltipText = windowAvailable ? "" : GameText.Get("host.window-no-window").Trim();
        _buttons[1].TooltipText = fullscreenAvailable ? "" : GameText.Get("host.window-no-fullscreen").Trim();
        if (_buttons[_selected].Disabled) _selected = 2;
        Select();
    }

    internal void Suspend() => _interaction.Suspend();
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || !GetWindow().HasFocus()) { Suspend(); return; }
        _interaction.ReleaseIfNeutral();
    }
    internal void Handle(GameAction action)
    {
        _interaction.Suspend();
        if (action is GameAction.Up or GameAction.Down)
        {
            _selected = MenuInteraction.StepIndex(_selected, _buttons.Count, action == GameAction.Up ? -1 : 1, i => !_buttons[i].Disabled);
            Select();
        }
        else if (action is GameAction.Left or GameAction.Right)
            _scroll.ScrollVertical += action == GameAction.Right ? 128 : -128;
        else if (action == GameAction.Confirm) Activate();
        else if (action == GameAction.Cancel) Quit();
    }
    private void Select()
    { for (int i = 0; i < _buttons.Count; i++) StoryTheme.Select(_buttons[i], i == _selected); }
    private void Activate()
    {
        if (_buttons[_selected].Disabled) return;
        if (_selected == 0) RestoreWindow();
        else if (_selected == 1) Fullscreen();
        else Quit();
    }
    internal void HandlePointer(InputEvent input)
    {
        if (!GetWindow().HasFocus()) { Suspend(); return; }
        var mouse = (InputEventMouse)input;
        int hit = MenuInteraction.HitButton(_buttons, mouse.Position, canSelect: button => !button.Disabled);
        _interaction.HandleListPointer(
            input,
            hit,
            hit >= 0 ? _buttons[hit].GetGlobalRect() : default,
            default,
            _boundary,
            blocked: false,
            onHover: index => { if (index != _selected) { _selected = index; Select(); } },
            onActivate: index => { _selected = index; Activate(); },
            onBack: null,
            onWheel: (pos, step) => { if (_scroll.GetGlobalRect().HasPoint(pos)) _scroll.ScrollVertical += step; },
            wheelStep: 96);
    }
    internal object Observe() => new { selected = _selected, message = _message.Text,
        panel = Battles.BattleMapViewport.Rectangle(_shell.Panel.GetGlobalRect()), scroll = _scroll.ScrollVertical,
        scrollMaximum = Math.Max(0, _scroll.GetVScrollBar().MaxValue - _scroll.GetVScrollBar().Page),
        reading = Battles.BattleMapViewport.Rectangle(_scroll.GetGlobalRect()),
        buttons = _buttons.Select(button => new { text = button.Text, enabled = !button.Disabled,
            rect = Battles.BattleMapViewport.Rectangle(button.GetGlobalRect()) }) };
}
