using Godot;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Entry;

// One finite host menu; existing hosts still own settings, persistence and replacement.
internal sealed partial class SystemMenuView : Control
{
    internal required GameInput Input { get; init; }
    internal required Action Resume { get; init; }
    private readonly List<Button> _buttons = [];
    private readonly List<Label> _reasons = [];
    private readonly List<Label> _groups = [];
    private readonly MenuPointer _pointer = new();
    private Action[] _actions = [];
    private Label _title = null!, _hint = null!, _padNotice = null!;
    private bool _largeText;
    private PanelContainer _panel = null!;
    private ScrollContainer _scroll = null!;
    private int _selected = 2;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.CreateEntry(journey: true);
        var shade = new ColorRect { Color = new("051225b8"), MouseFilter = MouseFilterEnum.Ignore };
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); AddChild(shade);
        _panel = new PanelContainer { Name = "SystemMenuWindow", MouseFilter = MouseFilterEnum.Ignore }; AddChild(_panel);
        var column = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", 8); _panel.AddChild(column);
        _title = new Label { Name = "SystemMenuTitle", HorizontalAlignment = HorizontalAlignment.Center };
        column.AddChild(_title);
        _scroll = new ScrollContainer { Name = "SystemMenuReading", SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        column.AddChild(_scroll);
        _scroll.GetVScrollBar().VisibilityChanged += RefreshInputHints;
        var rows = new VBoxContainer { Theme = StoryTheme.CreateEntry(journey: true, groupedRows: true), SizeFlagsHorizontal = SizeFlags.ExpandFill };
        rows.AddThemeConstantOverride("separation", 8); _scroll.AddChild(rows);
        string[] names = ["Save", "Load", "Settings", "NewGame", "Quit"];
        for (int index = 0; index < names.Length; index++)
        {
            if (index is 0 or 3)
            {
                var group = new Label();
                rows.AddChild(group); _groups.Add(group);
            }
            var button = new Button { Name = "System" + names[index], CustomMinimumSize = new(0, 64),
                AutowrapMode = TextServer.AutowrapMode.WordSmart,
                FocusMode = FocusModeEnum.None, MouseFilter = MouseFilterEnum.Ignore };
            StoryTheme.EntryChoice(button); rows.AddChild(button); _buttons.Add(button);
            var reason = new Label { Name = "Reason" + names[index], AutowrapMode = TextServer.AutowrapMode.WordSmart,
                MouseFilter = MouseFilterEnum.Ignore };
            reason.AddThemeColorOverride("font_color", StoryTheme.Unavailable);
            rows.AddChild(reason); _reasons.Add(reason);
        }
        _hint = new Label { Name = "SystemMenuHint", AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _hint.ThemeTypeVariation = ReadingSize.HintRole; column.AddChild(_hint);
        _padNotice = new Label { Name = "SystemMenuPadNotice", AutowrapMode = TextServer.AutowrapMode.WordSmart,
            MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        rows.AddChild(_padNotice);
        ReadingSize.Follow(this, large =>
        {
            _largeText = large;
            StoryTheme.ConfigureEntryReading(Theme, large);
            StoryTheme.ConfigureEntryReading(rows.Theme, large);
            _title.AddThemeFontSizeOverride("font_size", large ? StoryTheme.LargeBodySize : 34);
            foreach (var text in _groups.Concat(_reasons))
                text.AddThemeFontSizeOverride("font_size", large ? StoryTheme.LargeBodySize : StoryTheme.HintSize);
            RefreshInputHints();
        });
        Resized += Arrange; Arrange();
        GetWindow().SizeChanged += SuspendPointer;
    }
    public override void _ExitTree() => GetWindow().SizeChanged -= SuspendPointer;
    private void Arrange()
    {
        _pointer.Suspend();
        _panel.Size = new(Math.Min(800, Math.Max(1, Size.X - 64)), Math.Min(920, Math.Max(1, Size.Y - 64)));
        _panel.Position = (Size - _panel.Size) / 2;
    }

    internal void Present(bool save, string saveReason, bool settings, bool newGame,
        Action showSave, Action showLoad, Action showSettings, Action showEntry, Action quit)
    {
        _pointer.Suspend();
        _actions = [showSave, showLoad, showSettings, showEntry, quit];
        _title.Text = GameText.Get("system.title");
        _groups[0].Text = GameText.Get("system.journey"); _groups[1].Text = GameText.Get("system.session");
        string[] keys = ["entry.save-menu", "entry.load-menu", "ui.settings.title", "entry.new-menu", "entry.quit-menu"];
        bool[] allowed = [save, save, settings, newGame, true];
        string[] reasons = [saveReason, saveReason, GameText.Get("system.settings-reason"), GameText.Get("system.new-reason"), ""];
        for (int index = 0; index < _buttons.Count; index++)
        {
            _buttons[index].Text = GameText.Get(keys[index]); _buttons[index].Disabled = !allowed[index];
            _reasons[index].Text = allowed[index] ? "" : reasons[index]; _reasons[index].Visible = !allowed[index];
        }
        RefreshInputHints();
        Select(_selected);
    }
    internal void RefreshInputHints()
    {
        _hint.Text = GameText.Get("system.hint", Input.CompactHint(GameAction.Menu),
            Input.CompactHint(GameAction.Confirm), Input.CompactHint(GameAction.Cancel));
        if (_scroll.GetVScrollBar().Visible) _hint.Text += "\n" + GameText.Get("host.menu-reading", Input.CompactHint(GameAction.Left), Input.CompactHint(GameAction.Right));
        _padNotice.Visible = _largeText && !Input.MenuPadAvailable;
        if (Input.MenuPadAvailable) return;
        if (_largeText) _padNotice.Text = GameText.Get("system.no-pad");
        else _hint.Text += "\n" + GameText.Get("system.no-pad");
    }
    private void Select(int index)
    {
        _selected = index;
        for (int i = 0; i < _buttons.Count; i++) StoryTheme.Select(_buttons[i], i == index);
        _scroll.EnsureControlVisible(_buttons[index]);
    }
    private void Activate(int index)
    {
        if (_buttons[index].Disabled) return;
        Select(index); _pointer.Suspend(); _actions[index]();
    }
    internal int SelectedIndex => _selected;
    internal bool Handle(GameAction action)
    {
        _pointer.Suspend();
        if (action is GameAction.Cancel or GameAction.Menu) Resume();
        else if (action is GameAction.Left or GameAction.Right)
            _scroll.ScrollVertical += action == GameAction.Left ? -112 : 112;
        else if (action is GameAction.Up or GameAction.Down)
        {
            int step = action == GameAction.Up ? -1 : 1;
            int next = _selected;
            do { next = (next + step + _buttons.Count) % _buttons.Count; } while (_buttons[next].Disabled);
            Select(next);
        }
        else if (action == GameAction.Confirm && !_buttons[_selected].Disabled) Activate(_selected);
        else return false;
        return true;
    }
    internal void SuspendPointer() => _pointer.Suspend();
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || !GetWindow().HasFocus()) { _pointer.Suspend(); return; }
        _pointer.ReleaseIfNeutral();
    }
    internal void HandlePointer(InputEvent input)
    {
        if (!GetWindow().HasFocus()) { _pointer.Suspend(); return; }
        if (input is InputEventMouseMotion motion)
        {
            if (_pointer.Moved(motion))
            {
                int hover = Hit(motion.Position);
                if (hover >= 0 && !_buttons[hover].Disabled) Select(hover);
            }
            return;
        }
        if (input is not InputEventMouseButton mouse) return;
        if (mouse.ButtonIndex is MouseButton.WheelUp or MouseButton.WheelDown)
        {
            _pointer.Cancel();
            if (mouse.Pressed && _scroll.GetGlobalRect().HasPoint(mouse.Position))
                _scroll.ScrollVertical += mouse.ButtonIndex == MouseButton.WheelDown ? 96 : -96;
            return;
        }
        int hit = Hit(mouse.Position);
        string? id = mouse.ButtonIndex == MouseButton.Right ? "back" : hit < 0 ? null : hit.ToString();
        var bounds = mouse.ButtonIndex == MouseButton.Right ? GetGlobalRect() : hit < 0 ? new Rect2() : _buttons[hit].GetGlobalRect();
        string? clicked = _pointer.Read(mouse, id, bounds, this);
        if (clicked == "back") Resume();
        else if (clicked is not null) Activate(int.Parse(clicked, System.Globalization.CultureInfo.InvariantCulture));
    }
    private int Hit(Vector2 position) => _buttons.FindIndex(button =>
        _scroll.GetGlobalRect().Intersection(button.GetGlobalRect()).HasPoint(position));
}
