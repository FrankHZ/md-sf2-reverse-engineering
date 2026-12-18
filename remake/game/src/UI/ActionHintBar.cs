using Godot;

namespace Sf2.Remake.GodotAdapter.UI;

internal readonly record struct ActionHintItem(string Badge, string Label);

internal readonly record struct ActionBarButtonSpec(
    string Badge,
    string Label,
    bool Visible,
    bool Enabled,
    Action? OnPressed,
    string? Tooltip = null);

internal readonly record struct ActionHintSpec(
    bool Visible,
    IReadOnlyList<ActionHintItem> Items,
    string? StatusNotice = null,
    ActionBarButtonSpec? SecondaryAction = null,
    ActionBarButtonSpec? MenuAction = null);

// Host-owned bottom dock aligned to StoryDialoguePanel's 1440px rail:
// gold-framed content-hugging hint capsule on the left, open transparent center,
// and a matching gold-framed action capsule (Adventure / Menu) on the right.
internal sealed partial class ActionHintBar : Control
{
    private readonly PanelContainer _capsule = new()
    {
        Name = "HintCapsule",
        MouseFilter = MouseFilterEnum.Stop,
        Visible = false,
    };
    private readonly PanelContainer _actionCapsule = new()
    {
        Name = "ActionCapsule",
        MouseFilter = MouseFilterEnum.Stop,
        Visible = false,
    };
    private readonly VBoxContainer _root = new()
    {
        Alignment = BoxContainer.AlignmentMode.Center,
        MouseFilter = MouseFilterEnum.Ignore,
    };
    private readonly Label _status = new()
    {
        Name = "ActionStatusNotice",
        ThemeTypeVariation = StoryTheme.HintRole,
        AutowrapMode = TextServer.AutowrapMode.WordSmart,
        Visible = false,
        MouseFilter = MouseFilterEnum.Ignore,
    };
    private readonly HFlowContainer _itemsRow = new()
    {
        Name = "HintItems",
        SizeFlagsHorizontal = SizeFlags.ExpandFill,
        SizeFlagsVertical = SizeFlags.ShrinkCenter,
        MouseFilter = MouseFilterEnum.Ignore,
    };
    private readonly HBoxContainer _actionsRow = new()
    {
        Name = "ActionBarButtons",
        SizeFlagsVertical = SizeFlags.ShrinkCenter,
        MouseFilter = MouseFilterEnum.Ignore,
    };
    private readonly List<(HBoxContainer Group, PanelContainer Pill, Label Badge, Label Verb)> _pool = [];
    private readonly StyleBoxFlat _pillStyle = StoryTheme.KeycapPillStyle();

    private HBoxContainer _secondaryRow = null!;
    private PanelContainer _secondaryPill = null!;
    private HBoxContainer _menuRow = null!;
    private PanelContainer _menuPill = null!;
    private Label _menuBinding = null!;
    private Label _menuTitle = null!;
    internal Button SecondaryButton { get; private set; } = null!;
    internal Label SecondaryBinding { get; private set; } = null!;
    internal Label SecondaryTitle { get; private set; } = null!;
    internal Button MenuButton { get; private set; } = null!;

    private Action? _secondaryCallback;
    private Action? _menuCallback;
    private string _renderedKey = "";
    private Vector2 _arrangedUi;
    private bool _arranging;
    private bool _arrangeQueued;

    public override void _Ready()
    {
        Theme = StoryTheme.Create();
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 200;

        _capsule.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(horizontal: 18, vertical: 12));
        _actionCapsule.AddThemeStyleboxOverride("panel", StoryTheme.PanelFrame(horizontal: 16, vertical: 12));
        _root.AddThemeConstantOverride("separation", 4);
        _itemsRow.AddThemeConstantOverride("h_separation", 20);
        _itemsRow.AddThemeConstantOverride("v_separation", 6);
        _actionsRow.AddThemeConstantOverride("separation", 10);

        _status.AddThemeColorOverride("font_color", StoryTheme.Selected);
        _root.AddChild(_status);
        _root.AddChild(_itemsRow);
        _capsule.AddChild(_root);
        AddChild(_capsule);

