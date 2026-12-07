using Godot;
using Sf2.Remake.GodotAdapter.UI;

namespace Sf2.Remake.GodotAdapter.Exploration;

internal sealed partial class PartyDetailsPanel
{
    private void FitMemberSlotGaps()
    {
        int gap = 4;
        if (_slotCount > 1 && _items.Size.Y > 0)
        {
            // Keep clean row breathing room unless wrapped long item names need that space.
            float rowHeight = _itemRows.Take(_slotCount).Sum(slot => slot.Surface.GetCombinedMinimumSize().Y);
            gap = Mathf.Clamp(Mathf.FloorToInt((_items.Size.Y - rowHeight) / (_slotCount - 1)), 0, gap);
        }
        if (_inventory.GetThemeConstant("separation") != gap)
            _inventory.AddThemeConstantOverride("separation", gap);
    }

    private void ConfigureMemberReaders()
    {
        var noFocusBox = new StyleBoxEmpty();
        _magicTitle.FocusMode = _itemsTitle.FocusMode = FocusModeEnum.All;
        _magicTitle.AddThemeStyleboxOverride("focus", noFocusBox);
        _itemsTitle.AddThemeStyleboxOverride("focus", noFocusBox);
        _magicTitle.FocusEntered += () => { FocusPane = 1; RefreshDetailPresentation(); };
        _itemsTitle.FocusEntered += () => { FocusPane = 2; RefreshDetailPresentation(); };
        foreach (var (title, pane) in new[] { (_magicTitle, 1), (_itemsTitle, 2) })
        {
            var button = ButtonFor!(null, () => ReadingControl(pane).GrabFocus());
            title.AddChild(button);
            button.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        }
        var reader = MemberPageButton.Stack(_spells);
        reader.SizeFlagsVertical = SizeFlags.ExpandFill;
        reader.AddChild(ButtonFor!(_magic, () => _magicTitle.GrabFocus()));
        _magic.AddChild(reader);
    }

    internal Control ReadingControl(int pane, int? slot = null) => pane == 1 ? _magicTitle :
        _slotCount > 0 ? _itemRows[slot ?? ItemSlot].Row : _itemsTitle;

    internal void MoveSlotFocus(int step)
    {
        if (_slotCount > 0)
            ReadingControl(2).FindValidFocusNeighbor(step < 0 ? Side.Top : Side.Bottom)?.GrabFocus();
    }

    // Flat SF2 main sheet shared by Member pages and Battle Direct Full inspection:
    // Name/Class | Divider | 50/50 2x4 Stats (with numeric HP/MP) | Divider | 50/50 Magic & Items | Hover Tooltip.
    private void BuildFlatSheet()
    {
        var root = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        root.AddThemeConstantOverride("separation", 6);
        int sideInset = MemberLayout ? 28 : 24;
        int columnGap = MemberLayout ? 32 : 24;
        var inset = UiPrimitives.Inset(root, left: sideInset, top: 18, right: sideInset, bottom: 18);
        AddChild(inset);
        inset.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        // 1. Identity header directly on the main panel surface.
        var identity = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        identity.AddThemeConstantOverride("separation", 2);
        identity.AddChild(_name);
        identity.AddChild(_class);
        root.AddChild(identity);

        root.AddChild(UiPrimitives.Divider(top: 2, bottom: 2));

        // 2. Classic SF2 2x4 attributes (equal 50/50 columns aligned with Magic & Items below).
        var statsBody = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        statsBody.AddThemeConstantOverride("separation", columnGap);
        var leftStats = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsStretchRatio = 1f, MouseFilter = MouseFilterEnum.Ignore };
        var rightStats = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsStretchRatio = 1f, MouseFilter = MouseFilterEnum.Ignore };
        leftStats.AddThemeConstantOverride("separation", 2);
        rightStats.AddThemeConstantOverride("separation", 2);
        statsBody.AddChild(leftStats);
        statsBody.AddChild(rightStats);

        _hpRow = StatRow((_hpTitle, _hpValue));
        _mpRow = StatRow((_mpTitle, _mpValue));
        leftStats.AddChild(StatRow(_stats[0]));  // LEVEL
        leftStats.AddChild(_hpRow);              // HP (numeric)
        leftStats.AddChild(_mpRow);              // MP (numeric)
        leftStats.AddChild(StatRow(_stats[4]));  // EXP
        rightStats.AddChild(StatRow(_stats[1])); // ATTACK
        rightStats.AddChild(StatRow(_stats[2])); // DEFENSE
        rightStats.AddChild(StatRow(_stats[3])); // AGILITY
        rightStats.AddChild(StatRow(_stats[5])); // MOVE
        root.AddChild(statsBody);

        root.AddChild(UiPrimitives.Divider(top: 2, bottom: 2));

        // 3. Equal 50/50 Magic and Items columns at primary level (zero sub-cards, zero idle row borders).
        var lists = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill, MouseFilter = MouseFilterEnum.Ignore };
        lists.AddThemeConstantOverride("separation", columnGap);
        root.AddChild(lists);
        BuildReadingColumn(lists, _magicTitle, _magic);
        BuildReadingColumn(lists, _itemsTitle, _items);

        // 4. Floating hover/focus tooltip overlay (does not steal list height; transparent at rest).
        _descriptionCard = new PanelContainer
        {
            Name = "DescriptionTooltip",
            ZIndex = 5,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        _descriptionCard.AddThemeStyleboxOverride("panel", _descriptionEmptyStyle);
        _descriptionCard.AddChild(_description);
        AddChild(_descriptionCard);
    }

    private static HBoxContainer StatRow((Label Title, Label Value) stat)
    {
        var row = new HBoxContainer { CustomMinimumSize = new(0, 44), MouseFilter = MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", 8);
        stat.Title.CustomMinimumSize = new(112, 44);
        stat.Title.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        stat.Value.CustomMinimumSize = new(0, 44);
        row.AddChild(stat.Title);
        row.AddChild(stat.Value);
        return row;
    }

    private static void BuildReadingColumn(HBoxContainer parent, Label title, ScrollContainer scroll)
    {
        var column = new VBoxContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            SizeFlagsVertical = SizeFlags.ExpandFill,
            SizeFlagsStretchRatio = 1f,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        column.AddThemeConstantOverride("separation", 4);
        column.AddChild(title);
        scroll.SizeFlagsVertical = SizeFlags.ExpandFill;
        column.AddChild(scroll);
        parent.AddChild(column);
    }
}
