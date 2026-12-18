using Godot;
using Sf2.Remake.Application.Runtime;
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
    private readonly MenuInteraction _interaction = new();
    private Action[] _actions = [];
    private Label _title = null!, _notice = null!, _hint = null!;
    private Control _noticeDivider = null!;
    private ModalWindowShell _shell;
    private ScrollContainer _scroll = null!;
    private VBoxContainer _rows = null!;
    private bool _saveAllowed = true, _settingsAllowed = true, _newGameAllowed = true;
    private string _saveReason = "";
    private bool _arranging, _showingScrollHint;
    private int _selected = 2;

    public override void _Ready()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect); Theme = StoryTheme.CreateEntry(journey: true);
        _shell = UiPrimitives.CreateModalShell(this, "SystemMenuWindow", StoryTheme.ShadeModal,
            panelFilter: MouseFilterEnum.Ignore, marginX: ContentMarginX, marginY: ContentMarginY, separation: ColumnSeparation);
        _title = new Label { Name = "SystemMenuTitle", HorizontalAlignment = HorizontalAlignment.Center };
        _shell.Body.AddChild(_title);
        _scroll = UiPrimitives.ReadingScroll("SystemMenuReading");
        _shell.Body.AddChild(_scroll);
        _scroll.GetVScrollBar().VisibilityChanged += SyncScrollHint;
        _rows = new VBoxContainer { Theme = StoryTheme.CreateEntry(journey: true, groupedRows: true), SizeFlagsHorizontal = SizeFlags.ExpandFill };
        _rows.AddThemeConstantOverride("separation", RowSeparation); _scroll.AddChild(_rows);
        string[] names = ["Save", "Load", "Settings", "EnemyTargeting", "NewGame", "Quit"];
        for (int index = 0; index < names.Length; index++)
        {
            if (index == 4) _rows.AddChild(UiPrimitives.Divider(top: 4, bottom: 4));
            var button = UiPrimitives.ChoiceButton("System" + names[index], minHeight: 64f, ignoreMouse: true);
            _rows.AddChild(button); _buttons.Add(button);
        }
        _noticeDivider = UiPrimitives.Divider(top: 6, bottom: 2);
        _noticeDivider.Visible = false;
        _rows.AddChild(_noticeDivider);
        _notice = UiPrimitives.WrappingLabel("SystemMenuNotice", expandHorizontal: true);
        _notice.Visible = false;
        _notice.AddThemeColorOverride("font_color", StoryTheme.Unavailable);
        _rows.AddChild(_notice);
        _hint = UiPrimitives.WrappingLabel("SystemMenuHint", hint: true, alignment: HorizontalAlignment.Center);
        _shell.Body.AddChild(_hint);
        RefreshInputHints();
        Resized += OnResized;
        GetWindow().SizeChanged += SuspendPointer;
    }
    public override void _ExitTree() => GetWindow().SizeChanged -= SuspendPointer;
    private void OnResized() => Arrange();
    private void Arrange(bool forceScrollHint = false, bool suspendPointer = true)
    {
        if (_arranging) return;
        _arranging = true;
        try
        {
            var previousBounds = _shell.Panel.GetGlobalRect();
            if (suspendPointer) _interaction.Suspend();
            var bounds = _shell.FitCentered(Size, MaxPanelWidth, MaxPanelHeight, fixedHeight: false);
            float width = bounds.X, maxHeight = bounds.Y;
            var frame = _shell.Panel.GetThemeStylebox("panel").GetMinimumSize() + new Vector2(ContentMarginX * 2, ContentMarginY * 2);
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
            if (!suspendPointer && previousBounds.HasArea() && !_shell.Panel.GetGlobalRect().IsEqualApprox(previousBounds))
                _interaction.Suspend();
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
        EnemyTargetingSelection targeting, Action showSave, Action showLoad, Action showSettings,
        Action showStrategy, Action showEntry, Action quit)
    {
        _interaction.Suspend();
        _actions = [showSave, showLoad, showSettings, showStrategy, showEntry, quit];
        _saveAllowed = save; _saveReason = saveReason;
        _settingsAllowed = settings; _newGameAllowed = newGame;
        _title.Text = GameText.Get("system.title");
        string[] keys = ["entry.save-menu", "entry.load-menu", "ui.settings.title", "system.strategy", "entry.new-menu", "entry.quit-menu"];
        bool[] allowed = [save, save, settings, targeting.Allowed, newGame, true];
        for (int index = 0; index < _buttons.Count; index++)
        {
            _buttons[index].Text = GameText.Get(keys[index]);
            _buttons[index].Disabled = !allowed[index];
        }
        var strategy = _buttons[3];
        // An unsupported start has no editable journey. A terminal battle still has a live policy.
        if (targeting.Error != "enemy-targeting-unavailable" || targeting is { ThisBattle: not null, NextBattle: null })
            strategy.Text += "\n" + GameText.StrategySummary(targeting.ThisBattle, targeting.NextBattle);
        if (targeting.Error is { } reason) strategy.Text += "\n" + GameText.StrategyError(reason);
        UpdateNotice();
        Arrange();
        Select(_selected);
    }
    internal void RefreshInputHints()
    {
        string previousNotice = _notice.Text;
        bool previousNoticeVisible = _notice.Visible;
        string previousHint = _hint.Text;
        UpdateNotice();
        SetHintText(includeScrollHint: _showingScrollHint);
        if (_notice.Text != previousNotice || _notice.Visible != previousNoticeVisible ||
            _hint.Text != previousHint || _shell.Panel.Size == Vector2.Zero)
            Arrange(suspendPointer: false);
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
        Select(index); _interaction.Suspend(); _actions[index]();
    }
    internal int SelectedIndex => _selected;
    internal bool Handle(GameAction action)
    {
        _interaction.Suspend();
        if (action is GameAction.Cancel or GameAction.Menu) Resume();
        else if (action is GameAction.Left or GameAction.Right)
            _scroll.ScrollVertical += action == GameAction.Left ? -112 : 112;
        else if (action is GameAction.Up or GameAction.Down)
            Select(MenuInteraction.StepIndex(_selected, _buttons.Count, action == GameAction.Up ? -1 : 1, i => !_buttons[i].Disabled));
        else if (action == GameAction.Confirm && !_buttons[_selected].Disabled) Activate(_selected);
        else return false;
        return true;
    }
    internal void SuspendPointer() => _interaction.Suspend();
    public override void _Process(double delta)
    {
        if (!IsVisibleInTree() || !GetWindow().HasFocus()) { _interaction.Suspend(); return; }
        _interaction.ReleaseIfNeutral();
    }
    internal void HandlePointer(InputEvent input)
    {
        if (!GetWindow().HasFocus()) { _interaction.Suspend(); return; }
        if (input is not InputEventMouse mouse) return;
        int hit = Hit(mouse.Position);
        _interaction.HandleListPointer(
            input,
            hit,
            hit >= 0 ? _buttons[hit].GetGlobalRect() : default,
            GetGlobalRect(),
            this,
            blocked: false,
            onHover: index => { if (index != _selected) Select(index); },
            onActivate: Activate,
            onBack: Resume,
            onWheel: (pos, step) => { if (_scroll.GetGlobalRect().HasPoint(pos)) _scroll.ScrollVertical += step; },
            wheelStep: 96);
    }
    private int Hit(Vector2 position) => MenuInteraction.HitButton(_buttons, position, _ => _scroll, button => !button.Disabled);
}
