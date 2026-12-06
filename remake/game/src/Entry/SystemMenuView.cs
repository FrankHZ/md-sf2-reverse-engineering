using Godot;
using Sf2.Remake.GodotAdapter.Input;
using Sf2.Remake.GodotAdapter.Localization;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Entry;

// One finite host menu; existing hosts still own settings, persistence and replacement.
internal sealed partial class SystemMenuView : Control
{
    private const float MaxPanelWidth = 960f;
    private const float MaxPanelHeight = 920f;
    private const int ColumnSeparation = 12;
    private const int RowSeparation = 8;
    private const int ContentMarginX = 12;
    private const int ContentMarginY = 8;

    internal required GameInput Input { get; init; }
    internal required Action Resume { get; init; }
    private readonly List<Button> _buttons = [];
    private readonly MenuPointer _pointer = new();
    private Action[] _actions = [];
    private Label _title = null!, _notice = null!, _hint = null!;
    private Control _noticeDivider = null!;
    private PanelContainer _panel = null!;
    private ScrollContainer _scroll = null!;
    private VBoxContainer _rows = null!;
    private bool _saveAllowed = true, _settingsAllowed = true, _newGameAllowed = true;
    private string _saveReason = "";
    private bool _arranging, _showingScrollHint;
    private int _selected = 2;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.CreateEntry(journey: true);
        var shade = new ColorRect { Color = new("051225b8"), MouseFilter = MouseFilterEnum.Ignore };
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); AddChild(shade);
        var center = new CenterContainer { MouseFilter = MouseFilterEnum.Ignore };
        AddChild(center); center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        _panel = new PanelContainer { Name = "SystemMenuWindow", MouseFilter = MouseFilterEnum.Ignore }; center.AddChild(_panel);
        var pad = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        pad.AddThemeConstantOverride("margin_left", ContentMarginX);
        pad.AddThemeConstantOverride("margin_right", ContentMarginX);
        pad.AddThemeConstantOverride("margin_top", ContentMarginY);
        pad.AddThemeConstantOverride("margin_bottom", ContentMarginY);
        _panel.AddChild(pad);
        var column = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        column.AddThemeConstantOverride("separation", ColumnSeparation); pad.AddChild(column);
        _title = new Label { Name = "SystemMenuTitle", HorizontalAlignment = HorizontalAlignment.Center };
        column.AddChild(_title);
        _scroll = new ScrollContainer { Name = "SystemMenuReading", SizeFlagsVertical = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        column.AddChild(_scroll);
        _scroll.GetVScrollBar().VisibilityChanged += SyncScrollHint;
        _rows = new VBoxContainer { Theme = StoryTheme.CreateEntry(journey: true, groupedRows: true), SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _rows.AddThemeConstantOverride("separation", RowSeparation); _scroll.AddChild(_rows);
        string[] names = ["Save", "Load", "Settings", "NewGame", "Quit"];
        for (int index = 0; index < names.Length; index++)
        {
            if (index == 3) _rows.AddChild(CreateDivider(top: 4, bottom: 4));
            var button = new Button { Name = "System" + names[index], CustomMinimumSize = new(0, 64),
                AutowrapMode = TextServer.AutowrapMode.WordSmart,
                FocusMode = FocusModeEnum.None, MouseFilter = MouseFilterEnum.Ignore };
            StoryTheme.EntryChoice(button); _rows.AddChild(button); _buttons.Add(button);
        }
        _noticeDivider = CreateDivider(top: 6, bottom: 2);
        _noticeDivider.Visible = false;
        _rows.AddChild(_noticeDivider);
        _notice = new Label { Name = "SystemMenuNotice", AutowrapMode = TextServer.AutowrapMode.WordSmart,
            SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore, Visible = false };
        _notice.AddThemeColorOverride("font_color", StoryTheme.Unavailable);
        _rows.AddChild(_notice);
        _hint = new Label { Name = "SystemMenuHint", HorizontalAlignment = HorizontalAlignment.Center,
            AutowrapMode = TextServer.AutowrapMode.WordSmart, MouseFilter = MouseFilterEnum.Ignore };
        _hint.ThemeTypeVariation = StoryTheme.HintRole; column.AddChild(_hint);
        RefreshInputHints();
        Resized += OnResized;
        GetWindow().SizeChanged += SuspendPointer;
    }
    public override void _ExitTree() => GetWindow().SizeChanged -= SuspendPointer;
    private static MarginContainer CreateDivider(int top, int bottom)
    {
        var wrap = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        wrap.AddThemeConstantOverride("margin_top", top);
        wrap.AddThemeConstantOverride("margin_bottom", bottom);
        wrap.AddChild(new ColorRect { Color = new("2d4766"), CustomMinimumSize = new(0, 1),
            SizeFlagsHorizontal = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore });
        return wrap;
    }
    private void OnResized() => Arrange();
    private void Arrange(bool forceScrollHint = false)
    {
        if (_arranging) return;
        _arranging = true;
        try
        {
            _pointer.Suspend();
            float width = Math.Min(MaxPanelWidth, Math.Max(1f, Size.X - 64f));
            float maxHeight = Math.Min(MaxPanelHeight, Math.Max(1f, Size.Y - 64f));
            var frame = _panel.GetThemeStylebox("panel").GetMinimumSize() + new Vector2(ContentMarginX * 2, ContentMarginY * 2);
            float innerWidth = Math.Max(1f, width - frame.X);

            _title.CustomMaximumSize = new(innerWidth, -1); _title.Size = new(innerWidth, 0);
            _notice.CustomMaximumSize = new(innerWidth, -1); _notice.Size = new(innerWidth, 0);
            float rowsHeight = MeasureRows(innerWidth);

            SetHintText(includeScrollHint: forceScrollHint);
            _hint.CustomMaximumSize = new(innerWidth, -1); _hint.Size = new(innerWidth, 0);
            float chrome = frame.Y + _title.GetMinimumSize().Y + _hint.GetMinimumSize().Y + ColumnSeparation * 2;
            float maxScroll = Math.Max(64f, maxHeight - chrome);
            bool overflow = forceScrollHint || rowsHeight > maxScroll + 1f;
            if (overflow && !forceScrollHint)
            {
                SetHintText(includeScrollHint: true);
                _hint.Size = new(innerWidth, 0);
                chrome = frame.Y + _title.GetMinimumSize().Y + _hint.GetMinimumSize().Y + ColumnSeparation * 2;
                maxScroll = Math.Max(64f, maxHeight - chrome);
            }
            float scrollHeight = overflow ? MathF.Floor(maxScroll) : MathF.Ceiling(rowsHeight);
            _scroll.CustomMinimumSize = new(0, Math.Min(scrollHeight, MathF.Floor(maxScroll)));
            _panel.CustomMinimumSize = new(width, 0);
        }
        finally { _arranging = false; }
    }
    private float MeasureRows(float innerWidth)
    {
        float height = 0f;
        int visible = 0;
        foreach (Control child in _rows.GetChildren().OfType<Control>())
        {
            if (!child.Visible) continue;
            if (child is Label label) label.Size = new(innerWidth, 0);
            else if (child is Button button) button.Size = new(innerWidth, 0);
            height += child.GetCombinedMinimumSize().Y;
            visible++;
        }
        if (visible > 1) height += (visible - 1) * RowSeparation;
        return height;
    }

    internal void Present(bool save, string saveReason, bool settings, bool newGame,
        Action showSave, Action showLoad, Action showSettings, Action showEntry, Action quit)
    {
        _pointer.Suspend();
        _actions = [showSave, showLoad, showSettings, showEntry, quit];
        _saveAllowed = save; _saveReason = saveReason;
        _settingsAllowed = settings; _newGameAllowed = newGame;
        _title.Text = GameText.Get("system.title");
        string[] keys = ["entry.save-menu", "entry.load-menu", "ui.settings.title", "entry.new-menu", "entry.quit-menu"];
        bool[] allowed = [save, save, settings, newGame, true];
        for (int index = 0; index < _buttons.Count; index++)
        {
            _buttons[index].Text = GameText.Get(keys[index]);
            _buttons[index].Disabled = !allowed[index];
        }
        RefreshInputHints();
        Select(_selected);
    }
    internal void RefreshInputHints()
    {
        UpdateNotice();
        Arrange();
    }
    private void UpdateNotice()
    {
        var lines = new List<string>(3);
        if (!_saveAllowed && !string.IsNullOrWhiteSpace(_saveReason))
            lines.Add(GameText.Get("system.save-load-notice", _saveReason));
        if (!_settingsAllowed && !_newGameAllowed)
            lines.Add(GameText.Get("system.settings-new-reason"));
        else if (!_settingsAllowed)
            lines.Add(GameText.Get("system.settings-reason"));
        else if (!_newGameAllowed)
            lines.Add(GameText.Get("system.new-reason"));
        if (!Input.MenuPadAvailable)
            lines.Add(GameText.Get("system.no-pad"));
        string text = string.Join("\n", lines);
        _notice.Text = text;
        bool hasNotice = text.Length > 0;
        _noticeDivider.Visible = hasNotice;
        _notice.Visible = hasNotice;
    }
    private void SetHintText(bool includeScrollHint)
    {
        _showingScrollHint = includeScrollHint;
        _hint.Text = GameText.Get("system.hint", Input.CompactHint(GameAction.Confirm), Input.CompactHint(GameAction.Cancel));
        if (includeScrollHint)
            _hint.Text += "\n" + GameText.Get("host.menu-reading", Input.CompactHint(GameAction.Left), Input.CompactHint(GameAction.Right));
    }
    private void SyncScrollHint()
    {
        if (_arranging) return;
        bool barVisible = _scroll.GetVScrollBar().Visible;
        if (barVisible == _showingScrollHint) return;
        Arrange(forceScrollHint: barVisible);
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
                if (hover >= 0 && hover != _selected && !_buttons[hover].Disabled) Select(hover);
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