        SecondaryButton = new Button
        {
            Name = "FieldMenuShortcut",
            Theme = StoryTheme.CreateActionBarButton(primary: false),
            FocusMode = FocusModeEnum.None,
            Visible = false,
        };
        SecondaryButton.Pressed += () => _secondaryCallback?.Invoke();
        (_secondaryRow, _secondaryPill, SecondaryBinding, SecondaryTitle) = BuildChipContent("FieldMenuEntry", "FieldMenuTitle", _pillStyle);
        SecondaryButton.AddChild(_secondaryRow);
        _actionsRow.AddChild(SecondaryButton);

        MenuButton = new Button
        {
            Name = "SystemMenuEntry",
            Theme = StoryTheme.CreateActionBarButton(primary: false),
            FocusMode = FocusModeEnum.None,
            Visible = false,
        };
        MenuButton.Pressed += () => _menuCallback?.Invoke();
        (_menuRow, _menuPill, _menuBinding, _menuTitle) = BuildChipContent("SystemMenuBadge", "SystemMenuEntryTitle", _pillStyle);
        MenuButton.AddChild(_menuRow);
        _actionsRow.AddChild(MenuButton);

        _actionCapsule.AddChild(_actionsRow);
        AddChild(_actionCapsule);
        _itemsRow.MinimumSizeChanged += QueueArrange;
        _capsule.MinimumSizeChanged += QueueArrange;
        _actionsRow.MinimumSizeChanged += QueueArrange;
        Hide();
    }

    private void QueueArrange()
    {
        if (_arranging || _arrangeQueued || !IsInsideTree() || !Visible || _arrangedUi.X <= 0) return;
        _arrangeQueued = true;
        Callable.From(() =>
        {
            _arrangeQueued = false;
            if (IsInsideTree() && Visible && _arrangedUi.X > 0)
                Arrange(_arrangedUi);
        }).CallDeferred();
    }

    private static (HBoxContainer Row, PanelContainer Pill, Label Binding, Label Title) BuildChipContent(
        string bindingName, string titleName, StyleBoxFlat pillStyle)
    {
        var row = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        row.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        row.AddThemeConstantOverride("separation", 8);
        var pill = new PanelContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        pill.AddThemeStyleboxOverride("panel", pillStyle);
        var binding = new Label
        {
            Name = bindingName,
            ThemeTypeVariation = StoryTheme.HintRole,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        binding.AddThemeColorOverride("font_color", StoryTheme.Selected);
        pill.AddChild(binding);
        var title = new Label
        {
            Name = titleName,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        row.AddChild(pill);
        row.AddChild(title);
        return (row, pill, binding, title);
    }

    internal void Present(ActionHintSpec spec, Vector2 uiSize)
    {
        _secondaryCallback = spec.SecondaryAction?.OnPressed;
        _menuCallback = spec.MenuAction?.OnPressed;

        if (!spec.Visible)
        {
            if (Visible) Hide();
            _capsule.Visible = false;
            _actionCapsule.Visible = false;
            MenuButton.Visible = false;
            MenuButton.Disabled = !(spec.MenuAction?.Enabled ?? false);
            SecondaryButton.Visible = false;
            _renderedKey = "";
            return;
        }

        string key = BuildRenderKey(spec);
        bool changed = key != _renderedKey;
        if (changed)
        {
            _renderedKey = key;
            ApplySpec(spec);
        }
        if (!Visible) Show();
        if (changed || !_arrangedUi.IsEqualApprox(uiSize))
        {
            Arrange(uiSize);
            if (changed) QueueArrange();
        }
    }

    private void ApplySpec(ActionHintSpec spec)
    {
        string notice = spec.StatusNotice?.Trim() ?? "";
        _status.Text = notice;
        _status.Visible = notice.Length > 0;

        int count = spec.Items.Count;
        while (_pool.Count < count) _pool.Add(CreateItem());
        for (int i = 0; i < _pool.Count; i++)
        {
            var entry = _pool[i];
            if (i < count)
            {
                var item = spec.Items[i];
                entry.Badge.Text = item.Badge;
                entry.Pill.Visible = !string.IsNullOrWhiteSpace(item.Badge);
                entry.Verb.Text = item.Label;
                entry.Group.Visible = true;
            }
            else
            {
                entry.Group.Visible = false;
            }
        }
        _itemsRow.Visible = count > 0;
        _capsule.Visible = count > 0 || _status.Visible;

        if (spec.SecondaryAction is { Visible: true } secondary)
        {
            bool hasBadge = !string.IsNullOrWhiteSpace(secondary.Badge);
            SecondaryBinding.Text = hasBadge ? secondary.Badge : "";
            _secondaryPill.Visible = hasBadge;
            SecondaryTitle.Text = secondary.Label;
            SecondaryButton.Disabled = !secondary.Enabled;
            _secondaryRow.Modulate = secondary.Enabled ? Colors.White : new Color(0.7f, 0.78f, 0.9f, 0.58f);
            SecondaryButton.TooltipText = secondary.Tooltip ?? "";
            SecondaryButton.Visible = true;
            SizeChip(SecondaryButton, _secondaryRow);
        }
        else
        {
            SecondaryButton.Visible = false;
        }

        if (spec.MenuAction is { Visible: true } menu)
        {
            bool hasBadge = !string.IsNullOrWhiteSpace(menu.Badge);
            _menuBinding.Text = hasBadge ? menu.Badge : "";
            _menuPill.Visible = hasBadge;
            _menuTitle.Text = menu.Label;
            MenuButton.Disabled = !menu.Enabled;
            _menuRow.Modulate = menu.Enabled ? Colors.White : new Color(0.7f, 0.78f, 0.9f, 0.58f);
            MenuButton.Visible = true;
            SizeChip(MenuButton, _menuRow);
        }
        else
        {
            MenuButton.Visible = false;
            MenuButton.Disabled = !(spec.MenuAction?.Enabled ?? false);
        }
        _actionCapsule.Visible = SecondaryButton.Visible || MenuButton.Visible;
    }

    private static void SizeChip(Button button, HBoxContainer row)
    {
        var content = row.GetCombinedMinimumSize();
        button.CustomMinimumSize = new(content.X + 28, MathF.Max(52, content.Y + 4));
    }

    private (HBoxContainer Group, PanelContainer Pill, Label Badge, Label Verb) CreateItem()
    {
        var group = new HBoxContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore,
            Visible = false,
        };
        group.AddThemeConstantOverride("separation", 8);
        var pill = new PanelContainer
        {
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        pill.AddThemeStyleboxOverride("panel", _pillStyle);
        var badge = new Label
        {
            ThemeTypeVariation = StoryTheme.HintRole,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        badge.AddThemeColorOverride("font_color", StoryTheme.Selected);
        pill.AddChild(badge);
        var verb = new Label
        {
            ThemeTypeVariation = StoryTheme.HintRole,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        group.AddChild(pill);
        group.AddChild(verb);
        _itemsRow.AddChild(group);
        return (group, pill, badge, verb);
    }

    internal void Arrange(Vector2 uiSize)
    {
        _arrangedUi = uiSize;
        if (_arranging || uiSize.X <= 0 || uiSize.Y <= 0) return;
        _arranging = true;
        try
        {
            var ui = new Rect2(Vector2.Zero, uiSize);
            var area = PresentationCanvas.MenuArea(ui);
            float areaMaxWidth = MathF.Max(160f, area.Size.X - 2 * StoryTheme.GameplayInset);
            float baseWidth = Mathf.Min(StoryTheme.ActionBarMaxWidth, areaMaxWidth);

            if (SecondaryButton.Visible) SizeChip(SecondaryButton, _secondaryRow);
            if (MenuButton.Visible) SizeChip(MenuButton, _menuRow);
            bool anyAction = SecondaryButton.Visible || MenuButton.Visible;
            _actionCapsule.Visible = anyAction;

            float actionWidth = 0f, actionHeight = 0f;
            if (anyAction)
            {
                var actionFrameMin = _actionCapsule.GetThemeStylebox("panel").GetMinimumSize();
                var actionsSize = _actionsRow.GetCombinedMinimumSize();
                actionWidth = MathF.Ceiling(actionFrameMin.X + actionsSize.X);
                actionHeight = MathF.Max(StoryTheme.ActionBarHeight, MathF.Ceiling(actionFrameMin.Y + actionsSize.Y));
            }

            float totalWidth = baseWidth;
            float actionReserve = anyAction ? actionWidth + 16f : 0f;
            float hSep = 20f;
            if (_capsule.Visible && _itemsRow.Visible)
            {
                var frameMin = _capsule.GetThemeStylebox("panel").GetMinimumSize();
                float maxInnerAtBase = MathF.Max(1f, baseWidth - actionReserve - frameMin.X);
                float singleRow20 = MeasureSingleRowWidth(20f);
                if (singleRow20 + 4f > maxInnerAtBase)
                {
                    hSep = 14f;
                    float singleRow14 = MeasureSingleRowWidth(hSep);
                    float neededWidth = MathF.Ceiling(singleRow14 + 4f + frameMin.X + actionReserve);
                    totalWidth = Mathf.Clamp(neededWidth, baseWidth, areaMaxWidth);
                }
                _itemsRow.AddThemeConstantOverride("h_separation", (int)hSep);
            }

            float capsuleWidth = 0f, capsuleHeight = 0f;
            if (_capsule.Visible)
            {
                var frameMin = _capsule.GetThemeStylebox("panel").GetMinimumSize();
                float maxCapsuleWidth = MathF.Max(160f, totalWidth - actionReserve);
                float maxInnerWidth = MathF.Max(1f, maxCapsuleWidth - frameMin.X);
                var (itemsWidth, itemsHeight) = MeasureItemsFlow(maxInnerWidth, hSep);
                float statusWidth = 0f, statusHeight = 0f;
                if (_status.Visible)
                {
                    _status.CustomMaximumSize = new(maxInnerWidth, -1);
                    var natural = _status.GetThemeFont("font").GetStringSize(_status.Text, HorizontalAlignment.Left, -1,
                        _status.GetThemeFontSize("font_size"));
                    float targetStatusWidth = MathF.Min(maxInnerWidth, MathF.Max(itemsWidth, natural.X + 4f));
                    _status.Size = new(targetStatusWidth, 0);
                    var statusMin = _status.GetMinimumSize();
                    statusWidth = MathF.Min(maxInnerWidth, MathF.Max(targetStatusWidth, statusMin.X));
                    statusHeight = statusMin.Y + (_itemsRow.Visible ? 4f : 0f);
                }
                float paddedItemsWidth = itemsWidth > 0f ? MathF.Min(maxInnerWidth, MathF.Ceiling(itemsWidth) + 4f) : 0f;
                float innerWidth = MathF.Min(maxInnerWidth, MathF.Max(paddedItemsWidth, MathF.Ceiling(statusWidth)));
                if (_itemsRow.Visible)
                {
                    _itemsRow.CustomMinimumSize = new(0f, MathF.Ceiling(itemsHeight));
                    _itemsRow.Size = new(innerWidth, MathF.Ceiling(itemsHeight));
                }
                capsuleWidth = MathF.Ceiling(frameMin.X + innerWidth);
                capsuleHeight = MathF.Max(StoryTheme.ActionBarHeight, MathF.Ceiling(frameMin.Y + statusHeight + itemsHeight));
            }

            float barHeight = MathF.Max(StoryTheme.ActionBarHeight, MathF.Max(capsuleHeight, actionHeight));
            Size = new(totalWidth, barHeight);
            Position = new(area.GetCenter().X - totalWidth / 2f, area.End.Y - StoryTheme.ActionBarBottomInset - barHeight);

            if (_capsule.Visible)
            {
                _capsule.CustomMinimumSize = new(capsuleWidth, capsuleHeight);
                _capsule.Size = new(capsuleWidth, capsuleHeight);
                _capsule.Position = new(0f, barHeight - capsuleHeight);
            }
            if (anyAction)
            {
                _actionCapsule.CustomMinimumSize = new(actionWidth, actionHeight);
                _actionCapsule.Size = new(actionWidth, actionHeight);
                _actionCapsule.Position = new(totalWidth - actionWidth, barHeight - actionHeight);
            }
        }
        finally
        {
            _arranging = false;
        }
    }

    private float MeasureSingleRowWidth(float hSep)
    {
        float width = 0f;
        int visibleCount = 0;
        foreach (var entry in _pool)
        {
            if (!entry.Group.Visible) continue;
            float itemW = entry.Group.GetCombinedMinimumSize().X;
            width += visibleCount > 0 ? hSep + itemW : itemW;
            visibleCount++;
        }
        return width;
    }

    private (float Width, float Height) MeasureItemsFlow(float maxWidth, float hSep)
    {
        if (!_itemsRow.Visible) return (0f, 0f);
        const float vSep = 6f;
        float flowWidth = 0f, flowHeight = 0f, rowW = 0f, rowH = 0f;
        int rowCount = 0;
        foreach (var entry in _pool)
        {
            if (!entry.Group.Visible) continue;
            var size = entry.Group.GetCombinedMinimumSize();
            if (rowW > 0f && rowW + hSep + size.X > maxWidth)
            {
                flowWidth = MathF.Max(flowWidth, rowW);
                flowHeight += (rowCount > 0 ? vSep : 0f) + rowH;
                rowCount++;
                rowW = size.X;
                rowH = size.Y;
            }
            else
            {
                rowW = rowW > 0f ? rowW + hSep + size.X : size.X;
                rowH = MathF.Max(rowH, size.Y);
            }
        }
        if (rowW > 0f)
        {
            flowWidth = MathF.Max(flowWidth, rowW);
            flowHeight += (rowCount > 0 ? vSep : 0f) + rowH;
        }
        return (flowWidth, flowHeight);
    }

    internal bool Covers(Vector2 uiPoint) => Visible && (
        (_capsule.IsVisibleInTree() && _capsule.GetGlobalRect().HasPoint(uiPoint)) ||
        (_actionCapsule.IsVisibleInTree() && _actionCapsule.GetGlobalRect().HasPoint(uiPoint)));

    internal void CancelPresses()
    {
        CancelButtonPress(MenuButton);
        CancelButtonPress(SecondaryButton);
    }

    private static void CancelButtonPress(Button? button)
    {
        if (button is not { ButtonPressed: true, Disabled: false }) return;
        button.Disabled = true;
        button.Disabled = false;
    }

    private static string BuildRenderKey(ActionHintSpec spec)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append(spec.StatusNotice ?? "").Append('|');
        foreach (var item in spec.Items)
            sb.Append(item.Badge).Append(':').Append(item.Label).Append(';');
        if (spec.SecondaryAction is { } s)
            sb.Append("|S:").Append(s.Visible).Append(',').Append(s.Enabled).Append(',').Append(s.Badge).Append(',').Append(s.Label);
        if (spec.MenuAction is { } m)
            sb.Append("|M:").Append(m.Visible).Append(',').Append(m.Enabled).Append(',').Append(m.Badge).Append(',').Append(m.Label);
        return sb.ToString();
    }

    internal object Observe()
    {
        var liveItems = _pool.Where(entry => entry.Group.IsVisibleInTree()).Select(entry => new
        {
            badge = entry.Pill.IsVisibleInTree() ? entry.Badge.Text : "",
            label = entry.Verb.Text,
            fontSize = entry.Verb.GetThemeFontSize("font_size"),
        }).ToArray();
        string summary = string.Join(" · ", liveItems.Select(item =>
            string.IsNullOrWhiteSpace(item.badge) ? item.label : $"{item.badge} {item.label}"));
        int hintFontSize = liveItems.Length > 0 ? liveItems[0].fontSize
            : _status.IsVisibleInTree() ? _status.GetThemeFontSize("font_size")
            : SecondaryTitle.IsVisibleInTree() ? SecondaryTitle.GetThemeFontSize("font_size")
            : _menuTitle.IsVisibleInTree() ? _menuTitle.GetThemeFontSize("font_size")
            : StoryTheme.HintSize;
        return new
        {
            visible = IsVisibleInTree(),
            rect = Battles.BattleMapViewport.Rectangle(GetGlobalRect()),
            capsuleVisible = _capsule.IsVisibleInTree(),
            capsuleRect = Battles.BattleMapViewport.Rectangle(_capsule.GetGlobalRect()),
            actionCapsuleVisible = _actionCapsule.IsVisibleInTree(),
            actionCapsuleRect = Battles.BattleMapViewport.Rectangle(_actionCapsule.GetGlobalRect()),
            status = _status.IsVisibleInTree() ? _status.Text : "",
            summary,
            items = liveItems,
            hintFontSize,
            secondaryVisible = SecondaryButton.IsVisibleInTree(),
            secondaryText = SecondaryButton.IsVisibleInTree()
                ? (_secondaryPill.Visible ? $"{SecondaryBinding.Text} {SecondaryTitle.Text}" : SecondaryTitle.Text)
                : "",
            secondaryRect = Battles.BattleMapViewport.Rectangle(SecondaryButton.GetGlobalRect()),
            menuVisible = MenuButton.IsVisibleInTree(),
            menuDisabled = MenuButton.Disabled,
            menuText = MenuButton.IsVisibleInTree()
                ? (_menuPill.Visible ? $"{_menuBinding.Text} {_menuTitle.Text}" : _menuTitle.Text)
                : "",
            menuRect = Battles.BattleMapViewport.Rectangle(MenuButton.GetGlobalRect()),
        };
    }
}
